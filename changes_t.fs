
: changes-test-new
    s" m0110 m1010" string-to-stack \ m10 m01
    invert abort" string-to-stack failed?"

    changes-new                     \ cngs
    cr ." changes: " dup .changes cr

    changes-deallocate

    \ Check for memory leaks.
    check-project-deallocated

    cr ." changes-test-new - Ok"
;

: changes-test-new-state-to-state
    s" s1010 s0101" string-to-stack-a       \ sta-a sta-5

    2dup changes-new-state-to-state         \ sta-a sta-5 cngs

    \ cr ." csgs: " dup .changes cr

    s" 01-10-01-10-" changes-from-string-a  \ sta-a sta-5 cngs cngs-tst
    \ cr ." tst: " dup .changes cr

    2dup changes-eq?                        \ sta-a sta-5 cngs cngs-tst bool
    invert abort" changes ne?"

    \ Deallocate.
    changes-deallocate
    changes-deallocate
    state-deallocate
    state-deallocate

    \ Check for memory leaks.
    check-project-deallocated

    cr ." changes-test-new-state-to-state - Ok"
;

: changes-tests
    changes-test-new
    changes-test-new-state-to-state
    cr
;
