\ Implement a group struct and functions.

#43717 constant group-struct-id
    #5 constant group-struct-number-cells

\ Struct fields
0                           constant group-header-disp      \ 16 bits, [0] struct id, [1] use count (16),
                                                            \ [2] pnc (8 bits) Action instance ID ( 8 bits )
                                                            \ [3] Domain instance ID ( 8 bits )
group-header-disp   cell+   constant group-region-disp      \ The group region.
group-region-disp   cell+   constant group-s-region-disp    \ A Region covered by the group's base-pn squares, often a proper subset of the group-region.
group-s-region-disp cell+   constant group-squares-disp     \ A square-list.
group-squares-disp  cell+   constant group-rules-disp       \ A rule-list.

0 value group-mma \ Storage for group mma instance.

\ Init group mma, return the addr of allocated memory.
: group-mma-init ( num-items -- ) \ sets group-mma.
    dup 1 <
    if
        ." group-mma-init: Invalid number of items."
        abort
    then

    cr ." Initializing Group store."
    group-struct-number-cells swap mma-new to group-mma
;

\ Check if tos is an allocated group.
: is-group? ( addr -- bool )
    \ Check arg type.
    dup group-mma mma-is-item?  \ addr bool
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

\ Return the group action id.
: group-get-act-inst-id ( grp0 -- id )
    \ Check arg.
    assert( tos is-group? )

    5c@                 \ Fetch the field.
;

\ Set the group action id.
\ Do not inc parent use count.
: _group-set-act-inst-id ( id1 grp0 -- )
    5c!
;

\ Return the group domain id.
: group-get-dom-inst-id ( grp0 -- id )
    \ Check arg.
    assert( tos is-group? )

    6c@                 \ Fetch the field.
;

\ Set the group domain id.
: _group-set-dom-inst-id ( id1 grp0 -- )
    6c!
;

\ Return the group region.
: group-get-region ( grp0 -- reg )
    \ Check arg.
    assert( tos is-group? )

    group-region-disp + \ Add offset.
    @                   \ Fetch the field.
;

\ Set the region of a group instance, use only in this file.
: _group-set-region ( reg1 grp0 -- )
    assert( tos group-region-disp + @ 0= )

    group-region-disp + \ Add offset.
    !struct             \ Set the field.
;

\ Return the group squares region.
: group-get-s-region ( grp0 -- reg )
    \ Check arg.
    assert( tos is-group? )

    group-s-region-disp +   \ Add offset.
    @                       \ Fetch the field.
;

\ Set the square region of a group instance, use only in this file.
: _group-set-s-region ( reg1 grp0 -- )
    group-s-region-disp +   \ Add offset.
    !struct                 \ Set the field.
;

\ Return group's pnc value.
: group-get-pnc ( sqr0 -- bool )
    \ Check arg.
    assert( tos is-group? )

    4c@
    0<>     \ Change 255 to -1
;

: _group-set-pnc ( bool sqr -- )
    4c!
;

: group-get-rules ( sqr0 -- rul-lst )
    \ Check arg.
    assert( tos is-group? )

    group-rules-disp + @
;

: _group-set-rules ( rul-lst1 sqr0 -- )
    group-rules-disp +
    !struct
;

\ Return the group squares.
: group-get-squares ( grp0 -- sqr-lst )
    \ Check arg.
    assert( tos is-group? )

    group-squares-disp +    \ Add offset.
    @                       \ Fetch the field.
;

\ Set the squares field of a group instance, use only in this file.
: _group-set-squares ( sqr-lst grp0 -- )
    assert( tos group-squares-disp + @ 0= )

    group-squares-disp +    \ Add offset.
    !struct                 \ Set the field.
;

\ Return a group's pn value.
: group-get-pn ( grp0 -- pn )
    \ Check arg.
    assert( tos is-group? )

    group-get-rules
    list-get-length
;

\ End accessors.

\ Calc, and set, group s-region, based on group square list.
: _group-calc-set-s-region ( grp0 -- )
    \ Check arg.
    assert( tos is-group? )

    dup group-get-squares       \ grp0 sqr-lst
    square-list-region          \ grp0, r-reg t | f
    0= abort" _group-calc-set-s-region: group s-region not found?"

    dup                         \ grp0 r-reg r-reg
    #2 pick group-get-region    \ grp0 r-reg r-reg g-reg
    region-superset?            \ grp0 r-reg bool
    if
        swap _group-set-s-region
    else
        cr ." _group-calc-set-s-region: s-region not subset group region?"
    then
;

\ Replace current s-region with new region.
: _group-update-s-region ( grp0 -- )
    \ Check arg.
    assert( tos is-group? )

    dup group-get-s-region swap \ reg-old reg1 grp0
    _group-calc-set-s-region    \ reg-old
    region-deallocate           \ Deallocate last, so struct field is never invalid.
;

