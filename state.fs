\ The state struct, storing a state number.
#61717 constant state-struct-id
    #2 constant state-struct-number-cells

\ State struct fields.
0                         constant state-header-disp   \ 16 bits, [0] id, [1] use count [2] Number bits ( 8 bits ).
state-header-disp cell+   constant state-number-disp

0 value state-mma \ Storage for the state mma instance addr.

\ Init state mma.
: state-mma-init ( num-items -- ) \ sets state-mma.
    dup 1 <
    if
        ." state-mma-init: Invalid number items."
        abort
    then

    cr ." Initializing State store."
    state-struct-number-cells swap mma-new to state-mma
;

\ Check if tos is an allocated state.
: is-state? ( tos -- flag )
    \ Check arg type.
    dup state-mma mma-is-item? \ addr bool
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

\ Get the number of bits.
: state-get-num-bits ( sta0 -- nb )
    \ Check arg.
    assert( tos is-state? )

    4c@
;

\ Set the number of bits.
: _state-set-num-bits ( nb sta0 -- )
    4c!
;

\ Get state number.
: state-get-number ( sta0 -- lst0 )
    state-number-disp + @
;

\ Set state number.
: _state-set-number ( lst1 sta0 -- )
    state-number-disp + !
;

\ End accessors.

\ Allocate a new state, field values will be zero.
: state-allocate ( -- sta )
    state-struct-id state-mma   \ id mma
    struct-allocate             \ sta
;

\ Return a new state struct instance address, with given data list and number bits.
: state-new ( num1 nb0 -- sta )
    \ Check args.

    \ Check number bits.
    dup 1 < abort" Number bits < 1?"
    dup cell-bits > abort" Number bits too large"

    \ Check number.
    2dup                        \ num1 nb0 num1 nb0
    _max-num-from-num-bits      \ num1 nb0 num1 max
    u> abort" Number too large for number bits given"

    \ Allocate a state instance.
    state-allocate              \ num1 nb0 sta

    \ Set number bits.
    tuck                        \ num1 sta nb0 sta
    _state-set-num-bits         \ num1 sta

    \ Store number given.
    tuck                        \ sta num1 sta
    _state-set-number           \ sta
    \ cr ." state-new: " dup hex. cr
;

' state-new to state-new-xt

\ Push a character representation of a state onto the stack, c-addr (pad) u.
\ The result should be used, or stored, before pad is used again.
: state-string ( sta0 -- c-addr u )
    \ Check arg.
    assert( tos is-state? )

    \ Set up pad start address, and current character address.
    pad dup rot                 \ p-addr c-addr sta0

    \ Save string length.
    dup state-get-num-bits      \ p-addr c-addr sta0 nc
    -rot                        \ p-addr nc c-addr sta0

    \ Store prefix.
    [char] s #2 pick c!
    swap 1+ swap

    \ Setup for bit-position loop.
    dup state-get-number        \ p-addr nc c-addr sta0 num
    swap                        \ p-addr nc c-addr num sta0
    state-get-num-bits          \ p-addr nc c-addr num nc
    tuck                        \ p-addr nc c-addr nc num nc
    _msb-from-num-bits          \ p-addr nc c-addr nc num ms-bit
    rot                         \ p-addr nc c-addr num ms-bit nc
    0

    do
        \ Apply msb to state, to get an isolated bit.
                                \ p-addr nc c-addr num ms-bit
        2dup and                \ p-addr nc c-addr num ms-bit bit

        if
            [char] 1            \ p-addr nc c-addr num ms-bit chr
        else
            [char] 0            \ p-addr nc c-addr num ms-bit chr
        then

        \ Store char to pad.
        #3 pick                 \ p-addr nc c-addr num ms-bit chr pad+
        c!                      \ p-addr nc c-addr num ms-bit

        \ Point to next c-addr char.
        rot 1+ -rot             \ p-addr nc c-addr num ms-bit

        \ Adjust msb state.
        1 rshift                \ p-addr nc c-addr num ms-bit
    loop
    2drop drop                  \ p-addr nc
    1+
;

\ Return a token containing a string representation of a state.
: state-token ( sta0 -- tkn )
    \ Check arg.
    assert( tos is-state? )

    state-string                    \ c-addr u
    token-new                       \ tkn t | f
    invert abort" token-new failed?"
;

\ Print a state.
: .state ( sta0 -- )
    \ Check arg.
    assert( tos is-state? )

    \ Put state string on stack.
    state-string        \ tkn'

    type
;

\ Deallocate a state.
: state-deallocate ( sta -- )
    \ Check arg type, and double deallocation.
    assert( tos is-state? )

    dup struct-get-use-count    \ sta count

    dup 0< abort" state-deallocate: Invalid use count"

    #2 <
    if
        state-mma mma-deallocate \ Deallocate instance.
    else
        struct-dec-use-count
    then
