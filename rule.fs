\ Implement a rule struct and functions.
\
\ Represent how a rule changes bits.

#23131 constant rule-struct-id
    #4 constant rule-struct-number-cells

\ Struct fields.
0                           constant rule-header-disp   \ 16-bits, [0] struct id, [1] use count.
rule-header-disp    cell+   constant rule-m00-disp      \ 0->0 mask mask.
rule-m00-disp       cell+   constant rule-m11-disp      \ 1->0 mask mask.
rule-m11-disp       cell+   constant rule-changes-disp  \ A changes instance, containing 0->1 and 1->0 masks.

0 value rule-mma    \ Storage for rule mma instance.

: rule-mma-init ( num-items -- ) \ Init rule mma, return the addr of allocated memory.
    dup 1 <
    abort" rule-mma-init: Invalid number of items."

    cr ." Initializing Rule store."
    rule-struct-number-cells swap mma-new to rule-mma
;

\ Check instance type.

\ Check if tos is an allocated rule.
: is-rule? ( addr -- flag )
    \ Check arg type.
    dup rule-mma mma-is-item?   \ addr bool
    if
        \ Check for use after deallocation.
        struct-get-id
        0<>                     \ bool
    else
        drop
        false                   \ f
    then
;

\ Start accessors.

: rule-get-m00 ( rul0 -- msk ) \ Return the m00 field of a rule instance.
    \ Check arg.
    assert( tos is-rule? )

    rule-m00-disp + \ Add offset.
    @               \ Fetch the field.
;

: _rule-set-m00 ( msk1 rul0 -- )  \ Set the m00 field of a rule instance, use only in this file.
    \ Check args.
    assert( tos is-rule? )
    assert( nos is-mask? )
    assert( tos rule-m00-disp + @ 0= )

    rule-m00-disp + \ Add offset.
    !struct         \ Set the field.
;

: rule-get-m11 ( rul0 -- msk ) \ Return the m11 field of a rule instance.
    \ Check arg.
    assert( tos is-rule? )

    rule-m11-disp + \ Add offset.
    @               \ Fetch the field.
;

: _rule-set-m11 ( msk1 rul0 -- )  \ Set the m11 field of a rule instance, use only in this file.
    \ Check args.
    assert( tos is-rule? )
    assert( nos is-mask? )
    assert( tos rule-m11-disp + @ 0= )

    rule-m11-disp + \ Add offset.
    !struct         \ Set the field.
;

: rule-get-changes ( rul0 -- cngs ) \ Return the changes field of a rule instance.
    \ Check arg.
    assert( tos is-rule? )

    rule-changes-disp + \ Add offset.
    @                   \ Fetch the field.
;

: _rule-set-changes ( cngs1 rul0 -- )  \ Set the changes field of a rule instance, use only in this file.
    \ Check args.
    assert( tos is-rule? )
    assert( nos is-changes? )
    assert( tos rule-changes-disp + @ 0= )

    rule-changes-disp + \ Add offset.
    !struct             \ Set the field.
;

: rule-get-m01 ( rul0 -- msk ) \ Return the m01 field of a rule instance.
    \ Check arg.
    assert( tos is-rule? )

    rule-get-changes    \ cngs
    changes-get-m01     \ msk
;

: _rule-set-m01 ( msk1 rul0 -- )  \ Set the m01 field of a rule instance, use only in this file.
    \ Check args.
    assert( tos is-rule? )
    assert( nos is-mask? )

    rule-get-changes    \ cngs
    _changes-set-m01
;

: rule-get-m10 ( rul0 -- msk ) \ Return the m10 field of a rule instance.
    \ Check arg.
    assert( tos is-rule? )

    rule-get-changes    \ cngs
    changes-get-m10     \ msk
;

: _rule-set-m10 ( msk1 rul0 -- )  \ Set the m10 field of a rule instance, use only in this file.
    \ Check args.
    assert( tos is-rule? )
    assert( nos is-mask? )

    rule-get-changes    \ cngs
    _changes-set-m10
;

\ End accessors.

\ Allocate a new rule, field values will be zero.
: rule-allocate ( -- rul )
    rule-struct-id rule-mma \ id mma
    struct-allocate         \ rul

    \ Add empty changes instance.
    changes-allocate        \ rul cngs
    over _rule-set-changes  \ rul
;

: rule-new ( sta-result sta-initial -- rul )    \ Create a rule from two masks on the stack.
    \ Check args.
    assert( tos is-state? )
    assert( nos is-state? )
    assert( 2dup states-same-num-bits? )

    \ Init rule.
    rule-allocate           \ s-r s-i rul

    \ Store fields.
    over                    \ s-r s-i rul s-i
    state-invert-to-mask    \ s-r s-i rul m-i-not'
    #3 pick                 \ s-r s-i rul m-i-not' s-r
    state-invert-to-mask    \ s-r s-i rul m-i-not' m-r-not'
    2dup mask-and           \ s-r s-i rul m-i-not' m-r-not' m00
    swap mask-deallocate    \ s-r s-i rul m-i-not' m00
    swap mask-deallocate    \ s-r s-i rul m00
    over _rule-set-m00      \ s-r s-i rul

    over                    \ s-r s-i rul s-r
    state-invert-to-mask    \ s-r s-i rul m-i-not'
    #3 pick                 \ s-r s-i rul m-i-not' s-r
    over swap               \ s-r s-i rul m-i-not' m-i-not' s-r
    state-and-mask-to-mask  \ s-r s-i rul m-i-not' m01
    swap mask-deallocate    \ s-r s-i rul m01
    over _rule-set-m01      \ s-r s-i rul

    over                    \ s-r s-i rul s-i
    #3 pick                 \ s-r s-i rul s-i s-r
    state-and-state-to-mask \ s-r s-i rul m11
    over _rule-set-m11      \ s-r s-i rul

    over                    \ s-r s-i rul s-i
    #3 pick                 \ s-r s-i rul s-i s-r
    state-invert-to-mask    \ s-r s-i rul s-i m-r-not'
    tuck swap               \ s-r s-i rul m-r-not' m-r-not' s-i
    state-and-mask-to-mask  \ s-r s-i rul m-r-not' m10
    swap mask-deallocate    \ s-r s-i rul m10
    over _rule-set-m10      \ s-r s-i rul

    \ Return result.
    nip nip                 \ rul
;

\ Return a rule from a sample.
: rule-new-from-sample ( smpl0 -- rul )
    \ Check arg.
    assert( tos is-sample? )

    dup sample-get-result       \ smpl0 rslt
    swap sample-get-initial     \ rslt init
    rule-new                    \ rul
;

