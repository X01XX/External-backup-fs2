\ Implement the changes struct and functions.
\
#53171 constant changes-struct-id
    #3 constant changes-struct-number-cells

\ Struct fields.
0                           constant changes-header-disp    \ 16-bits [0] struct id, [1] use count.
changes-header-disp cell+   constant changes-m01-disp       \ 0->1 mask.
changes-m01-disp    cell+   constant changes-m10-disp       \ 1->0 mask.

0 value changes-mma    \ Storage for changes mma instance.

\ Init changes mma, return the addr of allocated memory.
: changes-mma-init ( num-items -- ) \ sets changes-mma.
    dup 1 <
    abort" changes-mma-init: Invalid number of items."

    cr ." Initializing Changes store."
    changes-struct-number-cells swap mma-new to changes-mma
;

\ Check if tos is an allocated changes.
: is-changes? ( tos -- bool )
    \ Check arg type.
    dup changes-mma mma-is-item?    \ tos bool
    if
        \ Check for use after deallocation.
        struct-get-id
        0<>                         \ bool
    else
        drop
        false                       \ f
    then
;

\ Start accessors.

\ Return the m01 field of a changes instance.
: changes-get-m01 ( cngs0 -- u)
    \ Check arg.
    assert( tos is-changes? )

    changes-m01-disp +  \ Add offset.
    @                   \ Fetch the field.
;

\ Set the m01 field of a changes instance, use only in this file.
: _changes-set-m01 ( u1 cngs0 -- )
    \ Check arg.
    assert( tos is-changes? )
    assert( tos changes-m01-disp + @ 0= )

    changes-m01-disp +  \ Add offset.
    !struct             \ Set the field.
;

\ Return the m10 field of a changes instance.
: changes-get-m10 ( cngs0 -- u)
    \ Check arg.
    assert( tos is-changes? )

    changes-m10-disp +  \ Add offset.
    @                   \ Fetch the field.
;

\ Set the m10 field of a changes instance, use only in this file.
: _changes-set-m10 ( u1 cngs0 -- )
    \ Check arg.
    assert( tos is-changes? )
    assert( tos changes-m10-disp + @ 0= )

    changes-m10-disp +  \ Add offset.
    !struct             \ Set the field.
;

\ End accessors.

\ Allocate a changes instance, field values will be zero.
: changes-allocate ( -- cngs )
    \ Allocate space.
    changes-struct-id changes-mma   \ id mma
    struct-allocate                 \ cngs
;

\ Create a changes from two numbers on the stack.
: changes-new ( msk-m10 msk-m01 -- addr)
    \ Check args.
    assert( tos is-mask? )
    assert( nos is-mask? )

    changes-allocate        \ m10 m01 addr

    \ Store fields.
    tuck                    \ m10 addr m01 addr
    _changes-set-m01        \ m10 addr

    tuck                    \ addr m10 addr
    _changes-set-m10        \ addr
;

\ Create a changes instance, from a state to a region.
: changes-new-state-to-region ( to-reg1 from-state0 -- cngs )
    \ Check args.
    assert( tos is-state? )
    assert( nos is-region? )

    \ Calc 1->0 mask.
    over region-edge-0-mask     \ t-reg1 f-sta0 e0-msk'
    dup #2 pick                 \ t-reg1 f-sta0 e0-msk' e0-msk' f-sta0
    state-and-mask-to-mask      \ t-reg1 f-sta0 e0-msk' m10'
    swap mask-deallocate        \ t-reg1 f-sta0 m10'

    \ Calc 0->1 mask.
    swap state-invert-to-mask   \ t-reg1 m10' s-zeros'
    rot region-edge-1-mask      \ m10' s-zeros' r-ones'
    2dup mask-and               \ m10' s-zeros' r-ones' m01'
    swap mask-deallocate
    swap mask-deallocate        \ m10' m01'

    \ Return.
    changes-new
;