;

\ Return true if two states have a different number of bits.
: states-dif-num-bits? ( sta1 sta0 -- flag )
    \ Check args.
    assert( tos is-state? )
    assert( nos is-state? )

    state-get-num-bits   \ sta1 nb0
    swap                 \ nb0 sta1
    state-get-num-bits   \ nb0 nb1
    <>
;

\ Return true if two states have the same number of bits.
: states-same-num-bits? ( sta1 sta0 -- flag )
    \ Check args.
    assert( tos is-state? )
    assert( nos is-state? )

    state-get-num-bits   \ sta1 nb0
    swap                 \ nb0 sta1
    state-get-num-bits   \ nb0 nb1
    =
;

\ Return a state inverted, as a mask.
: state-invert-to-mask ( sta0 -- mask )
    \ Check arg.
    assert( tos is-state? )

    dup                         \ sta0 sta0
    state-get-num-bits       \ sta0 nb
    _max-num-from-num-bits      \ sta0 max

    over                        \ sta0 max sta0
    state-get-number            \ sta0 max num

    xor                         \ sta0 invert

    swap                        \ invert sta0
    state-get-num-bits       \ invert nb
    mask-new                    \ msk
;

\ Return the Boolean AND of two states, as a mask.
: state-and-state-to-mask ( sta1 sta0 -- mask )
    \ Check args.
    assert( tos is-state? )
    assert( nos is-state? )
    assert( 2dup states-same-num-bits? )

    over state-get-number   \ sta1 sta0 num1
    swap state-get-number   \ sta1 num1 num0
    and                     \ sta1 num
    swap                    \ num sta1
    state-get-num-bits   \ num nb
    mask-new                \ msk
;

\ Return the Boolean XOR of two states, as a mask.
: state-xor-to-mask ( sta1 sta0 -- mask )
    \ Check args.
    assert( tos is-state? )
    assert( nos is-state? )
    assert( 2dup states-same-num-bits? )

    over state-get-number   \ sta1 sta0 num1
    swap state-get-number   \ sta1 num1 num0
    xor                     \ sta1 num
    swap                    \ num sta1
    state-get-num-bits      \ num nb
    mask-new                \ msk
;

\ Return the Boolean OR of two states, as a state
: state-or ( sta1 sta0 -- sta )
    \ Check args.
    assert( tos is-state? )
    assert( nos is-state? )
    assert( 2dup states-same-num-bits? )

    over state-get-number   \ sta1 sta0 num1
    swap state-get-number   \ sta1 num1 num0
    or                      \ sta1 num
    swap                    \ num sta1
    state-get-num-bits      \ num nb
    state-new               \ msk
;

\ Return the Boolean OR of two states, as a state.
: state-or-mask ( msk1 sta0 -- sta )
    \ Check args.
    assert( tos is-state? )
    assert( nos is-mask? )
    assert( over mask-get-num-bits over state-get-num-bits = )

    over mask-get-number    \ msk1 sta0 num1
    swap state-get-number   \ msk1 num1 num0
    or                      \ msk1 num
    swap                    \ num msk1
    mask-get-num-bits    \ num nb
    state-new               \ sta
;

\ Return the Boolean AND of two states, as a state.
: state-and ( sta1 sta0 -- sta )
    \ Check args.
    assert( tos is-state? )
    assert( nos is-state? )
    assert( 2dup states-same-num-bits? )

    over state-get-number   \ sta1 sta0 num1
    swap state-get-number   \ sta1 num1 num0
    and                     \ sta1 num
    swap                    \ num sta1
    state-get-num-bits   \ num nb
    state-new               \ sta
;

\ Return the Boolean AND of a state and a mask, giving a state.
: state-and-mask ( msk1 sta0 -- sta )
    \ Check args.
    assert( tos is-state? )
    assert( nos is-mask? )
    assert( over mask-get-num-bits over state-get-num-bits = )

    over mask-get-number    \ msk1 sta0 num1
    swap state-get-number   \ msk1 num1 num0
    and                     \ msk1 num
    swap                    \ num msk1
    mask-get-num-bits       \ num nb
    state-new               \ sta
;

\ Return the Boolean XOR of a state and a mask, giving a state.
: state-xor-mask ( msk1 sta0 -- sta )
    \ Check args.
    assert( tos is-state? )
    assert( nos is-mask? )
    assert( over mask-get-num-bits over state-get-num-bits = )

    over mask-get-number    \ msk1 sta0 num1
    swap state-get-number   \ msk1 num1 num0
    xor                     \ msk1 num
    swap                    \ num msk1
    mask-get-num-bits       \ num nb
    state-new               \ sta
