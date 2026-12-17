\ Functions to execute to get the result from a given state.

: dom-0-act1-get-result ( msr current-state -- result )
    \ Check arg.
    assert( tos is-state? )

    nip
    dup state-get-number        \ csta cnum
    #1 xor                      \ csta rnum
    swap                        \ rnum csta
    state-get-num-bits          \ rnum nb
    state-new                   \ rsta
;

: dom-0-act2-get-result ( msr current-state -- result )
    \ Check arg.
    assert( tos is-state? )

    nip
    dup state-get-number        \ csta cnum
    #2 xor                      \ csta rnum
    swap                        \ rnum csta
    state-get-num-bits          \ rnum nb
    state-new                   \ rsta
;

: dom-0-act3-get-result ( msr current-state -- result )
    \ Check arg.
    assert( tos is-state? )

    nip
    dup state-get-number        \ csta cnum
    #4 xor                      \ csta rnum
    swap                        \ rnum csta
    state-get-num-bits          \ rnum nb
    state-new                   \ rsta
;

: dom-0-act4-get-result ( msr current-state -- result )
    \ Check arg.
    assert( tos is-state? )

    nip
    dup state-get-number        \ csta cnum
    #8 xor                      \ csta rnum
    swap                        \ rnum csta
    state-get-num-bits          \ rnum nb
    state-new                   \ rsta
;

: dom-0-act5-get-result ( msr current-state -- result )
    \ Check arg.
    assert( tos is-state? )

    nip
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

: dom-0-act6-get-result ( msr current-state -- result )
    \ Check arg.
    assert( tos is-state? )

    over 0=
    if
        \ No previous result, make a random choice.
        #2 random
        0<>                     \ msr cur-sta bool
    else
        2dup states-eq?         \ msr cur-sta bool
    then

    if
        nip                     \ cur-sta
        dup state-get-number    \ cur-sta cnum
        #2 xor                  \ cur-sta r-num
        swap state-get-num-bits \ r-num nb
        state-new               \ r-sta
    else
        nip                     \ cur-sta
    then
;
