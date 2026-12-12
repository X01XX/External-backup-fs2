\ Test action functions.

: action-test-new
    \ Run function..
    [ ' noop ] literal
    s" rXXXX 1" string-to-stack-a
    action-new              \ act

    \ Display results.
    cr dup .action cr

    \ Test results.
    dup action-get-num-bits #4 <> abort" num bits s/b 4?"
    dup action-get-inst-id 0<> abort" inst-id s/b 0?"
    dup action-get-dom-inst-id 1 <> abort" parent s/b 1?"

    \ Deallocate
    action-deallocate

    \ Check for memory leaks.
    check-project-deallocated

    cr ." action-test-new - Ok"
;

: action-test-add-sample
    \ Init action.
    [ ' noop ] literal
    s" rXXXX 0" string-to-stack-a
    action-new                              \ act

    cr dup .action cr

    \ Add A->A, create a new square.
    s" s1010->s1010" sample-from-string-a   \ act smpl1
    over action-add-sample                  \ act bool
    invert abort" Did not return true?"

    cr dup .action cr

    \ Add F->7, create a new square.
    s" s1111->s0111" sample-from-string-a   \ act smpl1
    over action-add-sample                  \ act bool
    invert abort" Did not return true?"

    cr dup .action cr
    s" (rX0XX rXXX0 rX1XX rXXX1)" list-from-string-a    \ act reg-lst'
    over action-get-groups group-list-regions           \ act reg-lst' grp-regs'
    2dup region-lists-eq?                               \ act reg-lst' grp-regs' bool
    if
        region-list-deallocate
        region-list-deallocate
    else
        cr ." action-test-add-sample: action groups " dup .region-list space ." unexpected?" cr
        abort
    then

    \ Add B->B, adjacent F, create a new square.
    s" s1011->s1011" sample-from-string-a   \ act smpl1
    over action-add-sample                  \ act bool
    invert abort" Did not return true?"

    cr dup .action cr

    \ Add to B->B, update an existing square.
    s" s1011->s1010" sample-from-string-a   \ act smpl1
    over action-add-sample                  \ act bool
    invert abort" Did not return true?"

    cr dup .action cr

    \ Update A->A, update an existing square.
    s" s1010->s1010" sample-from-string-a   \ act smpl1
    over action-add-sample                  \ act bool
    invert abort" Did not returned true?"

    cr dup .action cr

    \ Test results.
    dup action-get-adj-pairs list-get-length #2 <> abort" invalid number of adj pairs"
    dup action-get-adj-regions list-get-length #5 <> abort" invalid number of adj regions"
    dup action-get-nadj-pairs list-get-length 0<> abort" invalid number of nadj pairs"
    dup action-get-nadj-regions list-get-length 1 <> abort" invalid number of nadj regions"
    dup action-get-defining-regions list-get-length #3 <> abort" invalid number of defining regions"
    dup action-get-corner-clusters list-get-length 1 <> abort" invalid number of corner clusters"

    \ Deallocate
    action-deallocate

    \ Check for memory leaks.
    check-project-deallocated

    cr ." action-test-add-sample - Ok"
;

\ Set up an incompatible pair, then use updates to
\ change them to more sample needed, then compatible.
: action-test-check-incompatible-pairs-for-changed-square
    \ Init action.
    [ ' noop ] literal
    s" rXXXX 0" string-to-stack-a
    action-new                              \ act

    cr dup .action cr

    \ Add 4->4
    s" s0100->s0100" sample-from-string-a   \ act smpl1
    over action-add-sample drop             \ act

    \ Add 1->3
    s" s0001->s0011" sample-from-string-a   \ act smpl1
    over action-add-sample drop             \ act

    cr dup .action cr

    \ Add 3->1
    s" s0011->s0001" sample-from-string-a   \ act smpl1
    over action-add-sample drop             \ act

    \ Add 6->6
    s" s0110->s0110" sample-from-string-a   \ act smpl1
    over action-add-sample drop             \ act

    cr dup .action cr

    \ Add 9->9
    s" s1001->s1001" sample-from-string-a   \ act smpl1
    over action-add-sample drop             \ act

    \ Add F->7
    s" s1111->s0111" sample-from-string-a   \ act smpl1
    over action-add-sample drop             \ act

    cr dup .action cr

    \ Update square 9, to make it MSN with square F.
    s" s1001->s0001" sample-from-string-a   \ act smpl1
    over action-add-sample                  \ act bool
    invert abort" sample did not change sqr9?"

    cr dup .action cr

    \ Update square F, to make it Compatible with square 9.
    s" s1111->s1111" sample-from-string-a   \ act smpl1
    over action-add-sample                  \ act bool
    invert abort" sample did not change sqrF?"

    cr dup .action cr

    action-deallocate

    \ Check for memory leaks.
    check-project-deallocated

    cr ." action-test-check-incompatible-pairs-for-changed-square - Ok"
;

: action-test-corner-clusters
    \ Init action.
    [ ' noop ] literal
    s" rXXXX 0" string-to-stack-a
    action-new                              \ act

    cr dup .action cr

    \ Add 5->5
    s" s0101->s0101" sample-from-string-a   \ act smpl1
    over action-add-sample drop             \ act

    \ Add 7->F
    s" s0111->s1111" sample-from-string-a   \ act smpl1
    over action-add-sample drop             \ act

    cr dup .action cr

    \ Add D->F
    s" s1101->s1111" sample-from-string-a   \ act smpl1
    over action-add-sample drop             \ act

    cr dup .action cr

    \ Test
    dup action-get-corner-clusters          \ act clstr-lst
    dup list-get-length                     \ act clstr-lst len
    1 <> abort" corner cluster list length ne 1?"

    dup list-get-first-item                 \ act clstr-lst clstr
    list-get-length                         \ act clstr-lst len
    #3 <> abort" corner cluster length ne 3?"
    drop                                    \ act

    \ Deallocate
    action-deallocate

    \ Check for memory leaks.
    check-project-deallocated

    cr ." action-test-corners2 - Ok"
;

: action-test-calc-resolve-uncertainty-needs
    \ Init action.
    [ ' noop ] literal
    s" rXXXX 0" string-to-stack-a
    action-new                              \ act

    \ Add 1->1
    s" s0001->s0001" sample-from-string-a   \ act smpl
    over action-add-sample drop             \ act

    \ Add 7->7
    s" s0111->s0111" sample-from-string-a   \ act smpl
    over action-add-sample drop             \ act

    \ Add 3->A
    s" s0011->s1010" sample-from-string-a   \ act smpl
    over action-add-sample drop             \ act

    \ Add 6->F
    s" s0110->s1111" sample-from-string-a   \ act smpl
    over action-add-sample drop             \ act

    \ Add 9->0
    s" s1001->s0000" sample-from-string-a   \ act smpl
    over action-add-sample drop             \ act

    cr dup .action cr

    \ Create fake domain current state.
    s" s1100" state-from-string-a swap          \ sta act
    2dup action-calc-resolve-uncertainty-needs  \ sta act, ned-lst' t | f
    if
        cr s" needs: " #2 pick .struct-list-prefix cr

        \ Test needs.
        dup list-get-length #2 < abort" needs len lt 2?"

        s" s1101" state-from-string-a dup   \ act sta' ned-lst' stax' stax'
        actneed-type-resunc                 \ act sta' ned-lst' stax' stax' typ
        #3 pick                             \ act sta' ned-lst' stax' stax' typ ned-lst'
        actneed-list-contains               \ act sta' ned-lst' stax' bool
        invert abort" actneed list does not contain need for s1101?"
        state-deallocate                    \ act sta' ned-lst'

        s" s0100" state-from-string-a dup   \ act sta' ned-lst' stax' stax'
        actneed-type-resunc                 \ act sta' ned-lst' stax' stax' typ
        #3 pick                             \ act sta' ned-lst' stax' stax' typ ned-lst'
        actneed-list-contains               \ act sta' ned-lst' stax' bool
        invert abort" actneed list does not contain need for s0100?"
        state-deallocate                    \ act sta' ned-lst'

        actneed-list-deallocate
    else
        cr ." no needs found" cr abort
    then

    \ Deallocate.
    action-deallocate
    dup is-state?
    if
        state-deallocate
    else
        drop
    then

    \ Check for memory leaks.
    check-project-deallocated

    cr ." action-test-calc-resolve-uncertainty-needs - Ok"
;

\ Take an actionstep that produces an unexpected result,
\ update an existing square.
: action-test-take-step-1
    \ Init action.
    [ ' noop ] literal
    s" rXXXX 0" string-to-stack-a
    action-new                              \ act

    \ Add 5->4
    s" s0101->s0100" sample-from-string-a   \ act smpl
    over action-add-sample drop             \ act

    \ Add 6->7
    s" s0110->s0111" sample-from-string-a   \ act smpl
    over action-add-sample drop             \ act

    cr dup .action cr

    0 s" s0100" state-from-string-a s" s0101" state-from-string-a 0 0 actionstep-new
                                            \ act actstp
    swap                                    \ actstp act
    cr ." actionstep: " over .actionstep cr

    2dup action-take-step                   \ actstp act smpl'

    cr over .action cr

    \ Test result.
    over action-get-squares list-get-length #2 <> abort" s/b two squares"
    s" s0101" state-from-string-a dup       \ actstp act smpl' sta5 sta5
    #3 pick action-get-squares              \ actstp act smpl' sta5 sta5 sqr-lst
    square-list-find                        \ actstp act smpl' sta5, sqr5 t | f
    invert abort" square not found?"

    square-get-pn #2 <> abort" sqr 5 pn not 2?"

    \ Deallocate.
    state-deallocate
    sample-deallocate
    action-deallocate
    actionstep-deallocate

    \ Check for memory leaks.
    check-project-deallocated

    cr ." action-test-take-step-1 - Ok"
;

\ Take an actionstep that produces an unexpected result,
\ Create a new square.
: action-test-take-step-2
    \ Init action.
    [ ' noop ] literal
    s" rXXXX 0" string-to-stack-a
    action-new                              \ act

    \ Add 5->4
    s" s0101->s0100" sample-from-string-a   \ act smpl
    over action-add-sample drop             \ act

    \ Add 6->7
    s" s0110->s0111" sample-from-string-a   \ act smpl
    over action-add-sample drop             \ act

    cr dup .action cr

    0 s" s0110" state-from-string-a s" s0111" state-from-string-a 0 0 actionstep-new
                                            \ act actstp
    swap                                    \ actstp act
    cr ." actionstep: " over .actionstep cr

    2dup action-take-step                   \ actstp act smpl'

    cr over .action cr

    \ Test result.
    over action-get-squares list-get-length #3 <> abort" s/b three squares"

    \ Deallocate.
    sample-deallocate
    action-deallocate
    actionstep-deallocate

    \ Check for memory leaks.
    check-project-deallocated

    cr ." action-test-take-step-2 - Ok"
;

\ Take an actionstep that produces an unexpected result,
\ don't create a new square, due to the alternate possible result being matched.
: action-test-take-step-3
    \ Init action.
    [ ' noop ] literal
    s" rXXXX 0" string-to-stack-a
    action-new                              \ act

    \ Add 5->4
    s" s0101->s0100" sample-from-string-a   \ act smpl
    over action-add-sample drop             \ act

    \ Add 5->5
    s" s0101->s0101" sample-from-string-a   \ act smpl
    over action-add-sample drop             \ act

    \ Add 6->7
    s" s0110->s0111" sample-from-string-a   \ act smpl
    over action-add-sample drop             \ act

    \ Add 6->6
    s" s0110->s0110" sample-from-string-a   \ act smpl
    over action-add-sample drop             \ act

    cr dup .action cr

    s" s0111" state-from-string-a s" s0110" state-from-string-a s" s0111" state-from-string-a 0 0 actionstep-new
                                            \ act actstp
    swap                                    \ actstp act
    cr ." actionstep: " over .actionstep cr

    2dup action-take-step                   \ actstp act smpl'

    cr over .action cr

    \ Test result.
    over action-get-squares list-get-length #2 <> abort" s/b two squares"

    \ Deallocate.
    sample-deallocate
    action-deallocate
    actionstep-deallocate

    \ Check for memory leaks.
    check-project-deallocated

    cr ." action-test-take-step-3 - Ok"
;

\ From defining regions:
\
\   Calc defining parts of defining regions.
\
\   Calc congruent intersections of adjacent defining parts of adjacent defining regions, areas
\        where adjacent pairs of dissimilar anchors might exist.
\        Where more than one pair may exist, the congruent region has more than one X-bit, that
\        pair has yet to be chosen.
\
\ Using a state from an existing incompatible pair, in only one region, choose the following states
\ from the congruent intersections, to form corners that describe the defining regions.
\
\ In cases where the defining regions were calculated by chance, non-optimal samples, the
\ corners will suggest a more optimal set of samples, some of which may need to be sampled.
\
: action-test-calc-minimum-corner-clusters
    \ Init action.
    [ ' noop ] literal
    s" rXXXX 0" string-to-stack-a
    action-new                                                      \ act

    \ Form XX00.

    \ Add 0->0
    s" s0000->s0000" sample-from-string-a   \ act smpl
    over action-add-sample drop             \ act

    \ Add 1->E
    s" s0001->s1110" sample-from-string-a   \ act smpl
    over action-add-sample drop             \ act

    \ Add 2->D
    s" s0010->s1101" sample-from-string-a   \ act smpl
    over action-add-sample drop             \ act

    \ Form XX01.

    \ Add 5->A
    s" s0101->s1010" sample-from-string-a   \ act smpl
    over action-add-sample drop             \ act

    \ Add 4->4
    s" s0100->s0100" sample-from-string-a   \ act smpl
    over action-add-sample drop             \ act

    \ Add 7->7
    s" s0111->s0111" sample-from-string-a   \ act smpl
    over action-add-sample drop             \ act

    \ Form XX11.

    \ Add F->F
    s" s1111->s1111" sample-from-string-a   \ act smpl
    over action-add-sample drop             \ act

    \ Add D->2
    s" s1101->s0010" sample-from-string-a   \ act smpl
    over action-add-sample drop             \ act

    \ Add E->1
    s" s1110->s0001" sample-from-string-a   \ act smpl
    over action-add-sample drop             \ act

    \ Add E again, to give tho 11XX row more samples than the other rows.
    \ The chosen corner cluster s/b C-D-F-E, with C not yet sampled.
    s" s1110->s0001" sample-from-string-a   \ act smpl
    over action-add-sample drop             \ act

    \ Form XX10.

    \ Add A->5
    s" s1010->s0101" sample-from-string-a   \ act smpl
    over action-add-sample drop             \ act

    \ Add B->B
    s" s1011->s1011" sample-from-string-a   \ act smpl
    over action-add-sample drop             \ act

    \ Add 8->8
    s" s1000->s1000" sample-from-string-a   \ act smpl
    over action-add-sample drop             \ act

    dup .action

    \ Run function.
    dup action-calc-minimum-corner-clusters \ act, crn-clstrs' t | f
    if
        cr ." result: " dup .struct-list cr

        \ Check there are four corners.
        dup list-get-length #1 <> abort" not one corner cluster?"
        dup list-get-first-item list-get-length #4 <> abort" not 4 corners?"

        \ Init expected corners.
        s" (((crn s1100 rXX00 (s1101 s1110)) (crn s1110 rXX10 (s1111 s1100)) (crn s1101 rXX01 (s1100 s1111)) (crn s1111 rXX11 (s1110 s1101))))" list-from-string-a    \ crn-clstrs' crn-clstrs-tst'
        cr ." test:   " dup .struct-list cr

        \ 2dup struct-lists-eq-in-order?
        2dup struct-lists-eq-any-order?
        invert abort" unexpected results?"

        \ Check corner clusters needs.
        #2 pick action-get-corner-clusters-needs    \ act crn-clstrs crn-clstrs, needs t | f
        if
            cr s" needs: " #2 pick .struct-list-prefix cr
            dup list-get-length #4 <> abort" s/b 4 needs"

            struct-list-deallocate
        else
            cr ." no needs? "
        then

        struct-list-deallocate
        struct-list-deallocate
    else
        cr ." no clusters?" cr abort
    then

    \ Add C->C, to confrm corner cluster, and update first square in group XX00.
    s" s1100->s1100" sample-from-string-a   \ act smpl
    over action-add-sample drop             \ act

    dup .action

    \ Test group XX00 first square state.
    s" rXX00" region-from-string-a          \ act regx
    dup                                     \ act regx regx
    #2 pick action-get-groups               \ act regx regx grp-lst
    group-list-find                         \ act regx, grp t | f
    invert abort" group find failed?"

    group-get-squares                       \ act regx sqr-lst
    list-get-first-item                     \ act regx sqr-f
    square-get-state                        \ act regx sqr-sta
    s" s1100" state-from-string-a           \ act regx sqr-sta sta-tst
    tuck                                    \ act regx sta-tst sqr-sta sta-tst
    states-eq?                              \ act regx sta-tst bool
    invert abort" C is not the first square state in group XX00?"

    \ Deallocate.
    state-deallocate
    region-deallocate
    action-deallocate

    \ Check for memory leaks.
    check-project-deallocated

    cr ." action-test-calc-minimum-corner-clusters - Ok"
;

: action-test-discover-corner-needs
    \ Init action.
    [ ' noop ] literal
    s" rXXXX 0" string-to-stack-a
    action-new                              \ act

    \ Add 1->1
    s" s0001->s0001" sample-from-string-a   \ act smpl
    over                                    \ act smpl act
    2dup action-add-sample drop             \ act smpl act
    2dup action-add-sample drop             \ act smpl act
    2dup action-add-sample drop             \ act smpl act
    action-add-sample drop                  \ act

    \ Add 4->4
    s" s0100->s0100" sample-from-string-a   \ act smpl
    over                                    \ act smpl act
    2dup action-add-sample drop             \ act smpl act
    2dup action-add-sample drop             \ act smpl act
    2dup action-add-sample drop             \ act smpl act
    action-add-sample drop                  \ act

    \ Add 3->C
    s" s0011->s1100" sample-from-string-a   \ act smpl
    over                                    \ act smpl act
    2dup action-add-sample drop             \ act smpl act
    2dup action-add-sample drop             \ act smpl act
    2dup action-add-sample drop             \ act smpl act
    action-add-sample drop                  \ act

    \ Add C->3
    s" s1100->s0011" sample-from-string-a   \ act smpl
    over                                    \ act smpl act
    2dup action-add-sample drop             \ act smpl act
    2dup action-add-sample drop             \ act smpl act
    2dup action-add-sample drop             \ act smpl act
    action-add-sample drop                  \ act

    \ Add E->1
    s" s1110->s0001" sample-from-string-a   \ act smpl
    over                                    \ act smpl act
    2dup action-add-sample drop             \ act smpl act
    2dup action-add-sample drop             \ act smpl act
    2dup action-add-sample drop             \ act smpl act
    action-add-sample drop                  \ act

    \ Add B->4
    s" s1011->s0100" sample-from-string-a   \ act smpl
    over                                    \ act smpl act
    2dup action-add-sample drop             \ act smpl act
    2dup action-add-sample drop             \ act smpl act
    2dup action-add-sample drop             \ act smpl act
    action-add-sample drop                  \ act

    cr dup .action cr

    dup action-discover-corner-needs        \ act, ned-lst' t | f
    if
        cr s" needs: " #2 pick .struct-list-prefix cr
        dup list-get-length 1 <> abort" not one need?"

        s" s1001" state-from-string-a       \ act ned-lst' sta-9'
        2dup swap                           \ act ned-lst' sta-9' sta-9' ned-lst'
        actneed-type-dc swap                \ act ned-lst' sta-9' sta-9' typ ned-lst'
        actneed-list-contains               \ act ned-lst' sta-9' bool
        ifnot cr ." expected need not found?" cr abort then

        state-deallocate
        actneed-list-deallocate
    else
        cr ." No needs?" cr abort
    then

    \ Add 9->6
    s" s1001->s0110" sample-from-string-a   \ act smpl
    over                                    \ act smpl act
    2dup action-add-sample drop             \ act smpl act
    2dup action-add-sample drop             \ act smpl act
    2dup action-add-sample drop             \ act smpl act
    action-add-sample drop                  \ act

    cr dup .action cr

    \ Test.
    dup action-get-corner-clusters          \ act crn-clstrs
    dup list-get-length 1 <> abort" not one corner cluster?"

    list-get-first-item                     \ act crn-clstr
    list-get-length #3 <> abort" not three corners?"

    \ Deallocate.
    action-deallocate

    \ Check for memory leaks.
    check-project-deallocated

    cr ." action-test-discover-corner-needs - Ok"
;

: action-test-anchor-checks
    \ Init action.
    [ ' noop ] literal
    s" rXXXX 0" string-to-stack-a
    action-new                              \ act

    \ Add 0->0
    s" s0000->s0000" sample-from-string-a   \ act smpl
    over                                    \ act smpl act
    2dup action-add-sample drop             \ act smpl act
    2dup action-add-sample drop             \ act smpl act
    2dup action-add-sample drop             \ act smpl act
    action-add-sample drop                  \ act

    \ Add 5->5
    s" s0101->s0101" sample-from-string-a   \ act smpl
    over                                    \ act smpl act
    2dup action-add-sample drop             \ act smpl act
    2dup action-add-sample drop             \ act smpl act
    2dup action-add-sample drop             \ act smpl act
    action-add-sample drop                  \ act

    \ Add 7->8
    s" s0111->s1000" sample-from-string-a   \ act smpl
    over                                    \ act smpl act
    2dup action-add-sample drop             \ act smpl act
    2dup action-add-sample drop             \ act smpl act
    2dup action-add-sample drop             \ act smpl act
    action-add-sample drop                  \ act

    \ Add 8->7
    s" s1000->s0111" sample-from-string-a   \ act smpl
    over                                    \ act smpl act
    2dup action-add-sample drop             \ act smpl act
    2dup action-add-sample drop             \ act smpl act
    2dup action-add-sample drop             \ act smpl act
    action-add-sample drop                  \ act

    \ Add A->5
    s" s1010->s0101" sample-from-string-a   \ act smpl
    over                                    \ act smpl act
    2dup action-add-sample drop             \ act smpl act
    2dup action-add-sample drop             \ act smpl act
    2dup action-add-sample drop             \ act smpl act
    action-add-sample drop                  \ act

    cr dup .action cr

    \ Test square A, which has an adjacent compatible square, 8, outside of rxx1x.
    \ So it cannot be an anchor.
    s" rxx1x s1010" string-to-stack-a       \ act reg-xx1x' sta-a'
    dup #3 pick action-find-square          \ act reg-xx1x' sta-a', sqr-a t | f
    invert abort" square A not found?"
    swap state-deallocate                   \ act reg-xx1x' sqr-a
    over swap                               \ act reg-xx1x' reg-xx1x' sqr-a
    #3 pick                                 \ act reg-xx1x' reg-xx1x' sqr-a act
    action-square-is-anchor-for-region?     \ act reg-xx1x' char
    swap region-deallocate                  \ act char
    [char] F <> abort" A may be an anchor for xx1x?"

    \ Test square 7, which has an adjacent incompatible square, 5, outside of rxx1x.
    \ It only needs one such square, so it is an anchor.
    s" rxx1x s0111" string-to-stack-a       \ act reg-xx1x' sta-7'
    dup #3 pick action-find-square          \ act reg-xx1x' sta-7', sqr-7 t | f
    invert abort" square A not found?"
    swap state-deallocate                   \ act reg-xx1x' sqr-7
    over swap                               \ act reg-xx1x' reg-xx1x' sqr-7
    #3 pick                                 \ act reg-xx1x' reg-xx1x' sqr-7 act
    action-square-is-anchor-for-region?     \ act reg-xx1x' char
    swap region-deallocate                  \ act bool
    [char] T <> abort" 7 is not an anchor for xx1x?"

    \ Test square 5, which has an adjacent incompatible square, 7, outside of r0x0x.
    \ It also needs square D, so it may be an anchor.
    s" r0x0x s0101" string-to-stack-a       \ act reg-0x0x' sta-5'
    dup #3 pick action-find-square          \ act reg-0x0x' sta-5', sqr-5 t | f
    invert abort" square A not found?"
    swap state-deallocate                   \ act reg-0x0x' sqr-5
    over swap                               \ act reg-0x0x' reg-0x0x' sqr-5
    #3 pick                                 \ act reg-0x0x' reg-0x0x' sqr-5 act
    action-square-is-anchor-for-region?     \ act reg-0x0x' char
    swap region-deallocate                  \ act char
    [char] M <> abort" 5 not a potential anchor for 0x0x?"

    \ Deallocate.
    action-deallocate

    \ Check for memory leaks.
    check-project-deallocated

    cr ." action-test-anchor-checks - Ok"
;

: action-test-atsetr-functions
    \ Init action.
    [ ' noop ] literal
    s" rXXXX 0" string-to-stack-a
    action-new                              \ act

    \ Add 5->5/4
    s" s0101->s0101" sample-from-string-a   \ act smpl
    over                                    \ act smpl act
    action-add-sample drop                  \ act
    s" s0101->s0100" sample-from-string-a   \ act smpl
    over                                    \ act smpl act
    action-add-sample drop                  \ act

    \ Add 1->3, incompatible to 5->5/4
    s" s0001->s0011" sample-from-string-a   \ act smpl
    over                                    \ act smpl act
    action-add-sample drop                  \ act

    \ Add 4->4, more samples needed to determint relationship with 5->5/4
    s" s0100->s0100" sample-from-string-a   \ act smpl
    over                                    \ act smpl act
    action-add-sample drop                  \ act

    \ Add 7->6/7, compatible with 5->5/4.
    s" s0111->s0110" sample-from-string-a   \ act smpl
    over                                    \ act smpl act
    action-add-sample drop                  \ act
    s" s0111->s0111" sample-from-string-a   \ act smpl
    over                                    \ act smpl act
    action-add-sample drop                  \ act

    \ cr dup .action cr

    s" r0101 s0101" string-to-stack-a       \ act reg sta
    dup #3 pick action-find-square          \ act reg sta, sqr5 t | f
    invert abort" square 5 not found?"
    swap state-deallocate                   \ act reg sqr5

    \ Test action-atsetr-incompatible-states
    2dup #4 pick                            \ act reg sqr5 reg sqr5 act
    action-atsetr-incompatible-states       \ act reg sqr5, sta-lst t | f
    invert abort" No atsetr incompat states?"
    cr ." asetr incompatible square states: " dup .state-list cr
    dup list-get-length 1 <> abort" atsetr incompat state list length ne 1?"
    s" s0001" state-from-string-a           \ act reg sqr5 sta-lst sta1
    [ ' states-eq? ] literal                \ act reg sqr5 sta-lst sta1 xt
    over #3 pick                            \ act reg sqr5 sta-lst sta1 xt sta1 sta-lst
    list-member?                            \ act reg sqr5 sta-lst sta1 bool
    invert abort" astetr incompat state ne s0001?"
    state-deallocate                        \ act reg sqr5 sta-lst
    state-list-deallocate                   \ act reg sqr5

    \ Test action-atsetr-msn-states.
    2dup #4 pick                            \ act reg sqr5 reg sqr5 act
    action-atsetr-msn-states                \ act reg sqr5, sta-lst t | f
    invert abort" No atsetr msn states?"
    cr ." asetr msn square states: " dup .state-list cr
    dup list-get-length 1 <> abort" atsetr incompat state list length ne 1?"
    s" s0100" state-from-string-a           \ act reg sqr5 sta-lst sta4
    [ ' states-eq? ] literal                \ act reg sqr5 sta-lst sta4 xt
    over #3 pick                            \ act reg sqr5 sta-lst sta4 xt sta4 sta-lst
    list-member?                            \ act reg sqr5 sta-lst sta4 bool
    invert abort" astetr msn state ne s0100?"
    state-deallocate                        \ act reg sqr5 sta-lst
    state-list-deallocate                   \ act reg sqr5

    \ Test action-atsetr-unsampled-states.
    2dup #4 pick                            \ act reg sqr5 reg sqr5 act
    action-atsetr-unsampled-states          \ act reg sqr5, sta-lst t | f
    invert abort" No atsetr unsampled states?"
    cr ." asetr unsampled states: " dup .state-list cr
    dup list-get-length 1 <> abort" atsetr incompat state list length ne 1?"
    s" s1101" state-from-string-a           \ act reg sqr5 sta-lst staD
    [ ' states-eq? ] literal                \ act reg sqr5 sta-lst staD xt
    over #3 pick                            \ act reg sqr5 sta-lst staD xt staD sta-lst
    list-member?                            \ act reg sqr5 sta-lst staD bool
    invert abort" astetr unsampled state ne s1101?"
    state-deallocate                        \ act reg sqr5 sta-lst
    state-list-deallocate                   \ act reg sqr5

    \ Deallocate.
    drop                                    \ act reg
    region-deallocate
    action-deallocate

    \ Check for memory leaks.
    check-project-deallocated

    cr ." action-test-atsetr-functions - Ok"
;

: action-test-discover-anchor-needs
    \ Init action.
    [ ' noop ] literal
    s" rXXXX 0" string-to-stack-a
    action-new                              \ act

    \ Add 1->1
    s" s0001->s0001" sample-from-string-a   \ act smpl
    over                                    \ act smpl act
    2dup action-add-sample drop             \ act smpl act
    2dup action-add-sample drop             \ act smpl act
    2dup action-add-sample drop             \ act smpl act
    action-add-sample drop                  \ act

    \ Add 4->4
    s" s0100->s0100" sample-from-string-a   \ act smpl
    over                                    \ act smpl act
    2dup action-add-sample drop             \ act smpl act
    2dup action-add-sample drop             \ act smpl act
    2dup action-add-sample drop             \ act smpl act
    action-add-sample drop                  \ act

    \ Add 3->C
    s" s0011->s1100" sample-from-string-a   \ act smpl
    over                                    \ act smpl act
    2dup action-add-sample drop             \ act smpl act
    2dup action-add-sample drop             \ act smpl act
    2dup action-add-sample drop             \ act smpl act
    action-add-sample drop                  \ act

    \ Add C->3
    s" s1100->s0011" sample-from-string-a   \ act smpl
    over                                    \ act smpl act
    2dup action-add-sample drop             \ act smpl act
    2dup action-add-sample drop             \ act smpl act
    2dup action-add-sample drop             \ act smpl act
    action-add-sample drop                  \ act

    \ Add 5->5
    s" s0101->s0101" sample-from-string-a   \ act smpl
    over                                    \ act smpl act
    2dup action-add-sample drop             \ act smpl act
    2dup action-add-sample drop             \ act smpl act
    2dup action-add-sample drop             \ act smpl act
    action-add-sample drop                  \ act

    cr dup .action cr

    dup action-discover-anchor-needs        \ act, ned-lst t | f
    if
        cr s" Needs: " #2 pick .struct-list-prefix cr
        actneed-list-deallocate
    else
        cr ." No needs?" cr
    then

    \ Deallocate.
    action-deallocate

    \ Check for memory leaks.
    check-project-deallocated

    cr ." action-test-discover-anchor-needs - Ok"
;

: action-tests
    action-test-new
    action-test-add-sample
    action-test-check-incompatible-pairs-for-changed-square
    action-test-corner-clusters
    action-test-calc-resolve-uncertainty-needs
    action-test-take-step-1
    action-test-take-step-2
    action-test-take-step-3
    action-test-calc-minimum-corner-clusters
    action-test-discover-corner-needs
    cr
;