\ Deallocate a changes.
: changes-deallocate ( cngs0 -- )
    \ Check arg type, and double deallocation.
    assert( tos is-changes? )

    dup struct-get-use-count      \ cngs0 count
    dup 0< abort" invalid use count"

    #2 <
    if
        \ Deallocate fields.
        dup changes-get-m01 mask-deallocate
        dup changes-get-m10 mask-deallocate

        \ Deallocate instance.
        changes-mma mma-deallocate
    else
        struct-dec-use-count
    then
;

\ Return the union of two changes.
: changes-calc-union ( cngs1 cngs0 -- cngs )
    \ Check args.
    assert( tos is-changes? )
    assert( nos is-changes? )

    over changes-get-m10    \ cngs1 cngs0 1m10
    over changes-get-m10    \ cngs1 cngs0 1m10 0m10
    mask-or                 \ cngs1 cngs0 m10'
    -rot                    \ m10' cngs1 cngs0
    changes-get-m01         \ m10' cngs1 0m01
    swap                    \ m10' 0m01 cngs1
    changes-get-m01         \ m10' 0m01 1m01
    mask-or                 \ m10' m01'
    changes-new             \ cngs
;

\ Return a state with all possible changes applied.
: changes-apply-to-state ( sta1 cngs0 -- sta )
    \ Check args.
    assert( tos is-changes? )
    assert( nos is-state? )

    2dup changes-get-m10            \ sta1 cngs0 sta1 m10
    mask-and                        \ sta1 cngs0 msk10'
    swap changes-get-m01            \ sta1 msk10' m01
    #2 pick state-invert-to-mask    \ sta1 msk10' m01 ~sta1'
    tuck mask-and                   \ sta1 msk10' ~sta1' msk01'
    swap mask-deallocate            \ sta1 msk10' msk01'
    2dup mask-or                    \ sta1 msk10' msk01' msk'
    swap mask-deallocate            \ sta1 msk10' msk'
    swap mask-deallocate            \ sta1 msk'
    2dup swap state-xor-mask        \ sta1 msk' result-state
    swap mask-deallocate            \ sta1 rslt
    nip                             \ rslt
;

: .changes ( cngs -- )
    \ Check arg.
    assert( tos is-changes? )

    \ Get the bit-change masks.
    dup changes-get-m10 swap    \ m10 rul0
    changes-get-m01             \ m10 m01

    \ Prep for loop.
    dup mask-get-num-bits   \ m10 m01 nb
    -1 swap                 \ m10 m01 -1 nb
    1-                      \ m10 m01 -1 nb-

    do
        \ Init sum.
        0               \ m10 m01 | sum

        \ Check m10
        i               \ m10 m01 | sum i
        #3 pick         \ m10 m01 | sum i m10
        mask-bit        \ m10 m01 | sum bt
        if
            1+          \ m10 m01 | sum
        then

        \ Check m01
        i               \ m10 m01 | sum i
        #2 pick         \ m10 m01 | sum i m01
        mask-bit        \ m10 m01 | sum bt
        if
            #2 +        \ m10 m01 | sum
        then

        \ Print changes position.
        case
              0 of ." XX" endof
              1 of ." 10" endof
             #2 of ." 01" endof
             #3 of ." Xx" endof
        endcase

        ." -"
    1 -loop

    \ m10 m01
    2drop
;

\ Create a changes instance, from a region to a state.
: changes-new-state-from-region ( to-state1 from-region0 -- cngs )
    \ Check args.
    assert( tos is-region? )
    assert( nos is-state? )
    cr ." changes-new-state-from-region: start: to: " over .state space ." from: " dup .region

    \ Calc 0->1 mask.
    dup region-edge-0-mask      \ t-sta1 f-reg0 e0-msk'
    dup #3 pick                 \ t-sta1 f-reg0 e0-msk' e0-msk' t-sta1
    state-and-mask-to-mask      \ t-sta1 f-reg0 e0-msk' m10'
    swap mask-deallocate        \ t-sta1 f-reg0 m01'

    \ Calc 1->0 mask.
    rot state-invert-to-mask    \ f-reg0 m01' s-zeros'
    rot region-edge-1-mask      \ m01' s-zeros' r-ones'
    2dup mask-and               \ m01' s-zeros' r-ones' m10'
    swap mask-deallocate
    swap mask-deallocate        \ m01' m10'

    \ Return.
    swap                        \ m10' m01'
    changes-new
    space ." cngs: " dup .changes cr
