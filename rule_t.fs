
: rule-test-union

    \ Test all possible valid unions, and the reverse order.
    s" 00/XX/X0/01/X1/Xx/11/XX/X1/10/X0/Xx_00/XX/X0/01/X1/Xx/11/XX/X1/10/X0/Xx/" rule-from-string-a \ rul1
    s" 00/00/00/01/01/01/11/11/11/10/10/10_00/11/10/01/11/10/11/00/01/10/00/01/" rule-from-string-a \ rul1 rul2
    s" 00/11/10/01/11/10/11/00/01/10/00/01_00/00/00/01/01/01/11/11/11/10/10/10/" rule-from-string-a \ rul1 rul2 rul3
    2dup rule-union                     \ rul1 rul2 rul3, rul-u t | f
    if
        swap rule-deallocate            \ rul1 rul-u
        swap rule-deallocate            \ rul1 rul-u
        cr ." rule-union: " dup .rule
        2dup rules-eq?                  \ rul1 rul-u bool
        ifnot
            ." rules ne?"
            abort
        then
        rule-deallocate
        rule-deallocate
    else
        true abort" Rule union 1 failed?"
    then

    \ Test non-unions, and the reverse order.
    s" 00/" rule-from-string-a  \ rul1
    s" 01/" rule-from-string-a  \ rul1 rul2
    2dup rule-union             \ rul1 rul2, rul-u t | f
    abort" rule-union 2 succeded?"

    2dup swap rule-union        \ rul1 rul2, rul-u t | f
    abort" rule-union 3 succeded?"
    rule-deallocate            \ rul1 rul-u
    rule-deallocate            \ rul-u

    s" 11/" rule-from-string-a  \ rul1
    s" 10/" rule-from-string-a  \ rul1 rul2
    2dup rule-union             \ rul1 rul2, rul-u t | f
    abort" rule-union 4 succeded?"

    2dup swap rule-union        \ rul1 rul2, rul-u t | f
    abort" rule-union 5 succeded?"

    rule-deallocate            \ rul1 rul-u
    rule-deallocate            \ rul-u

    \ Check for memory leaks.
    check-project-deallocated

    cr ." rule-test-union - Ok"
;

: rule-test-intersection
    \ Test all possible valid intersections, and the reverse order.
    s" 10/01/00/11_10/01/00/11/" rule-from-string-a \ rul1
    s" Xx/Xx/XX/XX_X0/X1/X0/X1/" rule-from-string-a \ rul1 rul2
    s" X0/X1/X0/X1_Xx/Xx/XX/XX/" rule-from-string-a \ rul1 rul2 rul3
    2dup rule-intersection                          \ rul1 rul2 rul3, rul-i t | f
    if
        swap rule-deallocate            \ rul1 rul2 rul-i
        swap rule-deallocate            \ rul1 rul-i
        cr ." rule-intersection: " dup .rule
        2dup rules-eq?                  \ rul1 rul-i bool
        ifnot
            ." rules ne?"
            abort
        then
        rule-deallocate                 \ rul1
        rule-deallocate                 \
    else
        true abort" rule-intersection 1 failed?"
    then

    \ Test non-intersections, and the reverse order.
    s" Xx/" rule-from-string-a  \ rul1
    s" XX/" rule-from-string-a  \ rul1 rul2
    2dup rule-intersection      \ rul1 rul2, rul-u t | f
    abort" rule-intersection 2 succeded?"

    2dup swap rule-intersection \ rul1 rul2, rul-u t | f
    abort" rule-intersection 3 succeded?"
    rule-deallocate             \ rul2
    rule-deallocate             \

    s" X0/" rule-from-string-a  \ rul1
    s" X1/" rule-from-string-a  \ rul1 rul2
    2dup rule-intersection      \ rul1 rul2, rul-u t | f
    abort" rule-intersection 4 succeded?"

    2dup swap rule-intersection \ rul1 rul2, rul-u t | f
    abort" rule-intersection 5 succeded?"

    rule-deallocate             \ rul1
    rule-deallocate

    \ Check for memory leaks.
    check-project-deallocated

    cr ." rule-test-intersection - Ok"
;