\ Calc, and set, group rules, based on group square list.
\ Return true if it succeeds.
: _group-calc-set-rules ( grp0 -- bool )
    \ Check arg.
    assert( tos is-group? )
    \ cr ." _group-calc-set-rules: start: " .stack cr

    dup group-get-squares   \ grp0 sqr-lst
    square-list-calc-rules  \ grp0, ruls t | f
    if
        swap                \ ruls grp0
        _group-set-rules
        true
        \ cr ." _group-calc-set-rules: exit 1: " cr
    else
        drop
        false
        \ cr ." _group-calc-set-rules: exit 2: " cr
    then
;

\ Replace current rules with new rules.
\ Return true if it succeeds.
: _group-update-rules ( grp0 -- bool )
    \ Check arg.
    assert( tos is-group? )

    dup group-get-rules swap    \ ruls-old grp0
    _group-calc-set-rules       \ ruls-old bool
    if
        rule-list-deallocate    \ Deallocate last, so struct field is never invalid.
        true
        \ cr ." _group-update-rules: exit 1" cr
    else
        drop
        false
        \ cr ." _group-update-rules: exit 2" cr
    then
;

\ Calc, and set, group pnc, based on the first
\ square in the group square list, and its far square
\ in the group region.
: _group-calc-set-pnc ( grp0 -- )
    \ Check arg.
    assert( tos is-group? )

    \ Check if group region EQ group s-region.
    dup group-get-region            \ grp0 reg
    over group-get-s-region         \ grp0 reg r-reg
    regions-eq?                     \ grp0 bool
    ifnot
        false swap _group-set-pnc
        exit
    then

    \ Check first square.
    dup group-get-squares           \ grp0 sqrs
    list-get-first-item             \ grp0 sqr
    square-get-pnc                  \ grp0 bool
    ifnot
        false swap _group-set-pnc
        exit
    then

    \ Check if far square exists.
    dup group-get-squares           \ grp0 sqrs
    dup list-get-first-item         \ grp0 sqrs sqr
    square-get-state                \ grp0 sqrs sta
    #2 pick group-get-region        \ grp0 sqrs sta reg
    region-far-state                \ grp0 sqrs sta-f'
    2dup swap square-list-find      \ grp0 sqrs sta-f', sqr t | f
    ifnot
        state-deallocate            \ grp0 sqrs
        drop                        \ grp0
        false swap _group-set-pnc
        exit
    then

    \ Check use for square pnc.
    square-get-pnc                  \ grp0 sqrs sta-f' bool
    swap state-deallocate           \ grp0 sqrs bool
    nip                             \ grp0 bool
    swap _group-set-pnc
;

: group-get-inst-ids ( grp0 -- act-id dom-id )
    \ Check arg.
    assert( tos is-group? )

    dup group-get-act-inst-id
    swap group-get-dom-inst-id
;

\ Allocate a new group, field values will be zero.
: group-allocate ( -- grp )
    group-struct-id group-mma   \ id mma
    struct-allocate             \ grp
;

\ Return a new group, given a domain id, action id, region and square-list.
\ Return false if the given square list is empty,
\ or contains an incompatible pair,
\ or are not all within the given region.
\
\ Due to the incompatible pairs logic, every group region will match
\ a possible region, and no squares in the group will be incompatible.
: group-new    ( sqrs4 reg3 action-inst-id2 domain-inst-id1 -- grp t | f )
    \ Check args.
    assert( tos is-valid-inst-id? )
    assert( nos is-valid-inst-id? )
    assert( 3os is-region? )
    assert( 4os is-square-list? )

    \ Calc the square list's region.
    #3 pick                         \ sqrs4 reg3 act-id2 dom-id1 | sqrs4
    square-list-region              \ sqrs4 reg3 act-id2 dom-id1 | s-reg' t | f
    invert abort" group-new: square-list-region failed?"

    \ Check if square list region is a subset of the given group region.
    dup #4 pick                     \ sqrs4 reg3 act-id2 dom-id1 | s-reg' s-reg' reg3
    region-superset?                \ sqrs4 reg3 act-id2 dom-id1 | s-reg' bool
    ifnot
        region-deallocate
        2drop 2drop
        false
        \ cr ." group-new: exit 1" cr
        exit
    then

    \ Calc square rules.
    #4 pick                         \ sqrs4 reg3 act-id2 dom-id1 | s-reg' sqrs4
    square-list-calc-rules          \ sqrs4 reg3 act-id2 dom-id1 | s-reg', ruls' t | f
    ifnot
        region-deallocate
        2drop 2drop
        false
        \ cr ." group-new: exit 2" cr
        exit
    then

    \ Allocate instance.
    group-allocate                  \ sqrs4 reg3 act-id2 dom-id1 | s-reg' ruls' grp

    \ Set fields.
    tuck _group-set-rules           \ sqrs4 reg3 act-id2 dom-id1 | s-reg' grp
    tuck _group-set-s-region        \ sqrs4 reg3 act-id2 dom-id1 | grp
    tuck _group-set-dom-inst-id     \ sqrs4 reg3 act-id2 grp
    tuck _group-set-act-inst-id     \ sqrs4 reg3 grp
    tuck _group-set-region          \ sqrs4 grp
    tuck _group-set-squares         \ grp

    dup _group-calc-set-pnc         \ grp
    \ cr ." group-new: " dup .group-xt execute cr

    true
