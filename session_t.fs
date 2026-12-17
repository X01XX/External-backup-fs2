
: session-test-new
    \ Make valued-regioncorr list.
    list-new                        \ regc-lst
\    s" ( regc 0  -1 (r01XX r01X))" string-to-stack-a over list-push-struct
\    s" ( regc 0  -1 (r0X1X r0X0))" string-to-stack-a over list-push-struct
   s" ( regc 0  -1 (r01XX))" string-to-stack-a over list-push-struct
   s" ( regc 0  -1 (r0X1X))" string-to-stack-a over list-push-struct

    \ Make domain-list.
    list-new                        \ regc-lst dom-lst
    #4 domain-new                   \ regc-lst dom-lst dom
    over domain-list-push-end       \ regc-lst dom-lst
\    #3 domain-new                   \ regc-lst dom-lst dom
\    over domain-list-push-end       \ regc-lst dom-lst

    session-new                     \ sess

    cr dup .session cr

    \ Deallocate.
    session-deallocate

    \ Check for memory leaks.
    check-project-deallocated

    cr ." session-test-new - Ok"
;

: stmis-dom-0-act1-get-result ( msr current-state -- result )
    \ Check arg.
    assert( tos is-state? )

    swap drop
    dup state-get-number        \ csta cnum
    #1 xor                      \ csta rnum
    swap                        \ rnum csta
    state-get-num-bits          \ rnum nb
    state-new                   \ rsta
;

: stmis-dom-0-act2-get-result ( msr current-state -- result )
    \ Check arg.
    assert( tos is-state? )

    swap drop
    dup state-get-number        \ csta cnum
    #2 xor                      \ csta rnum
    swap                        \ rnum csta
    state-get-num-bits          \ rnum nb
    state-new                   \ rsta
;

: stmis-dom-0-act3-get-result ( msr current-state -- result )
    \ Check arg.
    assert( tos is-state? )

    swap drop
    dup state-get-number        \ csta cnum
    #4 xor                      \ csta rnum
    swap                        \ rnum csta
    state-get-num-bits          \ rnum nb
    state-new                   \ rsta
;

: stmis-dom-0-act4-get-result ( msr current-state -- result )
    \ Check arg.
    assert( tos is-state? )

    swap drop
    dup state-get-number        \ csta cnum
    #8 xor                      \ csta rnum
    swap                        \ rnum csta
    state-get-num-bits          \ rnum nb
    state-new                   \ rsta
;

: session-test-make-it-so
    \ Make valued-regioncorr list.
    list-new                        \ regc-lst
    s" ( regc  0 #-2 (r01XX r00000))" regioncorr-from-string-a over list-push-struct
    s" ( regc  0 #-2 (r0X1X r00000))" regioncorr-from-string-a over list-push-struct
    s" ( regc  0  -1 (r11XX r00000))" regioncorr-from-string-a over list-push-struct
    s" ( regc #2   0 (rX00X r00000))" regioncorr-from-string-a over list-push-struct

    \ Make domain-list.
    list-new                        \ regc-lst dom-lst

    \ Make domain.
    #4 domain-new                   \ regc-lst dom-lst dom

    \ Add actions to domain.
    [ ' stmis-dom-0-act1-get-result ] literal over domain-add-action
    [ ' stmis-dom-0-act2-get-result ] literal over domain-add-action
    [ ' stmis-dom-0-act3-get-result ] literal over domain-add-action
    [ ' stmis-dom-0-act4-get-result ] literal over domain-add-action

    \ Pre-load action 1.
    1 over domain-find-action invert abort" act not found?" \ regc-lst dom-lst dom act1
    s" s0000->s0001" sample-from-string-a over action-add-sample invert abort" sample not added?"
    s" s1111->s1110" sample-from-string-a over action-add-sample invert abort" sample not added?"
    drop

    \ Pre-load action 2.
    #2 over domain-find-action invert abort" act not found?" \ regc-lst dom-lst dom act2
    s" s0000->s0010" sample-from-string-a over action-add-sample invert abort" sample not added?"
    s" s1111->s1101" sample-from-string-a over action-add-sample invert abort" sample not added?"
    drop

    \ Pre-load action 3.
    #3 over domain-find-action invert abort" act not found?" \ regc-lst dom-lst dom act3
    s" s0000->s0100" sample-from-string-a over action-add-sample invert abort" sample not added?"
    s" s1111->s1011" sample-from-string-a over action-add-sample invert abort" sample not added?"
    drop

    \ Pre-load action 4.
    #4 over domain-find-action invert abort" act not found?" \ regc-lst dom-lst dom act4
    s" s0000->s1000" sample-from-string-a over action-add-sample invert abort" sample not added?"
    s" s1111->s0111" sample-from-string-a over action-add-sample invert abort" sample not added?"
    drop

    \ Store domain.
    over domain-list-push-end       \ regc-lst dom-lst

    \ Make second domain.
    #5 domain-new                       \ regc-lst dom-lst dom
    s" s00000" state-from-string-a      \ regc-lst dom-lst dom sta
    over domain-update-current-state    \ regc-lst dom-lst dom
    over domain-list-push-end           \ regc-lst dom-lst

    session-new                     \ sess

    \ Set session current states.
    s" ( stac (s1111 s00000))" statecorr-from-string-a  \ sess from1'
    2dup swap session-set-current-states                \ sess from1'
    statecorr-deallocate                                \ sess

    cr dup .session cr

    s" ( stac (s0001 s00000))" statecorr-from-string-a  \ sess goal'

    2dup swap                                           \ sess goal' goal' sess
    session-make-it-so                                  \ sess goal' bool
    invert abort" Change failed!"
                                                        \ sess goal'
    statecorr-deallocate                                \ sess

    \ Check memory use.
    .memory-use

    \ Deallocate.
    cr ." Deallocating ..." cr
    session-deallocate

    \ Check for memory leaks.
    check-project-deallocated

    cr ." session-test-make-it-so - Ok"
;

: session-tests
    session-test-new
    session-test-make-it-so
    cr
;