;

\ Put both changes masks on the stack.
: changes-get-masks ( cngs0 -- m10 m01 )
    \ Check arg.
    assert( tos is-changes? )

    dup changes-get-m10
    swap changes-get-m01
;

\ Return changes required to go from tos state to nos state.
: changes-new-state-to-state ( sta1 sta0 -- cngs )
    \ Check args.
    assert( tos is-state? )
    assert( nos is-state? )

    tuck state-xor-to-mask      \ sta0 d-msk'

    \ Calc 1->0 mask.
    2dup swap                   \ sta0 d-msk' d-msk' sta0
    state-and-mask-to-mask      \ sta0 d-msk' m10'
    -rot                        \ m10' sta0 d-msk'

    \ Calc 0->1 mask.
    swap state-invert-to-mask   \ m10' d-msk' 0-msk'
    2dup mask-and               \ m10' d-msk' 0-msk' m01'

    \ Clean up.
    swap mask-deallocate        \ m10' d-msk' m01'
    swap mask-deallocate        \ m10' m01'

    \ Return.
    changes-new                 \ cngs
;

\ Return the changes needed to translate a region (TOS) to another (NOS).
\ 0->1 = X->1 union 0->1.
\ 1->0 = X->0 union 1->0.
: change-masks-region-to-region ( reg-to reg-from -- m10 m01 )
    \ Check args.
    assert( tos is-region? )
    assert( nos is-region? )

    \ Get reg-from masks.
    dup region-calc-x-mask -rot \ fx reg-to reg-from
    dup region-calc-0-mask -rot \ fx f0 reg-to reg-from
    region-calc-1-mask swap     \ fx f0 f1 reg-to

    \ Get reg-to masks.
    dup region-calc-0-mask swap \ fx f0 f1 t0 reg-to
    region-calc-1-mask          \ fx f0 f1 t0 t1

    \ Calc changes m10.
    #4 pick #2 pick mask-and    \ fx f0 f1 t0 t1 | mx0'
    #3 pick #3 pick mask-and    \ fx f0 f1 t0 t1 | mx0' m10'
    2dup mask-or                \ fx f0 f1 t0 t1 | mx0' m10' c10'
    swap mask-deallocate        \ fx f0 f1 t0 t1 | mx0' c10'
    swap mask-deallocate        \ fx f0 f1 t0 t1 | c10

    \ Calc changes m01.
    #5 pick #2 pick mask-and    \ fx f0 f1 t0 t1 | c10 mx1'
    #5 pick #3 pick mask-and    \ fx f0 f1 t0 t1 | c10 mx1' m01'
    2dup mask-or                \ fx f0 f1 t0 t1 | c10 mx1' m01' c01
    swap mask-deallocate        \ fx f0 f1 t0 t1 | c10 mx1' c01
    swap mask-deallocate        \ fx f0 f1 t0 t1 | c10 c01

    \ Clean up.
    2swap 2drop                 \ fx f0 f1 c10 c01
    2swap 2drop                 \ fx c10 c01
    rot drop                    \ c10 c01
;

\ Return changes needed to translate a region (tos) to intersect with another (nos).
: changes-new-region-to-region ( reg-to reg-from -- cngs )
    \ Check args.
    assert( tos is-region? )
    assert( nos is-region? )

    \ cr ." changes-new-region-to-region: from: " dup .region space ." to " over .region
    change-masks-region-to-region           \ m10 m01
    changes-new                             \ cngs
    \ space ." = " dup .changes cr

;