;

: group-deallocate ( grp0 -- )
    \ Check for use after deallocation.
    assert( tos is-group? )
    \ cr ." group-deallocate: " dup group-get-region .region cr

    dup struct-get-use-count    \ grp0 count
    dup 0< abort" invalid use count"

    #2 <
    if
        \ Deallocate instance.
        dup group-get-region region-deallocate
        dup group-get-s-region region-deallocate
        dup group-get-squares square-list-deallocate
        dup group-get-rules rule-list-deallocate

        group-mma mma-deallocate
    else
        struct-dec-use-count
    then
;

: .group ( grp0 -- )
    \ Check arg.
    assert( tos is-group? )

    ." ("
    dup group-get-region .region
    space ." pnc: " dup group-get-pnc .bool

    space ." - "
    dup group-get-s-region .region
    space
    dup group-get-rules  .rule-list

    space
    group-get-squares   .square-list-states

    ." )"
;

' .group to .group-xt

: .group-region ( grp0 -- )
    \ Check arg.
    assert( tos is-group? )

    group-get-region        \ reg
    .region
;

\ Return true if a group's region equals its s-region.
: _group-region-eq-s-region? ( grp0 -- bool )
    \ Check arg.
    assert( tos is-group? )

    dup group-get-region        \ grp0 reg
    swap group-get-s-region     \ reg s-reg
    regions-eq?
;

\ Check a square that has changed.
\ The change may invalidate the group.
\ Return true if the group is still Ok.
: group-check-changed-square ( sqr1 grp0 -- bool )
    \ Check args.
    assert( tos is-group? )
    assert( nos is-square? )
    \ cr ." group-check-changed-square: start: " .stack cr

    \ Check square in group.
    over square-get-state           \ sqr1 grp0 sta
    over group-get-region           \ sqr1 grp0 sta reg0
    region-superset-of-state?       \ sqr1 grp0 bool
    ifnot
        2drop
        true
        \ cr ." group-check-changed-square: exit 1" cr
        exit
    then

    \ Check that the square is already in the square list.
    2dup                            \ sqr1 grp0 sqr1 grp0
    group-get-squares               \ sqr1 grp0 sqr1 sqr-lst
    square-list-member?             \ sqr1 grp0 bool
    invert abort" group-check-changed-square: square not in group square list?"

    \ Check if squares are still compatible.
    2dup                            \ sqr1 grp0 sqr1 grp
    group-get-squares               \ sqr1 grp0 sqr1 sqr-lst
    square-list-square-compatible?  \ sqr1 grp0 bool
    ifnot
        2drop
        false
        \ cr ." group-check-changed-square: exit 2: " cr
        exit
    then

    \ Check if square pn GT group pn.
    \ So a group of single-sample squares could be changed,
    \ not invalidated by, a square that became pn = 2.
    over square-get-pn          \ sqr1 grp0 s-pn
    over group-get-pn           \ sqr1 grp0 s-pn g-pn
    >
    if
        \ Update s-region and rules.
        dup _group-update-s-region  \ sqr1 grp0
        dup _group-update-rules     \ sqr1 grp0 bool
        invert abort" rule calc should work"
    else
        \ Check if square pn = group pn, and not in s-region.
        over square-get-pn                  \ sqr1 grp0 s-pn
        over group-get-pn                   \ sqr1 grp0 s-pn g-pn
        =
        if
            over square-get-state           \ sqr1 grp0 sta
            over group-get-region           \ sqr1 grp0 sta reg
            region-superset-of-state?       \ sqr1 grp0 bool
            ifnot
                \ Update s-region and rules.
                dup _group-update-s-region  \ sqr1 grp0
                dup _group-update-rules     \ sqr1 grp0 bool
                invert abort" rule calc should work"
            then
        then
    then

    \ See if the square's change affects the group's pnc value.
    _group-calc-set-pnc             \ sqr1
    drop
    true
    \ cr ." group-check-changed-square: end: " .stack cr
;

