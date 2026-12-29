\ The mask struct, storing a mask number.
#61719 constant mask-struct-id
    #2 constant mask-struct-number-cells

\ mask struct fields.
0                       constant mask-header-disp   \ 16 bits, [0] id, [1] use count [2] Number bits ( 8 bits ).
mask-header-disp cell+  constant mask-number-disp

0 value mask-mma    \ Storage for the mask mma instance addr.

1 cells #8 * value cell-bits

\ Init mask mma.
: mask-mma-init ( num-items -- )    \ sets mask-mma.
    dup 1 <
    if
        ." mask-mma-init: Invalid number items."
        abort
    then

    cr ." Initializing Mask store."
    mask-struct-number-cells swap mma-new to mask-mma
;

\ Check if tos is an allocated mask.
: is-mask? ( tos -- bool )
    \ Check arg type.
    dup mask-mma mma-is-item?   \ addr bool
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
: mask-get-num-bits ( msk0 -- nb )
    \ Check arg.
    assert( tos is-mask? )

    4c@
;

\ Set the number of bits.
: _mask-set-num-bits ( nb msk0 -- )
    4c!
;

\ Get mask number.
: mask-get-number ( msk0 -- lst0 )
    mask-number-disp + @
;

\ Set mask number.
: _mask-set-number ( lst1 msk0 -- )
    mask-number-disp + !
;

\ Return the msb for a given number of bits.
\ e.g. 8 for 4 bits.
: _msb-from-num-bits ( nb0 -- msb )
    1 swap
    1-
    lshift
 ;

\ Return the maximum number for a given number of bits.
\ e.g. 15 for 4 bits.
: _max-num-from-num-bits ( nb0 -- num )
    _msb-from-num-bits
    1-
    1 lshift
    1+
;

\ Allocate a new mask, field values will be zero.
: mask-allocate ( -- mskc )
    mask-struct-id mask-mma \ id mma
    struct-allocate         \ mskc
;

\ Return a new mask struct instance address, with given data list and number bits.
: mask-new ( num1 nb0 -- msk )
    \ Check args.

    \ Check number bits.
    dup 1 < abort" Number bits < 1?"
    dup cell-bits > abort" Number bits too large"

    \ Check number.
    2dup                    \ num1 nb0 num1 nb0
    _max-num-from-num-bits  \ num1 nb0 num1 max
    u> abort" Number too large for number bits given"

    \ Allocate a mask instance.
    mask-allocate           \ num1 nb0 msk

    \ Set number bits.
    tuck                    \ num1 msk nb0 msk
    _mask-set-num-bits      \ num1 msk

    \ Store number given.
    tuck                    \ msk num1 msk
    _mask-set-number        \ msk
;

\ Return a copy of a mask.
: mask-copy ( msk0 -- msk )
    \ Check arg.
    assert( tos is-mask? )

    dup mask-get-number         \ msk0 num1
    swap mask-get-num-bits   \ num1 nb
    mask-new
;

\ Deallocate a mask.
: mask-deallocate ( msk -- )
    \ Check arg type, and double deallocation.
    assert( tos is-mask? )

    dup struct-get-use-count    \ msk count

    dup 0< abort" mask-deallocate: Invalid use count"

    #2 <
    if
        mask-mma mma-deallocate \ Deallocate instance.
    else
        struct-dec-use-count
    then
;

\ Return mask remainder and mask lsb, if mask is non-zero.
: mask-split-lsb ( msk0 -- msk-rem msk-lsb t | f )
    \ Check arg.
    assert( tos is-mask? )

    \ Get mask remainder and lsb.
    dup mask-get-number         \ msk0 num
    split-lsb                   \ msk0, rem lsb t | f
    if
        rot                     \ rem lsb msk0
        mask-get-num-bits    \ rem lsb nb
        tuck                    \ rem nb lsb nb
        mask-new                \ rem nb msk-lsb
        -rot                    \ msk-lsb rem nb
        mask-new                \ msk-lsb msk-rem
        swap                    \ msk-rem msk-lsb
        true
    else                        \ msk0
        drop
        false
    then
;

\ Return a mask-list of one-bit masks, from a 0->n bit mask.
: mask-split ( msk0 -- msk-lst )
    \ Check arg.
    assert( tos is-mask? )

    \ Init return list.
    list-new swap           \ ret-lst msk0

    \ Copy mask so it can be deallocated in the loop.
    mask-copy                   \ ret-lst msk'

    begin
        dup mask-split-lsb      \ ret-lst msk', msk-rem' msk-lsb' t | f
        ifnot
            mask-deallocate
            exit
        then

        #3 pick                 \ ret-lst msk' msk-rem' msk-lsb' ret-lst
        list-push-struct        \ ret-lst msk' msk-rem'
        swap mask-deallocate    \ ret-lst msk-rem'
    again
;