: .rule ( rul0 -- ) \ Print a rule.
    \ Check arg.
    assert( tos is-rule? )

    \ Get the bit-change masks.
    dup rule-get-m00 swap   \ m00 rul0
    dup rule-get-m01 swap   \ m00 m01 rul0
    dup rule-get-m11 swap   \ m00 m01 m11 rul0
    rule-get-m10            \ m00 m01 m11 m10

    \ Prep for loop.
    dup mask-get-num-bits    \ m00 m01 m11 m10 nb
    -1 swap                     \ m00 m01 m11 m10 -1 nb
    1-                          \ m00 m01 m11 m10 -1 nb-

    do
        \ Init sum.
        0               \ m00 m01 m11 m10 | sum

        \ Check m00
        i               \ m00 m01 m11 m10 | sum i
        #5 pick         \ m00 m01 m11 m10 | sum i m00
        mask-bit        \ m00 m01 m11 m10 | sum bt
        if
            1+          \ m00 m01 m11 m10 | sum
        then

        \ Check m01
        i               \ m00 m01 m11 m10 | sum i
        #4 pick         \ m00 m01 m11 m10 | sum i m01
        mask-bit        \ m00 m01 m11 m10 | sum bt
        if
            #2 +        \ m00 m01 m11 m10 | sum
        then

        \ Check m11
        i               \ m00 m01 m11 m10 | sum i
        #3 pick         \ m00 m01 m11 m10 | sum i m11
        mask-bit        \ m00 m01 m11 m10 | sum bt
        if
            #4 +        \ m00 m01 m11 m10 | sum
        then

        \ Check m10
        i               \ m00 m01 m11 m10 | sum i
        #2 pick         \ m00 m01 m11 m10 | sum i m10
        mask-bit        \ m00 m01 m11 m10 | sum bt
        if
            #8 +        \ m00 m01 m11 m10 | sum
        then

        \ Print rule position.
        \ Of 4 masks, one or two can have a bit set and be valid.
        \ Not zero, three or four.
        case
              0 of ." 0?" endof
              1 of ." 00" endof
             #2 of ." 01" endof
             #3 of ." 0X" endof
             #4 of ." 11" endof
             #5 of ." XX" endof
             #6 of ." X1" endof
             #7 of ." 3?" endof
             #8 of ." 10" endof
             #9 of ." X0" endof
            #10 of ." Xx" endof
            #11 of ." 3?" endof
            #12 of ." 1X" endof
            #13 of ." 3?" endof
            #14 of ." 3?" endof
            #15 of ." 4?" endof
        endcase

        ." /"
    1 -loop

    \ m00 m01 m11 m10
    2drop 2drop
;

: rule-deallocate ( rul0 -- )   \ Deallocate a rule.
    \ Check arg type, and double deallocation.
    assert( tos is-rule? )

    dup struct-get-use-count      \ rule-addr count
    dup 0< abort" rule-deallocate: Invalid use count"

    #2 <
    if
        \ Deallocate masks.
        dup rule-get-m00 mask-deallocate
        dup rule-get-m11 mask-deallocate
        dup rule-get-changes changes-deallocate

        \ Deallocate instance.
        rule-mma mma-deallocate
    else
        struct-dec-use-count
    then
;

\ Return false if a string is not a representation of a rule.
\
\ Otherwise, generate a rule from the string.
\ Like s" 00/01/11/10/X0/x0/X1/x1/XX/xx/Xx/xX/" rule-from-string
\ The right-most character is required.
: rule-from-string ( c-addr u -- rul t | f )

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
    [char] / <>
    if
        over #2 + c@
        [char] _ <>
        if
            2drop
            false
            exit
        then
    then

    \ Get number rule bits.
    #3 /                    \ c-addr rb

    \ init rule masks.
    0 over mask-new -rot    \ m00 c-addr rb
    0 over mask-new -rot    \ m00 m01 c-addr rb
    0 over mask-new -rot    \ m00 m01 m11 c-addr rb
    0 over mask-new -rot    \ m00 m01 m11 m10 c-addr rb

    0 do                    \ m00 m01 m11 m10 c-addr

        \ For each set of 3 characters, left to right.

        \ Shift masks left 1 bit.
        #1 pick mask-lshift-1
        #2 pick mask-lshift-1
        #3 pick mask-lshift-1
        #4 pick mask-lshift-1
        dup c@
        case
            [char] 0 of     \ m00 m01 m11 m10 c-addr
                1+ dup c@
                case
                    [char] 0 of
                        \ 00 found
                        #4 pick mask-add-1
                    endof
                    [char] 1 of
                        \ 01 found
                        #3 pick mask-add-1
                    endof
                    \ Unrecognized char, or 0X, exit with false.
                    2drop
                    mask-deallocate
                    mask-deallocate
                    mask-deallocate
                    mask-deallocate
                    unloop
                    false
                    exit
                endcase
            endof
            [char] 1 of     \ m00 m01 m11 m10 c-addr
                1+ dup c@
                case
                    [char] 0 of
                        \ 10 found
                        #1 pick mask-add-1
                    endof
                    [char] 1 of
                        \ 11 found
                        #2 pick mask-add-1
                    endof
                    \ Unrecognized char, or 1X, exit with false.
                    2drop
                    mask-deallocate
                    mask-deallocate
                    mask-deallocate
                    mask-deallocate
                    unloop
                    false
                    exit
                endcase
            endof
            [char] X of     \ m00 m01 m11 m10 c-addr
                1+ dup c@
                case
                    [char] 0 of
                        \ X0 found
                        #4 pick mask-add-1  \ m00
                        #1 pick mask-add-1  \ m10
                    endof
                    [char] 1 of
                        \ X1 found
                        #3 pick mask-add-1  \ m01
                        #2 pick mask-add-1  \ m11
                    endof
                    [char] X of
                        \ XX found
                        #4 pick mask-add-1  \ m00
                        #2 pick mask-add-1  \ m11
                    endof
                    [char] x of
                        \ Xx found
                        #3 pick mask-add-1  \ m01
                        #1 pick mask-add-1  \ m10
                    endof
                    \ Unrecognized char, exit with false.
                    2drop
                    mask-deallocate
                    mask-deallocate
                    mask-deallocate
                    mask-deallocate
                    unloop
                    false
                    exit
                endcase
            endof
            [char] x of     \ m00 m01 m11 m10 c-addr
                1+ dup c@
                case
                    [char] 0 of
                        \ x0 found
                        #4 pick mask-add-1  \ m00
                        #1 pick mask-add-1  \ m10
                    endof
                    [char] 1 of
                        \ x1 found
                        #3 pick mask-add-1  \ m01
                        #2 pick mask-add-1  \ m11
                    endof
                    [char] X of
                        \ xX found
                        #3 pick mask-add-1  \ m01
                        #1 pick mask-add-1  \ m10
                    endof
                    [char] x of
                        \ xx found
                        #4 pick mask-add-1  \ m00
                        #2 pick mask-add-1  \ m11
                    endof
                    \ Unrecognized char, exit with false.
                    2drop
                    mask-deallocate
                    mask-deallocate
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
            mask-deallocate
            mask-deallocate
            unloop
            false
            exit
        endcase

        \ Check separator.
        1+ dup c@
        case
            [char] / of
            endof
            [char] _ of
            endof
            \ Unrecognized char, exit with false.
            2drop
            mask-deallocate
            mask-deallocate
            mask-deallocate
            mask-deallocate
            unloop
            false
            exit
        endcase

        \ Point to next rule bit.
        1+

    loop
                                \ m00 m01 m11 m10 c-addr+
    drop                        \ m00 m01 m11 m10

    \ Allocate a new rule.
    rule-allocate               \ m00 m01 m11 m10 rul

    \ Load masks.
    tuck _rule-set-m10          \ m00 m01 m11 rul
    tuck _rule-set-m11          \ m00 m01 rul
    tuck _rule-set-m01          \ m00 rul
    tuck _rule-set-m00          \ rul

    true