\ Attempt to add a new, single-sample, square to a group.
\ The addition may invalidate the group.
\ Return true if the addition is Ok.
: group-add-new-square ( sqr1 grp0 -- bool )
    \ Check args.
    assert( tos is-group? )
    assert( nos is-square? )
    assert( nos square-get-num-samples 1 = )
    \ cr ." group-add-new-square: start: " over .square dup .group cr

    \ Check that the square state is a subset of the group's region.
    over square-get-state                   \ sqr1 grp0 sta
    over group-get-region                   \ sqr1 grp0 sta reg
    region-superset-of-state?               \ sqr1 grp0 bool
    ifnot
        2drop
        true
        \ cr ." group-add-new-square: exit 1: "  cr
        exit
    then

    \ Check if the square is already in the square list.
    over square-get-state                   \ sqr1 grp0 sta
    over group-get-squares                  \ sqr1 grp0 sta sqr-lst
    square-list-find                        \ sqr1 grp0, sqr t | f
    if
        cr ." square already in list?" abort
    then

    \ Check if the square will invalidate the group.
    2dup group-get-squares                  \ sqr1 grp0 sqr1 sqr-lst
    square-list-union-square-ok?            \ sqr1 grp0 bool
    ifnot
        2drop
        false
        \ cr ." group-add-new-square: exit 3: "  cr
        exit
    then

    \ Add the square to the square list.
    2dup group-get-squares                  \ sqr1 grp0 sqr1 sqr-lst
    list-push-end-struct                    \ sqr1 grp0

    \ Check if the new square is in the s-region.
    over square-get-state                   \ sqr1 grp0 sta
    over group-get-s-region                 \ sqr1 grp0 sta r-reg
    region-superset-of-state?               \ sqr1 grp0 bool
    ifnot
        dup _group-update-s-region          \ sqr1 grp0
        dup _group-update-rules             \ sqr1 grp0 bool
        invert abort" rules cal should work"
        dup _group-calc-set-pnc             \ sqr1 grp0
    then

    2drop
    true
    \ cr ." group-add-new-square: end: " cr
;

\ Return true if a group's region is superset of a square's state.
: group-superset-square? ( sqr1 grp0 -- bool )
    \ Check args.
    assert( tos is-group? )
    assert( nos is-square? )

    swap square-get-state
    swap group-get-region
    region-superset-of-state?
;

\ Return true if a group region is equal to a given region.
: group-region-eq? ( reg1 grp0 -- bool )
    \ Check args.
    assert( tos is-group? )
    assert( nos is-region? )

    group-get-region    \ reg1 g-reg
    regions-eq?
;

\ Return an actstep if a rule can produce at least one wanted bit change.
\ Allow a step where the from-state needs to be changed to reach the rule
\ initial region.
: _group-get-wanted-change-steps2 ( rule3 cngs2 from-sta1 grp0 -- actstp t | f)
    \ Check args.
    assert( tos is-group? )
    assert( nos is-state? )
    assert( 3os is-changes? )
    assert( 4os is-rule? )

    \ Check if the rule contains a wanted change.
    #2 pick                             \ rul3 cngs2 f-sta1 grp0 cngs2
    #4 pick                             \ rul3 cngs2 f-sta1 grp0 cngs2 rul3
    rule-includes-at-least-one-change?  \ rul3 cngs2 f-sta1 grp0 bool
    ifnot
        \ No wanted change, return false.
        2drop 2drop
        false
        exit
    then

    \ Check if from-state intersects the rule initial region.
    #3 pick rule-calc-initial-region    \ rul3 cngs2 f-sta1 grp0 i-reg'
    #2 pick                             \ rul3 cngs2 f-sta1 grp0 i-reg' f-sta1
    over                                \ rul3 cngs2 f-sta1 grp0 i-reg' f-sta1 i-reg'
    region-superset-of-state?           \ rul3 cngs2 f-sta1 grp0 i-reg' bool

    \ Set up from-state or translated from-state.
    if
        region-deallocate               \ rul3 cngs2 f-sta1 grp0
        over state-copy                 \ rul3 cngs2 f-sta1 grp0 f-sta1'
    else
        \ Tanslate from-state to rule initial region, with fewest changes.
        dup                             \ rul3 cngs2 f-sta1 grp0 i-reg' i-reg'
        #3 pick                         \ rul3 cngs2 f-sta1 grp0 i-reg' i-reg' f-sta1
        state-translate-to-region       \ rul3 cngs2 f-sta1 grp0 i-reg' f-sta1'

        \ Check if going to the rule initial region requires a needed change.
        dup #4 pick                     \ rul3 cngs2 f-sta1 grp0 i-reg' f-sta1' f-sta1' f-sta1
        changes-new-state-to-state      \ rul3 cngs2 f-sta1 grp0 i-reg' f-sta1' cngs'
        dup                             \ rul3 cngs2 f-sta1 grp0 i-reg' f-sta1' cngs' cngs'
        #6 pick                         \ rul3 cngs2 f-sta1 grp0 i-reg' f-sta1' cngs' cngs' cngs2
        changes-intersect?              \ rul3 cngs2 f-sta1 grp0 i-reg' f-sta1' cngs' bool
        swap changes-deallocate         \ rul3 cngs2 f-sta1 grp0 i-reg' f-sta1' bool
        if
            \ Step with a needed change must be done before this rule is used, so skip it for now.
            state-deallocate            \ rul3 cngs2 f-sta1 grp0 i-reg'
            region-deallocate           \ rul3 cngs2 f-sta1 grp0
            2drop 2drop
            false
            exit
        then

        swap region-deallocate          \ rul3 cngs2 f-sta1 grp0 f-sta1'
    then
                                        \ rul3 cngs2 f-sta1 grp0 f-sta1'

    \ Apply the rule to the from-state, to get the result state.
    dup                                 \ rul3 cngs2 f-sta1 grp0 f-sta1' f-sta1'
    #5 pick                             \ rul3 cngs2 f-sta1 grp0 f-sta1' f-sta1' rul3
    rule-apply-to-state                 \ rul3 cngs2 f-sta1 grp0 f-sta1', r-sta' t | f
    invert abort" apply rule failed?"

    \ Make an actstep.
    swap                                \ rul3 cngs2 f-sta1 grp0 r-sta' f-sta1'
    #2 pick group-get-inst-ids          \ rul3 cngs2 f-sta1 grp0 r-sta' f-sta1' act-id dom-id
    actstep-new                         \ rul3 cngs2 f-sta1 grp0 actstp

    \ Return.
    2nip                                \ rul3 grp0 actstp
    nip nip                             \ actstp

    true
