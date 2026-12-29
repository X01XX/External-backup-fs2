\ Functions for action lists.

\ Check TOS for action-list.
: is-action-list? ( tos -- bool )
    dup is-list?        \ tos bool
    ifnot
        drop
        false
        exit
    then

    dup list-is-empty?  \ tos bool
    if
        drop
        true
        exit
    then

    list-get-links      \ link
    link-get-data       \ data
    is-action?          \ bool
;

: .action-list ( actlst0 -- )
    \ Check args.
    assert( tos is-list? )

    [ ' .action ] literal swap list-apply
;

\ Deallocate an action list.
: action-list-deallocate ( lst0 -- )
    \ Check arg.
    assert( tos is-action-list? )

    \ Check if the list will be deallocated for the last time.
    dup struct-get-use-count                        \ lst0 uc
    #2 < if
        \ Deallocate action instances in the list.
        [ ' action-deallocate ] literal over        \ lst0 xt lst0
        list-apply                                  \ lst0

        \ Deallocate the list.
        list-deallocate                             \
    else
        struct-dec-use-count
    then
;

: action-id-eq? ( id1 act0 -- bool )
    \ Check args.
    assert( tos is-action? )

    action-get-inst-id  \ id1 id0
    =
;

\ Find a action in a list, by instance id, if any.
: action-list-find ( id1 list0 -- dom t | f )
    \ Check arg.
    assert( tos is-action-list? )

    [ ' action-id-eq? ] literal -rot list-find
;

\ Push a action, set the action instance id to its position in the list.
\ So only push to the end of the list.
: action-list-push-end ( domx dom-lst -- )
    \ Check args.
    assert( tos is-action-list? )
    assert( nos is-action? )

    \ Set action instance, list position, id.
    dup list-get-length         \ domx dom-lst len
    #2 pick                     \ domx dom-lst len domx
    action-set-inst-id          \ domx dom-lst

    list-push-end-struct
;

\ Return needs of actions in an action-list, if any.
: action-list-get-needs ( sta1 act-lst0 -- actned-lst t | f )
    \ Check args.
    assert( tos is-action-list? )
    assert( nos is-state? )

    \ Init return list.
    list-new -rot                   \ ret-lst sta1 act-lst0

    foreach                         \ ret-lst sta1 act-lnk actx
        #2 pick swap                \ ret-lst sta1 act-lnk sta1 actx
        action-get-needs            \ ret-lst sta1 act-lnk, ned-lst' t | f
        if
            dup                     \ ret-lst sta1 act-lnk ned-lst' ned-lst'
            #4 pick                 \ ret-lst sta1 act-lnk ned-lst' ned-lst' ret-lst
            list-append-struct      \ ret-lst sta1 act-lnk ned-lst'
            actneed-list-deallocate \ ret-lst sta1 act-lnk
        then
    next-item
                                    \ ret-lst sta1
    drop                            \ ret-lst

    check-list-return
;

\ Return rulepath options with at least one needed change.
: action-list-get-rulepath-options ( cngs1 act-lst0 -- stp-lst t | f )
    \ Check args.
    assert( tos is-action-list? )
    assert( nos is-changes? )
    \ cr ." action-list-get-rulepath-options: start: cngs " over .changes cr

    \ Init return list.
    list-new swap                       \ cngs1 ret-lst' act-lst0

    foreach                             \ cngs1 ret-lst' act-lnk act-x
        #3 pick swap                    \ cngs1 ret-lst' act-lnk cngs1 act-x
        action-get-rulepath-options     \ cngs1 ret-lst' act-lnk, rp-lst' t | f
        if
            \ cr ." rp-lst: " dup .rulepath-list cr
            dup                         \ cngs1 ret-lst' act-lnk rp-lst' rp-lst'
            #3 pick                     \ cngs1 ret-lst' act-lnk rp-lst' rp-lst' ret-lst'
            list-append-struct          \ cngs1 ret-lst' act-lnk rp-lst'
            rulepath-list-deallocate    \ cngs1 ret-lst' act-lnk
        else
            \ cr ." no action options" cr
        then
    next-item
                                        \ cngs1 ret-lst'
    nip
    check-list-return
;