;

\ Return a rule from a string, or abort.
: rule-from-string-a ( c-addr u -- rul )
    rule-from-string    \ rul t | f
    invert abort" rule-from-string failed."
;

\ Return the number of bits used for a rule.
: rule-get-num-bits ( rul0 -- nb )
    \ Check arg.
    assert( tos is-rule? )

    rule-get-m00            \ m00
    mask-get-num-bits       \ nb
;

\ Return true if two rules have a different number of bits.
: rules-dif-num-bits? ( rul1 rul0 -- flag )
    \ Check args.
    assert( tos is-rule? )
    assert( nos is-rule? )

    rule-get-num-bits  \ rul1 nb0
    swap               \ nb0 rul1
    rule-get-num-bits  \ nb0 nb1
    <>
;

\ Return true if two rules have the same number of bits.
: rules-same-num-bits? ( rul1 rul0 -- flag )
    \ Check args.
    assert( tos is-rule? )
    assert( nos is-rule? )

    rule-get-num-bits  \ rul1 nb0
    swap               \ nb0 rul1
    rule-get-num-bits  \ nb0 nb1
    =
;

\ Return true if a rule is valid after a union.
: rule-valid-union? ( rul0 -- bool )
    \ Check arg.
    assert( tos is-rule? )

    \ Check for 1X.
    dup rule-get-m11        \ rul0 m11
    over rule-get-m10       \ rul0 m11 m10
    mask-and                \ rul0 m1x
    dup mask-is-zero?       \ rul0 m1x bool
    if
        mask-deallocate
    else
        mask-deallocate
        drop
        false
        exit
    then

    \ Check for 0X.
    dup rule-get-m00        \ rul0 m00
    over rule-get-m01       \ rul0 m00 m01
    mask-and                \ rul0 m0x
    dup mask-is-zero?       \ rul0 m0x bool
    swap mask-deallocate    \ rul0 bool
    nip                     \ bool
;

\ Return true if a rule is valid after an intersection.
: rule-valid-intersection? ( rul0 -- bool )
    \ Check arg.
    assert( tos is-rule? )

    \ Get mask for 0X.
    dup rule-get-m00        \ rul0 m00
    over rule-get-m01       \ rul0 m00 m01
    mask-or                 \ rul0 msk0x'

    \ Get mask for 1X.
    over rule-get-m11       \ rul0 msk0x' m11
    #2 pick rule-get-m10    \ rul0 msk0x' m11 m10
    mask-or                 \ rul0 msk0x' msk1x'

    \ Or both masks.
    2dup mask-or            \ rul0 msk0x' msk1x' mskxx'
    swap mask-deallocate    \ rul0 msk0x' mskxx'
    swap mask-deallocate    \ rul0 mskxx'

    \ Check results cover all bit positions.
    dup mask-all-bits?      \ rul0 mskxx' bool

    \ Clean up, return.
    swap mask-deallocate    \ rul0 bool
    nip                     \ bool
;

\ Return the union of two rules.
: rule-union ( rul1 rul0 -- rul t | f )
    \ Check args.
    assert( tos is-rule? )
    assert( nos is-rule? )
    assert( 2dup rules-same-num-bits? )

    \ Get union m00.
    over rule-get-m00
    over rule-get-m00
    mask-or -rot            \ m00' rul1 rul0

    \ Get union m01.
    over rule-get-m01
    over rule-get-m01
    mask-or -rot            \ m00' m01' rul1 rul0

    \ Get union m11.
    over rule-get-m11
    over rule-get-m11
    mask-or -rot            \ m00' m01' m11' rul1 rul0

    \ Get union m10.
    over rule-get-m10
    over rule-get-m10
    mask-or -rot            \ m00' m01' m11' m10' rul1 rul0

    \ Make new rule.
    2drop                   \ m00' m01' m11' m10'

    \ Init rule.
    rule-allocate           \ m00' m01' m11' m10' rul

    \ Load rule.
    tuck _rule-set-m10      \ m00' m01' m11' rul
    tuck _rule-set-m11      \ m00' m01' rul
    tuck _rule-set-m01      \ m00' rul
    tuck _rule-set-m00      \ rul

    \ Return
    dup rule-valid-union?   \ rul bool
    if
        true
    else
        rule-deallocate
        false
    then
;

\ Return the intersection of two rules.
: rule-intersection ( rul1 rul0 -- rul t | f )
    \ Check args.
    assert( tos is-rule? )
    assert( nos is-rule? )
    assert( 2dup rules-same-num-bits? )

    \ Get intersection m00.
    over rule-get-m00
    over rule-get-m00
    mask-and -rot           \ m00' rul1 rul0

    \ Get intersection m01.
    over rule-get-m01
    over rule-get-m01
    mask-and -rot           \ m00' m01' rul1 rul0

    \ Get intersection m11.
    over rule-get-m11
    over rule-get-m11
    mask-and -rot           \ m00' m01' m11' rul1 rul0

    \ Get intersection m10.
    over rule-get-m10
    over rule-get-m10
    mask-and -rot           \ m00' m01' m11' m10' rul1 rul0

    \ Make new rule.
    2drop                   \ m00' m01' m11' m10'

    \ Init rule.
    rule-allocate           \ m00' m01' m11' m10' rul

    \ Load rule.
    tuck _rule-set-m10      \ m00' m01' m11' rul
    tuck _rule-set-m11      \ m00' m01' rul
    tuck _rule-set-m01      \ m00' rul
    tuck _rule-set-m00      \ rul

    \ Return.
    dup rule-valid-intersection?    \ rul bool
    if
        true
    else
        rule-deallocate
        false
    then
;

