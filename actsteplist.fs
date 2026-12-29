\ Functions for actstep lists.

\ Check TOS for actstep-list.
: is-actstep-list? ( tos -- bool )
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
    is-actstep?             \ bool
;

\ Print a actstep-list
: .actstep-list ( actstp-lst0 -- )
    \ Check arg.
    assert( tos is-actstep-list? )

    [ ' .actstep ] literal swap .list
;

\ Deallocate a actstep list.
: actstep-list-deallocate ( actstp-lst0 -- )
    \ Check arg.
    assert( tos is-actstep-list? )

    \ Check if the list will be deallocated for the last time.
    dup struct-get-use-count                        \ actstp-lst0 uc
    #2 < if
        \ Deallocate actstep instances in the list.
        [ ' actstep-deallocate ] literal over       \ actstp-lst0 xt actstp-lst0
        list-apply                                  \ actstp-lst0

        \ Deallocate the list.
        list-deallocate                             \
    else
        struct-dec-use-count
    then
;

: actstep-list-single-result-forward-steps ( goal-sta3 from-sta2 actstp-lst1 -- actned-lst t | f )
    \ Check args.
    assert( tos is-actstep-list? )
    assert( nos is-state? )
    assert( 3os is-state? )
    assert( #2 pick #2 pick states-eq? invert )

    \ Init return list.
    list-new swap                   \ g-sta3 f-sta2 ret-lst' actstp-lst1

    foreach                         \ g-sta3 f-sta2 ret-lst' actstp-lnk actstp-x
        actstep-get-alt-to          \ g-sta3 f-sta2 ret-lst' actstp-lnk actstp-x-alt
        0=                          \ g-sta3 f-sta2 ret-lst' actstp-lnk bool
        if
            dup link-get-data       \ g-sta3 f-sta2 ret-lst' actstp-lnk actstp-x
            actstep-get-to          \ g-sta3 f-sta2 ret-lst' actstp-lnk actstp-to
            #4 pick swap            \ g-sta3 f-sta2 ret-lst' actstp-lnk g-sta3 actstp-to
            #4 pick swap            \ g-sta3 f-sta2 ret-lst' actstp-lnk g-sta3 f-sta2 actstp-to
            state-between?          \ g-sta3 f-sta2 ret-lst' actstp-lnk bool
            if
                dup link-get-data   \ g-sta3 f-sta2 ret-lst' actstp-lnk actstp-x
                #2 pick             \ g-sta3 f-sta2 ret-lst' actstp-lnk actstp-x ret-lst'
                list-push-struct    \ g-sta3 f-sta2 ret-lst' actstp-lnk
            then
        then
    next-item
                                    \ g-sta3 f-sta2 ret-lst'
    nip nip                         \ ret-lst'
    check-list-return
;

: actstep-list-two-result-alt-no-change-forward-steps ( goal-sta3 from-sta2 actstp-lst1 -- actned-lst t | f )
    \ Check args.
    assert( tos is-actstep-list? )
    assert( nos is-state? )
    assert( 3os is-state? )
    assert( #2 pick #2 pick states-eq? invert )

    \ Init return list.
    list-new swap                       \ g-sta3 f-sta2 ret-lst' actstp-lst1

    foreach                             \ g-sta3 f-sta2 ret-lst' actstp-lnk actstp-x
        actstep-get-alt-to              \ g-sta3 f-sta2 ret-lst' actstp-lnk actstp-x-alt
        0<>                             \ g-sta3 f-sta2 ret-lst' actstp-lnk
        if
            dup link-get-data           \ g-sta3 f-sta2 ret-lst' actstp-lnk actstp-x
            actstep-alt-to-no-change?   \ g-sta3 f-sta2 ret-lst' actstp-lnk bool
            if
                dup link-get-data       \ g-sta3 f-sta2 ret-lst' actstp-lnk actstp-x
                actstep-get-to          \ g-sta3 f-sta2 ret-lst' actstp-lnk actstp-to
                #4 pick swap            \ g-sta3 f-sta2 ret-lst' actstp-lnk g-sta3 actstp-to
                #4 pick swap            \ g-sta3 f-sta2 ret-lst' actstp-lnk g-sta3 f-sta2 actstp-to
                state-between?          \ g-sta3 f-sta2 ret-lst' actstp-lnk bool
                if
                    dup link-get-data   \ g-sta3 f-sta2 ret-lst' actstp-lnk actstp-x
                    #2 pick             \ g-sta3 f-sta2 ret-lst' actstp-lnk actstp-x ret-lst'
                    list-push-struct    \ g-sta3 f-sta2 ret-lst' actstp-lnk
                then
            then
        then
    next-item
                                    \ g-sta3 f-sta2 ret-lst'
    nip nip                         \ ret-lst'
    check-list-return
;

\ Return the to-state of the last actstep, in a non-empty list.
: actstep-list-end-state ( actstp0 -- sta )
    \ Check arg.
    assert( tos is-actstep-list? )
    assert( tos list-is-not-empty? )

    list-get-last-item      \ actstp
    actstep-get-to          \ sta
;
