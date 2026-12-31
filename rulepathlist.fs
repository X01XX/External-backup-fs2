\ Functions for manipulating rulepath lists.

\ Check TOS for rulepath-list.
: is-rulepath-list? ( tos -- bool )
    dup is-list?            \ tos bool
    ifnot
        drop
        false
        exit
    then

    dup list-is-empty?      \ tos bool
    if
        drop
        true
        exit
    then

    list-get-links          \ link
    link-get-data           \ data
    is-rulepath?            \ bool
;

\ Deallocate a rulepath list.
: rulepath-list-deallocate ( rp-lst0 -- )
    \ Check arg.
    assert( tos is-rulepath-list? )

    \ Check if the list will be deallocated for the last time.
    dup struct-get-use-count                        \ rp-lst0 uc
    #2 < if
        \ Deallocate rulepath instances in the list.
        [ ' rulepath-deallocate ] literal over      \ rp-lst0 xt rp-lst0
        list-apply                                  \ rp-lst0

        \ Deallocate the list.
        list-deallocate                             \
    else
        struct-dec-use-count
    then
;

\ Print a rulepath-list
: .rulepath-list ( rp-lst0 -- )
    \ Check arg.
    assert( tos is-rulepath-list? )

    [ ' .rulepath ] literal swap .list
;

\ Return all changes available in a non-empty list of rulepaths.
: rulepath-list-available-changes ( rul-lst0 -- cngs )
    \ Check arg.
    assert( tos is-rulepath-list? )
    assert( tos list-is-not-empty? )

    \ cr ." rulepath-list-available-changes: start: " .stack cr

    \ Get a copy of the first rulepath's changes.
    list-get-links              \ rul-lnk
    dup link-get-data           \ rul-lnk rul-x
    rulepath-get-changes        \ rul-lnk cngs
    changes-copy                \ rul-lnk cngs'
    swap                        \ cngs' rul-lnk

    \ Add following rulepath changes.
    link-get-next               \ cngs' rul-lnk

    begin
        ?dup
    while
        \ Add next rulepath's changes.
        dup link-get-data       \ cngs' rul-lnk rul-x
        rulepath-get-changes    \ cngs' rul-lnk cngs-x
        #2 pick                 \ cngs' rul-lnk cngs-x cngs'
        changes-union           \ cngs' rul-lnk cngs''

        \ Replace previous changes.
        rot changes-deallocate  \ rul-lnk cngs''
        swap                    \ cngs'' rul-lnk

        link-get-next
    repeat
    \ cr ." rulepath-list-available-changes: end: " .stack cr
;

\ Return a list of rulepaths that have innitial regions that intersect
\ a  state.
: rulepath-list-any-first-step-rules ( state1 rulepath-list0 -- rulepath-list t | f )
    \ Check args.
    assert( tos is-rulepath-list? )
    assert( nos is-state? )

    \ Init return list.
    list-new swap                                   \ f-sta1 ret-lst rp-l
    foreach                                         \ f-sta1 ret-lst rp-lnk rp-x
        rulepath-get-rule                           \ f-sta1 ret-lst rp-lnk rul-x
        #3 pick swap                                \ f-sta1 ret-lst rp-lnk f-sta1 rul-x
        rule-initial-region-superset-of-state?      \ f-sta1 ret-lst rp-lnk bool
        if
            dup link-get-data                       \ f-sta1 ret-lst rp-lnk rp-x
            #2 pick list-push-struct                \ f-sta1 ret-lst rp-lnk
        then
    next-item
                                                    \ f-sta1 ret-lst
    nip                                             \ ret-lst
    check-list-return
;

\ Return true if any rulepath can change a state into a state that is within a region.
: rulepath-list-any-one-rule-to ( to-reg2 from-state1 rulepath-list0 -- rulepath t | f )
    \ Check args.
    assert( tos is-rulepath-list? )
    assert( nos is-state? )
    assert( 3os is-region? )

    foreach                             \ t-reg2 f-sta1 rp-lnk rp-x
        rulepath-get-rule               \ t-reg2 f-sta1 rp-lnk rul-x
        #2 pick swap                    \ t-reg2 f-sta1 rp-lnk f-sta1 rul-x
        rule-apply-to-state             \ t-reg2 f-sta1 rp-lnk, sta' t | f
        if
            dup                         \ t-reg2 f-sta1 rp-lnk sta' sta'
            #4 pick                     \ t-reg2 f-sta1 rp-lnk sta' sta' t-reg2
            region-superset-of-state?   \ t-reg2 f-sta1 rp-lnk sta' bool
            swap state-deallocate       \ t-reg2 f-sta1 rp-lnk bool
            if
                nip nip                 \ pr-lnk
                link-get-data           \ rp
                true
                exit
            then
        then
    next-item
                                        \ t-reg2 f-sta1
    2drop
    false
;

\ Return true if any rulepath can change a state in a region into a given state.
: rulepath-list-any-one-rule-from ( to-state2 from-region1 rulepath-list0 -- rulepath t | f )
    \ Check args.
    assert( tos is-rulepath-list? )
    assert( nos is-region? )
    assert( 3os is-state? )
    cr ." rulepath-list-any-one-rule-from: start: to: " #2 pick .state space ." from: " over .region cr

    \ Get wanted changes.
    #2 pick #2 pick                     \ t-sta2 f-reg1 rp-lst0 t-sta2 f-reg1
    changes-new-state-from-region       \ t-sta2 f-reg1 rp-lst0 cngs'
    swap                                \ t-sta2 f-reg1 cngs' rp-lst0

    foreach                             \ t-sta2 f-reg1 cngs' rp-lnk rp-x
    \ cr ." check rp: " dup .rulepath cr
        rulepath-get-rule               \ t-sta2 f-reg1 cngs' rp-lnk rul-x
        #2 pick swap                    \ t-sta2 f-reg1 cngs' rp-lnk cngs' rul-x
        #5 pick swap                    \ t-sta2 f-reg1 cngs' rp-lnk cngs' t-sta2 rul-x
    \ cr ." cngs: " #2 pick .changes space ." to: " over .state space ." rule: " dup .rule cr
        rule-apply-from-state           \ t-sta2 f-reg1 cngs' rp-lnk, i-sta' t | f
    \ cr ." after apply: " .stack cr

        if
            \ cr ." state from: " dup .state cr
            dup                         \ t-sta2 f-reg1 cngs' rp-lnk i-sta' i-sta'
            #4 pick                     \ t-sta2 f-reg1 cngs' rp-lnk i-sta' i-sta' f-reg1
            region-superset-of-state?   \ t-sta2 f-reg1 cngs' rp-lnk i-sta' bool
            swap state-deallocate       \ t-sta2 f-reg1 cngs' rp-lnk bool
            if
                swap changes-deallocate \ t-sta2 f-reg1 rp-lnk
                nip nip                 \ pr-lnk
                link-get-data           \ rp
                true
                exit
            then
        then
    next-item
                                        \ t-sta2 f-reg1 cngs'
    changes-deallocate                  \ t-sta2 f-reg1
    2drop
    false
;

: ?rulepath-list-any-two-rules ( to-state from-state rulepath-list -- rulepath-list t | f )
    \ Check args.
    assert( tos is-rulepath-list? )
    assert( nos is-state? )
    assert( 3os is-state? )

    dup                             \ t-sta2 f-sta1 rp-lst0 rp-lst0
    foreach                         \ t-sta2 f-sta1 rp-lst0 rp-lnk rp-x
        rulepath-get-rule           \ t-sta2 f-sta1 rp-lst0 rp-lnk rul-x
        #3 pick swap                \ t-sta2 f-sta1 rp-lst0 rp-lnk f-sta1 rul-x
        rule-apply-to-state         \ t-sta2 f-sta1 rp-lst0 rp-lnk, sta' t | f
        if
            #2 pick                 \ t-sta2 f-sta1 rp-lst0 rp-lnk sta' rp-lst0
            foreach                 \ t-sta2 f-sta1 rp-lst0 rp-lnk sta' rp-lnk2 rp-y
                rulepath-get-rule   \ t-sta2 f-sta1 rp-lst0 rp-lnk sta' rp-lnk2 rul-y
                #2 pick swap        \ t-sta2 f-sta1 rp-lst0 rp-lnk sta' rp-lnk2 sta' rul-y
                rule-apply-to-state \ t-sta2 f-sta1 rp-lst0 rp-lnk sta' rp-lnk2, sta2' t | f
                if
                    dup                     \ t-sta2 f-sta1 rp-lst0 rp-lnk sta' rp-lnk2 sta2' sta2'
                    #7 pick                 \ t-sta2 f-sta1 rp-lst0 rp-lnk sta' rp-lnk2 sta2' sta2' t-sta2
                    states-eq?              \ t-sta2 f-sta1 rp-lst0 rp-lnk sta' rp-lnk2 sta2' bool
                    swap state-deallocate   \ t-sta2 f-sta1 rp-lst0 rp-lnk sta' rp-lnk2 bool
                    if
                        list-new                \ t-sta2 f-sta1 rp-lst0 rp-lnk sta' rp-lnk2 ret-lst
                        swap link-get-data      \ t-sta2 f-sta1 rp-lst0 rp-lnk sta' rp-lnk2 ret-lst rp-y
                        over list-push-struct   \ t-sta2 f-sta1 rp-lst0 rp-lnk sta' ret-lst
                        swap state-deallocate   \ t-sta2 f-sta1 rp-lst0 rp-lnk ret-lst
                        swap link-get-data      \ t-sta2 f-sta1 rp-lst0 ret-lst rp-x
                        over list-push-struct   \ t-sta2 f-sta1 rp-lst0 ret-lst
                        2nip nip                \ ret-lst
                        true
                        exit
                    then
                then
            next-item
                                    \ t-sta2 f-sta1 rp-lst0 rp-lnk, sta'
            state-deallocate        \ t-sta2 f-sta1 rp-lst0 rp-lnk
        then
    next-item
                                    \ t-sta2 f-sta1 rp-lst0
    2drop drop
    false
;