;

\ Return the Boolean and of two states, as a mask.
: state-and-mask-to-mask ( msk1 sta0 -- mask )
    \ Check args.
    assert( tos is-state? )
    assert( nos is-mask? )
    assert( over mask-get-num-bits over state-get-num-bits = )

    over mask-get-number    \ msk1 sta0 num1
    swap state-get-number   \ msk1 num1 num0
    and                     \ msk1 num
    swap                    \ num msk1
    mask-get-num-bits    \ num nb
    mask-new                \ msk
;

\ Return the state of a given bit number.
: state-bit ( u1 sta0 -- bit )
    \ Check arg.
    assert( tos is-state? )

    over                \ u1 sta0 u1
    0< abort" Invalid bit number?"
    2dup                \ u1 sta0 u1 sta0
    state-get-num-bits
    > abort" Invalid bit number?"

    state-get-number    \ u1 num
    swap                \ num u1
    1 swap              \ num 1 u1
    lshift              \ num msk
    and                 \ bit ( could be 0, 1, 2, 4, 8 etc. )
    if
        1
    else
        0
    then
;

\ Return false if a string is not a representation of a state.
\
\ Otherwise, generate a state from the string.
\ Valid chars are 0, 1, and underscore as separator.
\ All bit positions must be specified.
\ Like s" s1010" state-from-string
: state-from-string ( c-addr u --  reg t | f)

    \ Check length GT 1.
    dup #2 <
    if
        2drop
        false
        exit
    then

    \ Check for prefix.
    over c@ [char] s <>
    if
        2drop
        false
        exit
    then

    \ Inc address.
    swap 1+ swap

    \ Dec len.
    1-

    \ Init character counter.
    0 swap              \ c-addr cnt u

    \ Init number
    0 swap              \ c-addr cnt num u
    0                   \ c-addr cnt num u 0

    \ For each character...
    do                  \ c-addr cnt num num0
        \ Get a character.
        #2 pick         \ c-addr cnt num c-addr
        i +             \ c-addr cnt num c-addr+
        c@              \ c-addr cnt num chr

        \ Process character.
        case
            [char] 0 of
                        \ Update num
                        1 lshift
                        \ Update char counter.
                        swap 1+ swap
                    endof
            [char] 1 of
                        \ Update num
                        1 lshift 1+
                        \ Update char counter.
                        swap 1+ swap
                    endof
            [char] _ of
                    endof
            \ Unrecognized character, return false.

            \ Drop stack items.
            2drop
            2drop

            \ Set return bool.
            false

            \ Cancel do loop.
            unloop

            \ Return.
            exit
        endcase
    loop

    \ Create state.         \ c-addr cnt num
    swap                    \ c-addr num cnt
    state-new               \ c-addr msk

    nip                     \ msk
    true
;

\ Return a state from a string, or abart.
: state-from-string-a ( c-addr u -- sta )
    state-from-string   \ sta t | f
    invert abort" Invalid state string"
;

\ Return true if two states are equal.
: states-eq? ( sta1 sta0 -- bool )
    \ Check args.
    assert( tos is-state? )
    assert( nos is-state? )
    assert( 2dup states-same-num-bits? )

    \ Check addrs.
    2dup =
    if
        2drop
        true
        exit
    then

    \ Check numbers.
    state-get-number        \ sta1 num0
    swap state-get-number   \ num0 num1
    =
;

\ Return true if two states are not equal.
: states-neq? ( sta1 sta0 -- bool )
    \ Check args.
    assert( tos is-state? )
    assert( nos is-state? )
    assert( 2dup states-same-num-bits? )

    \ Check addrs.
    2dup =
    if
        2drop
        false
        exit
    then

    \ Check numbers.
    state-get-number        \ sta1 num0
    swap state-get-number   \ num0 num1
    <>
;

\ Return true if two states are adjacent.
: states-adjacent? ( sta1 sta0 -- bool )
    \ Check args.
    assert( tos is-state? )
    assert( nos is-state? )
    assert( 2dup states-same-num-bits? )

    state-get-number        \ sta1 num0
    swap state-get-number   \ num0 num1
    xor                     \ x
    only-one-bit-set?       \ bool
;

\ Return the copy of a state.
: state-copy ( sta0 -- sta )
    \ Check arg.
    assert( tos is-state? )

    dup state-get-number    \ sta0 num
    swap state-get-num-bits \ num nb
    state-new
;

\ Return a different bit mask.
: state-dif-mask ( sta1 sta0 -- msk )
    \ Check args.
    assert( tos is-state? )
    assert( nos is-state? )
    assert( 2dup states-same-num-bits? )

    \ Save number bits.
    dup state-get-num-bits -rot \ nb sta1 sta0

    \ Get state numbers.
    state-get-number swap       \ nb u0 sta1
    state-get-number            \ nb u0 u1

    \ Calc dif.
    xor                         \ nb dif

    \ Return mask.
    swap mask-new               \ msk