\ Return true if two rules are equal.
: rules-eq? ( rul1 rul0 -- bool )
    \ Check args.
    assert( tos is-rule? )
    assert( nos is-rule? )
    assert( 2dup rules-same-num-bits? )

    \ Check m00.
    over rule-get-m00 over rule-get-m00 masks-eq?   \ rul1 rul0 bool
    if
    else
        2drop
        false
        exit
    then

    \ Check m01
    over rule-get-m01 over rule-get-m01 masks-eq?   \ rul1 rul0 bool
    if
    else
        2drop
        false
        exit
    then

    \ Check m11
    over rule-get-m11 over rule-get-m11 masks-eq?   \ rul1 rul0 bool
    if
    else
        2drop
        false
        exit
    then

    \ Check m10
    rule-get-m10 swap rule-get-m10 masks-eq?   \ bool
;

\ Return a rule's initial region.
: rule-get-initial-region ( rul0 -- reg )
    \ Check arg.
    assert( tos is-rule? )

    \ Get zeros.
    dup rule-get-m01 mask-invert    \ rul0 ~m01'
    over rule-get-m00 mask-invert   \ rul0 ~m01' ~m00'
    2dup mask-or                    \ rul0 ~m01' ~m00' m0x'
    swap mask-deallocate            \ rul0 ~m01' m0x'
    swap mask-deallocate            \ rul0 m0x'
    dup mask-invert                 \ rul0 m0x' ~m0x'
    swap mask-deallocate            \ rul0 ~m0x'
    dup mask-to-state               \ rul0 ~m0x' sta0s
    swap mask-deallocate            \ rul0 sta0s

    \ Get ones.
    over rule-get-m10               \ rul0 sta0s m10
    rot rule-get-m11                \ sta0s m10 m11
    mask-or                         \ sta0s m1x'
    dup mask-to-state               \ sta0s m1x' sta1s
    swap mask-deallocate            \ sta0s sta1s

    \ Return.
    region-new                      \ reg
;

\ Return the result of applying a rule to a state.
: rule-apply-to-state ( sta1 rul0 -- sta t | f )
    \ Check args.
    assert( tos is-rule? )
    assert( nos is-state? )
    \ cr ." rule-apply-to-state: " over .state space dup .rule cr

    \ Check rule can apply.
    over                            \ sta1 rul0 sta1
    over rule-get-initial-region    \ sta1 rul0 sta1 reg'
    \ cr ." rule initial region: " dup .region cr
    tuck region-superset-of-state?  \ sta1 rul0 reg' bool
    swap region-deallocate          \ sta1 rul0 bool
    ifnot
        2drop
        false
        \ cr ." rule-apply-to-state: exit 1" cr
        exit
    then

    \ Get mask of bits to change from 0 to 1.
    dup rule-get-m01        \ sta1 rul0 m01
    #2 pick                 \ sta1 rul0 m01 sta1
    state-invert-to-mask    \ sta1 rul0 m01 ~sta1'
    tuck mask-and           \ sta1 rel0 ~sta1' m01'
    swap mask-deallocate    \ sta1 rul0 m01'

    \ Get mask of bits to change from 1 to zero.
    swap rule-get-m10       \ sta1 m01' m10
    #2 pick                 \ sta1 m01' m10 sta1
    state-and-mask-to-mask  \ sta1 m01' m10'

    \ Combine the two change masks.
    2dup mask-or            \ sta1 m01' m10' mcng'
    swap mask-deallocate    \ sta1 m01' mcng'
    swap mask-deallocate    \ sta1 mcng'

    \ Get changed state.
    tuck                    \ mcng' sta1 mcng'
    swap state-xor-mask     \ mcng' sta
    swap mask-deallocate    \ sta
    true
;

\ Return true if the tos rule is a superset of the nos rule.
: rule-superset? ( rul1 rul0 -- bool )
    \ Check args.
    assert( tos is-rule? )
    assert( nos is-rule? )
    \ cr ." rule-superset?: start: " dup .rule space ." superset of: " over .rule cr

    \ Check 00 mask.
    over rule-get-m00 dup       \ rul1 rul0 1m00 1m00
    #2 pick rule-get-m00        \ rul1 rul0 1m00 1m00 0m00
    mask-and                    \ rul1 rul0 1m00 m00'
    tuck                        \ rul1 rul0 m00' 1m00 m00'
    masks-eq?                   \ rul1 rul0 m00' bool
    swap mask-deallocate        \ rul1 rul0 bool
    ifnot
        2drop
        false
        \ cr ." rule-superset?: exit 1: false" cr
        exit
    then

    \ Check 01 mask.
    over rule-get-m01 dup       \ rul1 rul0 1m01 1m01
    #2 pick rule-get-m01        \ rul1 rul0 1m01 1m01 0m01
    mask-and                    \ rul1 rul0 1m01 m01'
    tuck                        \ rul1 rul0 m01' 1m01 m01'
    masks-eq?                   \ rul1 rul0 m01' bool
    swap mask-deallocate        \ rul1 rul0 bool
    ifnot
        2drop
        false
        \ cr ." rule-superset?: exit 2: false" cr
        exit
    then

    \ Check 11 mask.
    over rule-get-m11 dup       \ rul1 rul0 1m11 1m11
    #2 pick rule-get-m11        \ rul1 rul0 1m11 1m11 0m11
    mask-and                    \ rul1 rul0 1m11 m11'
    tuck                        \ rul1 rul0 m11' 1m11 m11'
    masks-eq?                   \ rul1 rul0 m11' bool
    swap mask-deallocate        \ rul1 rul0 bool
    ifnot
        2drop
        false
        \ cr ." rule-superset?: exit 3: false" cr
        exit
    then

    \ Check 10 mask.
    swap rule-get-m10 dup       \ rul0 1m10 1m10
    rot rule-get-m10            \ 1m10 1m10 0m10
    mask-and                    \ 1m10 m10'
    tuck                        \ m10' 1m10 m10'
    masks-eq?                   \ m10' bool
    swap mask-deallocate        \ bool
    \ cr ." rule-superset?: exit 4: " dup .bool cr
;

: rule-subset? ( rul1 rul0 -- bool )
    swap rule-superset?
;

\ Return true if a rule contains at least one change.
: rule-includes-at-least-one-change? ( cngs1 rul0 -- bool )
    \ Check args.
    assert( tos is-rule? )
    assert( nos is-changes? )
    \ cr ." rule-includes-at-least-one-change?: start: " dup .rule space over .changes

    \ Check 0->1.
    over changes-get-m01            \ cngs1 rul0 c-m01
    over rule-get-m01               \ cngs1 rul0 c-m01 r-m01
    mask-and                        \ cngs1 rul0 a-m01'
    dup mask-is-zero?               \ cngs1 rul0 a-m01' bool
    swap mask-deallocate            \ cngs1 rul0 bool
    ifnot
        2drop
        \ space ." t" cr
        true
        exit
    then

    \ Check 1->0.
    rule-get-m10                    \ cngs1 r-m10
    swap changes-get-m10            \ r-m10 c-m10
    mask-and                        \ a-m10'
    dup mask-is-zero?               \ a-m10' bool
    swap mask-deallocate            \ bool
    invert
    \ space dup .bool cr
