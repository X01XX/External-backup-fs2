\ Functions to execute to get the result from a given state.

: dom-0-act1-get-result ( current-state -- result )
    \ Check arg.
    assert( tos is-state? )

    dup state-get-number        \ csta cnum
    #1 xor                      \ csta rnum
    swap                        \ rnum csta
    state-get-num-bits          \ rnum nb
    state-new                   \ rsta
;

: dom-0-act2-get-result ( current-state -- result )
    \ Check arg.
    assert( tos is-state? )

    dup state-get-number        \ csta cnum
    #2 xor                      \ csta rnum
    swap                        \ rnum csta
    state-get-num-bits          \ rnum nb
    state-new                   \ rsta
;

: dom-0-act3-get-result ( current-state -- result )
    \ Check arg.
    assert( tos is-state? )

    dup state-get-number        \ csta cnum
    #4 xor                      \ csta rnum
    swap                        \ rnum csta
    state-get-num-bits          \ rnum nb
    state-new                   \ rsta
;

: dom-0-act4-get-result ( current-state -- result )
    \ Check arg.
    assert( tos is-state? )

    dup state-get-number        \ csta cnum
    #8 xor                      \ csta rnum
    swap                        \ rnum csta
    state-get-num-bits          \ rnum nb
    state-new                   \ rsta
;

: dom-0-act5-get-result ( current-state -- result )
    \ Check arg.
    assert( tos is-state? )

    dup state-get-number        \ csta cnum
    dup #3  and #1 =            \ csta cnum bool
    over #3 and #2 = or         \ csta cnum bool
    if                          \ XX01, XX10
        #3 xor                  \ csta rnum
    else
        noop                    \ csta rnum
    then

    swap                        \ rnum csta
    state-get-num-bits          \ rnum nb
    state-new                   \ rsta
;


