\ Struct for finding a rule path between the current state and a goal state.

#47137 constant rulepath-struct-id
    #2 constant rulepath-struct-number-cells

\ Struct fields
0                               constant rulepath-header-disp   \ 16-bits [0] struct id [1] use count.
                                                                \ [2] Action ID ( 8 bits ).
rulepath-header-disp    cell+   constant rulepath-rule-disp     \ A rule.

0 value rulepath-mma    \ Storage for rulepath mma instance.

\ Init rulepath mma, return the addr of allocated memory.
: rulepath-mma-init ( num-items -- ) \ sets rulepath-mma.
    dup 1 <
    abort" rulepath-mma-init: Invalid number of items."

    cr ." Initializing RulePath store."
    rulepath-struct-number-cells swap mma-new to rulepath-mma
;

\ Check if tos is an allocated rulepath.
: is-rulepath? ( tos -- flag )
    \ Check arg type.
    dup rulepath-mma mma-is-item?   \ addr bool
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

\ Return the rulepath action id.
: rulepath-get-act-inst-id ( rp0 -- id )
    \ Check arg.
    assert( tos is-rulepath? )

    4c@                 \ Fetch the field.
;

\ Set the rulepath action id.
: _rulepath-set-act-inst-id ( id1 rp0 -- )
    4c!
;

\ Return the rule field from a rulepath instance.
: rulepath-get-rule ( rp0 -- rul )
    \ Check arg.
    assert( tos is-rulepath? )

    rulepath-rule-disp +    \ Add offset.
    @                       \ Fetch the field.
;

\ Set the rule field from a rulepath instance, use only in this file.
: _rulepath-set-rule ( rul1 rp0 -- )
    \ Check arg.
    assert( tos is-rulepath? )
    assert( nos is-rule? )
    assert( tos rulepath-rule-disp + @ 0= )

    rulepath-rule-disp +    \ Add offset.
    !struct                 \ Set the field.
;

\ End accessors.

\ Allocate a new rulepath, field values will be zero.
: rulepath-allocate ( -- reg )
    rulepath-struct-id rulepath-mma \ id mma
    struct-allocate                 \ reg
;

\ Create a rulepath from two states on the stack.
\ The states may be the same.
: rulepath-new ( rul1 id0 -- rp )
    \ Check args.
    assert( nos is-rule? )

    \ Allocate instance.
    rulepath-allocate               \ rul1 id0 rp

    \ Store rule.
    tuck _rulepath-set-act-inst-id  \ rul1 rp
    tuck _rulepath-set-rule         \ rp
;

\ Print a rulepath.
: .rulepath ( rp0 -- )
    \ Check arg.
    assert( tos is-rulepath? )

    ." ("
    dup rulepath-get-act-inst-id dec.
    space rulepath-get-rule .rule
    ." )"
;

\ Deallocate a rulepath.
: rulepath-deallocate ( rp0 -- )
    \ Check arg type, and double deallocation.
    assert( tos is-rulepath? )

    \ Check instance use count.
    dup struct-get-use-count        \ rp0 count
    dup 0<
    if
        cr ." rulepath-deallocate: Invalid use count" cr abort
    then

    #2 <
    if
        \ Deallocate instance.
        dup rulepath-get-rule rule-deallocate
        rulepath-mma mma-deallocate
    else
        struct-dec-use-count
    then
;

\ Return the changes of the rulepath rule.
: rulepath-get-changes ( rp0 -- cngs )
    \ Check arg.
    assert( tos is-rulepath? )

    rulepath-get-rule   \ rule
    rule-get-changes    \ cngs
;

\ Return true if a rulepath rule initial region is a superset of a state.
: rulepath-initial-region-superset-of-state? ( sta1 rp0 -- bool )
    \ Check args.
    assert( tos is-rulepath? )
    assert( nos is-state? )

    rulepath-get-rule               \ sta1 rule
    rule-calc-initial-region        \ sta1 reg'
    tuck                            \ reg' sta1 reg1
    region-superset-of-state?       \ reg' bool
    swap region-deallocate          \ bool
;

\ Return true if a rulepath rule result region is a superset of a state.
: rulepath-result-region-superset-of-state? ( sta1 rp0 -- bool )
    \ Check args.
    assert( tos is-rulepath? )
    assert( nos is-state? )

    rulepath-get-rule               \ sta1 rule
    rule-calc-result-region         \ sta1 reg'
    tuck                            \ reg' sta1 reg1
    region-superset-of-state?       \ reg' bool
    swap region-deallocate          \ bool
;