;

\ Return the initial region of a rule.
: rule-calc-initial-region ( rul0 -- reg0 )
    \ Check arg.
    assert( tos is-rule? )

    \ Calc most ones.
    dup rule-get-m11        \ rul0 m11
    over rule-get-m10       \ rul0 m11 m10
    mask-or                 \ rul0 most-ones'
    dup mask-to-state       \ rul0 most-ones-msk' most-ones-sta'
    swap mask-deallocate    \ rul0 most-ones-sta'
    swap                    \ most-ones-sta' rul0

    \ Calc most zeros.
    dup rule-get-m00        \ most-ones-sta' rul0 m00
    swap rule-get-m01       \ most-ones-sta' m00 m01
    mask-or                 \ most-ones-sta' zeros'
    dup mask-invert         \ most-ones-sta' zeros' most-zeros-msk'
    swap mask-deallocate    \ most-ones-sta' most-zeros-msk'
    dup mask-to-state       \ most-ones-sta' most-zeros-msk' most-zeros-sta'
    swap mask-deallocate    \ most-ones-sta' most-zeros-sta'

    region-new
;

\ Return the result region of a rule.
: rule-calc-result-region ( rul0 -- reg0 )
    \ Check arg.
    assert( tos is-rule? )

    \ Calc most ones.
    dup rule-get-m11        \ rul0 m11
    over rule-get-m01       \ rul0 m11 m10
    mask-or                 \ rul0 most-ones'
    dup mask-to-state       \ rul0 most-ones-msk' most-ones-sta'
    swap mask-deallocate    \ rul0 most-ones-sta'
    swap                    \ most-ones-sta' rul0

    \ Calc most zeros.
    dup rule-get-m00        \ most-ones-sta' rul0 m00
    swap rule-get-m10       \ most-ones-sta' m00 m01
    mask-or                 \ most-ones-sta' zeros'
    dup mask-invert         \ most-ones-sta' zeros' most-zeros-msk'
    swap mask-deallocate    \ most-ones-sta' most-zeros-msk'
    dup mask-to-state       \ most-ones-sta' most-zeros-msk' most-zeros-sta'
    swap mask-deallocate    \ most-ones-sta' most-zeros-sta'

    region-new
;

\ Return a rule, with its initial region restricted to a given region.
: rule-restrict-initial-region ( reg1 rul0 -- rul t | f )
    \ Check args.
    assert( tos is-rule? )
    assert( nos is-region? )
    over region-get-num-bits    \ reg1 rul0 rnb
    over rule-get-num-bits      \ reg1 rul0 rnb unb
    <> abort" num bits mismatch?"
    \ cr ." rule-restrict-initial-region: " over .region space dup .rule cr

    2dup rule-calc-initial-region       \ reg1 rul0 reg1 i-reg'
    tuck regions-intersect?             \ reg1 rul0 i-reg' bool
    swap region-deallocate              \ reg1 rul0 bool
    ifnot
        2drop
        false
        exit
    then

    \ Get the inverse of the region edge bits that are 1.
    swap dup region-edge-1-mask         \ rul0 reg1 e1-msk'
    dup mask-invert                     \ rul0 reg1 e1-msk' ~e1-msk'
    swap mask-deallocate                \ rul0 reg1 ~e1-msk'

    \ Get the inverse of the region edge bits that are 0.
    swap region-edge-0-mask             \ rul0 ~e1-msk' e0-msk'
    dup mask-invert                     \ rul0 ~e1-msk' e0-msk' ~e0-msk'
    swap mask-deallocate                \ rul0 ~e1-msk' ~e0-msk

    \ Calc new rule m00 and m01 masks, by masking out edge positions that s/b 1.
    rot                                 \ ~e1-msk' ~e0-msk rul0
    dup rule-get-m00                    \ ~e1-msk' ~e0-msk rul0 m00
    #3 pick                             \ ~e1-msk' ~e0-msk rul0 m00 ~e1-msk'
    mask-and swap                       \ ~e1-msk' ~e0-msk m00' rul0

    dup rule-get-m01                    \ ~e1-msk' ~e0-msk m00' rul0 m01
    #4 pick                             \ ~e1-msk' ~e0-msk m00' rul0 m01 ~e1-msk'
    mask-and swap                       \ ~e1-msk' ~e0-msk m00' m01' rul0

    \ Calc new rule m11 and m10 masks, by masking out edge positions that s/b 0.
    dup rule-get-m11                    \ ~e1-msk' ~e0-msk m00' m01' rul0 m11
    #4 pick                             \ ~e1-msk' ~e0-msk m00' m01' rul0 m11 ~e0-msk
    mask-and swap                       \ ~e1-msk' ~e0-msk m00' m01' m11' rul0

    rule-get-m10                        \ ~e1-msk' ~e0-msk m00' m01' m11' m10
    #4 pick                             \ ~e1-msk' ~e0-msk m00' m01' m11' m10 ~e0-msk
    mask-and                            \ ~e1-msk' ~e0-msk m00' m01' m11' m10'

    \ Allocate new rule.
    rule-allocate                       \ ~e1-msk' ~e0-msk m00' m01' m11' m10' rul

    \ Set rule masks.
    tuck _rule-set-m10                  \ ~e1-msk' ~e0-msk m00' m01' m11' rul
    tuck _rule-set-m11                  \ ~e1-msk' ~e0-msk m00' m01' rul
    tuck _rule-set-m01                  \ ~e1-msk' ~e0-msk m00' rul
    tuck _rule-set-m00                  \ ~e1-msk' ~e0-msk rul

    \ Clean up, return.
    swap mask-deallocate                \ ~e1-msk' rul'
    swap mask-deallocate                \ rul'

    true
;

