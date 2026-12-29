\ Functions for rule lists.

\ Check TOS for rule-list.
: is-rule-list? ( tos -- bool )
    tos is-list?        \ tos bool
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
    is-rule?            \ bool
;

\ Deallocate a rule list.
: rule-list-deallocate ( lst0 -- )
    \ Check arg.
    assert( tos is-rule-list? )

    \ Check if the list will be deallocated for the last time.
    dup struct-get-use-count                        \ lst0 uc
    #2 < if
        \ Deallocate square instances in the list.
        [ ' rule-deallocate ] literal over         \ lst0 xt lst0
        list-apply                                  \ lst0

        \ Deallocate the list.
        list-deallocate                             \
    else
        struct-dec-use-count
    then
;

' rule-list-deallocate to rule-list-deallocate-xt

\ Print a rule-list
: .rule-list ( list0 -- )
    \ Check arg.
    assert( tos is-rule-list? )

    [ ' .rule ] literal swap .list
;

\ Return a rule-list from a string.
: rule-list-from-string ( c-addr u -- reg-lst t | f )
    list-from-string-xt execute \ lst t | f
    if
        \ Check items.
        [ ' is-rule? ] literal over             \ lst xt lst
        list-apply-all-true?                    \ lst bool
        if
            true
        else
            struct-list-deallocate
            false
        then
    else
        false
    then
;

\ Return a rule-list from a string.
: rule-list-from-string-a ( c-addr u -- reg-lst )
    rule-list-from-string  \ lst t | f
    invert abort" Invalid rule-list?"
;

\ Return true if two rule lists are equal.
: rule-lists-eq? ( reg-lst1 reg-lst0 -- bool )
    \ Check args.
    assert( tos is-rule-list? )
    assert( nos is-rule-list? )

    [ ' rules-eq? ] literal -rot    \ xt reg-lst1 reg-lst0
    struct-lists-eq?                \ bool
;

\ Return true if a region can form a union with at
\ least one region in a region list pair.
: rule-list-union-superset? ( rul1 rul-lst0 -- bool )
    \ Check args.
    assert( tos is-rule-list? )
    assert( nos is-rule? )
    dup list-get-length #2 < abort" rule list too short?"

    \ Check union with first list rule.
    dup list-get-first-item     \ rul1 rul-lst0 rul0a
    #2 pick                     \ rul1 rul-lst0 rul0a rul1
    rule-union                  \ rul1 rul-lst0, rul t | f
    if
        rule-deallocate
        2drop
        true
        exit
    then

    \ Check union with second list rule.
    list-get-second-item        \ rul1 rul0b
    rule-union                  \ rul t | f
    if
        rule-deallocate
        true
    else
        false
    then
;

\ Return rule-list union.
\ For a pair try two different orders of union, return true if one order works, and the other does not.
: rule-list-union ( rul-lst1 rul-lst0 -- rul-lst t | f )
    \ Check args.
    assert( tos is-rule-list? )
    assert( nos is-rule-list? )
    assert( over list-get-length over list-get-length = )
    assert( dup list-get-length #3 < )
    assert( dup list-get-length 0> )
    \ cr ." rule-list-union: start: " .stack cr

    \ Check order one.
    list-new -rot                   \ ret-lst1 rul-lst1 rul-lst0
    over list-get-first-item        \ ret-lst1 rul-lst1 rul-lst0 rul1a
    over list-get-first-item        \ ret-lst1 rul-lst1 rul-lst0 rul1a rul0a

    rule-union                      \ ret-lst1 rul-lst1 rul-lst0, rul-u t | f

    if
        \ Check for two length 1 rule lists.
        over list-get-length        \ ret-lst1 rul-lst1 rul-lst0 rul-u len
        1 = if
            #3 pick                 \ ret-lst1 rul-lst1 rul-lst0 rul-u ret-lst
            list-push-struct        \ ret-lst1 rul-lst1 rul-lst0
            2drop                   \ ret-lst
            true
            \ cr ." rule-list-union: exit 0: " .stack cr
            exit
        then

        #3 pick                     \ ret-lst1 rul-lst1 rul-lst0 rul-u ret-lst1
        list-push-struct            \ ret-lst1 rul-lst1 rul-lst0
        \ Check rul0b union rul1b.
        over list-get-second-item   \ ret-lst1 rul-lst1 rul-lst0 rul1b
        over list-get-second-item   \ ret-lst1 rul-lst1 rul-lst0 rul1b rul0b
        rule-union                  \ ret-lst1 rul-lst1 rul-lst0, rul-u t | f
        if
            #3 pick                 \ ret-lst1 rul-lst1 rul-lst0 rul-u ret-lst1
            list-push-struct        \ ret-lst1 rul-lst1 rul-lst0
            2drop
            true
            \ cr ." rule-list-union: exit 2" cr
            exit
        else
            rot                     \ rul-lst1 rul-lst0 ret-lst1
            rule-list-deallocate    \ rul-lst1 rul-lst0
        then
    else
            rot list-deallocate     \ rul-lst1 rul-lst0
    then

    \ Check order two.
    list-new -rot                   \ ret-lst2 rul-lst1 rul-lst0
    over list-get-first-item        \ ret-lst2 rul-lst1 rul-lst0 rul1a
    over list-get-second-item       \ ret-lst2 rul-lst1 rul-lst0 rul1a rul0b
    rule-union                      \ ret-lst2 rul-lst1 rul-lst0, rul-u t | f
    if
        #3 pick                     \ ret-lst2 rul-lst1 rul-lst0 rul-u ret-lst2
        list-push-struct            \ ret-lst2 rul-lst1 rul-lst0
        \ Check rul0b union rul1b.
        over list-get-second-item   \ ret-lst2 rul-lst1 rul-lst0 rul1b
        over list-get-first-item    \ ret-lst2 rul-lst1 rul-lst0 rul1b rul0a
        rule-union                  \ ret-lst2 rul-lst1 rul-lst0, rul-u t | f
        if
            #3 pick                 \ ret-lst2 rul-lst1 rul-lst0 rul-u ret-lst2
            list-push-struct        \ ret-lst2 rul-lst1 rul-lst0
            2drop                   \ ret-lst2
            true
            \ cr ." rule-list-union: exit 3" cr
            exit
        else
            2drop                   \ ret-lst2
            rule-list-deallocate    \
            false
            \ cr ." rule-list-union: exit 4" cr
        then
    else
        2drop                       \ ret-lst2
        list-deallocate             \
        false
        \ cr ." rule-list-union: exit 5" cr
    then
;

\ Return a copy of a rule-list.
: rule-list-copy ( rul-lst0 -- rul-lst )
    \ Check arg.
    assert( tos is-rule-list? )

    list-new swap               \ ret-lst rul-lst0

    foreach                     \ ret-lst rul-lnk rule
        #2 pick                 \ ret-lst rul-lnk rule ret-lst
        list-push-end-struct    \ ret-lst rul-lnk
    next-item
                                \ ret-lst
;

\ Return true if the nos 2-rule-list is a subset of the tos 2-rule-list
\ using correspanding order 1-1 2-2.
: rule-list-superset-alternate? ( rul-lst1 rul-lst0 -- bool )
    \ Check args.
    assert( tos is-rule-list? )
    assert( nos is-rule-list? )
    assert( tos list-get-length #2 = )
    assert( nos list-get-length #2 = )

    \ Compare first pair.
    over list-get-first-item        \ rul-lst1 rul-lst0 rul1
    over list-get-first-item        \ rul-lst1 rul-lst0 rul1 rul0
    rule-superset?                  \ rul-lst1 rul-lst0 bool
    ifnot
        2drop
        false
        exit
    then

    \ Compare second pair.
    swap list-get-second-item       \ rul-lst0 rul1
    over list-get-second-item       \ rul1 rul0
    rule-superset?                  \ bool
;

\ Return true if the nos 2-rule-list is a subset of the tos 2-rule-list
\ using alternate order 1-2 2-1.
: rule-list-superset-corresponding? ( rul-lst1 rul-lst0 -- bool )
    \ Check args.
    assert( tos is-rule-list? )
    assert( nos is-rule-list? )
    assert( tos list-get-length #2 = )
    assert( nos list-get-length #2 = )

    \ Compare first pair.
    over list-get-first-item        \ rul-lst1 rul-lst0 rul1
    over list-get-second-item       \ rul-lst1 rul-lst0 rul1 rul0
    rule-superset?                  \ rul-lst1 rul-lst0 bool
    ifnot
        2drop
        false
        exit
    then

    \ Compare second pair.
    swap list-get-second-item       \ rul-lst0 rul1
    over list-get-first-item        \ rul1 rul0
    rule-superset?                  \ bool
;

\ Return true if the tos rule list is a superset of the nos rule-list.
: rule-list-superset? ( rul-lst1 rul-lst0 -- bool )
    \ Check args.
    assert( tos is-rule-list? )
    assert( nos is-rule-list? )
    assert( tos list-get-length #3 < )
    assert( tos list-get-length 0<> )
    assert( nos list-get-length #3 < )
    assert( nos list-get-length 0<> )

    \ Check for 2 1 lengths.
    over list-get-length    \ rul-lst1 rul-lst0 len1
    over list-get-length    \ rul-lst1 rul-lst0 len1 len0
    > if
        2drop
        false
        \ cr ." rule-list-superset?: exit 1" cr
        exit
    then

    \ Calc the sum of the list lengths.
    over list-get-length    \ rul-lst1 rul-lst0 len1
    over list-get-length    \ rul-lst1 rul-lst0 len1 len0
    +                       \ rul-lst1 rul-lst0 num

    \ Process the lists.
    case
        #2 of               \ len 1 1
            list-get-first-item swap    \ rul0 rul-lst1
            list-get-first-item swap    \ rul0 rul1
            rule-superset?              \ bool
            \ cr ." rule-list-superset?: exit 2" cr
        endof
        #3 of               \ len 1 2
            \ Check first rule of possible supereset.
            over list-get-first-item    \ rul-lst1 rul-lst0 rul1
            over list-get-first-item    \ rul-lst1 rul-lst0 rul1 rul0
            rule-superset?              \ rul-lst1 rul-lst0 bool
            if
                2drop
                true
                \ cr ." rule-list-superset?: exit 3" cr
            else
                swap list-get-first-item    \ rul-lst0 rul1
                swap list-get-second-item   \ rul-lst1 rul-lst0 rul1 rul0
                rule-superset?              \ rul-lst1 rul-lst0 bool
                if
                    true
                    \ cr ." rule-list-superset?: exit 4" cr
                else
                    false
                    \ cr ." rule-list-superset?: exit 5" cr
                then
            then
        endof
        #4 of               \ len 2 2
            2dup rule-list-superset-corresponding?  \ rul-lst1 rul-lst0 bool
            if
                2drop
                true
                \ cr ." rule-list-superset?: exit 6" cr
            else
                rule-list-superset-alternate?       \ bool
            then
        endof
        true abort" unexpected sum"
    endcase
;

\ Remove the first subset rule from a rule-list, and deallocate.
\ xt signature is ( item list-data -- flag )
\ Return true if a rule was removed.
: rule-list-remove-subset ( rul1 rul-lst0 -- bool )
    \ Check args.
    assert( tos is-rule-list? )
    assert( nos is-rule? )

    [ ' rule-subset? ] literal          \ rul1 rul-lst0  xt
    -rot                                \ xt rul1 rul-lst0

    list-remove                         \ rul2 t | f
    if
        rule-deallocate
        true
    else
        false
    then
;

\ Push a rule onto a list, if there are no supersets in the list.
\ If there are no supersets in the list, delete any subsets and push the rule.
\ Return true if the rule is added to the list.
: rule-list-push-nosubs ( rul1 rul-lst0 -- flag )
    \ Check args.
    assert( tos is-rule-list? )
    assert( nos is-rule? )

    \ Return if any rule in the list is a superset of rul1.
    2dup                                    \ rul1 rul-lst0 rul1 rul-lst0
    [ ' rule-superset? ] literal            \ rul1 rul-lst0 rul1 rul-lst0 xt
    -rot                                    \ rul1 rul-lst0 xt rul1 rul-lst0
    list-member?                            \ rul1 rul-lst0 flag
    if
        2drop
        false
        exit
    then
                                            \ rul1 rul-lst0

    \ Remove all subsets.
    begin
        2dup                                \ rul1 rul-lst0 rul1 rul-lst0
        rule-list-remove-subset             \ rul1 rul-lst0 | flag
    while
    repeat

    \ Add rule to list.                     \ rul1 rul-lst0
    list-push-struct
    true
;

\ Append nos rules to tos list, no subsets.
: rule-list-append-nosubs ( rul-lst1 rul-lst0 -- )
    \ Check args.
    assert( tos is-rule-list? )
    assert( nos is-rule-list? )

    swap                        \  rul-lst0 rul-lst1

    foreach                     \  rul-lst0 rul-lnk1 rulx
        #2 pick                 \  rul-lst0 rul-lnk1 rulx  rul-lst0
        rule-list-push-nosubs   \  rul-lst0 rul-lnk1 bool
        drop
    next-item
                                \  rul-lst0
    drop
;

' rule-list-append-nosubs to rule-list-append-nosubs-xt

