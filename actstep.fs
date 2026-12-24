#61379 constant actstep-struct-id
    #4 constant actstep-struct-number-cells

\ Struct fields
0                           constant actstep-header-disp   \ 16-bits [0] struct id [1] use count [2] Action instance ID ( 8 bits ) Domain instance ID ( 8 bits ).
actstep-header-disp cell+   constant actstep-from-disp     \ From state.
actstep-from-disp   cell+   constant actstep-to-disp       \ To state.
actstep-to-disp     cell+   constant actstep-alt-to-disp   \ Possible alternate result state, may be zero.

0 value actstep-mma \ Storage for actstep mma instance.

\ Init actstep mma, return the addr of allocated memory.
: actstep-mma-init ( num-items -- ) \ sets actstep-mma.
    dup 1 <
    abort" actstep-mma-init: Invalid number of items."

    cr ." Initializing ActionStep store."
    actstep-struct-number-cells swap mma-new to actstep-mma
;

\ Check if tos is an allocated actstep.
: is-actstep? ( tos -- flag )
    \ Check acg type.
    dup actstep-mma mma-is-item?    \ addr bool
    if
        \ Check for use after deallocation.
        struct-get-id
        0<>                         \ bool
    else
        drop
        false
    then
;

\ Start accessors.

\ Return the actstep domain id.
: actstep-get-dom-inst-id ( actstp0 -- id )
    \ Check arg.
    assert( tos is-actstep? )

    5c@                 \ Fetch the field.
;

\ Set the actstep domain id.
: _actstep-set-dom-inst-id ( id1 actstp0 -- )
    5c!
;

\ Get the actstep id.
: actstep-get-act-inst-id ( actstp0 -- id )
    \ Check arg.
    assert( tos is-actstep? )

    4c@
;

\ Set the actstep id.
: _actstep-set-act-inst-id ( id actstp0 -- )
    4c!
;

: actstep-get-from ( actstp0 -- sta )
    \ Check arg.
    assert( tos is-actstep? )

    actstep-from-disp +
    @
;

: _actstep-set-from ( sta1 actstp0 -- )
    \ Check args.
    assert( tos is-actstep? )
    assert( nos is-state? )
    assert( tos actstep-from-disp + @ 0= )

    actstep-from-disp +
    !struct
;

: actstep-get-to ( actstp0 -- sta )
    \ Check arg.
    assert( tos is-actstep? )

    actstep-to-disp +
    @
;

: _actstep-set-to ( sta1 actstp0 -- )
    \ Check args.
    assert( tos is-actstep? )
    assert( nos is-state? )
    assert( tos actstep-to-disp + @ 0= )

    actstep-to-disp +
    !struct
;

: actstep-get-alt-to ( actstp0 -- sta | 0 )
    \ Check arg.
    assert( tos is-actstep? )

    actstep-alt-to-disp +
    @
;

: actstep-set-alt-to ( sta1 actstp0 -- )
    \ Check args.
    assert( tos is-actstep? )

    actstep-alt-to-disp +

    over 0=             \ sta1 actstp0+
    if
        !
    else
        !struct
    then
;

\ End accessors.

\ Allocate a new actstep, field values will be zero.
: actstep-allocate ( -- actstp )
    actstep-struct-id actstep-mma   \ id mma
    struct-allocate                 \ actstp
;

\ Return a new actneed instance.
: actstep-new ( to-sta3 from-sta2 act-id1 dom-id0 -- actstp )
    \ Check args.
    assert( 3os is-state? )
    assert( 4os is-state? )
    \ cr ." actstep-new: more arg checks todo " .stack cr

    \ Allocate instance.
    actstep-allocate                \ to-sta3 from-sta2 act-id1 dom-id0 actstp

    \ Store fields.
    tuck _actstep-set-dom-inst-id   \ to-sta3 from-sta2 act-id1 actstp
    tuck _actstep-set-act-inst-id   \ to-sta3 from-sta2 actstp
    tuck _actstep-set-from          \ to-sta3 actstp
    tuck _actstep-set-to            \ actstp
    0 over actstep-set-alt-to       \ actstp
;

\ Deallocate a actstep.
: actstep-deallocate ( actstp0 -- )
    \ Check arg type, and double deallocation.
    assert( tos is-actstep? )

    dup struct-get-use-count      \ actstp0 count
    dup 0< abort" actstep-deallocate: Invalid use count"

    #2 <
    if
        \ Deallocate states.
        dup actstep-get-from state-deallocate
        dup actstep-get-to state-deallocate
        dup actstep-get-alt-to
        ?dup
        if
            state-deallocate
        then

        \ Deallocate instance.
        actstep-mma mma-deallocate
    else
        struct-dec-use-count
    then
;

: .actstep ( actstp -- )
    \ Check arg.
    assert( tos is-actstep? )

    ." ( actstp Dom: "
    dup actstep-get-dom-inst-id dec.
    space ." Act: "
    dup actstep-get-act-inst-id dec.
    space ." from: "
    dup actstep-get-from .state
    space ." to: " dup actstep-get-to .state
    actstep-get-alt-to
    ?dup
    if
        space ." alt-to: " .state
    then
    ." )"
;

\ Return true if the alternate result is no change.
: actstep-alt-to-no-change? ( actstp0 -- bool )
    \ Check arg.
    assert( tos is-actstep? )

    dup actstep-get-from        \ actstp0 from-sta
    swap actstep-get-alt-to     \ from-sta alt-sta
    states-eq?
;