\ Return a rule, with its result region restricted to a given region.
: rule-restrict-result-region ( reg1 rul0 -- rul t | f )
    \ Check args.
    assert( tos is-rule? )
    assert( nos is-region? )
    over region-get-num-bits    \ reg1 rul0 rnb
    over rule-get-num-bits      \ reg1 rul0 rnb unb
    <> abort" num bits mismatch?"

    2dup rule-calc-result-region        \ reg1 rul0 reg1 i-reg'
    tuck regions-intersect?             \ reg1 rul0 i-reg' bool
    swap region-deallocate              \ reg1 reg0 bool
    ifnot
        2drop
        false
        exit
    then

    \ Get the inverse of the region edge bits that are 1.
    swap dup region-edge-1-mask         \ rul0 reg1 e1-msk'
    dup mask-invert                     \ rul0 reg1 e1-msk' ~e1-msk'
    swap mask-deallocate                \ rul0 reg1 ~e1-msk'

    \ Get the inverse of the region edge bits that are 0.
    swap region-edge-0-mask             \ rul0 ~e1-msk' e0-msk'
    dup mask-invert                     \ rul0 ~e1-msk' e0-msk' ~e0-msk'
    swap mask-deallocate                \ rul0 ~e1-msk' ~e0-msk

    \ Calc new rule m00 and m10 masks, by masking out edge positions that s/b 1.
    rot                                 \ ~e1-msk' ~e0-msk rul0
    dup rule-get-m00                    \ ~e1-msk' ~e0-msk rul0 m00
    #3 pick                             \ ~e1-msk' ~e0-msk rul0 m00 ~e1-msk'
    mask-and swap                       \ ~e1-msk' ~e0-msk m00' rul0

    dup rule-get-m10                    \ ~e1-msk' ~e0-msk m00' rul0 m10
    #4 pick                             \ ~e1-msk' ~e0-msk m00' rul0 m10 ~e1-msk'
    mask-and swap                       \ ~e1-msk' ~e0-msk m00' m10' rul0

    \ Calc new rule m11 and m01 masks, by masking out edge positions that s/b 0.
    dup rule-get-m11                    \ ~e1-msk' ~e0-msk m00' m10' rul0 m11
    #4 pick                             \ ~e1-msk' ~e0-msk m00' m10' rul0 m11 ~e0-msk
    mask-and swap                       \ ~e1-msk' ~e0-msk m00' m10' m11' rul0

    rule-get-m01                        \ ~e1-msk' ~e0-msk m00' m10' m11' m01
    #4 pick                             \ ~e1-msk' ~e0-msk m00' m10' m11' m01 ~e0-msk
    mask-and                            \ ~e1-msk' ~e0-msk m00' m10' m11' m01'

    \ Allocate new rule.
    rule-allocate                       \ ~e1-msk' ~e0-msk m00' m10' m11' m01' rul

    \ Set rule masks.
    tuck _rule-set-m01                  \ ~e1-msk' ~e0-msk m00' m10' m11' rul
    tuck _rule-set-m11                  \ ~e1-msk' ~e0-msk m00' m10' rul
    tuck _rule-set-m10                  \ ~e1-msk' ~e0-msk m00' rul
    tuck _rule-set-m00                  \ ~e1-msk' ~e0-msk rul

    \ Clean up, return.
    swap mask-deallocate                \ ~e1-msk' rul'
    swap mask-deallocate                \ rul'

    true
;

\ Return a rule where the initial region and the result region
\ are restricted to a given region.
: rule-within-region ( reg1 rul0 -- rul t | f )
    \ Check args.
    assert( tos is-rule? )
    assert( nos is-region? )
    over region-get-num-bits        \ reg1 rul0 rnb
    over rule-get-num-bits          \ reg1 rul0 rnb unb
    <> abort" num bits mismatch?"
    \ cr ." rule-within-region: start" cr

    over swap                       \ reg1 reg1 rul0
    rule-restrict-initial-region    \ reg1, rul0' t | f
    ifnot
        drop
        false
        \ cr ." rule-within-region: exit 1" cr
        exit
    then

    tuck                            \ rul0' reg1 rul0'
    rule-restrict-result-region     \ rul0', rul0'' t | f
    if
        swap rule-deallocate
        true
        \ cr ." rule-within-region: exit 2" cr
    else
        rule-deallocate
        false
        \ cr ." rule-within-region: exit 3" cr
    then
;

: rule-copy ( rul0 -- rul )
    \ Check arg.
    assert( tos is-rule? )

    \ Allocate new rule.
    rule-allocate           \ rul0 rul

    over rule-get-m00 over _rule-set-m00    \ rul0 rul
    over rule-get-m01 over _rule-set-m01    \ rul0 rul
    over rule-get-m11 over _rule-set-m11    \ rul0 rul
    swap rule-get-m10 over _rule-set-m10    \ rul
;

\ Return a list of rules after subtraction an region-to-avoid from
\ a rule's initial region.
: rule-subtract-from-initial-region ( reg1 rul0 -- rul-lst t | f )
    assert( tos is-rule? )
    assert( nos is-region? )

    \ Check if rule initial region is wholly within the region to avoid.
    dup rule-calc-initial-region    \ reg1 rul0 i-reg'
    dup #3 pick region-superset?    \ reg1 rul0 i-reg' bool
    if
        region-deallocate
        2drop
        false
        exit
    then

    \ Init rule list.
    list-new swap                   \ reg1 rul0 rul-lst i-reg'

    \ Check if the rule initial region intersects the given region.
    dup #4 pick regions-intersect?  \ reg1 rul0 rul-lst i-reg' bool
    if
        \ Parse the rule.
        #3 pick over                \ reg1 rul0 rul-lst i-reg' reg1 i-reg'
        region-subtract             \ reg1 rul0 rul-lst i-reg' reg-lst'
        swap region-deallocate      \ reg1 rul0 rul-lst reg-lst1'

        \ Process each region.
        dup                                 \ reg1 rul0 rul-lst reg-lst' reg-lst'
        foreach                             \ reg1 rul0 rul-lst reg-lst' reg-lnk reg-x
            #4 pick                         \ reg1 rul0 rul-lst reg-lst' reg-lnk reg-x rul0
            rule-restrict-initial-region    \ reg1 rul0 rul-lst reg-lst' reg-lnk, rul0' t | f
            if
                #3 pick                     \ reg1 rul0 rul-lst reg-lst' reg-lnk rul0' rul-lst'
                list-push-struct            \ reg1 rul0 rul-lst reg-lst' reg-lnk
            then
        next-item
        region-list-deallocate              \ reg1 rul0 rul-lst
        nip                                 \ reg1 rul-lst
    else
        \ Save the whole rule.
        region-deallocate           \ reg1 rul0 rul-lst
        swap rule-copy              \ reg1 rul-lst rul0'
        over list-push-struct       \ reg1 rul-lst
    then

    nip                             \ rul-lst
    check-list-return
;