\ Push a character representation of a mask onto the stack, c-addr (pad) u.
\ The result should be used, or stored, before pad is used again.
: mask-string ( msk0 -- c-addr u )
    \ Check arg.
    assert( tos is-mask? )

    \ Set up pad start address, and current character address.
    pad dup rot                 \ p-addr c-addr msk0

    \ Save string length.
    dup mask-get-num-bits       \ p-addr c-addr msk0 nc
    -rot                        \ p-addr nc c-addr msk0

    \ Store prefix.
    [char] m #2 pick c!
    swap 1+ swap

    \ Setup for bit-position loop.
    dup mask-get-number         \ p-addr nc c-addr msk0 num
    swap                        \ p-addr nc c-addr num msk0
    mask-get-num-bits           \ p-addr nc c-addr num nc
    tuck                        \ p-addr nc c-addr nc num nc
    _msb-from-num-bits          \ p-addr nc c-addr nc num ms-bit
    rot                         \ p-addr nc c-addr num ms-bit nc
    0

    do
        \ Apply msb to mask, to get an isolated bit.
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

        \ Adjust msb mask.
        1 rshift                \ p-addr nc c-addr num ms-bit
    loop
    2drop drop                  \ p-addr nc
    1+
;

\ Return a token containing a string representation of a mask.
: mask-token ( msk0 -- tkn )
    \ Check arg.
    assert( tos is-mask? )

    mask-string                     \ c-addr u
    token-new                       \ tkn t | f
    invert abort" token-new failed?"
;

\ Print a mask.
: .mask ( msk0 -- )
    \ Check arg.
    assert( tos is-mask? )

    \ Put mask string on stack.
    mask-string         \ tkn'

    type
;

\ Return true if two masks have a different number of bits.
: masks-dif-num-bits? ( msk1 msk0 -- flag )
    \ Check args.
    assert( tos is-mask? )
    assert( nos is-mask? )

    mask-get-num-bits    \ msk1 nb0
    swap                 \ nb0 msk1
    mask-get-num-bits    \ nb0 nb1
    <>
;

\ Return true if two masks have the same number of bits.
: masks-same-num-bits? ( msk1 msk0 -- flag )
    \ Check args.
    assert( tos is-mask? )
    assert( nos is-mask? )

    mask-get-num-bits    \ msk1 nb0
    swap                 \ nb0 msk1
    mask-get-num-bits    \ nb0 nb1
    =
;

\ Return true if two masks are equal.
: masks-eq? ( msk1 msk0 -- flag )
    \ Check args.
    assert( tos is-mask? )
    assert( nos is-mask? )
    assert( 2dup masks-same-num-bits? )

    \ Check addrs.
    2dup =
    if
        2drop
        true
        exit
    then

    \ Check numbers.
    mask-get-number     \ msk1 lst0
    swap                \ lst0 msk1
    mask-get-number     \ lst0 lst1

    =
;

\ Return a mask inverted.
: mask-invert ( msk0 -- msk )
    \ Check arg.
    assert( tos is-mask? )

    dup                         \ msk0 msk0
    mask-get-num-bits           \ msk0 nb
    _max-num-from-num-bits      \ msk0 max

    over                        \ msk0 max msk0
    mask-get-number             \ msk0 max num

    xor                         \ msk0 invert

    swap                        \ invert msk0
    mask-get-num-bits           \ invert nb
    mask-new                    \ msk
;

\ Return the Boolean AND of two masks.
: mask-and ( msk1 msk0 -- msk )
    \ Check args.
    assert( tos is-mask? )
    assert( nos is-mask? )
    assert( 2dup masks-same-num-bits? )

    over mask-get-number    \ msk1 msk0 num1
    swap mask-get-number    \ msk1 num1 num0
    and                     \ msk1 num
    swap                    \ num msk1
    mask-get-num-bits       \ num nb
    mask-new                \ msk
;

\ Return the Boolean OR of two masks.
: mask-or ( msk1 msk0 -- msk )
    \ Check args.
    assert( tos is-mask? )
    assert( nos is-mask? )
    assert( 2dup masks-same-num-bits? )

    over mask-get-number   \ msk1 msk0 num1
    swap mask-get-number   \ msk1 num1 num0
    or                     \ msk1 num
    swap                   \ num msk1
    mask-get-num-bits   \ num nb
    mask-new               \ msk
;

\ Return the mask of a given bit number.
: mask-bit ( u1 msk0 -- bit )
    \ Check arg.
    assert( tos is-mask? )

    over                \ u1 msk0 u1
    0< abort" Invalid bit number?"
    2dup                \ u1 msk0 u1 msk0
    mask-get-num-bits
    > abort" Invalid bit number?"

    mask-get-number     \ u1 num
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