;

\ Return actstep list if a group's rules can be used on a state,
\ to produce at least one wanted bit change, between a from-state
\ and a to-state.
: group-get-wanted-change-steps ( cngs2 from-sta1 grp0 -- actstp-lst t | f )
    \ Check args.
    assert( tos is-group? )
    assert( nos is-state? )
    assert( 3os is-changes? )
    \ cr ." group-get-wanted-change-steps: " over .state space dup .group cr

    \ Check pn value.
    dup group-get-pn                    \ cngs2 f-sta1 grp0 pn
    0= if
        2drop drop
        false
        exit
    then

    \ Process group rules.
    dup group-get-rules                 \ cngs2 f-sta1 grp0 rul-lst
    dup list-get-length                 \ cngs2 f-sta1 grp0 rul-lst len

    1 =                                 \ cngs2 f-sta1 grp0 rul-lst bool
    if
        \ Handle single-result rule.
        list-get-first-item             \ cngs2 f-sta1 grp0 rul0
        #3 pick #3 pick #3 pick         \ cngs2 f-sta1 grp0 rul0 cngs2 f-sta1 grp0
        _group-get-wanted-change-steps2 \ cngs2 f-sta1 grp0, actstp t | f
        if
            list-new tuck               \ cngs2 f-sta1 grp0 ret-lst actstp ret-lst
            list-push-struct            \ cngs2 f-sta1 grp0 ret-lst
            2nip                        \ grp0 ret-lst
            nip
            true
            exit
        else
            2drop drop
            false
            exit
        then
    then

    \ Must be two rules.

    \ Init return list.
    list-new                            \ cngs2 f-sta1 grp0 rul-lst ret-lst'

    \ Check the first rule.
    over list-get-first-item            \ cngs2 f-sta1 grp0 rul-lst ret-lst' rul0
    #5 pick #5 pick #5 pick             \ cngs2 f-sta1 grp0 rul-lst ret-lst' rul0 cngs2 f-sta1 grp0
    _group-get-wanted-change-steps2     \ cngs2 f-sta1 grp0 rul-lst ret-lst', actstp t | f
    if
        \ Get and set the alternate result.
        #4 pick                         \ cngs2 f-sta1 grp0 rul-lst ret-lst' actstp f-sta1
        #3 pick list-get-second-item    \ cngs2 f-sta1 grp0 rul-lst ret-lst' actstp f-sta1 rul1
        rule-apply-to-state-extended    \ cngs2 f-sta1 grp0 rul-lst ret-lst' actstp, r-sta1 t | f
        invert abort" rule failed?"
        over actstep-set-alt-to         \ cngs2 f-sta1 grp0 rul-lst ret-lst' actstp

        \ Save step to return list.
        over list-push-struct           \ cngs2 f-sta1 grp0 rul-lst ret-lst'
    then

    \ Check the second rule.
    over list-get-second-item           \ cngs2 f-sta1 grp0 rul-lst ret-lst' rul1
    #5 pick #5 pick #5 pick             \ cngs2 f-sta1 grp0 rul-lst ret-lst' rul1 cngs2 f-sta1 grp0
    _group-get-wanted-change-steps2     \ cngs2 f-sta1 grp0 rul-lst ret-lst', actstp t | f
    if
        \ Get and set the alternate result.
        #4 pick                         \ cngs2 f-sta1 grp0 rul-lst ret-lst' actstp f-sta1
        #3 pick list-get-first-item     \ cngs2 f-sta1 grp0 rul-lst ret-lst' actstp f-sta1 rul0
        rule-apply-to-state-extended    \ cngs2 f-sta1 grp0 rul-lst ret-lst' actstp, r-sta0 t | f
        invert abort" rule failed?"
        over actstep-set-alt-to         \ cngs2 f-sta1 grp0 rul-lst ret-lst' actstp

        \ Save step to return list.
        over list-push-struct           \ cngs2 f-sta1 grp0 rul-lst ret-lst'
    then

    \ Return.
    2nip                                \ cngs2 rul-lst ret-lst'
    nip nip                             \ ret-lst'
    check-list-return