\ Return a list of rules after subtraction an region-to-avoid from
\ a rule's result region.
: rule-subtract-from-result-region ( reg1 rul0 -- rul-lst t | f )
    assert( tos is-rule? )
    assert( nos is-region? )

    \ Check if rule initial region is wholly within the region to avoid.
    dup rule-calc-result-region     \ reg1 rul0 r-reg'
    dup #3 pick region-superset?    \ reg1 rul0 r-reg' bool
    if
        region-deallocate
        2drop
        false
        exit
    then

    \ Init rule list.
    list-new swap                   \ reg1 rul0 rul-lst r-reg'

    \ Check if the rule initial region intersects the given region.
    dup #4 pick regions-intersect?  \ reg1 rul0 rul-lst r-reg' bool
    if
        \ Parse the rule.
        #3 pick over                \ reg1 rul0 rul-lst r-reg' reg1 r-reg'
        region-subtract             \ reg1 rul0 rul-lst r-reg' reg-lst'
        swap region-deallocate      \ reg1 rul0 rul-lst reg-lst1'

        \ Process each region.
        dup                                 \ reg1 rul0 rul-lst reg-lst' reg-lst'
        foreach                             \ reg1 rul0 rul-lst reg-lst' reg-lnk reg-x
            #4 pick                         \ reg1 rul0 rul-lst reg-lst' reg-lnk reg-x rul0
            rule-restrict-result-region     \ reg1 rul0 rul-lst reg-lst' reg-lnk, rul0' t | f
            if
                #3 pick                     \ reg1 rul0 rul-lst reg-lst' reg-lnk rul0' rul-lst'
                list-push-struct            \ reg1 rul0 rul-lst reg-lst' reg-lnk
            then
        next-item
        region-list-deallocate              \ reg1 rul0 rul-lst
        nip                                 \ reg1 rul-lst
    else
        \ Save the whole rule.
        region-deallocate           \ reg1 rul0 rul-lst
        swap rule-copy              \ reg1 rul-lst rul0'
        over list-push-struct       \ reg1 rul-lst
    then

    nip                             \ rul-lst
    check-list-return
;

\ Return a rule prevented from being within a region.
: rule-avoid-region ( reg1 rul0 -- rul-lst t | f )
    \ Check args.
    assert( tos is-rule? )
    assert( nos is-region? )
    over region-get-num-bits                \ reg1 rul0 rnb
    over rule-get-num-bits                  \ reg1 rul0 rnb unb
    <> abort" num bits mismatch?"

    2dup rule-subtract-from-initial-region  \ reg1 rul0, rul-lst1' t | f
    ifnot
        2drop
        false
        exit
    then

    \ Init return list.
    list-new                                \ reg1 rul0 rul-lst1' rul-lst2'
    over                                    \ reg1 rul0 rul-lst1' rul-lst2' rul-lst1'
    foreach                                 \ reg1 rul0 rul-lst1' rul-lst2' rul-lnk1' rul-x
        #5 pick swap                        \ reg1 rul0 rul-lst1' rul-lst2' rul-lnk1' reg1 rul-x
        rule-subtract-from-result-region    \ reg1 rul0 rul-lst1' rul-lst2' rul-lnk1', rul-lst3' t | f
        if
            dup                             \ reg1 rul0 rul-lst1' rul-lst2' rul-lnk1' rul-lst3' rul-lst3'
            #3 pick                         \ reg1 rul0 rul-lst1' rul-lst2' rul-lnk1' rul-lst3' rul-lst3' rul-lst2'
            rule-list-append-nosubs-xt      \ reg1 rul0 rul-lst1' rul-lst2' rul-lnk1' rul-lst3' rul-lst3' rul-lst2' xt
            execute                         \ reg1 rul0 rul-lst1' rul-lst2' rul-lnk1' rul-lst3'
            rule-list-deallocate-xt         \ reg1 rul0 rul-lst1' rul-lst2' rul-lnk1' rul-lst3' xt
            execute                         \ reg1 rul0 rul-lst1' rul-lst2' rul-lnk1'
        then
    next-item
                                            \ reg1 rul0 rul-lst1' rul-lst2'
    swap rule-list-deallocate-xt            \ reg1 rul0 rul-lst2' rul-lst1' xt
    execute                                 \ reg1 rul0 rul-lst2'

    nip nip                                 \ rul-lst2'

    check-list-return
;

\ Return true if the nos rule result region equals the tos rule initial region.
: rules-linked? ( rul1 rul0 -- bool )
    \ Check args.
    assert( tos is-rule? )
    assert( nos is-rule? )
    \ cr ." rules-linked? " over .rule space dup .rule

    \ Calc regions.
    rule-calc-initial-region    \ rul-x reg-0'
    swap                        \ reg-0' rul-x
    rule-calc-result-region     \ reg-0' reg-1'
    \ space over .region space dup .region

    \ Make test.
    2dup regions-eq?            \ reg-0' reg-1' bool

    \ Clean up.
    swap region-deallocate      \ reg-0' bool
    swap region-deallocate      \ bool
    \ space dup .bool cr
;

\ Apply a rule to a state, even if the state must be translated
\ to be within the  rule's initial region.
: rule-apply-to-state-extended ( sta1 rul0 -- sta t | f )
    \ Check args.
    assert( tos is-rule? )
    assert( nos is-state? )

    over                            \ sta1 rul0 sta1
    over rule-calc-initial-region   \ sta1 rul0 sta1 n-reg'
    tuck                            \ sta1 rul0 n-reg' sta1 n-reg'
    region-superset-of-state?       \ sta1 rul0 n-reg' bool
    if
        region-deallocate           \ sta1 rul0
        rule-apply-to-state         \ r-sta t | f
    else
        dup                         \ sta1 rul0 n-reg' n-reg'
        #3 pick                     \ sta1 rul0 n-reg' n-reg' sta1
        state-translate-to-region   \ sta1 rul0 n-reg' sta1'
        swap region-deallocate      \ sta1 rul0 sta1'
        rot drop                    \ rul0 sta1'
        tuck swap                   \ sta1' sta1' rul0
        rule-apply-to-state         \ sta1', r-sta t | f
        invert abort" rule failed?"
        swap state-deallocate       \ r-sta
        true
    then
;

\ Return true if a rule initial region is superset
\ a given state.
: rule-initial-region-superset-of-state? ( state1 rule0 -- bool )
    \ Check args.
    assert( tos is-rule? )
    assert( nos is-state? )

    rule-calc-initial-region        \ sta1 reg'
    tuck region-superset-of-state?  \ reg' bool
    swap region-deallocate          \ bool
;

\ Return true if a rule result region is superset
\ a given state.
: rule-result-region-superset-of-state? ( state1 rule0 -- bool )
    \ Check args.
    assert( tos is-rule? )
    assert( nos is-state? )

    rule-calc-result-region         \ sta1 reg'
    tuck region-superset-of-state?  \ reg' bool
    swap region-deallocate          \ bool
;

