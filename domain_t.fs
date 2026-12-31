\ Test domain functions.

: domain-test-new

    \ Run function.
    #4 domain-new               \ dom

    \ Display results.
    cr dup .domain cr

    \ Test results.
    dup domain-get-actions
    list-get-length 1 <> abort" num actions s/b one?"

    dup domain-get-num-bits #4 <> abort" num bits s\b 4?"

    dup domain-get-inst-id 0<> abort" id s/b 0?"

    \ Clean up.
    domain-deallocate

    \ Check for memory leaks.
    check-project-deallocated

    cr ." domain-test-new - Ok"
;

: domain-test-add-action
    \ Run function.
    #4 domain-new                       \ dom

    [ ' dom-0-act2-get-result ] literal \ dom xt
    over                                \ dom xt dom
    domain-add-action                   \ dom

    \ Diplay results.
    cr dup .domain cr

    \ Test results.
    dup domain-get-actions
    list-get-length #2 <> abort" s/b two actions?"

    \ Clean up.
    domain-deallocate

    \ Check for memory leaks.
    check-project-deallocated

    cr ." domain-test-add-action - Ok"
;

: domain-test-find-plan-forward
    \ Run function.
    #4 domain-new                           \ dom

    [ ' nip ] literal                       \ dom xt
    over                                    \ dom xt dom
    domain-add-action                       \ dom

    [ ' nip ] literal                       \ dom xt
    over                                    \ dom xt dom
    domain-add-action                       \ dom

    1 over domain-find-action               \ dom, act t | f
    invert abort" act not found?"

    \ Add action 1 groups.

    \ Add 4->5
    s" s0100->s0101" sample-from-string-a   \ dom act smpl
    over action-add-sample drop             \ dom act

    \ Add 8->9
    s" s1000->s1001" sample-from-string-a   \ dom act smpl
    over action-add-sample drop             \ dom act

    \ Add 5->7
    s" s0101->s0111" sample-from-string-a   \ dom act smpl
    over action-add-sample drop             \ dom act

    \ Add 9->B
    s" s1001->s1011" sample-from-string-a   \ dom act smpl
    over action-add-sample drop             \ dom act

    \ Add 7->6
    s" s0111->s0110" sample-from-string-a   \ dom act smpl
    over action-add-sample drop             \ dom act

    \ Add B->A
    s" s1011->s1010" sample-from-string-a   \ dom act smpl
    over action-add-sample drop             \ dom act

    \ Add 6->4
    s" s0110->s0100" sample-from-string-a   \ dom act smpl
    over action-add-sample drop             \ dom act

    \ Add A->8
    s" s1010->s1000" sample-from-string-a   \ dom act smpl
    over action-add-sample drop             \ dom act

    drop                                    \ dom

    \ Add action 2 groups.

    #2 over domain-find-action              \ dom, act t | f
    invert abort" act not found?"

    \ Add 1->5
    s" s0001->s0101" sample-from-string-a   \ dom act smpl
    over action-add-sample drop             \ dom act

    \ Add 2->6
    s" s0010->s0110" sample-from-string-a   \ dom act smpl
    over action-add-sample drop             \ dom act

    \ Add 5->D
    s" s0101->s1101" sample-from-string-a   \ dom act smpl
    over action-add-sample drop             \ dom act

    \ Add 6->E
    s" s0110->s1110" sample-from-string-a   \ dom act smpl
    over action-add-sample drop             \ dom act

    \ Add D->9
    s" s1101->s1001" sample-from-string-a   \ dom act smpl
    over action-add-sample drop             \ dom act

    \ Add E->A
    s" s1110->s1010" sample-from-string-a   \ dom act smpl
    over action-add-sample drop             \ dom act

    \ Add 9->1
    s" s1001->s0001" sample-from-string-a   \ dom act smpl
    over action-add-sample drop             \ dom act

    \ Add A->2
    s" s1010->s0010" sample-from-string-a   \ dom act smpl
    over action-add-sample drop             \ dom act

    drop                                    \ dom

    \ Display domain.
    cr dup .domain cr

    \ Run test.
    s" r0111 s1000" string-to-stack-a       \ dom r7 s8
    2dup #6                                 \ dom r7 s8 r7 s8 6
    #5 pick                                 \ dom r7 s8 r7 s8 dom
    domain-find-plan-forward                \ dom r7 s8, actstp-lst t | f
    if
        cr s" path: " #2 pick .struct-list-prefix cr
        actstep-list-deallocate
    else
        cr ." no path" cr abort
    then

    \ Clean up.
    state-deallocate
    region-deallocate
    domain-deallocate

    \ Check for memory leaks.
    check-project-deallocated

    cr ." domain-test-find-plan-forward - Ok"
;

: domain-test-find-plan-backward
    \ Run function.
    #4 domain-new                           \ dom

    [ ' nip ] literal                       \ dom xt
    over                                    \ dom xt dom
    domain-add-action                       \ dom

    [ ' nip ] literal                       \ dom xt
    over                                    \ dom xt dom
    domain-add-action                       \ dom

    1 over domain-find-action               \ dom, act t | f
    invert abort" act not found?"

    \ Add action 1 groups.

    \ Add 4->5
    s" s0100->s0101" sample-from-string-a   \ dom act smpl
    over action-add-sample drop             \ dom act

    \ Add 8->9
    s" s1000->s1001" sample-from-string-a   \ dom act smpl
    over action-add-sample drop             \ dom act

    \ Add 5->7
    s" s0101->s0111" sample-from-string-a   \ dom act smpl
    over action-add-sample drop             \ dom act

    \ Add 9->B
    s" s1001->s1011" sample-from-string-a   \ dom act smpl
    over action-add-sample drop             \ dom act

    \ Add 7->6
    s" s0111->s0110" sample-from-string-a   \ dom act smpl
    over action-add-sample drop             \ dom act

    \ Add B->A
    s" s1011->s1010" sample-from-string-a   \ dom act smpl
    over action-add-sample drop             \ dom act

    \ Add 6->4
    s" s0110->s0100" sample-from-string-a   \ dom act smpl
    over action-add-sample drop             \ dom act

    \ Add A->8
    s" s1010->s1000" sample-from-string-a   \ dom act smpl
    over action-add-sample drop             \ dom act

    drop                                    \ dom

    \ Add action 2 groups.

    #2 over domain-find-action              \ dom, act t | f
    invert abort" act not found?"

    \ Add 1->5
    s" s0001->s0101" sample-from-string-a   \ dom act smpl
    over action-add-sample drop             \ dom act

    \ Add 2->6
    s" s0010->s0110" sample-from-string-a   \ dom act smpl
    over action-add-sample drop             \ dom act

    \ Add 5->D
    s" s0101->s1101" sample-from-string-a   \ dom act smpl
    over action-add-sample drop             \ dom act

    \ Add 6->E
    s" s0110->s1110" sample-from-string-a   \ dom act smpl
    over action-add-sample drop             \ dom act

    \ Add D->9
    s" s1101->s1001" sample-from-string-a   \ dom act smpl
    over action-add-sample drop             \ dom act

    \ Add E->A
    s" s1110->s1010" sample-from-string-a   \ dom act smpl
    over action-add-sample drop             \ dom act

    \ Add 9->1
    s" s1001->s0001" sample-from-string-a   \ dom act smpl
    over action-add-sample drop             \ dom act

    \ Add A->2
    s" s1010->s0010" sample-from-string-a   \ dom act smpl
    over action-add-sample drop             \ dom act

    drop                                    \ dom

    \ Display domain.
    cr dup .domain cr

    \ Run test.
\    s" s1000 r0111" string-to-stack-a       \ dom s7 r8
    s" s1000 r0100" string-to-stack-a       \ dom sC r8
    2dup #6                                 \ dom s7 r8 s7 r8 6
    #5 pick                                 \ dom s7 r8 s7 r8 dom
    domain-find-plan-backward               \ dom s7 r8, actstp-lst t | f
    if
        cr s" path: " #2 pick .struct-list-prefix cr
        actstep-list-deallocate
    else
        cr ." no path" cr
    then

    \ Clean up.
    region-deallocate
    state-deallocate
    domain-deallocate

    \ Check for memory leaks.
    check-project-deallocated

    cr ." domain-test-find-plan-backward - Ok"
;

: domain-tests
    domain-test-new
    domain-test-add-action
    domain-test-find-plan-forward
    cr
;
