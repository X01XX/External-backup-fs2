\ Functions for region lists.

\ Check TOS for region-list.
: is-region-list? ( tos -- bool )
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
    is-region?              \ bool
;

' is-region-list? to is-region-list?-xt

\ Deallocate a region list.
: region-list-deallocate ( reg-lst0 -- )
    \ Check arg.
    assert( tos is-region-list? )

    \ Check if the list will be deallocated for the last time.
    dup struct-get-use-count                        \ reg-lst0 uc
    #2 < if
        \ Deallocate region instances in the list.
        [ ' region-deallocate ] literal over        \ reg-lst0 xt reg-lst0
        list-apply                                  \ reg-lst0

        \ Deallocate the list.
        list-deallocate                             \
    else
        struct-dec-use-count
    then
;

\ Print a region-list
: .region-list ( reg-lst0 -- )
    \ Check arg.
    assert( tos is-region-list? )

    [ ' .region ] literal swap .list
;

\ Push a region to a region-list.
: region-list-push ( reg1 reg-lst0 -- )
    \ Check args.
    assert( tos is-region-list? )
    assert( nos sb-region? )

    list-push-struct
;

\ Push a region to the end of a region-list.
: region-list-push-end ( reg1 reg-lst0 -- )
    \ Check args.
    assert( tos is-region-list? )
    assert( nos sb-region? )

    list-push-end-struct
;

\ Return a region-list from a string.
: region-list-from-string ( c-addr u -- reg-lst t | f )
    list-from-string-xt execute                 \ lst t | f
    if
        \ Check items.
        [ ' is-region? ] literal over           \ lst xt lst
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

\ Return a region-list from a string, or abort.
: region-list-from-string-a ( c-addr u -- reg-lst )
    region-list-from-string \ reg-list t | f
    invert abort" region-list-from-string failed."
;

\ Return true if two region-lists are equal.
: region-lists-eq? ( reg-lst1 reg-lst0 -- bool )
    \ Check args.
    assert( tos is-region-list? )
    assert( nos is-region-list? )

    \ Check list lengths.
    over list-get-length
    over list-get-length                \ reg-lst1 reg-lst0 len1 len0
    <>
    if
        2drop
        false
        exit
    then

    \  Check list contents.
    foreach                             \ reg-lst1 lnk0 regx
        \ Check if its in the other list.
        [ ' regions-eq? ] literal swap  \ reg-lst1 lnk0 xt regx
        #3 pick                         \ reg-lst1 lnk0 xt regx lst1
        list-member?                    \ reg-lst1 lnk0 flag

        ifnot
            2drop
            false
            exit
        then
    next-item
                                        \ reg-lst1
    drop
    true
;

\ Remove the first subset region from a region-list, and deallocate.
\ xt signature is ( item list-data -- flag )
\ Return true if a region was removed.
: region-list-remove-subset ( reg1 reg-lst0 -- bool )
    \ Check args.
    assert( tos is-region-list? )
    assert( nos sb-region? )

    [ ' region-subset? ] literal        \ reg1 reg-lst0  xt
    -rot                                \ xt reg1 reg-lst0

    list-remove                         \ reg2 t | f
    if
        region-deallocate
        true
    else
        false
    then
;

\ Push a region onto a list, if there are no supersets in the list.
\ If there are no supersets in the list, delete any subsets and push the region.
\ Return true if the region is added to the list.
: region-list-push-nosubs ( reg1 reg-lst0 -- flag )
    \ Check args.
    assert( tos is-region-list? )
    assert( nos sb-region? )

    \ Return if any region in the list is a superset of reg1.
    2dup                                    \ reg1 reg-lst0 reg1 reg-lst0
    [ ' region-superset? ] literal          \ reg1 reg-lst0 reg1 reg-lst0 xt
    -rot                                    \ reg1 reg-lst0 xt reg1 reg-lst0
    list-member?                            \ reg1 reg-lst0 flag
    if
        2drop
        false
        exit
    then
                                            \ reg1 reg-lst0

    \ Remove all subsets.
    begin
        2dup                                \ reg1 reg-lst0 reg1 reg-lst0
        region-list-remove-subset           \ reg1 reg-lst0 | flag
    while
    repeat

    \ Add region to list.                   \ reg1 reg-lst0
    region-list-push
    true
;

\ Push a region onto a list, if there are no duplicates in the list.
\ Return true if the region is added to the list.
: region-list-push-nodups ( reg1 reg-lst0 -- flag )
    \ Check args.
    assert( tos is-region-list? )
    assert( nos sb-region? )

    \ Return if any region in the list is a superset of reg1.
    2dup                                    \ reg1 reg-lst0 reg1 reg-lst0
    [ ' regions-eq? ] literal               \ reg1 reg-lst0 reg1 reg-lst0 xt
    -rot                                    \ reg1 reg-lst0 xt reg1 reg-lst0
    list-member?                            \ reg1 reg-lst0 flag
    if
        2drop
        false
        exit
    then
                                            \ reg1 reg-lst0

    \ Add region to list.                   \ reg1 reg-lst0
    region-list-push
    true
;

\ Return a list of region intersections with a region-list, no subsets.
: region-list-intersections-nosubs ( reg-lst1 reg-lst0 -- reg-lst )
    \ Check args.
    assert( tos is-region-list? )
    assert( nos is-region-list? )

    \ reg-lst1 reg-lst0
    list-new -rot                       \ ret-lst reg-lst1 reg-lst0
    foreach                             \ ret-lst reg-lst1 reg-lnk0 reg0
        #2 pick                         \ ret-lst reg-lst1 reg-lnk0 reg0 reg-lst1

        foreach                         \ ret-lst reg-lst1 reg-lnk0 reg0 reg-lnk1 reg1
            #2 pick                     \ ret-lst reg-lst1 reg-lnk0 reg0 reg-lnk1 reg1 reg0
            region-intersection         \ ret-lst reg-lst1 reg-lnk0 reg0 reg-lnk1, reg-int t | f
            if
                                        \ ret-lst reg-lst1 reg-lnk0 reg0 reg-lnk1 reg-int
                dup                     \ ret-lst reg-lst1 reg-lnk0 reg0 reg-lnk1 reg-int reg-int
                #6 pick                 \ ret-lst reg-lst1 reg-lnk0 reg0 reg-lnk1 reg-int reg-int ret-list
                region-list-push-nosubs \ ret-lst reg-lst1 reg-lnk0 reg0 reg-lnk1 reg-int flag
                if
                    drop
                else
                    region-deallocate
                then
            then
        next-item                       \ ret-lst reg-lst1 link0 reg0 reg-lnk1
                                        \ ret-lst reg-lst1 link0 reg0
        drop                            \ ret-lst reg-lst1 link0
    next-item
                                        \ ret-lst reg-lst1
    drop                                \ ret-lst
;

\ Combine two reigion-lists, deleting subsets.
: region-list-union-nosubs ( reg-lst1 reg-lst0 -- reg-lst )
    \ Check args.
    assert( tos is-region-list? )
    assert( nos is-region-list? )

    \ Init return list.
    list-new swap               \ reg-lst1 ret-lst reg-lst0

    foreach                     \ reg-lst1 ret-lst reg-lnk0 reg0
        #2 pick                 \ reg-lst1 ret-lst reg-lnk0 reg0 ret-lst
        region-list-push-nosubs \ reg-lst1 ret-lst reg-lnk0 bool
        drop
    next-item
                                \ reg-lst1 ret-lst
    \ Prep for loop 2.
    swap                        \ ret-lst reg-lst1

    foreach                     \ ret-lst reg-lnk1 reg1
        #2 pick                 \ ret-lst reg-lnk1 reg1 ret-lst
        region-list-push-nosubs \ ret-lst reg-lnk1 bool
        drop
    next-item
                                \ ret-lst
;

\ Return a copy of a list, except for any regions equal to a given region.
: region-list-copy-except ( reg1 reg-lst0 -- lst )
    \ Check args.
    assert( tos is-region-list? )
    assert( nos sb-region? )

    \ Init return list.
    list-new                        \ reg1 reg-lst0 ret-lst

    \ For each region in reg-lst0.
    over                            \ reg1 reg-lst0 ret-lst reg-lst0

    foreach                         \ reg1 reg-lst0 ret-lst reg-lnk0 regx
        #4 pick                     \ reg1 reg-lst0 ret-lst reg-lnk0 regx reg1
        regions-eq?                 \ reg1 reg-lst0 ret-lst reg-lnk0 bool
        if
        else
            dup link-get-data       \ reg1 reg-lst0 ret-lst reg-lnk0 regx
            #2 pick                 \ reg1 reg-lst0 ret-lst reg-lnk0 regx ret-lst
            region-list-push-end    \ reg1 reg-lst0 ret-lst reg-lnk0
        then
    next-item
                                    \ reg1 reg-lst0 ret-lst
    over list-get-length            \ reg1 reg-lst0 ret-lst len1
    over list-get-length            \ reg1 reg-lst0 ret-lst len1 len2
    = abort" region not found in list?"

    nip nip                         \ ret-lst
;

\ Return a TOS region-list minus the NOS region.
: region-list-subtract-region ( reg1 reg-lst0 -- lst )
    \ Check args.
    assert( tos is-region-list? )
    assert( nos sb-region? )
    \ cr ." region-list-subtract-region: start: " over .region space dup .region-list cr

    \ Init return list.
    list-new -rot                           \ ret-lst reg1 reg-lst0

    \ Scan through the given list.
    foreach                                 \ ret-lst reg1 reg-lnk0 reg0
        #2 pick swap                        \ ret-lst reg1 reg-lnk0 reg1 reg0

        \ Test if equal
        2dup region-subset?                 \ ret-lst reg1 reg-lnk0 reg1 reg0 flag
        if
            \ Skip, region does not appear in the result.
            2drop
        else
            \ Check if they intersect
            2dup regions-intersect?         \ ret-lst reg1 reg-lnk0 reg1 reg0 flag
            if
                \ They intersect, there will be some remainder.
                region-subtract-xt execute  \ ret-lst reg1 reg-lnk0 remainder-lst

                \ Add remainders to the return list
                dup                         \ ret-lst reg1 reg-lnk0 rem-lst rem-lst

                foreach                     \ ret-lst reg1 reg-lnk0 rem-lst rem-lnk rem-reg
                    #5 pick                 \ ret-lst reg1 reg-lnk0 rem-lst rem-lnk rem-reg ret-lst
                    region-list-push-nosubs \ ret-lst reg1 reg-lnk0 rem-lst rem-lnk flag
                    drop                    \ ret-lst reg1 reg-lnk0 rem-lst rem-lnk
                next-item
                                            \ ret-lst reg1 reg-lnk0 rem-lst
                region-list-deallocate      \ ret-lst reg1 reg-lnk0
            else
                \ Add whole region to the result.
                nip                         \ ret-lst reg1 reg-lnk0 reg0
                #3 pick                     \ ret-lst reg1 reg-lnk0 reg0 ret-lst
                region-list-push-nosubs     \ ret-lst reg1 reg-lnk0 flag
                drop                        \ ret-lst reg1 reg-lnk0
            then
        then
    next-item
                                            \ ret-lst reg1
    drop                                    \ ret-lst
;

\ Return a copy of a region-list.
: region-list-copy ( reg-lst0 -- reg-lst )
    \ Check arg.
    assert( tos is-region-list? )

    \ Init return list.
    list-new swap               \ ret-lst reg-lst0

    foreach                     \ ret-lst reg-lnk0 regx
        #2 pick                 \ ret-lst reg-lnk0 regx lst-n
        region-list-push-end    \ ret-lst reg-lnk0
    next-item
                                \ ret-lst
;

\ From the TOS region-list, subtract the NOS region-list.
: region-list-subtract ( reg-lst1 reg-lst0 -- ret-lst )
    \ Check args.
    assert( tos is-region-list? )
    assert( nos is-region-list? )

    \ Make a list that way be returned empty, or deallocated.
    region-list-copy                \ reg-lst1 ret-lst

    swap                            \ ret-lst reg-lst1

    \ Process each region in reg-lst1.
    foreach                         \ ret-lst reg-lnk1 regx
        rot                         \ reg-lnk1 reg0 ret-lst
        swap                        \ reg-lnk1 ret-lst regx
        over                        \ reg-lnk1 ret-lst regx ret-lst
        region-list-subtract-region \ reg-lnk1 ret-lst ret-lst-new
        -rot                        \ ret-lst-new reg-lnk1 ret-lst
        region-list-deallocate      \ ret-lst-new reg-lnk1
    next-item
                                    \ ret-lst
;

\ Return an intersection of all regions in a list.
: region-list-common-intersection ( reg-lst0 -- reg t | f )
    \ Check arg.
    assert( tos is-region-list? )
    assert( tos list-is-not-empty? )

    \ Init region-intersection.
    dup list-get-first-item
    region-get-num-bits
    region-max-x swap               \ reg-int' reg-lst0

    foreach                         \ reg-int' reg-lnk regx
        #2 pick                     \ reg-int' reg-lnk regx reg-int'
        region-intersection         \ reg-int' reg-lnk, reg-int'' t | f
        if
            rot region-deallocate   \ reg-lnk reg-int''
            swap                    \ reg-int'' reg-lnk
        else
            drop
            region-deallocate
            false
            exit
        then
    next-item
                                    \ reg-int'
    true
;

\ Return defining region info from a given region list.
\ Returns a list of (defining-region (defining-parts))
: region-list-defining-regions-parts ( reg-lst0 -- defining-parts )
    \ Check arg.
    assert( tos is-region-list? )

    \ Init return list.
    list-new swap                   \ ret-lst reg-lst0

    dup                             \ ret-lst reg-lst0 reg-lst0

    \ For each region.
    foreach                         \ ret-lst reg-lst0 reg-lnk0 reg0
        \ Get region list, except regx.
        dup                         \ ret-lst reg-lst0 reg-lnk0 reg0 reg0
        #3 pick                     \ ret-lst reg-lst0 reg-lnk0 reg0 reg0 reg-lst0
        region-list-copy-except     \ ret-lst reg-lst0 reg-lnk0 reg0 reg-lst-tmp'

        \ Get reg0 minus region list.
        swap                        \ ret-lst reg-lst0 reg-lnk0 reg-lst-tmp' reg0
        list-new                    \ ret-lst reg-lst0 reg-lnk0 reg-lst-tmp' reg0 regx-lst'
        tuck region-list-push       \ ret-lst reg-lst0 reg-lnk0 reg-lst-tmp' regx-lst'
        2dup                        \ ret-lst reg-lst0 reg-lnk0 reg-lst-tmp' regx-lst' reg-lst-tmp' regx-lst'
        region-list-subtract        \ ret-lst reg-lst0 reg-lnk0 reg-lst-tmp' regx-lst' regx-parts'
        swap region-list-deallocate \ ret-lst reg-lst0 reg-lnk0 reg-lst-tmp' regx-parts'
        swap region-list-deallocate \ ret-lst reg-lst0 reg-lnk0 regx-parts'

        \ Check subtraction results.
        dup list-get-length         \ ret-lst reg-lst0 reg-lnk0 regx-parts' len
        0=
        if
            list-deallocate         \ ret-lst reg-lst0 reg-lnk0
        else
            \ Build ( reg reg-parts ) list.
            list-new                \ ret-lst reg-lst0 reg-lnk0 regx-parts' lstx'
            tuck list-push-struct   \ ret-lst reg-lst0 reg-lnk0 lstx'
            over link-get-data      \ ret-lst reg-lst0 reg-lnk0 lstx' regx
            over list-push-struct   \ ret-lst reg-lst0 reg-lnk0 lstx'

            \ Add list to return list.
            #3 pick                 \ ret-lst reg-lst0 reg-lnk0 lstx' ret-lst
            list-push-struct        \ ret-lst reg-lst0 reg-lnk0
        then
    next-item
                                    \ ret-lst reg-lst0
    drop                            \ ret-lst
;

\ Return defining region info from a given region list.
\ Returns a list of defining-regions.
: region-list-defining-regions ( reg-lst0 -- dreg-lst )
    \ Check arg.
    assert( tos is-region-list? )

    \ Init return list.
    list-new swap                   \ ret-lst reg-lst0

    dup                             \ ret-lst reg-lst0 reg-lst0

    \ For each region.
    foreach                         \ ret-lst reg-lst0 reg-lnk0 regx
        \ Get region list, except regx.
        dup                         \ ret-lst reg-lst0 reg-lnk0 regx regx
        #3 pick                     \ ret-lst reg-lst0 reg-lnk0 regx regx reg-lst0
        region-list-copy-except     \ ret-lst reg-lst0 reg-lnk0 regx reg-lst-tmp'

        \ Get regx minus region list.
        swap                        \ ret-lst reg-lst0 reg-lnk0 reg-lst-tmp' regx
        list-new                    \ ret-lst reg-lst0 reg-lnk0 reg-lst-tmp' regx regx-lst'
        tuck region-list-push       \ ret-lst reg-lst0 reg-lnk0 reg-lst-tmp' regx-lst'
        2dup                        \ ret-lst reg-lst0 reg-lnk0 reg-lst-tmp' regx-lst' reg-lst-tmp' regx-lst'
        region-list-subtract        \ ret-lst reg-lst0 reg-lnk0 reg-lst-tmp' regx-lst' regx-parts'
        swap region-list-deallocate \ ret-lst reg-lst0 reg-lnk0 reg-lst-tmp' regx-parts'
        swap region-list-deallocate \ ret-lst reg-lst0 reg-lnk0 regx-parts'

        \ Check subtraction results.
        dup list-is-empty?          \ ret-lst reg-lst0 reg-lnk0 regx-parts' bool

        if
            list-deallocate         \ ret-lst reg-lst0 reg-lnk0 bool
        else
            region-list-deallocate  \ ret-lst reg-lst0 reg-lnk0

            \ Store region in return list.
            dup link-get-data       \ ret-lst reg-lst0 reg-lnk0 regx
            #3 pick                 \ ret-lst reg-lst0 reg-lnk0 regx ret-lst
            list-push-struct        \ ret-lst reg-lst0 reg-lnk0
        then
    next-item
                                    \ ret-lst reg-lst0
    drop                            \ ret-lst
;

\ Return a list of regions, in a given list, that a given state is in.
: region-list-regions-state-in ( sta1 reg-lst0 -- reg-lst t | f )
    \ Check args.
    assert( tos is-region-list? )
    assert( nos is-state? )

    \ Init return list.
    list-new -rot                   \ ret-lst sta1 reg-lst0

    foreach                         \ ret-lst sta1 reg-lnk regx
        #2 pick swap                \ ret-lst sta1 reg-lnk sta1 regx
        region-superset-of-state?   \ ret-lst sta1 reg-lnk bool
        if
            dup link-get-data       \ ret-lst sta1 reg-lnk reg-x
            #3 pick                 \ ret-lst sta1 reg-lnk reg-x ret-lst
            list-push-struct        \ ret-lst sta1 reg-lnk
        then
    next-item
                                    \ ret-lst sta1
    drop
    check-list-return
;

' region-list-regions-state-in to region-list-regions-state-in-xt

\ Function to help sort a list of ( state region-list ),
\ by ascending number of regions.
: state-regs-sort-xt ( sta-regs1 sta-regs0 -- bool )
    \ Check args.
    assert( tos is-state-list? )
    assert( nos is-state-list? )

    list-get-second-item list-get-length        \ sta-num1 len0
    swap list-get-second-item list-get-length   \ len0 len1
    <
;

\ Return the number of regions a state is in.
: region-list-num-state-in ( sta1 reg-lst0 -- u )
    \ Check args.
    assert( tos is-region-list? )
    assert( nos is-state? )

    \ Init count.
    0 swap                          \ sta1 cnt reg-lst0

    foreach                         \ sta1 cnt reg-lnk0 regx
        #3 pick swap                \ sta1 cnt reg-lnk0 sta1 regx

        region-superset-of-state?   \ sta1 cnt reg-lnk0 bool
        if
            \ Inc count.
            swap 1+ swap
        then
    next-item
                                    \ sta1 cnt
    nip
;

\ Return a list of states that are in only one region.
: region-list-states-in-only-one ( sta-lst1 reg-lst0 -- sta-lst )
    \ Check args.
    assert( tos is-region-list? )
    assert( nos is-state-list? )

    \ Init return list.
    list-new -rot                       \ ret-lst sta-lst1 reg-lst0

    swap                                \ ret-lst reg-lst0 sta-lst1

    foreach                             \ ret-lst reg-lst0 sta-lnk1 stax
        #2 pick                         \ ret-lst reg-lst0 sta-lnk1 stax reg-lst0
        region-list-num-state-in        \ ret-lst reg-lst0 sta-lnk1 u
        1 =                             \ ret-lst reg-lst0 sta-lnk1 bool
        if
            \ Add state to list.
            dup link-get-data           \ ret-lst reg-lst0 sta-lnk1 stax
            #3 pick                     \ ret-lst reg-lst0 sta-lnk1 stax ret-lst
            list-push-struct            \ ret-lst reg-lst0 sta-lnk1
        then
    next-item
                                        \ ret-lst reg-lst0
    drop
;

\ Return a list of regions a list of states are in.
: region-list-states-in ( sta-lst1 reg-lst0 -- reg-lst t | f )
    \ Check args.
    assert( tos is-region-list? )
    assert( nos is-state-list? )
    \ cr ." region-list-states-in: start: " .stack cr

    \ Init return list.
    list-new -rot                       \ ret-lst sta-lst1 reg-lst0

    swap                                \ ret-lst reg-lst0 sta-lst1

    foreach                             \ ret-lst reg-lst0 sta-lnk1 sta1
        #2 pick                         \ ret-lst reg-lst0 sta-lnk1 sta1 reg-lst0
        region-list-regions-state-in    \ ret-lst reg-lst0 sta-lnk1, sta-reg-lst' t | f
        if
            dup                             \ ret-lst reg-lst0 sta-lnk1 sta-reg-lst' sta-reg-lst'

            foreach                     \ ret-lst reg-lst0 sta-lnk1 sta-reg-lst' sta-reg-lnk regx
                #5 pick                 \ ret-lst reg-lst0 sta-lnk1 sta-reg-lst' sta-reg-lnk regx ret-lst
                region-list-push-nosubs \ ret-lst reg-lst0 sta-lnk1 sta-reg-lst' sta-reg-lnk bool
                drop
            next-item
                                        \ ret-lst reg-lst0 sta-lnk1 sta-reg-lst'
            region-list-deallocate      \ ret-lst reg-lst0 sta-lnk1
        then
    next-item
                                        \ ret-lst reg-lst0
    drop
    check-list-return
    \ cr ." region-list-states-in: end: " .stack cr
;

: region-list-state-in ( sta1 reg-lst0 -- reg-lst )
    \ Check args.
    \ cr ." region-list-state-in: start: " .stack cr
    assert( tos is-region-list? )
    assert( nos is-state? )

    \ Init return list.
    list-new -rot                   \ ret-lst sta1 reg-lst0

    foreach                         \ ret-lst sta1 reg-lnk0 regx
        #2 pick swap                \ ret-lst sta1 reg-lnk0 sta1 regx
        region-superset-of-state?   \ ret-lst sta1 reg-lnk0 bool
        if
            dup link-get-data       \ ret-lst sta1 reg-lnk0 regx
            #3 pick                 \ ret-lst sta1 reg-lnk0 regx ret-lst
            region-list-push        \ ret-lst sta1 reg-lnk0
        then
    next-item
                                    \ ret-lst sta1
    drop
;

: region-list-states-not-in ( sta-lst1 reg-lst0 -- sta-lst )
    \ Check args.
    \ cr ." region-list-states-not-in: start: " .stack cr
    assert( tos is-region-list? )
    assert( nos is-state-list? )

    \ Init return list.
    list-new -rot                       \ ret-lst sta-lst1 reg-lst0

    swap                                \ ret-lst reg-lst0 sta-lst1

    foreach                             \ ret-lst reg-lst0 sta-lnk1 sta1
        #2 pick                         \ ret-lst reg-lst0 sta-lnk1 sta1 reg-lst0
        region-list-num-state-in        \ ret-lst reg-lst0 sta-lnk1 u
        0=                              \ ret-lst reg-lst0 sta-lnk1 bool
        if
            \ Add state to list.
            dup link-get-data           \ ret-lst reg-lst0 sta-lnk1 sta1
            #3 pick                     \ ret-lst reg-lst0 sta-lnk1 sta1 ret-lst
            list-push-struct            \ ret-lst reg-lst0 sta-lnk1
        then
    next-item
                                        \ ret-lst reg-lst0
    drop
;

\ Given a list of states and a list of possible regions, evaluate for corners and needs.
: region-list-evaluate-for-corners ( sta-lst1 reg-lst0 -- )
    \ Check args.
    assert( tos is-region-list? )
    assert( nos is-state-list? )

    cr ." region-list-evaluate-for-corners: " over .state-list space dup .region-list cr

    \ Get states in only one region.
    2dup region-list-states-in-only-one         \ sta-lst1 reg-lst0 stas-in-one
    cr ." States in only one region: " dup .state-list cr

    \ Get defining regions, based on states given.
    2dup swap region-list-states-in             \ sta-lst1 reg-lst0 stas-in-one, def-regs t | f
    invert abort" no regions found?"

    cr ." Defining regions: " dup .region-list cr

    \ Get states not in defining regions.
    #3 pick                                     \ sta-lst1 reg-lst0 stas-in-one def-regs sta-lst1
    over region-list-states-not-in              \ sta-lst1 reg-lst0 stas-in-one def-regs stas-not-in
    cr ." States not in defining regions: " dup .state-list cr

    \ Get list of (states-not-in (regions in)), sorted in ascending order by number regions in.
    #3 pick                                     \ sta-lst1 reg-lst0 stas-in-one def-regs stas-not-in pos-reg-lst0
    over state-list-regions-states-in           \ sta-lst1 reg-lst0 stas-in-one def-regs stas-not-in, stas-reg t | f
    invert abort" no regions?"

    cr ." State-regs list: " dup .struct-list cr
    [ ' state-regs-sort-xt ] literal over       \ sta-lst1 reg-lst0 stas-in-one def-regs stas-not-in stas-reg xt stas-reg
    list-sort                                   \ sta-lst1 reg-lst0 stas-in-one def-regs stas-not-in stas-reg
    cr ." State-regs list sorted: " dup .struct-list cr

    \ Check for corners.
    #2 pick                                     \ sta-lst1 reg-lst0 stas-in-one def-regs stas-not-in stas-reg def-regs
    foreach                                     \ sta-lst1 reg-lst0 stas-in-one def-regs stas-not-in stas-reg def-lnk def-regx
        cr ." def reg: " .region cr
    next-item

    \ Check for new anchors.
    dup                                         \ sta-lst1 reg-lst0 stas-in-one def-regs stas-not-in stas-reg stas-reg
    foreach                                     \ sta-lst1 reg-lst0 stas-in-one def-regs stas-not-in stas-reg stas-reg-lnk sta-regx
        cr ." sta-regs: " .struct-list cr
    next-item
                                                \ sta-lst1 reg-lst0 stas-in-one def-regs stas-not-in stas-reg
    struct-list-deallocate                      \ sta-lst1 reg-lst0 stas-in-one def-regs stas-not-in
    state-list-deallocate                       \ sta-lst1 reg-lst0 stas-in-one def-regs
    region-list-deallocate                      \ sta-lst1 reg-lst0 stas-in-one
    state-list-deallocate                       \ sta-lst1 reg-lst0
    2drop
;

\ Return a list containing a region with max X bit positions,
\ given a number of bits.
: region-list-max-x ( nb -- reg-lst )
    region-max-x        \ reg-max
    list-new tuck       \ ret-lst reg-max ret-lst
    list-push-struct    \ ret-lst
;

\ Remove the first subset region from a region-list, and deallocate.
\ xt signature is ( item list-data -- flag )
\ Return true if a region was removed.
: region-list-remove-superset ( reg1 reg-lst0 -- bool )
    \ Check args.
    assert( tos is-region-list? )
    assert( nos sb-region? )

    [ ' region-superset? ] literal      \ reg1 reg-lst0  xt
    -rot                                \ xt reg1 reg-lst0

    list-remove                         \ reg2 t | f
    if
        region-deallocate
        true
    else
        false
    then
;

\ Push a region onto a list.
\ If there are no subsets in the list, delete any supersets and push the region,
\ return true.
: region-list-push-nosups ( reg1 reg-lnk0 -- flag )
    \ Check args.
    assert( tos is-region-list? )
    assert( nos sb-region? )

    \ Return if any region in the list is a superset of reg1.
    2dup                                    \ reg1 reg-lnk0 reg1 reg-lnk0
    [ ' region-subset? ] literal            \ reg1 reg-lnk0 reg1 reg-lnk0 xt
    -rot                                    \ reg1 reg-lnk0 xt reg1 reg-lnk0
    list-member?                            \ reg1 reg-lnk0 flag
    if
        2drop
        false
        exit
    then
                                            \ reg1 reg-lnk0
    \ Remove all supersets.
    begin
        2dup                                \ reg1 reg-lnk0 reg1 reg-lnk0
        region-list-remove-superset         \ reg1 reg-lnk0 | flag
    while
    repeat

    \ Store region in list.                 \ reg1 reg-lnk0
    region-list-push
    true
;

\ Return true if a region is in a region-list.
: region-list-member? ( reg1 reg-lst0 -- flag )
    \ Check args.
    assert( tos is-region-list? )
    assert( nos sb-region? )

    [ ' regions-eq? ] literal -rot list-member?
;

\ Return true if a region uses a given state.
: region-list-uses-state? ( sta1 reg-lst0 -- bool )
    \ Check args.
    assert( tos is-region-list? )
    assert( nos is-state? )

   [ ' region-uses-state? ] literal -rot list-member? \ lst
;

\ Return true if a state is in any region.
: region-list-any-superset-state? ( sta1 lst0 -- bool )
    \ Check args.
    assert( tos is-region-list? )
    assert( nos is-state? )

    foreach                             \ sta1 lnk regx
        \ Check the current region.
        #2 pick swap                    \ sta1 lnk sta1 regx

        region-superset-of-state?       \ sta1 lnk flag
        if                              \ sta1 lnk
            2drop
            true
            exit
        then

    next-item
                                        \ sta1
    drop
    false
;

\ Return a list of regions in a region-list that are superset of a
\ given region.
: region-list-supersets-of  ( reg1 reg-lst0 -- reg-lst )
    \ Check args.
    assert( tos is-region-list? )
    assert( nos sb-region? )

    [ ' region-superset? ] literal  \ reg1 reg-lst0 xt
    -rot                            \ xt reg1 reg-lst0
    list-find-all-struct            \ reg-lst
;

\ Return a list of states used to define regions in a region-list.
: region-list-states ( reg-lst0 -- sta-lst )
    \ Check arg.
    assert( tos is-region-list? )

    \ Init return list.
    list-new swap                   \ sta-lst reg-lst0

    foreach                         \ sta-lst reg-lnk regx

        \ Check region state-0.
        [ ' states-eq? ] literal    \ sta-lst reg-lnk regx xt
        over region-get-state-0     \ sta-lst reg-lnk regx xt sta0
        #4 pick                     \ sta-lst reg-lnk regx xt sta0 sta-lst
        list-member?                \ sta-lst reg-lnk regx bool
        ifnot
            dup region-get-state-0  \ sta-lst reg-lnk regx sta0
            #3 pick                 \ sta-lst reg-lnk regx sta0 sta-lst
            list-push-struct        \ sta-lst reg-lnk regx
        then

        \ Check region state-1.
        [ ' states-eq? ] literal    \ sta-lst reg-lnk regx xt
        over region-get-state-1     \ sta-lst reg-lnk regx xt sta1
        #4 pick                     \ sta-lst reg-lnk regx xt sta1 sta-lst
        list-member?                \ sta-lst reg-lnk regx bool
        ifnot
            region-get-state-1      \ sta-lst reg-lnk sta1
            #2 pick                 \ sta-lst reg-lnk sta1 sta-lst
            list-push-struct        \ sta-lst reg-lnk
        else
            drop                    \ sta-lst reg-lnk
        then

    next-item
;

\ Return true if a region-list contains a subset, or equal, region.
: region-list-any-subset-of? ( reg1 list0 -- bool )
    \ Check args.
    assert( tos is-region-list? )
    assert( nos sb-region? )

    [ ' region-subset? ] literal -rot list-member?
;

\ Remove a region from a list.
\ If use count becomes zero, deallocate it.
: region-list-remove ( reg1 reg-lst0 -- )
\ Check args.
    assert( tos is-region-list? )
    assert( nos sb-region? )
    \ cr ." region-list-remove: " over .region space ." from: " dup .region-list cr

    [ ' regions-eq? ] literal -rot  \ xt reg1 reg-lst0
    list-remove-struct              \ reg t | f
    if
        \ cr ." removed." cr
        dup struct-get-use-count    \ reg uc
        0=
        if
            region-deallocate
        else
            drop
        then
    \ else
    \     cr ." NOT removed." cr
    then
;

\ Return true if a region-list contains a superset, or equal, region.
: region-list-any-superset-of? ( reg1 list0 -- flag )
    \ Check args.
    assert( tos is-region-list? )
    assert( nos sb-region? )

    [ ' region-superset? ] literal -rot list-member?
;

\ Return true if a region intersects any region in a region-list.
: region-list-any-intersection? ( reg1 list0 -- flag )
    \ Check args.
    assert( tos is-region-list? )
    assert( nos sb-region? )

    [ ' regions-intersect? ] literal -rot list-member?
;

\ Return a list of intersections with a given region.
: region-list-all-intersections ( reg1 reg-lst0 -- reg-lst t | f )
    \ Check args.
    assert( tos is-region-list? )
    assert( nos sb-region? )

    [ ' regions-intersect? ] literal -rot
    list-find-all-struct
    check-list-return
;

\ Append nos region-list to the tos region-list.
: region-list-append ( reg-lst1 reg-lst0 -- )
    \ Check args.
    assert( tos is-region-list? )
    assert( nos is-region-list? )

    swap                    \  reg-lst0 reg-lst1
    list-get-links          \  reg-lst0 reg-lnk1
    begin
        ?dup
    while
        dup link-get-data   \  reg-lst0 reg-lnk1 regx
        #2 pick             \  reg-lst0 reg-lnk1 regx  reg-lst0
        region-list-push    \  reg-lst0 reg-lnk1

        link-get-next
    repeat
                            \  reg-lst0
    drop
;

\ Append nos region-list to the tos region-list, except duplicates.
: region-list-append-nodups (  reg-lst1  reg-lst0 -- )
    \ Check args.
    assert( tos is-region-list? )
    assert( nos is-region-list? )

    swap                        \  reg-lst0 reg-lst1
    list-get-links              \  reg-lst0 reg-lnk1
    begin
        ?dup
    while
        dup link-get-data       \  reg-lst0 reg-lnk1 regx
        #2 pick                 \  reg-lst0 reg-lnk1 regx  reg-lst0
        region-list-push-nodups \  reg-lst0 reg-lnk1 bool
        drop

        link-get-next
    repeat
                                \  reg-lst0
    drop
;

\ Append nos region-list to the tos region-list, no subsets.
: region-list-append-nosubs (  reg-lst1  reg-lst0 -- )
    \ Check args.
    assert( tos is-region-list? )
    assert( nos is-region-list? )

    swap                        \  reg-lst0 reg-lst1
    list-get-links              \  reg-lst0 reg-lnk1
    begin
        ?dup
    while
        dup link-get-data       \  reg-lst0 reg-lnk1 regx
        #2 pick                 \  reg-lst0 reg-lnk1 regx  reg-lst0
        region-list-push-nosubs \  reg-lst0 reg-lnk1 bool
        drop

        link-get-next
    repeat
                                \  reg-lst0
    drop
;

\ Append nos region-list to the tos region-list, no supersets.
: region-list-append-nosups (  reg-lst1  reg-lst0 -- )
    \ Check args.
    assert( tos is-region-list? )
    assert( nos is-region-list? )

    swap                        \  reg-lst0  reg-lst1
    list-get-links              \  reg-lst0 reg-lnk1
    begin
        ?dup
    while
        dup link-get-data       \  reg-lst0 reg-lnk1 regx
        #2 pick                 \  reg-lst0 reg-lnk1 regx  reg-lst0
        region-list-push-nosups \  reg-lst0 reg-lnk1 bool
        drop

        link-get-next
    repeat
                                \  reg-lst0
    drop
;

\ Return a list of propre intersections of any two regions in a list.
: region-list-proper-intersections ( reg-lst0 -- reg-lst t | f )
    \ Check arg.
    assert( tos is-region-list? )
    \ cr ." region-list-proper-intersections: start" cr
    \ Init return list.
    list-new swap                       \ ret-lst reg-lst

    list-get-links                      \ ret-lst reg-lnk1
    begin
        ?dup
    while
        dup link-get-next               \ ret-lst reg-lnk1 reg-lnk2
        begin
            ?dup
        while
            over link-get-data          \ ret-lst reg-lnk1 reg-lnk2 reg1
            over link-get-data          \ ret-lst reg-lnk1 reg-lnk2 reg1 reg2
            region-proper-intersection  \ ret-lst reg-lnk1 reg-lnk2, reg-int' t | f
            if
                dup                     \ ret-lst reg-lnk1 reg-lnk2 reg-int' reg-int'
                #4 pick                 \ ret-lst reg-lnk1 reg-lnk2 reg-int' reg-int' ret-lst
                region-list-push-nodups \ ret-lst reg-lnk1 reg-lnk2 reg-int' bool
                if
                    drop                \ ret-lst reg-lnk1 reg-lnk2
                else
                    region-deallocate   \ ret-lst reg-lnk1 reg-lnk2
                then
            then
        next-item
    next-item
                                        \ ret-lst

    check-list-return
    \ cr ." region-list-proper-intersections: end" cr
;

\ Return a list of intersections of any two regions in a list.
: region-list-self-intersections-nodups ( reg-lst0 -- reg-lst t | f )
    \ Check arg.
    assert( tos is-region-list? )
    \ cr ." region-list-self-intersections-nodups: start" cr
    \ Init return list.
    list-new swap                       \ ret-lst reg-lst

    list-get-links                      \ ret-lst reg-lnk1
    begin
        ?dup
    while
        dup link-get-next               \ ret-lst reg-lnk1 reg-lnk2
        begin
            ?dup
        while
            over link-get-data          \ ret-lst reg-lnk1 reg-lnk2 reg1
            over link-get-data          \ ret-lst reg-lnk1 reg-lnk2 reg1 reg2
            region-intersection         \ ret-lst reg-lnk1 reg-lnk2, reg-int' t | f
            if
                dup                     \ ret-lst reg-lnk1 reg-lnk2 reg-int' reg-int'
                #4 pick                 \ ret-lst reg-lnk1 reg-lnk2 reg-int' reg-int' ret-lst
                region-list-push-nodups \ ret-lst reg-lnk1 reg-lnk2 reg-int' bool
                if
                    drop                \ ret-lst reg-lnk1 reg-lnk2
                else
                    region-deallocate   \ ret-lst reg-lnk1 reg-lnk2
                then
            then
        next-item
    next-item
                                        \ ret-lst

    check-list-return
    \ cr ." region-list-self-intersections-nodups: end" cr
;

\ Split a region list by intersections.
\ So each result region is a subset of one, or more, of the original regions,
\ but never a proper intersection.
: region-list-split-by-intersections ( reg-lst0 -- reg-lst t | f )
    \ Check arg.
    assert( tos is-region-list? )

    \ Try first pass.
    dup region-list-self-intersections-nodups \ reg-lst0, int-regs' t | f
    ifnot
        drop
        false
        exit
    then

    \ Init return list.
    list-new -rot                           \ ret-lst reg-lst0 int-regs'

    \ Get arg regions minus intersections.
    2dup swap                               \ ret-lst reg-lst0 int-regs' int-regs' reg-lst0
    region-list-subtract                    \ ret-lst reg-lst0 int-regs' rem-lst'
    \ cr ." remainders: " dup .region-list cr

    \ Add remainders to the return list.
    dup #4 pick                             \ ret-lst reg-lst0 int-regs' rem-lst' rem-lst' ret-lst
    region-list-append-nodups               \ ret-lst reg-lst0 int-regs' rem-lst'

    \ Replace the current regions with the intersections.
    region-list-deallocate                  \ ret-lst reg-lst0 int-regs'
    swap drop                               \ ret-lst int-regs'

    begin
        dup                                 \ ret-lst cur-regs' cur-regs'
        region-list-self-intersections-nodups   \ ret-lst cur-regs', int-regs' t | f
        if
            \ Get current regions minus intersections.
            2dup swap                       \ ret-lst cur-regs' int-regs' int-regs' cur-regs'
            region-list-subtract            \ ret-lst cur-regs' int-regs' rem-lst'
            \ cr ." remainders: " dup .region-list cr

            \ Add remainders to the return list.
            dup #4 pick                     \ ret-lst cur-regs' int-regs' rem-lst' rem-lst' ret-lst
            region-list-append-nodups       \ ret-lst cur-regs' int-regs' rem-lst'

            \ Replace the current regions with the intersections.
            region-list-deallocate          \ ret-lst cur-regs' int-regs'
            swap region-list-deallocate     \ ret-lst int-regs'
        else
            \ No new intersections, add whats left.
            2dup swap                       \ ret-lst cur-regs' cur-regs' ret-lst

            region-list-append-nodups       \ ret-lst cur-regs'
            \ cr ." remainders: " dup .region-list cr
            region-list-deallocate
            true
            exit
        then
    again
;

\ Return true if any item in the nos list are proper intersections of any
\ region in the tos list.
: region-list-any-proper-intersections? ( reg-lst1 reg-lst0 -- bool )
    \ Check args.
    assert( tos is-region-list? )
    assert( nos is-region-list? )

    swap                                            \ reg-lst0 reg-lst1

    foreach                                         \ reg-lst0 reg-lnk regx
        [ ' region-proper-intersection? ] literal   \ reg-lst0 reg-lnk regx xt
        swap                                        \ reg-lst0 reg-lnk xt regx
        #3 pick                                     \ reg-lst0 reg-lnk xt regx reg-lst0
        list-member?                                \ reg-lst0 reg-lnk bool
        if
            cr ." reg: " dup link-get-data .region
            space ." is a proper subset of: " over .region-list cr
            2drop
            true
            exit
        then
    next-item
    drop
    false
;

\ Return non-overlapped parts of regions.
: region-list-defining-region-parts ( reg-lst0 -- reg-lst )
    \ Check arg.
    assert( tos is-region-list? )

    \ Init return list.
    list-new swap                               \ ret-lst reg-lst0
    dup                                         \ ret-lst reg-lst0 reg-lst0

    foreach                                     \ ret-lst reg-lst0 reg-lnk regx
        \ Init temp list.
        list-new swap                           \ ret-lst reg-lst0 reg-lnk tmp-lst' regx

        \ Create target list.
        2dup swap                               \ ret-lst reg-lst0 reg-lnk tmp-lst' regx regx tmp-lst'
        list-push-struct                        \ ret-lst reg-lst0 reg-lnk tmp-lst' regx
        swap                                    \ ret-lst reg-lst0 reg-lnk regx tmp-lst'

        \ Subtract all regions, except itself.
        #3 pick                                 \ ret-lst reg-lst0 reg-lnk regx tmp-lst' reg-lst0
        foreach                                 \ ret-lst reg-lst0 reg-lnk regx tmp-lst' reg-lnk regy
            #3 pick                             \ ret-lst reg-lst0 reg-lnk regx tmp-lst' reg-lnk regy regx
            <>                                  \ ret-lst reg-lst0 reg-lnk regx tmp-lst' reg-lnk bool
            if
                \ Region is not the target region.
                dup link-get-data               \ ret-lst reg-lst0 reg-lnk regx tmp-lst' reg-lnk regy
                #2 pick                         \ ret-lst reg-lst0 reg-lnk regx tmp-lst' reg-lnk regy tmp-lst'
                region-list-any-intersection?   \ ret-lst reg-lst0 reg-lnk regx tmp-lst' reg-lnk bool
                if
                    \ There is a reason to subtract.
                    dup link-get-data           \ ret-lst reg-lst0 reg-lnk regx tmp-lst' reg-lnk regy
                    #2 pick                     \ ret-lst reg-lst0 reg-lnk regx tmp-lst' reg-lnk regy tmp-lst'
                    region-list-subtract-region \ ret-lst reg-lst0 reg-lnk regx tmp-lst' reg-lnk rslt-lst'

                    \ Replace the temp list with the new result.
                    rot                         \ ret-lst reg-lst0 reg-lnk regx reg-lnk rslt-lst' tmp-lst'
                    region-list-deallocate      \ ret-lst reg-lst0 reg-lnk regx reg-lnk rslt-lst'
                    swap                        \ ret-lst reg-lst0 reg-lnk regx rslt-lst' reg-lnk
                then
            then
        next-item
                                                \ ret-lst reg-lst0 reg-lnk regx tmp-lst'
        dup                                     \ ret-lst reg-lst0 reg-lnk regx tmp-lst' tmp-lst'
        #5 pick                                 \ ret-lst reg-lst0 reg-lnk regx tmp-lst' tmp-lst' ret-lst
        region-list-append-nosubs               \ ret-lst reg-lst0 reg-lnk regx tmp-lst'
        region-list-deallocate                  \ ret-lst reg-lst0 reg-lnk regx
        drop                                    \ ret-lst reg-lst0 reg-ln
    next-item
    drop
;

\ Return a list of [ region, list of [ non-overlapped-parts]], if any.
: region-list-defining-region-parts-per-region ( reg-lst0 -- def-lst t | f )
    \ Check arg.
    assert( tos is-region-list? )

    \ Init return list.
    list-new swap                               \ ret-lst reg-lst0
    dup                                         \ ret-lst reg-lst0 reg-lst0

    foreach                                     \ ret-lst reg-lst0 reg-lnk regx

        \ Init temp list.
        list-new swap                           \ ret-lst reg-lst0 reg-lnk tmp-lst' regx

        \ Create target list.
        2dup swap                               \ ret-lst reg-lst0 reg-lnk tmp-lst' regx regx tmp-lst'
        list-push-struct                        \ ret-lst reg-lst0 reg-lnk tmp-lst' regx
        swap                                    \ ret-lst reg-lst0 reg-lnk regx tmp-lst'

        \ Subtract all regions, except itself.
        #3 pick                                 \ ret-lst reg-lst0 reg-lnk regx tmp-lst' reg-lst0

        foreach                                 \ ret-lst reg-lst0 reg-lnk regx tmp-lst' reg-lnk regy

            #3 pick                             \ ret-lst reg-lst0 reg-lnk regx tmp-lst' reg-lnk regy regx
            <>                                  \ ret-lst reg-lst0 reg-lnk regx tmp-lst' reg-lnk bool
            if
                \ Region is not the target region.
                dup link-get-data               \ ret-lst reg-lst0 reg-lnk regx tmp-lst' reg-lnk regy
                #2 pick                         \ ret-lst reg-lst0 reg-lnk regx tmp-lst' reg-lnk regy tmp-lst'
                region-list-any-intersection?   \ ret-lst reg-lst0 reg-lnk regx tmp-lst' reg-lnk bool

                if
                    \ There is a reason to subtract.
                    dup link-get-data           \ ret-lst reg-lst0 reg-lnk regx tmp-lst' reg-lnk regy
                    #2 pick                     \ ret-lst reg-lst0 reg-lnk regx tmp-lst' reg-lnk regy tmp-lst'
                    region-list-subtract-region \ ret-lst reg-lst0 reg-lnk regx tmp-lst' reg-lnk rslt-lst'

                    \ Replace the temp list with the new result.
                    rot                         \ ret-lst reg-lst0 reg-lnk regx reg-lnk rslt-lst' tmp-lst'
                    region-list-deallocate      \ ret-lst reg-lst0 reg-lnk regx reg-lnk rslt-lst'
                    swap                        \ ret-lst reg-lst0 reg-lnk regx rslt-lst' reg-lnk
                then

            then

        next-item
                                                \ ret-lst reg-lst0 reg-lnk regx tmp-lst'
        dup list-is-empty?
        if
            list-deallocate
            drop
        else
            \ Build list item.
            list-new                                \ ret-lst reg-lst0 reg-lnk regx tmp-lst' itm-lst'
            tuck list-push-struct                   \ ret-lst reg-lst0 reg-lnk regx itm-lst'
            tuck list-push-struct                   \ ret-lst reg-lst0 reg-lnk itm-lst'

            \ Store item.
            #3 pick                                 \ ret-lst reg-lst0 reg-lnk itm-lst' ret-lst
            list-push-struct                        \ ret-lst reg-lst0 reg-lnk
        then
    next-item
                                                \ ret-lst reg-lst0
    drop
    check-list-return
;

\ Return true if regionslist corresponding regions are equal.
: region-lists-corr-eq? ( reg-lst1 reg-lst0 -- bool )
    \ Check args.
    assert( tos is-region-list? )
    assert( nos is-region-list? )

    list-get-links swap         \  reg-lnk0 reg-lst1
    list-get-links              \  reg-lnk0  reg-lnk1

    begin
        ?dup
    while
        over link-get-data      \  reg-lnk0  reg-lnk1 reg0
        over link-get-data      \  reg-lnk0  reg-lnk1 reg0 reg1
        regions-eq?             \  reg-lnk0  reg-lnk1 bool
        ifnot
            2drop
            false
            exit
        then

        swap link-get-next
        swap link-get-next
    repeat
                                \  reg-lnk0
    drop
    true
;

\ Return true if all regions have adjacent states.
: region-list-all-have-adjacent-states? ( reg-lst -- bool )
    \ Check arg.
    assert( tos is-region-list? )

    foreach                 \ reg-lnk regx
        region-get-states   \ reg-lnk sta1 sta0
        states-adjacent?    \ reg-lnk bool
        ifnot
            \ Return false.
            drop
            false
            exit
        then
    next-item

    \ Return true.
    true
;

\ Return true if a list of regions with adjacent, dissimilar-valued, states,
\ predicts a given list of defining-valued regions.
: region-list-pairs-predict-defining-regions? ( def-lst1 pr-lst0 -- bool )
    \ Check args.
    assert( tos is-region-list? )
    assert( tos list-is-not-empty? )
    assert( nos is-region-list? )
    assert( tos list-is-not-empty? )

    \ Init calculated possible regions list.
    list-new                                \ def-lst1 pr-lst pos-lst'
    over list-get-first-item                \ def-lst1 pr-lst pos-lst' regx
    region-get-num-bits                     \ def-lst1 pr-lst pos-lst' nb
    region-max-x                            \ def-lst1 pr-lst pos-lst' reg-max
    over list-push-struct                   \ def-lst1 pr-lst pos-lst'
    swap                                    \ def-lst1 pos-lst' pr-lst

    foreach                                 \ def-lst1 pos-lst' pr-lnk prx
        \ Calc regions implied by pair.
        region-get-states                   \ def-lst1 pos-lst' pr-lnk sta1 sta0
        state-~a+~b-xt execute              \ def-lst1 pos-lst' pr-lnk tmp-lst'
        dup                                 \ def-lst1 pos-lst' pr-lnk tmp-lst' tmp-lst'
        #3 pick                             \ def-lst1 pos-lst' pr-lnk tmp-lst' tmp-lst' pos-lst'
        region-list-intersections-nosubs    \ def-lst1 pos-lst' pr-lnk tmp-lst' pos-lst-next'
        swap region-list-deallocate         \ def-lst1 pos-lst' pr-lnk pos-lst-next'

        \ Replace accumulated regions.
        rot                                 \ def-lst1 pr-lnk pos-lst-next' pos-lst'
        region-list-deallocate              \ def-lst1 pr-lnk pos-lst-next'
        swap                                \ def-lst1 pos-lst-next' pr-lnk
    next-item
                                            \ def-lst1 pos-lst'

    \ Get calculated defining regions.
    dup                                     \ def-lst1 pos-lst' pos-lst'
    region-list-defining-regions            \ def-lst1 pos-lst' clc-def-lst'
    swap region-list-deallocate             \ def-lst1 clc-def-lst'

    \ Check if the lists are equal.
    \ cr ." def1: " over .region-list space ." calc: " dup .region-list cr
    2dup region-lists-eq?                   \ def-lst1 clc-def-lst' bool
    swap region-list-deallocate             \ def-lst1 bool
    nip                                     \ bool
;

\ Return a list of states combined into regions with a given state.
: region-list-states-connected-to ( sta1 reg-lst0 -- sta-lst )
    \ Check args.
    assert( tos is-region-list? )
    assert( nos is-state? )

    \ Init return list.
    list-new -rot               \ sta-lst sta1 reg-lst0

    foreach                     \ sta-lst sta1 reg-lnk regx
        #2 pick swap            \ sta-lst sta1 reg-lnk sta1 regx
        region-uses-state?      \ sta-lst sta1 reg-lnk bool
        if
            \ Get other state.
            2dup link-get-data  \ sta-lst sta1 reg-lnk sta1 regx
            region-other-state  \ sta-lst sta1 reg-lnk stax

            \ Store other state.
            #3 pick             \ sta-lst sta1 reg-lnk stax sta-lst
            list-push-struct    \ sta-lst sta1 reg-lnk
        then
    next-item
                                \ sta-lst sta1
    drop
;

\ Return ~a + ~b regions from a non-empty pair list.
: region-list-calc-possible-regions-from-incompatible-pairs ( pr-lst1 -- reg-lst )
    \ Check args.
    assert( tos is-region-list? )
    assert( tos list-is-not-empty? )

    dup list-get-first-item                 \ pr-lst1 regx
    region-get-num-bits                     \ pr-lst1 nb
    region-max-x                            \ pr-lst1 reg-max
    list-new tuck list-push-struct          \ pr-lst1 pos-regs'

    swap                                    \ pos-regs' pr-lst1

    foreach                                 \ pos-regs' pr-lnk regx
        region-get-states                   \ pos-regs' pr-lnk sta1 sta0
        state-~a+~b-xt execute              \ pos-regs' pr-lnk reg-lst'
        dup                                 \ pos-regs' pr-lnk reg-lst' reg-lst'
        #3 pick                             \ pos-regs' pr-lnk reg-lst' reg-lst' pos-regs'
        region-list-intersections-nosubs    \ pos-regs' pr-lnk reg-lst' pos-regs-nxt'

        \ Clean up.
        swap region-list-deallocate         \ pos-regs' pr-lnk pos-regs-nxt'
        rot region-list-deallocate          \ pr-lnk pos-regs-nxt'
        swap                                \ pos-regs-nxt' pr-lnk
    next-item
                                            \ pos-regs
;

\ Given adjacent, incompatible, pairs and possible regions,
\ return corners.
\ If both states of an incompatible pair are in GT 1 possible region,
\ false will be returned.
: region-list-adj-pairs-to-corner-list ( pos-lst1 pr-lst0 -- crn-lst t | f )
    \ Check args.
    assert( tos is-region-list? )
    assert( nos is-region-list? )
    assert( tos region-list-all-have-adjacent-states? )

    \ Get all states in the pairs.
    region-list-states                      \ pos-lst1 sta-lst'

    \ Init corner list.
    list-new -rot                           \ crn-lst pos-lst1 sta-lst'

    \ Process each state.
    dup                                     \ crn-lst pos-lst1 sta-lst' sta-lst'
    foreach                                 \ crn-lst pos-lst1 sta-lst' sta-lnk sta-x
        #3 pick                             \ crn-lst pos-lst1 sta-lst' sta-lnk sta-x pos-lst1
        region-list-regions-state-in        \ crn-lst pos-lst1 sta-lst' sta-lnk, reg-lst t | f
        invert abort" state not in any regions?"

        dup list-get-length 1 =         \ crn-lst pos-lst1 sta-lst' sta-lnk reg-lst' bool
        if
            over link-get-data              \ crn-lst pos-lst1 sta-lst' sta-lnk reg-lst' sta-x
            over list-get-first-item        \ crn-lst pos-lst1 sta-lst' sta-lnk reg-lst' sta-x reg-x
            corner-new-xt execute           \ crn-lst pos-lst1 sta-lst' sta-lnk reg-lst', crn' t | f
            invert abort" corner-new failed?"

            #5 pick                         \ crn-lst pos-lst1 sta-lst' sta-lnk reg-lst' crn' crn-lst
            list-push-struct                \ crn-lst pos-lst1 sta-lst' sta-lnk reg-lst'
        then
        region-list-deallocate              \ crn-lst pos-lst1 sta-lst' sta-lnk
    next-item
                                            \ crn-lst pos-lst1 sta-lst'
    state-list-deallocate                   \ crn-lst pos-lst1
    drop

    check-list-return
;

\ Return congruent regions from adjacent region pairs between twe region lists.
: region-list-congruent-regions ( reg-lst1 reg-lst0 -- reg-lst t | f )
    \ Check args.
    assert( tos is-region-list? )
    assert( nos is-region-list? )

    \ Init return list.
    list-new -rot                               \ ret-lst reg-lst1 reg-lst0
    foreach                                     \ ret-lst reg-lst1 reg-lnk0 reg0
        #2 pick                                 \ ret-lst reg-lst1 reg-lnk0 reg0 reg-lst1
        foreach                                 \ ret-lst reg-lst1 reg-lnk0 reg0x reg-lnk reg1x
            #2 pick regions-adjacent?           \ ret-lst reg-lst1 reg-lnk0 reg0x reg-lnk bool
            if
                \ Get congruent intersection.
                dup link-get-data               \ ret-lst reg-lst1 reg-lnk0 reg0x reg-lnk reg1x
                #2 pick                         \ ret-lst reg-lst1 reg-lnk0 reg0x reg-lnk reg1x reg0x
                region-congruent-intersection   \ ret-lst reg-lst1 reg-lnk0 reg0x reg-lnk, regxy t | f
                invert abort" congruent intersection failed?"

                \ Store congruent intersection.
                #5 pick                         \ ret-lst reg-lst1 reg-lnk0 reg0x reg-lnk regxy ret-lst
                list-push-struct                \ ret-lst reg-lst1 reg-lnk0 reg0x reg-lnk
            then
        next-item
                                        \ ret-lst reg-lst1 reg-lnk0 reg0
        drop                            \ ret-lst reg-lst1 reg-lnk0
    next-item
                                        \ ret-lst reg-lst1
    drop

    check-list-return
;

\ Return the aggregate x mask of a non-empty region list.
: region-list-agg-x-mask ( reg-lst0 -- msk )
    \ Check args.
    assert( tos is-region-list? )
    assert( tos list-is-not-empty? )

    \ Init aggregate x mask with the x mask of the first region.
    list-get-links              \ reg-lnk
    dup link-get-data           \ reg-lnk reg-first
    region-x-mask swap          \ msk' reg-lnk
    link-get-next

    \ Process following regions.
    begin
        ?dup
    while
        \ Get current region x mask.
        dup link-get-data       \ msk' reg-lnk reg-x
        region-x-mask           \ msk' reg-lnk x-msk'

        \ Add region x mask to aggregate mask.
        #2 pick                 \ msk' reg-lnk x-msk' msk'
        over mask-or            \ msk' reg-lnk x-msk' msk-nxt'

        \ Replace previous aggregate mask.
        swap mask-deallocate    \ msk' reg-lnk msk-nxt'
        rot mask-deallocate     \ reg-lnk msk-nxt'
        swap                    \ msk-nxt' reg-lnk

        link-get-next
    repeat
;