\ Return the initial state from applying a state to a rule, backwards.
\ Bit positions that are X->0, or X->1, are a problem.
\ If the corresponding change is needed, the change should be selected.
\ If the corresponding change is not needed, the non-change should be selected.
: rule-apply-from-state ( cngs2 sta1 rul0 -- sta t | f )
    \ Check args.
    assert( tos is-rule? )
    assert( nos is-state? )
    assert( 3os is-changes? )
    \ cr ." rule-apply-from-state: " over .state space dup .rule cr

    \ Check if rule can apply.
    over                            \ cngs2 sta1 rul0 sta1
    over rule-calc-result-region    \ cngs2 sta1 rul0 sta1 reg'
    \ cr ." rule result region: " dup .region cr
    tuck region-superset-of-state?  \ cngs2 sta1 rul0 reg' bool
    swap region-deallocate          \ cngs2 sta1 rul0 bool
    ifnot
        2drop drop
        false
        \ cr ." rule-apply-from-state: exit 1" cr
        exit
    then

    \ Get rule initial region X mask.
    dup rule-calc-initial-region    \ cngs2 sta1 rul0 i-reg'
    dup region-x-mask               \ cngs2 sta1 rul0 i-reg' x-msk'
    swap region-deallocate          \ cngs2 sta1 rul0 x-msk'

    \ Calc rule X->1 mask.
    over rule-calc-result-region    \ cngs2 sta1 rul0 x-msk' rslt-reg'
    dup region-edge-1-mask          \ cngs2 sta1 rul0 x-msk' rslt-reg' e1-msk'
    dup                             \ cngs2 sta1 rul0 x-msk' rslt-reg' e1-msk' e1-msk'
    #3 pick                         \ cngs2 sta1 rul0 x-msk' rslt-reg' e1-msk' e1-msk' x-msk'
    mask-and                        \ cngs2 sta1 rul0 x-msk' rslt-reg' e1-msk' rx1-msk'
    swap mask-deallocate            \ cngs2 sta1 rul0 x-msk' rslt-reg' rx1-msk'
    -rot                            \ cngs2 sta1 rul0 rx1-msk' x-msk' rslt-reg'

    \ Calc rule X->0 mask.
    dup region-edge-0-mask          \ cngs2 sta1 rul0 rx1-msk' x-msk' rslt-reg' e0-msk'
    swap region-deallocate          \ cngs2 sta1 rul0 rx1-msk' x-msk' e0-msk'
    2dup mask-and                   \ cngs2 sta1 rul0 rx1-msk' x-msk' e0-msk' rx0-msk'
    swap mask-deallocate            \ cngs2 sta1 rul0 rx1-msk' x-msk' rx0-msk'
    swap mask-deallocate            \ cngs2 sta1 rul0 rx1-msk' rx0-msk'

    #4 pick                         \ cngs2 sta1 rul0 rx1-msk' rx0-msk' cngs2
    changes-get-m01                 \ cngs2 sta1 rul0 rx1-msk' rx0-msk' c-m01
    \ cr ." c-m01:  " dup .mask

    \ Calc X->1 change not wanted.
    mask-invert                     \ cngs2 sta1 rul0 rx1-msk' rx0-msk' ~c-m01'
    #2 pick                         \ cngs2 sta1 rul0 rx1-msk' rx0-msk' ~c-m01' rx1-msk'
    over mask-and                   \ cngs2 sta1 rul0 rx1-msk' rx0-msk' ~c-m01' 01nw-msk'
    swap mask-deallocate            \ cngs2 sta1 rul0 rx1-msk' rx0-msk' 01nw-msk'

    \ Calc 01 ok.
    dup mask-invert                 \ cngs2 sta1 rul0 rx1-msk' rx0-msk' 01nw-msk' 01ok-msk'
    swap mask-deallocate            \ cngs2 sta1 rul0 rx1-msk' rx0-msk' 01ok-msk'
    rot mask-deallocate             \ cngs2 sta1 rul0 rx0-msk' 01ok-msk'
    swap                            \ cngs2 sta1 rul0 01ok-msk' rx0-msk'

    \ Calc X->0 change not wanted.
    #4 pick changes-get-m10         \ cngs2 sta1 rul0 01ok-msk' rx0-msk' c-m10
    mask-invert                     \ cngs2 sta1 rul0 01ok-msk' rx0-msk' ~c-m10'
    2dup mask-and                   \ cngs2 sta1 rul0 01ok-msk' rx0-msk' ~c-m10' 10nw-msk'
    swap mask-deallocate            \ cngs2 sta1 rul0 01ok-msk' rx0-msk' 10nw-msk'
    swap mask-deallocate            \ cngs2 sta1 rul0 01ok-msk' 10nw-msk'

    \ Calc 10 ok.
    dup mask-invert                 \ cngs2 sta1 rul0 01ok-msk' 10nw-msk' 10ok-msk'
    swap mask-deallocate            \ cngs2 sta1 rul0 01ok-msk' 10ok-msk'

    \ Calc m10 change state mask.
    #2 pick rule-get-m10            \ cngs2 sta1 rul0 01ok-msk' 10ok-msk' r-m10
    #4 pick                         \ cngs2 sta1 rul0 01ok-msk' 10ok-msk' r-m10 sta1
    state-invert-to-mask            \ cngs2 sta1 rul0 01ok-msk' 10ok-msk' r-m10 ~sta1-msk
    tuck mask-and                   \ cngs2 sta1 rul0 01ok-msk' 10ok-msk' ~sta1-msk rm10'
    swap mask-deallocate            \ cngs2 sta1 rul0 01ok-msk' 10ok-msk' rm10'
    2dup mask-and                   \ cngs2 sta1 rul0 01ok-msk' 10ok-msk' r-m10' stcg10-msk'
    swap mask-deallocate            \ cngs2 sta1 rul0 01ok-msk' 10ok-msk' stcg10-msk'
    swap mask-deallocate            \ cngs2 sta1 rul0 01ok-msk' stcg10-msk'

    \ Calc m01 change state mask.
    swap                            \ cngs2 sta1 rul0 stcg10-msk' 01ok-msk'
    #2 pick rule-get-m01            \ cngs2 sta1 rul0 stcg10-msk' 01ok-msk' r-m01
    #4 pick                         \ cngs2 sta1 rul0 stcg10-msk' 01ok-msk' r-m01 sta1
    state-and-mask-to-mask          \ cngs2 sta1 rul0 stcg10-msk' 01ok-msk' r-m01'
    2dup mask-and                   \ cngs2 sta1 rul0 stcg10-msk' 01ok-msk' r-m01' stcg01-msk'
    swap mask-deallocate            \ cngs2 sta1 rul0 stcg10-msk' 01ok-msk' stcg01-msk'
    swap mask-deallocate            \ cngs2 sta1 rul0 stcg10-msk' stcg01-msk'

    \ Calculate change state mask.
    2dup mask-or                    \ cngs2 sta1 rul0 stcg10-msk' stcg01-msk' cng-msk'
    swap mask-deallocate            \ cngs2 sta1 rul0 stcg10-msk' cng-msk'
    swap mask-deallocate            \ cngs2 sta1 rul0 cng-msk'

    \ Change the state.
    dup #3 pick                     \ cngs2 sta1 rul0 cng-msk' cng-msk' sta1
    state-xor-mask                  \ cngs2 sta1 rul0 cng-msk' sta1'
    swap mask-deallocate            \ cngs2 sta1 rul0 sta1'

    2nip nip                        \ sta1'
    true
;