\ Return true if two changes intersect, in at least one bit.
: changes-intersect? ( cngs1 cngs0 -- bool )
    \ Check args.
    assert( tos is-changes? )
    assert( nos is-changes? )

    \ Check intersection of m01.
    over changes-get-m01        \ cngs1 cngs0 1m01
    over changes-get-m01        \ cngs1 cngs0 1m01 0m01
    mask-and                    \ cngs1 cngs0 msk1'
    dup mask-is-zero?           \ cngs1 cngs0 msk1' bool
    swap mask-deallocate        \ cngs1 cngs0 bool
    ifnot
        2drop
        true
        exit
    then

    \ Check intersection of m10.
    changes-get-m10             \ cngs1 0m10
    swap changes-get-m10        \ 0m10 1m10
    mask-and                    \ msk2'
    dup mask-is-zero?           \ msk2' bool
    swap mask-deallocate        \ bool
    invert
;

\ Return the intersection of two changes.
: changes-intersection ( cngs1 cngs0 -- cngs )
    \ Check args.
    assert( tos is-changes? )
    assert( nos is-changes? )

    \ Intersect m10.
    over changes-get-m10        \ cngs1 cngs0 1m10
    over changes-get-m10        \ cngs1 cngs0 1m10 0m10
    mask-and                    \ cngs1 cngs0 m10

    \ Intersect m01.
    #2 pick changes-get-m01     \ cngs1 cngs0 m10 1m01
    #2 pick changes-get-m01     \ cngs1 cngs0 m10 1m01 0m01
    mask-and                    \ cngs1 cngs0 m10 m01

    \ Build result changes.
    changes-new                 \ cngs1 cngs0 r-cngs

    \ Clean up.
    nip nip
;

: changes-null? ( cngs0 -- bool )    \ Return true if changes masks are all zero.
    \ Check arg.
    assert( tos is-changes? )

    dup changes-get-m01     \ cngs0 m01
    mask-is-zero?           \ cngs0 bool
    ifnot
        drop
        false
        exit
    then

    changes-get-m10         \ m10
    mask-is-zero?           \ bool
;

: changes-not-null? ( cngs0 -- bool )    \ Return true if changes masks are not all zero.
    changes-null?
    invert
;

: changes-invert ( cngs0 -- cngs )  \ Return the inversion of a changes masks.
    \ Check arg.
    assert( tos is-changes? )

    dup changes-get-m10 mask-invert     \ cngs0 ~m10

    swap changes-get-m01 mask-invert    \ ~m10 ~m01

    changes-new
;

: changes-number-changes ( cngs0 -- u ) \ Return number of 1-bits in the changes masks.
    \ Check arg.
    assert( tos is-changes? )

    dup changes-get-m10 mask-num-bits-set   \ cngs0 n10
    swap                                    \ n10 cngs0
    changes-get-m01 mask-num-bits-set       \ n10 n01
    +
;

\ Return true if two changes are equal.
: changes-eq? ( cngs1 cngs0 -- bool )
    \ Check args.
    assert( tos is-changes? )
    assert( nos is-changes? )

    \ Check by address.
    2dup =          \ cngs1 cngs0 bool
    if
        2drop
        true
        exit
    then

    changes-get-masks   \ cngs1 0m10 0m01
    rot                 \ 0m10 0m01 cngs1
    changes-get-masks   \ 0m10 0m01 1m10 1m01
    rot                 \ 0m10 1m10 1m01 0m01
    masks-eq? -rot      \ bool 0m10 1m10
    masks-eq?           \ bool bool
    and                 \ bool
;

\ Return true if the tos changes is a superset of the nos changes.
: changes-superset-of? ( cngs-sub cngs-sup -- bool )
    \ Check args.
    assert( tos is-changes? )
    assert( nos is-changes? )

    over                    \ cngs-sub cngs-sup cngs-sub
    changes-intersection    \ cngs-sub cngs-int'
    tuck                    \ cngs-int' cngs-sub cngs-int'
    changes-eq?             \ cngs-int' bool
    swap changes-deallocate \ bool
;