;

\ Print group domain and action.
: .group-inst-ids ( grp0 -- )
    \ Check arg.
    assert( tos is-group? )

    dup group-get-dom-inst-id       \ act0 dom-id
    ." Dom: " dec.
    group-get-act-inst-id           \ act-id
    ." Act: " dec.
;

\ Return true if a given state is in a group's s-region.
: group-state-in-s-region? ( sta1 grp0 -- bool )
    \ Check args.
    assert( tos is-group? )
    assert( nos is-state? )

    group-get-s-region          \ sta1 sreg
    region-superset-of-state?   \ bool
;

\ Return a need to confirm a group.
: group-make-need ( sta1 grp0 -- ned )
    \ Check args.
    assert( tos is-group? )
    assert( nos is-state? )

    \ Make actneed.

    \ Make token.
    group-get-region        \ sta1 reg
    region-token            \ sta1 tkn

    \ Finish need.
    swap                    \ tkn targ
    actneed-type-cg         \ tkn targ ned-typ
    0 0                     \ tkn targ ned-typ act-id dom-id
    actneed-new             \ actned
;

\ Return group needs, if any.
\ Caller should only call wint defining, non-pnc, groups.
\
\ This logic may set pnc on.
\
\ This is guided by the possible future need to use a square state
\ used in a corner cluster, by changing the first square in the
\ group square list, setting group pnc off, then let group needs,
\ then data deletion, finish the change.
: group-get-needs ( grp0 -- ned-lst t | f )
    \ Check arg.
    assert( tos is-group? )
    assert( tos group-get-pnc invert )
    \ cr ." group-needs: start: " dup group-get-region .region cr

    \ Check if a far state/square sample is needed.

    \ Get first square state.
    dup group-get-squares       \ grp0 sqr-lst
    list-get-first-item         \ grp0 sqr-first
    square-get-state            \ grp0 sta-first

    \ Calc far state.
    over group-get-region       \ grp0 sta-first g-reg
    region-far-state            \ grp0 sta-far'

    \ Check far square.
    dup #2 pick                 \ grp0 sta-far' sta-far' grp0
    group-get-squares           \ grp0 sta-far' sta-far' sqr-lst
    square-list-find            \ grp0 sta-far', sqr-far t | f
    if
        square-get-pnc          \ grp0 sta-far' pnc
        if
            state-deallocate    \ grp0
        else
            \ Return a need for an additional sample of the far square.
            over                \ grp0 sta-far' grp0
            group-make-need     \ grp0 actned
            nip                 \ actned
            list-new tuck       \ ret-lst actned ret-lst
            list-push-struct    \ ret-lst
            true
            \ cr ." group-needs: exit 1: " cr
            exit
        then
    else
        \ Return a need for an initial sample of the far state.
        swap                \ sta-far' grp0
        group-make-need     \ actned
        list-new tuck       \ ret-lst actned ret-lst
        list-push-struct    \ ret-lst
        true
        \ cr ." group-needs: exit 2: " cr
        exit
    then

                            \ grp0
    \ Check first square.

    \ Get first square.
    dup group-get-squares       \ grp0 sqr-lst
    list-get-first-item         \ grp0 sqr-first
    dup square-get-pnc          \ grp0 sqr-first pnc
    if
        \ No needs for first and far squares, set pnc true.
        drop                    \ grp0
        true swap               \ bool grp0
        _group-set-pnc          \
        false
        \ cr ." group-needs: exit 3: " cr
        exit
    then

    \ Make need for additional sample of the first square.
                                \ grp0 sqr-first
    square-get-state            \ grp0 sta-first
    swap                        \ sta-first grp0
    group-make-need             \ actned

    \ Return.
    list-new tuck               \ rel-lst actned ret-lst
    list-push-struct            \ ret-lst
    true
    \ cr ." group-needs: end: " cr
;