;

\ Return true if a state (tos) is between two other states, inclusive.
: state-between? ( sta2 sta1 btw-sta0 -- bool )
    \ Check args.
    assert( tos is-state? )
    assert( nos is-state? )
    assert( 2dup states-same-num-bits? )
    assert( 3os is-state? )
    assert( #2 pick over states-same-num-bits? )

    \ Get sta0 dif masks.
    tuck                    \ sta2 sta0 sta1 sta0
    state-dif-mask          \ sta2 sta0 dif1
    -rot                    \ dif1 sta2 sta0
    state-dif-mask          \ dif1 dif2

    \ Check if dif masks have the same bit set.
    2dup mask-and           \ dif1 dif2 dif12
    dup mask-is-zero?       \ dif1 dif2 dif12 bool

    \ Clean up.
    swap mask-deallocate    \ dif1 dif2 bool
    swap mask-deallocate    \ dif1 bool
    swap mask-deallocate
;

\ Return true if a state (tos) is between two other states,
\ but nos equal to either state.
: state-between-exclusive? ( sta2 sta1 sta0 -- bool )
    \ Check args.
    assert( tos is-state? )
    assert( nos is-state? )
    assert( 2dup states-same-num-bits? )
    assert( 3os is-state? )
    assert( #2 pick over states-same-num-bits? )

    \ Check if sta0 is equal to sta2.
    #2 pick over            \ sta2 sta1 sta0 sta2 sta0
    states-eq?              \ sta2 sta1 sta0 bool
    if
        2drop drop
        false
        exit
    then

    \ Check if sta0 is equal to sta1.
    2dup                    \ sta2 sta1 sta0 sta1 sta0
    states-eq?              \ sta2 sta1 sta0 bool
    if
        2drop drop
        false
        exit
    then

    \ Get sta0 dif masks.
    tuck                    \ sta2 sta0 sta1 sta0
    state-dif-mask          \ sta2 sta0 dif1
    -rot                    \ dif1 sta2 sta0
    state-dif-mask          \ dif1 dif2

    \ Check if dif masks have the same bit set.
    2dup mask-and           \ dif1 dif2 dif12
    dup mask-is-zero?       \ dif1 dif2 dif12 bool

    \ Clean up.
    swap mask-deallocate    \ dif1 dif2 bool
    swap mask-deallocate    \ dif1 bool
    swap mask-deallocate
;

: states-distance ( sta1 sta0 -- u )
    \ Check args.
    assert( tos is-state? )
    assert( nos is-state? )
    assert( 2dup states-same-num-bits? )

    state-dif-mask      \ msk'
    dup mask-count-bits \ msk' u
    swap mask-deallocate
;

: state-num-bits-set ( sta0 -- u )
    \ Check arg.
    assert( tos is-state? )

    state-get-number    \ u
    num-bits-set        \ u
;

: state-xor-mask-to-mask ( msk1 sta0 -- msk )
    \ Check args.
    assert( tos is-state? )
    assert( nos is-mask? )
    assert( over mask-get-num-bits over state-get-num-bits = )

    over mask-get-number    \ msk1 sta0 num1
    swap state-get-number   \ msk1 num1 num0
    xor                     \ msk1 num
    swap                    \ num msk1
    mask-get-num-bits       \ num nb
    mask-new                \ msk
;

\ Return a state in a region, making minimal changes to a given state.
: state-translate-to-region ( reg1 sta0 -- sta )
    \ Check args.
    assert( tos is-state? )
    assert( nos is-region?-xt execute )
    \ cr ." state-translate-to-region: start: " over .region-xt execute space dup .state cr
    assert( 2dup swap region-superset-of-state?-xt execute invert )

    \ Get change mask.
    over                            \ reg1 sta0 reg1
    region-get-state-0-xt execute   \ reg1 sta0 sta-0
    over                            \ reg1 sta0 sta-0 sta0
    state-xor-to-mask               \ reg1 sta0 dif-msk'
    rot                             \ sta0 dif-msk' reg1
    region-edge-mask-xt execute     \ sta0 dif-msk' edg-msk'
    2dup mask-and                   \ sta0 dif-msk' edg-msk' cng-msk'

    \ Clean up.
    swap mask-deallocate            \ sta0 dif-msk' cng-msk'
    swap mask-deallocate            \ sta0 cng-msk'

    \ Calc new state.
    tuck swap                       \ cng-msk' cng-msk' sta0
    state-xor-mask                  \ cng-msk' sta

    \ Clean up.
    swap mask-deallocate            \ sta
;