\ Return false if a string is not a representation of a changes instance.
\
\ Otherwise, generate a changes instance from the string.
\ Like s" 01-10-XX-Xx-" changes-from-string
\ The right-most character is required.
: changes-from-string ( c-addr u -- rul t | f )

    \ Try early exit, if possible.

    \ Check min length.
    dup #3 <
    if
        2drop
        false
        exit
    then

    \ Check length is a multiple of 3.
    dup #3 mod 0<>
    if
        2drop
        false
        exit
    then

    \ Check the first separator character.
    over #2 + c@
    [char] - <>
    if
        over #2 + c@
        [char] _ <>
        if
            2drop
            false
            exit
        then
    then

    \ Get number bits.
    #3 /                    \ c-addr rb

    \ init changes masks.
    0 over mask-new -rot    \ m10 c-addr rb
    0 over mask-new -rot    \ m10 m01 c-addr rb

    0 do                    \ m10 m01 c-addr

        \ For each set of 3 characters, left to right.

        \ Shift masks left 1 bit.
        #1 pick mask-lshift-1
        #2 pick mask-lshift-1
        dup c@
        case
            [char] 0 of     \ m10 m01 c-addr
                1+ dup c@
                case
                    [char] 1 of
                        \ 01 found
                        over mask-add-1
                    endof
                    \ Unrecognized char, exit with false.
                    2drop
                    mask-deallocate
                    mask-deallocate
                    unloop
                    false
                    exit
                endcase
            endof
            [char] 1 of     \ m10 m01 c-addr
                1+ dup c@
                case
                    [char] 0 of
                        \ 10 found
                        #2 pick mask-add-1
                    endof
                    \ Unrecognized char, exit with false.
                    2drop
                    mask-deallocate
                    mask-deallocate
                    unloop
                    false
                    exit
                endcase
            endof
            [char] X of     \ m10 m01 c-addr
                1+ dup c@
                case
                    [char] X of
                        \ XX found, mask position remains 00.
                    endof
                    [char] x of
                        \ Xx found
                        over    mask-add-1
                        #2 pick mask-add-1
                    endof
                    \ Unrecognized char, exit with false.
                    2drop
                    mask-deallocate
                    mask-deallocate
                    unloop
                    false
                    exit
                endcase
            endof
            [char] x of     \ m10 m01 c-addr
                1+ dup c@
                case
                    [char] X of
                        \ xX found
                        over    mask-add-1
                        #2 pick mask-add-1
                    endof
                    [char] x of
                        \ xx found, mask position remains 00.
                    endof
                    \ Unrecognized char, exit with false.
                    2drop
                    mask-deallocate
                    mask-deallocate
                    unloop
                    false
                    exit
                endcase
            endof
            \ Unrecognized char.
            2drop
            mask-deallocate
            mask-deallocate
            unloop
            false
            exit
        endcase

        \ Check separator.
        1+ dup c@
        case
            [char] - of
            endof
            [char] _ of
            endof
            \ Unrecognized char, exit with false.
            2drop
            mask-deallocate
            mask-deallocate
            unloop
            false
            exit
        endcase

        \ Point to next changes bit.
        1+

    loop
                                \ m10 m01 c-addr+
    drop                        \ m10 m01

    \ Allocate a new instance.
    changes-new                 \ cngs

    true
;

\ Return a changes instance from a string, or abort.
: changes-from-string-a ( c-addr u -- rul )
    changes-from-string    \ rul t | f
    invert abort" changes-from-string failed."
;

\ Return a copy of a changes instance.
: changes-copy ( cngs0 -- cngs )
    \ Check arg.
    assert( tos is-changes? )

    dup changes-get-m10     \ cngs m10
    swap                    \ m10 cngs
    changes-get-m01         \ m10 m01
    changes-new
;

\ Return the union of two changes.
: changes-union ( cngs1 cngs0 -- cngs )
    \ Check args.
    assert( tos is-changes? )
    assert( nos is-changes? )

    \ Calc the union of m10.
    over changes-get-m10        \ cngs1 cngs0 m10-1
    over changes-get-m10        \ cngs1 cngs0 m10-1 m10-0
    mask-union                  \ cngs1 cngs0 m10'

    \ Calc the union of m01.
    rot changes-get-m01         \ cngs0 m10' m01-1
    rot changes-get-m01         \ m10' m01-1 m01-0
    mask-union                  \ m10' m01'

    changes-new
;