\ Return false if a string is not a representation of a mask.
\
\ Otherwise, generate a mask from the string.
\ Valid chars are 0, 1, and underscore as separator.
\ All bit positions must be specified.
\ Like s" m1010" mask-from-string
: mask-from-string ( c-addr u --  reg t | f)

    \ Check length GT 1.
    dup #2 <
    if
        2drop
        false
        exit
    then

    \ Check for prefix.
    over c@ [char] m <>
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

    \ Create mask.          \ c-addr cnt num
    swap                    \ c-addr num cnt
    mask-new                \ c-addr msk

    nip                     \ sta
    true
;

\ Return a mask from a string, or abart.
: mask-from-string-a ( c-addr u -- sta )
    mask-from-string    \ sta t | f
    invert abort" Invalid mask string"
;

\ Return true if mask is zero.
: mask-is-zero? ( msk0 -- bool )
    \ Check arg.
    assert( tos is-mask? )

    mask-get-number     \ num
    0=                  \ bool
;

\ Shift a mask 1 bit to the left.
: mask-lshift-1 ( msk0 -- )
    \ Check arg.
    assert( tos is-mask? )

    \ Shift 1.
    dup mask-get-number     \ msk0 num
    1 lshift                \ msk0 num<

    \ Mask off excess bits, if any.
    over mask-get-num-bits  \ msk0 num< nb
    _max-num-from-num-bits  \ msk0 num< max
    and                     \ msk0 num<

    \ Finish.
    swap _mask-set-number   \
;

\ Add one to a mask.
: mask-add-1 ( msk0 -- )
    \ Check arg.
    assert( tos is-mask? )

    dup mask-get-number     \ msk0 num
    1+                      \ msk0 num+

    \ Mask off excess bits, if any.
    over mask-get-num-bits  \ msk0 num+ nb
    _max-num-from-num-bits  \ msk0 num+ max
    and                     \ msk0 num+

    \ Finish.
    swap _mask-set-number   \
;

\ Return true if a mask has all bits set.
: mask-all-bits? ( msk0 -- bool )
    \ Check arg.
    assert( tos is-mask? )

    dup mask-get-num-bits   \ msk0 nb
    all-bits                \ msk0 all
    swap mask-get-number    \ all num
    =
;

\ Return the number of bits set to one.
: mask-count-bits ( msk0 -- u )
    \ Check arg.
    assert( tos is-mask? )

    mask-get-number     \ u
    num-bits-set
;

\ Return true if exactly one bit is set.
: mask-only-one-bit? ( msk0 -- bool )
    \ Check arg.
    assert( tos is-mask? )

    mask-get-number     \ u
    only-one-bit-set?   \ bool
;

: mask-num-bits-set ( msk0 -- u )
    \ Check arg.
    assert( tos is-mask? )

    mask-get-number     \ u
    num-bits-set        \ u
;

\ Convert a mask into a state.
: mask-to-state ( msk0 - sta )
    \ Check arg.
    assert( tos is-mask? )

    dup mask-get-number     \ msk0 num
    swap mask-get-num-bits  \ num nb
    state-new-xt execute
;

\ Given a mask with GT one bit set, return a mask with roughly half the bits randomly chosen.
: mask-half-bits ( msk0 -- msk )
    \ Check arg.
    assert( tos is-mask? )

    \ Init return mask.
    0 over mask-get-num-bits    \ msk0 0 nb
    mask-new swap               \ ret-msk' msk0

    mask-split                  \ ret-msk' msk-lst'
    swap                        \ msk-lst' ret-msk'

    over list-get-length        \ msk-lst' ret-msk' len
    dup 1 < abort" mask-half-bits: too few bits in mask"

    dup                         \ msk-lst' ret-msk' len len
    pick-list -rot              \ msk-lst' pik-lst ret-msk' len

    \ Calc number of bits to combine.
    #2 /                        \ msk-lst' pik-lst ret-msk'  num-bits
    0                           \ msk-lst' pik-lst ret-msk'  num-bits start

    \ Pick bits.
    do                          \ msk-lst' pik-lst ret-msk'
        over random-pick        \ msk-lst' pik-lst ret-msk', inx t | f
        invert abort" random pick failed?"

        #3 pick                 \ msk-lst' pik-lst ret-msk' inx msk-lst'
        list-get-item           \ msk-lst' pik-lst ret-msk' mskx

        \ Update return mask.
        over mask-or            \ msk-lst' pik-lst ret-msk' ret-msk''
        swap mask-deallocate    \ msk-lst' pik-lst ret-msk''
    loop

    \ Clean up.
    swap list-deallocate        \ msk-lst' ret-msk
    swap                        \ ret-msk msk-lst'
    mask-list-deallocate-xt execute
;

\ Return the unios of two masks.
: mask-union ( msk1 msk0 -- msk )
    \ Check args.
    assert( tos is-mask? )
    assert( nos is-mask? )
    assert( 2dup masks-same-num-bits? )

    over mask-get-number    \ msk1 msk0 num1
    swap mask-get-number    \ msk1 num1 num0
    or                      \ msk1 num
    swap                    \ num msk1
    mask-get-num-bits       \ num nb
    mask-new                \ msk
;

