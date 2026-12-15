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

\ Calc, and set, group pnc, based on group square list.
: _group-calc-set-pnc ( grp0 -- )
    \ Check arg.
    assert( tos is-group? )

    \ Check if group region EQ group s-region.
    dup group-get-region            \ grp0 reg
    over group-get-s-region         \ grp0 reg r-reg
    regions-eq?                     \ grp0 bool
    ifnot
        false
        swap                        \ false grp0
        _group-set-pnc
        exit
    then

    \ Look for a pair of pnc squares.
    dup group-get-squares               \ grp0 sqr-lst
    square-list-pnc-squares             \ grp0, pnc-lst' t | f
    if
        dup square-list-region          \ grp0, pnc-lst', pnc-reg' t | f
        if
            swap square-list-deallocate \ grp0 pnc-reg'
            2dup swap                   \ grp0 pnc-reg' pnc-reg' grp0
            group-get-region            \ grp0 pnc-reg' pnc-reg' grp-reg
            regions-eq?                 \ grp0 pnc-reg' bool
            swap region-deallocate      \ grp0 bool
            if
                true
                swap                    \ false grp0
                _group-set-pnc
            else
                false
                swap                    \ false grp0
                _group-set-pnc
            then
        else
            true abort" unexpected"
        then
    else
        false
        swap                        \ false grp0
        _group-set-pnc
    then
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
    group-struct-id group-mma       \ sqrs4 reg3 act-id2 dom-id1 | s-reg' ruls' id mma
    struct-allocate                 \ sqrs4 reg3 act-id2 dom-id1 | s-reg' ruls' grp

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
    over square-get-pn          \ sqr1 grp0 s-pn
    over group-get-pn           \ sqr1 grp0 s-pn g-pn
    >
    if
        \ Update s-region and rules.
        dup                     \ sqr1 grp0 grp0
        _group-update-s-region  \ sqr1 grp0
        _group-update-rules     \ sqr1 bool
        ifnot
            drop
            false
            exit
        then

        drop
        true
        \ cr ." group-check-changed-square: exit 3: " .stack cr
        exit
    then

    \ Check if square is pnc.
    over square-get-pnc         \ sqr1 grp0 s-pnc
    ifnot
        2drop
        true
        \ cr ." group-check-changed-square: exit 3" cr
        exit
    then

    \ Check if group-region equals group-s-region.
    dup _group-region-eq-s-region?   \ sqr1 grp0 bool
    ifnot
        2drop
        true
        \ cr ." group-check-changed-square: exit 4" cr
        exit
    then

    \ See if the square's change allows setting the group's pnc to true.
    _group-calc-set-pnc             \ sqr1
    drop
    true
    \ cr ." group-check-changed-square: end: " .stack cr
;

\ Attempt to add a square to a group.
\ The addition may invalidate the group.
\ Return true if the addition is Ok.
: group-add-new-square ( sqr1 grp0 -- bool )
    \ Check args.
    assert( tos is-group? )
    assert( nos is-square? )
    \ cr ." group-add-new-square: start: "  .stack cr
    \ cr ." group-add-new-square: " over .square dup .group cr

    \ Check that square is new.
    over square-get-num-samples 1 <> if cr ." New square gt 1 samples?" cr then

    \ Check that the square is a subset of the group's region.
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
        \ Square already in, maybe new, group.
        2drop drop
        true
        \ cr ." group-add-new-square: exit 2: "  cr
        exit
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
    if
        over square-get-rules               \ sqr1 grp0 s-ruls
        over group-get-rules                \ sqr1 grp0 s-ruls g-rules
        rule-list-superset?                 \ sqr1 grp0 bool
        ifnot
            2drop
            false
            \ cr ." group-add-new-square: exit 4: " cr
            exit
        then
    else
        dup _group-update-s-region          \ sqr1 grp0
        dup _group-update-rules             \ sqr1 grp0 bool
        ifnot
            2drop
            false
            \ cr ." group-add-new-square: exit 5: "  cr
            exit
        then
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

\ Return actionstep list if a group's rules can be used on a state.
: group-get-forward-step ( from-sta1 grp0 -- actstp t | f )
    \ Check args.
    assert( tos is-group? )
    assert( nos is-state? )
    \ cr ." group-get-forward-step: " over .state space dup .group cr

    \ Check pn value.
    dup group-get-pn                \ f-sta1 grp0 pn
    0= if
        2drop
        false
        exit
    then

    \ Check if state can be acted on by the rules.
    over                            \ f-sta1 grp0 f-sta
    over group-get-s-region         \ f-sta1 grp0 f-sta s-reg
    region-superset-of-state?       \ f-sta1 grp0 bool
    ifnot
        2drop
        false
        exit
    then

    dup group-get-rules             \ f-sta1 grp0 rul-lst

    \ Get alternate result state, if any.
    over group-get-pn #2 =          \ f-sta1 grp0 rul-lst
    if
        #2 pick                     \ f-sta1 grp0 rul-lst f-sta1
        over list-get-second-item   \ f-sta1 grp0 rul-lst f-sta1 rul1
        rule-apply-to-state         \ f-sta1 grp0 rul-lst, alt-rslt t | f
        invert abort" rule apply failed?"
    else
        0                           \ f-sta1 grp0 rul-lst alt-rslt
    then

    \ Get result state.
    #3 pick                         \ f-sta1 grp0 rul-lst alt-rslt f-sta1
    #2 pick list-get-first-item     \ f-sta1 grp0 rul-lst alt-rslt f-sta1 rul0
    rule-apply-to-state             \ f-sta1 grp0 rul-lst alt-rslt, rslt t | f
    invert abort" rule apply failed?"

    \ Check that at least one result is different from the given state.
    over 0=                         \ f-sta1 grp0 rul-lst alt-rslt rslt bool
    if
        false                        \ f-sta1 grp0 rul-lst alt-rslt rslt bool
    else
        over #5 pick                \ f-sta1 grp0 rul-lst alt-rslt rslt alt-rslt f-sta1
        states-neq?                 \ f-sta1 grp0 rul-lst alt-rslt rslt bool
    then

    over #6 pick                    \ f-sta1 grp0 rul-lst alt-rslt rslt bool rslt f-sta1
    states-neq?                     \ f-sta1 grp0 rul-lst alt-rslt rslt bool bool
    or                              \ f-sta1 grp0 rul-lst alt-rslt rslt bool

    ifnot
        state-deallocate            \ f-sta1 grp0 rul-lst alt-rslt
        ?dup
        if state-deallocate then    \ f-sta1 grp0 rul-lst
        drop 2drop
        false
        exit
    then

    \ Make actionstep.
    #4 pick                         \ f-sta1 grp0 rul-lst alt-rslt rslt f-sta1
    #4 pick group-get-act-inst-id   \ f-sta1 grp0 rul-lst alt-rslt rslt f-sta1 act-id
    #5 pick group-get-dom-inst-id   \ f-sta1 grp0 rul-lst alt-rslt rslt f-sta1 act-id dom-id
    actionstep-new                    \ f-sta1 grp0 rul-lst actstp

    \ Return.
    nip nip nip                     \ actstp
    true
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