\ Chenge the first square in a group square list.
\ Return true if the change is made.
: group-change-first-square ( sta1 grp0 -- )
    \ Check args.
    assert( tos is-group? )
    assert( nos is-state? )
    \ cr ." group-change-first-square: sta: " over .state space dup .group cr

    [ ' square-state-eq? ] literal  \ sta1 grp0 xt
    #2 pick                         \ sta1 grp0 xt sta1
    #2 pick group-get-squares       \ sta1 grp0 xt sta1 sqr-lst
    list-remove-struct              \ sta1 grp0, sqr t | f
    if
        cr over .group-inst-ids
        over group-get-region .region
        space ." changed first square to: "
        dup .square cr
        over group-get-squares      \ sta1 grp0 sqr sqr-lst
        list-push-struct            \ sta1 grp0

        \ Reset pnc.
        false over _group-set-pnc
    else
        cr ." group-change-first-square: square not changed?" cr
    then
    2drop
;

\ Return true if two groups are adjacent.
: groups-adjacent? ( grp1 grp0 -- bool )
    \ Check args.
    assert( tos is-group? )
    assert( nos is-group? )

    group-get-region        \ grp1 reg0
    swap                    \ reg0 grp1
    group-get-region        \ reg0 reg1
    regions-adjacent?
;

: region-transtate-state-to ( sta1 reg0 -- sta )
    \ Check args.
    assert( tos is-region? )
    assert( nos is-state? )

    2dup region-superset-of-state?      \ sta1 reg0 bool

    if
        \ Take current state.
        drop                            \ sta1
        state-copy                      \ sta1'
    else
        \ Translate state to region, with fewest changes.
        swap                            \ reg0 sta1
        state-translate-to-region       \ sta1'
    then
;

\ Return an actstep if a rule can produce at least one bit change
\ from the 3os state toward the nos state.
\ Allow a step where the from-state needs to be changed to reach the rule
\ initial region.
: _group-get-forward-steps2 ( rule3 to-sta2 from-sta1 grp0 -- actstp t | f)
    \ Check args.
    assert( tos is-group? )
    assert( nos is-state? )
    assert( 3os is-state? )
    assert( 4os is-rule? )

    \ Check if from-state intersects the rule initial region.
    #3 pick rule-calc-initial-region    \ rul3 t-sta2 f-sta1 grp0 i-reg'
    #2 pick                             \ rul3 t-sta2 f-sta1 grp0 i-reg' f-sta1
    over                                \ rul3 t-sta2 f-sta1 grp0 i-reg' f-sta1 i-reg'
    region-superset-of-state?           \ rul3 t-sta2 f-sta1 grp0 i-reg' bool

    \ Set up from-state or translated from-state.
    if
        region-deallocate               \ rul3 t-sta2 f-sta1 grp0
        over state-copy                 \ rul3 t-sta2 f-sta1 grp0 f-sta1'
    else
        \ Translate from-state to rule initial region, with fewest changes.
        dup                             \ rul3 t-sta2 f-sta1 grp0 i-reg' i-reg'
        #3 pick                         \ rul3 t-sta2 f-sta1 grp0 i-reg' i-reg' f-sta1
        state-translate-to-region       \ rul3 t-sta2 f-sta1 grp0 i-reg' f-sta1'

        \ Check if going to the rule initial region requires a needed change.
        dup #4 pick                     \ rul3 t-sta2 f-sta1 grp0 i-reg' f-sta1' f-sta1' f-sta1
        changes-new-state-to-state      \ rul3 t-sta2 f-sta1 grp0 i-reg' f-sta1' cngs'
        dup                             \ rul3 t-sta2 f-sta1 grp0 i-reg' f-sta1' cngs' cngs'
        #6 pick                         \ rul3 t-sta2 f-sta1 grp0 i-reg' f-sta1' cngs' cngs' t-sta2
        changes-intersect?              \ rul3 t-sta2 f-sta1 grp0 i-reg' f-sta1' cngs' bool
        swap changes-deallocate         \ rul3 t-sta2 f-sta1 grp0 i-reg' f-sta1' bool
        if
            \ Step with a needed change must be done before this rule is used, so skip it for now.
            state-deallocate            \ rul3 t-sta2 f-sta1 grp0 i-reg'
            region-deallocate           \ rul3 t-sta2 f-sta1 grp0
            2drop 2drop
            false
            exit
        then

        swap region-deallocate          \ rul3 t-sta2 f-sta1 grp0 f-sta1'

        \ Check from state.
        #3 pick #3 pick #2 pick         \ rul3 t-sta2 f-sta1 grp0 f-sta1' t-sta2 f-sta1 f-sta1'
        state-between?                  \ rul3 t-sta2 f-sta1 grp0 f-sta1' bool
        ifnot
            state-deallocate
            2drop 2drop
            false
            exit
        then
    then
                                        \ rul3 t-sta2 f-sta1 grp0 f-sta1'


    \ Apply the rule to the from-state, to get the result state.
    dup                                 \ rul3 t-sta2 f-sta1 grp0 f-sta1' f-sta1'
    #5 pick                             \ rul3 t-sta2 f-sta1 grp0 f-sta1' f-sta1' rul3
    rule-apply-to-state                 \ rul3 t-sta2 f-sta1 grp0 f-sta1', r-sta' t | f
    invert abort" apply rule failed?"

    \ Check to state ne from state.
    dup                                 \ rul3 t-sta2 f-sta1 grp0 f-sta1' r-sta' r-sta'
    #2 pick                             \ rul3 t-sta2 f-sta1 grp0 f-sta1' r-sta' r-sta' f-sta1'
    states-eq?                          \ rul3 t-sta2 f-sta1 grp0 f-sta1' r-sta' bool
    if
        state-deallocate
        state-deallocate
        2drop 2drop
        false
        exit
    then

    \ Check state between from-sta1' and to-sta2.
    over                                \ rul3 t-sta2 f-sta1 grp0 f-sta1' r-sta' f-sta1'
    #5 pick                             \ rul3 t-sta2 f-sta1 grp0 f-sta1' r-sta' f-sta1' t-sta2
    #2 pick                             \ rul3 t-sta2 f-sta1 grp0 f-sta1' r-sta' f-sta1' t-sta2 r-sta'
    state-between?                      \ rul3 t-sta2 f-sta1 grp0 f-sta1' r-sta'
    ifnot
        state-deallocate
        state-deallocate
        2drop 2drop
        false
        exit
    then

    \ Make an actstep.
    swap                                \ rul3 t-sta2 f-sta1 grp0 r-sta' f-sta1'
    #2 pick group-get-inst-ids          \ rul3 t-sta2 f-sta1 grp0 r-sta' f-sta1' act-id dom-id
    actstep-new                         \ rul3 t-sta2 f-sta1 grp0 actstp

    \ Return.
    2nip                                \ rul3 grp0 actstp
    nip nip                             \ actstp

    true
;

\ Return actstep list if a group's rules can be used on a state,
\ to produce at least one wanted bit change, between a from-state
\ and a to-state.
: group-get-forward-steps ( to-sta2 from-sta1 grp0 -- actstp-lst t | f )
    \ Check args.
    assert( tos is-group? )
    assert( nos is-state? )
    assert( 3os is-state? )
    \ cr ." group-get-wanted-change-steps: " over .state space dup .group cr

    \ Check pn value.
    dup group-get-pn                    \ t-sta2 f-sta1 grp0 pn
    0= if
        2drop drop
        false
        exit
    then

    \ Process group rules.
    dup group-get-rules                 \ t-sta2 f-sta1 grp0 rul-lst
    dup list-get-length                 \ t-sta2 f-sta1 grp0 rul-lst len

    1 =                                 \ t-sta2 f-sta1 grp0 rul-lst bool
    if
        \ Handle single-result rule.
        list-get-first-item             \ t-sta2 f-sta1 grp0 rul0
        #3 pick #3 pick #3 pick         \ t-sta2 f-sta1 grp0 rul0 t-sta2 f-sta1 grp0
        _group-get-forward-steps2       \ t-sta2 f-sta1 grp0, actstp t | f
        if
            list-new tuck               \ t-sta2 f-sta1 grp0 ret-lst actstp ret-lst
            list-push-struct            \ t-sta2 f-sta1 grp0 ret-lst
            2nip                        \ grp0 ret-lst
            nip
            true
            exit
        else
            2drop drop
            false
            exit
        then
    then

    \ Must be two rules.

    \ Init return list.
    list-new                            \ t-sta2 f-sta1 grp0 rul-lst ret-lst'

    \ If rule0 changes, and rule1 does not.
    if
        exit
    then

    \ If rule1 changes, and rule 0 does not.
    if
        exit
    then

    \ Calc new f-sta1, if needed.

    \ Calc rule0 result, check if it is within f-sta1' and t-fsa.

    \ Calc rule1 result, check if it is within f-sta1' and t-fsa.

    \ Make two actsteps.


    exit
    \ eeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeee

    \ Check the first rule.
    over list-get-first-item            \ t-sta2 f-sta1 grp0 rul-lst ret-lst' rul0
    #5 pick #5 pick #5 pick             \ t-sta2 f-sta1 grp0 rul-lst ret-lst' rul0 t-sta2 f-sta1 grp0
    _group-get-forward-steps2           \ t-sta2 f-sta1 grp0 rul-lst ret-lst', actstp t | f
    if
        \ Check the second rule.
        over list-get-second-item           \ t-sta2 f-sta1 grp0 rul-lst ret-lst' rul1
        #5 pick #5 pick #5 pick             \ t-sta2 f-sta1 grp0 rul-lst ret-lst' rul1 t-sta2 f-sta1 grp0
        _group-get-forward-steps2           \ t-sta2 f-sta1 grp0 rul-lst ret-lst', actstp t | f
        if
        \ Get and set the alternate result.
        #4 pick                         \ t-sta2 f-sta1 grp0 rul-lst ret-lst' actstp f-sta1
        #3 pick list-get-first-item     \ t-sta2 f-sta1 grp0 rul-lst ret-lst' actstp f-sta1 rul0
        rule-apply-to-state-extended    \ t-sta2 f-sta1 grp0 rul-lst ret-lst' actstp, r-sta0 t | f
        invert abort" rule failed?"
        over actstep-set-alt-to         \ t-sta2 f-sta1 grp0 rul-lst ret-lst' actstp

        \ Save step to return list.
        over list-push-struct           \ t-sta2 f-sta1 grp0 rul-lst ret-lst'
        then
    then

    \ Return.
    2nip                                \ t-sta2 rul-lst ret-lst'
    nip nip                             \ ret-lst'
    check-list-return
;