: rule-test-calc-regions
    s" 00/01/11/10/XX/Xx/X1/X0/" rule-from-string-a     \ rul1
    dup rule-calc-initial-region            \ rul1 i-reg
    cr ." Initial region: " dup .region cr

    over rule-calc-result-region            \ rul1 i-reg ri-reg
    cr ." Result region:  " dup .region cr

    \ Deallocate.
    region-deallocate
    region-deallocate
    rule-deallocate

        \ Check for memory leaks.
    check-project-deallocated

    cr ." rule-test-calc-regions - Ok"
;

: rule-test-subtract-regions
    \ Test 1.
    s" rx0x1 01/xx/10/Xx/" string-to-stack-a    \ reg rul
    2dup rule-subtract-from-initial-region      \ reg rul, rul-lst t | f
    invert abort" subtract failed?"

    cr ." results: " dup .rule-list cr

    \ Check results.
    s" (01/XX/10/01/ 01/11/10/Xx/)" list-from-string-a   \ reg rul rul-lst tst-lst
    2dup struct-lists-eq-any-order?                     \ reg rul rul-lst tst-lst bool
    invert abort" unexpected result?"

    \ Deallocate.
    rule-list-deallocate
    rule-list-deallocate
    rule-deallocate
    region-deallocate

    \ Test 2.
    s" rx0x1 01/xx/10/Xx/" string-to-stack-a    \ reg rul
    2dup rule-subtract-from-result-region       \ reg rul, rul-lst t | f
    invert abort" subtract failed?"

    cr ." results: " dup .rule-list cr

    \ Check results.
    s" (01/XX/10/10/ 01/11/10/Xx/)" list-from-string-a  \ reg rul rul-lst tst-lst
    2dup struct-lists-eq-any-order?                     \ reg rul rul-lst tst-lst bool
    invert abort" unexpected result?"

    \ Deallocate.
    rule-list-deallocate
    rule-list-deallocate
    rule-deallocate
    region-deallocate

    \ Test 3.
    s" rx0x1 01/xx/10/Xx/" string-to-stack-a    \ reg rul
    2dup rule-avoid-region                      \ reg rul, rul-lst t | f
    invert abort" subtract failed?"

    cr ." results: " dup .rule-list cr

    \ Check results.
    s" (01/11/10/Xx/)" list-from-string-a               \ reg rul rul-lst tst-lst
    2dup struct-lists-eq-in-order?                      \ reg rul rul-lst tst-lst bool
    invert abort" unexpected result?"

    \ Deallocate.
    rule-list-deallocate
    rule-list-deallocate
    rule-deallocate
    region-deallocate

    \ Check for memory leaks.
    check-project-deallocated

    cr ." rule-test-subtract-regions - Ok"
;

: rule-test-within-region
    s" rxxx1 01/xx/10/XX/" string-to-stack-a    \ reg rul
    2dup rule-within-region                     \ reg rul, rul2 t | f
    invert abort" within failed?"

    cr ." results: " dup .rule cr

    \ Check results.
    s" 01/XX/10/11/" rule-from-string-a         \ reg rul rul2 tst-rul
    2dup rules-eq?                              \ reg rul rul2 tst-rul bool
    invert abort" rules ne?"

    \ Deallocate.
    rule-deallocate
    rule-deallocate
    rule-deallocate
    region-deallocate

    \ Check for memory leaks.
    check-project-deallocated

    cr ." rule-test-within-region - Ok"
;

: rule-test-apply-from-state
    s" 01-XX-10-XX- s1100 X1/X1/X0/X0/" string-to-stack-a   \ cngs sta rul
    cr ." Changes wanted: " #2 pick .changes
    cr ." Rule:           " dup .rule
    cr ." Result state:   " over .state

    #2 pick #2 pick #2 pick
    rule-apply-from-state           \ cngs sta rul, i-sta t | f
    invert abort" apply failed"

    cr ." Initial state:  " dup .state cr
    s" s0110" state-from-string-a   \ cngs sta rul i-sta t-sta
    2dup states-eq?                 \ cngs sta rul i-sta t-sta bool
    invert abort" states ne?"

    \ Deallocate.
    state-deallocate                \ cngs sta rul i-sta
    state-deallocate                \ cngs sta rul
    rule-deallocate
    state-deallocate
    changes-deallocate

    \ Check for memory leaks.
    check-project-deallocated

    cr ." rule-test-apply-from-state - Ok"
;

: rule-tests
    rule-test-union
    rule-test-intersection
    rule-test-calc-regions
    rule-test-within-region
;
