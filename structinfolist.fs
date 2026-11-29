\ Functions for a list of structinfos.

0 value structinfo-list-store   \ Storage for a list containing info on all structs.
                                \ Used for memory use print, memory leak checking,
                                \ freeing heap, struct-aware printing of the Forth stack.

\ Check TOS for strectinfo-list.
: is-structinfo-list? ( tos -- t )
    dup is-list?                \ tos bool
    ifnot
        drop
        false
        exit
    then

    dup list-is-empty?          \ tos bool
    if
        drop
        true
        exit
    then

    list-get-links              \ link
    link-get-data               \ data
    is-structinfo?              \ bool
;

\ Deallocate a structinfo list.
: structinfo-list-deallocate ( structinfo-lst -- )
    dup struct-get-use-count                        \ structinfo-lst uc
    #2 < if
        [ ' structinfo-deallocate ] literal over    \ structinfo-lst xt structinfo-lst
        list-apply                                  \ Deallocate structinfo instances in the list.

        list-deallocate                                 \ Deallocate list and links.
    else
        struct-dec-use-count
    then
;

\ Deallocate a structinfo list recursively.
: structinfo-list-deallocate-recursive ( structinfo-lst -- )
    dup struct-get-use-count                        \ structinfo-lst uc
    #2 < if
        [ ' structinfo-deallocate ] literal over    \ structinfo-lst xt structinfo-lst
        list-apply-recursive                        \ Deallocate structinfo instances in the list.

        list-deallocate-recursive                   \ Deallocate list and links.
    else
        struct-dec-use-count
    then
;

\ Find a structinfo instance in a list, by instance id, if any.
: structinfo-list-find ( id1 si-lst0 -- si t | f )
    \ Check args.
    assert( tos is-structinfo-list? )

    [ ' structinfo-inst-id-eq ] literal -rot list-find
;

' structinfo-list-find to structinfo-list-find-xt

\ Return the length of the longest struct name.
: structinfo-list-max-name-length ( si-lst0 -- u )
    \ Check args.
    assert( tos is-structinfo-list? )

    \ Init length counter.
    0 swap                       \ cnt si-lst0

    foreach                     \ cnt si-link si
        structinfo-get-name     \ cnt si-link c-addr u
        nip                     \ cnt si-link u
        rot                     \ si-link u cnt
        max                     \ si-link cnt
        swap                    \ cnt si-link
    next-item
;

\ Print memory use of structs.
: structinfo-list-.memory-use ( snf-lst -- )
    \ Check args.
    assert( tos is-structinfo-list? )

    cr ." Memory use:"
    \ Get/store longest name length.
    dup structinfo-list-max-name-length \ si-lst max
    over                                \ si-lst max si-lst

    foreach                             \ si-lst max si-link six
        \ Print struct name, and filler.
        dup                             \ si-lst max si-link six six
        structinfo-get-name             \ si-lst max si-link six c-addr u
        tuck                            \ si-lst max si-link six u c-addr u
        cr #4 spaces type               \ si-lst max si-link six u
        [char] : emit space
        #3 pick swap -
        spaces           \ si-lst max si-link six

        \ Print memory use.
        structinfo-get-mma              \ si-lst max si-link mmax
        .mma-usage                      \ si-lst max si-link
    next-item
                                        \ si-lst max
    \ Print Summary line.
    cr
    spaces
    #46 spaces ." Totals: "

    \ Sum struct instances in use.
    0 over                          \ si-lst cnt si-lst

    foreach                         \ si-lst cnt si-link six
        structinfo-get-mma          \ si-lst cnt si-link mmax
        mma-in-use                  \ si-lst cnt si-link totx
        rot                         \ si-lst si-link totx cnt
        + swap                      \ si-lst cnt+ si-link
    next-item

    \ Print array instances in use.
    #6 dec.r

    \ Sum array memory use.
    0 over                          \ si-lst cnt si-lst

    foreach                         \ si-lst cnt si-link six
        structinfo-get-mma          \ si-lst cnt si-link mmax
        mma-get-array-memory-use    \ si-lst cnt si-link totx
        rot                         \ si-lst si-link totx cnt
        + swap                      \ si-lst cnt+ si-link
    next-item

    \ Print array memory use.
    #30 spaces
    #7 dec.r

    \ Sum overhead memory use.
    0 over                          \ si-lst cnt si-lst

    foreach                         \ si-lst cnt si-link six
        structinfo-get-mma          \ si-lst cnt si-link mmax
        mma-get-overhead-memory-use \ si-lst cnt si-link totx
        rot                         \ si-lst si-link totx cnt
        + swap                      \ si-lst cnt+ si-link
    next-item

    \ Print overhead memory use.
    #11 spaces #7 dec.r

    \ Sum total memory use.
    0 over                          \ si-lst cnt si-lst

    foreach                         \ si-lst cnt si-link six
        structinfo-get-mma          \ si-lst cnt si-link mmax
        mma-get-total-memory-use    \ si-lst cnt si-link totx
        rot                         \ si-lst si-link totx cnt
        + swap                      \ si-lst cnt+ si-link
    next-item

    \ Print total memory use.
    #8 spaces
    dup #9 dec.r
    cell / #8 spaces #7 dec.r

    \ Sum number allocations.
    0 over                          \ si-lst cnt si-lst

    foreach                         \ si-lst cnt si-link six
        structinfo-get-mma          \ si-lst cnt si-link mmax
        _mma-get-num-allocations    \ si-lst cnt si-link allocx
        rot                         \ si-lst si-link allocx cnt
        + swap                      \ si-lst cnt+ si-link
    next-item

    \ Print number allocations.
    #7 spaces #12 dec.r

    drop
    cr .stack-structs-xt execute cr	\ si-lst
;

: structinfo-list-store-.memory-use ( -- )
    structinfo-list-store
    structinfo-list-.memory-use
;

' structinfo-list-store-.memory-use to structinfo-list-store-.memory-use-xt

: assert-forth-stack-empty ( -- )
    depth 0<>
    if
        cr ." Forth stack is not empty"
        cr .stack cr
        abort
    then
;

\ Return true if the structinfo-list-store is using a given address
\ for a list, link, or structinfo instance.
: structinfo-list-store-using-addr?  ( addr -- bool )
    \ Check list itself.
    structinfo-list-store           \ addr store
    over =                          \ addr bool
    if
        drop
        true
        exit
    then

    \ Check links and stores.
    structinfo-list-store           \ addr store
    list-get-links                  \ addr link

    begin
        ?dup
    while                           \ addr lnk
        \ Check link.
        2dup =                      \ addr lnk bool
        if
            2drop
            true
            exit
        then

        \ Check structinfo.
        dup link-get-data           \ addr lnk stkinf
        #2 pick =                   \ addr lnk bool
        if
            2drop
            true
            exit
        then
    next-item
                                    \ addr
    drop
    false
;

\ Print out addresses that are still in use,
\ except those in the structinfo-list-store.
\ Run like: <struct name>-mma .mma-in-use-except
\ Returns a count of printed addresses.
: .mma-in-use-except ( mma-addr -- )

    \ Setup for loop.
    dup mma-get-item-size swap      \ size mma
    dup _mma-get-stack swap         \ size stack mma
    dup _mma-get-end-addr swap      \ size stack end mma

    _mma-get-array                  \ size stack end next-item

    begin
        2dup <>
    while
        dup                         \ size stack end item item
        #3 pick                     \ size stack end item item stack
        stack-in                    \ size stack end item flag
        ifnot
            dup structinfo-list-store-using-addr?
            if
            else                    \ size stack end item
                cr dup ." In use: " #4 pick dump
            then
        then

        #3 pick                     \ size stack end item size
        +                           \ size stack end next-item
    repeat
    cr
    \ Clear stack
    2drop 2drop
;

\ Check all project struct instances are deallocated.
\ A lost higher-level struct instance will also complain about struct instances it contains.
: structinfo-list-check-project-deallocated ( snf-lst0 -- )
    \ Check args.
    assert( tos is-structinfo-list? )
    \ cr ." check-project-deallocated" cr

    \ Init error flag.
    0                                           \ snf-lst0 flg
    over                                        \ snf-lst0 flg snf-lst0

    foreach                                     \ snf-lst0 flg snf-link snfx
        dup structinfo-get-mma                  \ snf-lst0 flg snf-link snfx snf-mma
        swap structinfo-get-inst-id             \ snf-lst0 flg snf-link snf-mma snf-id
        case
            \ Handle lists, except the list defining structinfo-list-store.
            #17971  of
                        dup mma-in-use          \ snf-lst0 flg snf-link snf-mma in-use
                        1 <> if
                            cr ." List instances not fully deallocated" cr
                            .mma-in-use-except  \ snf-lst0 flg snf-link
                            nip true swap
                        else
                            drop
                        then
                    endof
            \ Handle links, except the links in structinfo-list-store.
            #17137  of
                        dup mma-in-use          \ snf-lst0 flg snf-link snf-mma in-use
                        #4 pick                 \ snf-lst0 flg snf-link snf-mma in-use snf-lst0
                        list-get-length         \ snf-lst0 flg snf-link snf-mma in-use lst-len
                        <> if
                            cr ." Link instances not fully deallocated" cr
                            .mma-in-use-except
                            nip true swap
                        else
                            drop
                        then
                    endof
            \ Handle structinfo, except the instances in structinfo-list-store.
            #53731  of
                        dup mma-in-use          \ snf-lst0 flg snf-link snf-mma in-use
                        #4 pick                 \ snf-lst0 flg snf-link snf-mma in-use snf-lst0
                        list-get-length         \ snf-lst0 flg snf-link snf-mma in-use lst-len
                        <> if
                            cr ." structinfo instances not fully deallocated" cr
                            .mma-in-use-except
                            nip true swap
                        else
                            drop
                        then
                    endof
            \ Handle other structs.
                                            \ snf-lst0 flg snf-link snf-mma snf-id
            over mma-in-use                 \ snf-lst0 flg snf-link snf-mma snf-id u
            0<> if
                #2 pick link-get-data
                structinfo-get-name cr type space ." instances not fully deallocated" cr
                swap .mma-in-use
                rot drop true -rot
            else
                drop
            then
        endcase
    next-item
                                    \ snf-lst flg
   if
        cr ." Memory leaks found!" abort
    else
        cr ." No memory leaks."
    then

    drop
    assert-forth-stack-empty
;

: structinfo-list-store-check-project-deallocated ( )
    structinfo-list-store
    structinfo-list-check-project-deallocated
;

' structinfo-list-store-check-project-deallocated to structinfo-list-store-check-project-deallocated-xt


\ Free heap of all mm_arrays.
: structinfo-list-free-heap ( snf-lst0 -- )
    \ Check args.
    assert( tos is-structinfo-list? )

    \ Init count.
    dup list-get-length swap                \ cnt snf-lst0

    \ Gather all mm array addresses.
    foreach                                 \ cnt snf-link snfx
        structinfo-get-mma                  \ cnt snf-link snf-mma
        -rot                                \ snf-mma cnt snf-link
    next-item

    \ Free each mm array.
                                            \ mma ... mma cnt
    0 do
        mma-free
    loop
;

\ Push a structinfo instance, insure no duplicat id.
: structinfo-list-push-end ( snf1 snf-lst0 -- )
    \ Check args.
    assert( tos is-structinfo-list? )
    assert( nos is-structinfo? )

    \ Check for duplicate struct id.
    [ ' structinfo-id-eq ] literal      \ snf1 snf-lst0 xt
    #2 pick #2 pick                     \ snf1 snf-lst0 xt snf1 snf-lst1
    list-member?                        \ snf1 snf-lst0 bool
    abort" structinfo-list-push-end: Duplicat struct id?"

    list-push-end-struct
;

: structinfo-list-store-push-end ( snf1 -- )
    \ Check arg.
    assert( tos is-structinfo? )

    structinfo-list-store
    structinfo-list-push-end
;

\ Push a structinfo instance, insure no duplicat id.
: structinfo-list-push ( snf1 snf-lst0 -- )
    \ Check args.
    assert( tos is-structinfo-list? )
    assert( nos is-structinfo? )

    \ Check for duplicate struct id.
    [ ' structinfo-id-eq ] literal      \ snf1 snf-lst0 xt
    #2 pick #2 pick                     \ snf1 snf-lst0 xt snf1 snf-lst1
    list-member?                        \ snf1 snf-lst0 bool
    abort" structinfo-list-push: Duplicate struct id?"

    list-push-struct
;

: structinfo-list-store-push ( snf1 -- )
    \ Check arg.
    assert( tos is-structinfo? )

    structinfo-list-store
    structinfo-list-push
;

\ Return true if an number/address refers to a strcut.
: is-struct? ( addr -- bool )
    get-first-word              \ w t | f
    if
        structinfo-list-store   \ w snf-lst
        structinfo-list-find    \ snf t | f
        if
            drop
            true
        else
            false
        then
    else
        false
    then
;

' is-struct? to is-struct?-xt

\ Return a structinfo instance for an address, if its a struct instance.
: get-structinfo ( addr -- snf t | f )
    get-first-word              \ w t | f
    if
        structinfo-list-store   \ w snf-lst
        structinfo-list-find    \ snf t | f
    else
        false
    then
;

\ Print a list of structures.
: structinfo-list-store-print-struct-list ( lst0 -- )
    \ Check args.
    assert( tos is-list? )

    ." ("

    list-get-links                      \ lst-link
    begin
        ?dup
    while
        dup link-get-data               \ lst-link data

        dup is-list?
        if
            recurse

            link-get-next
            dup 0<> if space then
        else
            dup get-structinfo              \ lst-link data, snf t | f
            if                              \ lst-link data snf
                \ Print a struct instance.
                structinfo-get-print-xt     \ lst-link data xt
                execute                     \ lst-link

                link-get-next
                dup 0<> if space then
            else                            \ lst-link data
                \ Print a number.
                .

                link-get-next
            then
        then
    repeat
    ." )"                               \
;

' structinfo-list-store-print-struct-list to structinfo-list-store-print-struct-list-xt

\ Print a list of structures, aligned with a prefix.
: structinfo-list-store-print-struct-list-prefix ( c-addr u lst0 -- )
    \ Check args.
    assert( tos is-list? )

    cr
    rot                 \ u lst0 c-addr
    #2 pick             \ u lst0 c-addr u
    type                \ u lst0
    ." ("

    dup list-is-empty?
    if
        ." None"
        2drop
        exit
    then

    list-get-links                      \ u lst-link
    begin
        ?dup
    while
        dup link-get-data               \ u lst-link data

        dup is-list?
        if
            structinfo-list-store-print-struct-list
        else
            dup get-structinfo              \ u lst-link data, snf t | f
            if                              \ u lst-link data snf
                \ Print a struct instance.
                structinfo-get-print-xt     \ u lst-link data xt
                execute                     \ u lst-link
            else                            \ u lst-link data
                \ Print a number.
                .
            then
        then
        link-get-next

        dup 0<>                             \ u lst-lnk bool
        if
            cr over 1+ spaces
        then
    repeat
                                            \ u
    drop
    ." )"
    cr
;

' structinfo-list-store-print-struct-list-prefix to structinfo-list-store-print-struct-list-prefix-xt

\ Deallocate any struct instance.
\ Do nothing to a non-struct.
\ So this will deallocate everything, when applied to a list.
: structinfo-list-deallocate-struct ( inst1 snf-lst -- )
    \ Check arg.
    assert( tos is-structinfo-list? )

    over get-first-word                     \ inst0 snf-lst0, w t | f
    if
        swap                                \ inst0 w snf-lst
        structinfo-list-find                \ inst0, snf t | f
        if
            structinfo-get-deallocate-xt    \ inst0 xt
            execute
        else
            cr ." structinfo-list-find failed?" abort
        then
    else
        2drop
    then
;

: structinfo-list-store-deallocate-struct ( inst0 -- )
    structinfo-list-store
    structinfo-list-deallocate-struct
;

' structinfo-list-store-deallocate-struct to structinfo-list-store-deallocate-struct-xt

\ Deallocate a list of anything, that may include struct instances.
: structinfo-list-struct-list-deallocate ( lst0 snf-lst -- )
    \ Check args.
    assert( tos is-structinfo-list? )
    assert( nos is-list? )

    drop

    dup struct-get-use-count                        \ lst0 uc
    0< abort" struct-list-deallocate: Invalid use count"

    dup struct-get-use-count                        \ lst0 uc
    #2 < if
        structinfo-list-store-deallocate-struct-xt  \ lst xt
        swap                                        \ xt lst
        list-deallocate-recursive-struct
    else
        struct-dec-use-count
    then
;

: structinfo-list-store-struct-list-deallocate ( lst -- )
    structinfo-list-store
    structinfo-list-struct-list-deallocate
;

' structinfo-list-store-struct-list-deallocate to structinfo-list-store-struct-list-deallocate-xt

\ Return a struct instance from a string.
: structinfolist-interpret-string ( c-addr u lst0 -- inst t | f )
    \ Check args.
    assert( tos is-structinfo-list? )
    \ cr ." structinfolist-interpret-string: " #2 pick #2 pick type cr

    foreach                             \ c-addr u link snfx
        structinfo-get-from-string-xt   \ c-addr u link xt
        [ ' noop ] literal              \ c-addr u link xt xt-nop
        over =                          \ c-addr u link xt bool
        if
            drop                        \ c-addr u link
        else                            \ c-addr u link xt
            #3 pick swap                \ c-addr u link c-addr xt
            #3 pick swap                \ c-addr u link c-addr u xt
            execute                     \ c-addr u link, inst t | f
            if                          \ c-addr u link inst
                2nip                    \ link inst
                nip                     \ inst
                true
                exit
            then
        then
    next-item
                                        \ c-addr u
    2drop
    false
;

\ Return true if two items are equal.
: structinfo-list-items-eq? ( itm1 itm0 -- bool )

    \ Handle the possibility of integers instead of structs.

    \ Check numeric equality, works for integers and struct addresses.
    2dup =
    if
        2drop true
        \ cr ." exit 1" cr
        exit
    then

    \ Get first word of itm1.
    over get-first-word         \ itm1 itm0, id1 t | f ( could be an integer )
    ifnot
        \ If its an integer, it already failed the numeric test, else I don't know what it is.
        2drop false
        \ cr ." exit 2" cr
        exit
    then

    \ Get first word of itm0.
    over get-first-word         \ itm1 itm0 id1, id0 t | f ( could be an integer )
    ifnot
        \ If its an integer, it already failed the numeric test, else I don't know what it is.
        2drop drop false
        \ cr ." exit 3" cr
        exit
    then

    \ We should be dealing with structs at this point.

    \ Check kind of structs.    \ itm1 itm0 id1 id0
    over =                      \ itm1 itm0 id1 bool
    ifnot
        drop 2drop false
        \ cr ." exit 4" cr
        exit
    then

    \ Check <struct>s-eq?
    structinfo-list-store       \ itm1 itm0 id1 snf-lst
    structinfo-list-find        \ itm1 itm0, snfx t | f
    ifnot
        \ Can't find info on an id.
        2drop false
        \ cr ." exit 5" cr
        exit
    then

    \ Get <struct>s-eq? xt.
    structinfo-get-eq-xt        \ itm1 itm0 eq-xt

    \ Check for noop xt.
    dup [ ' noop ] literal =    \ itm1 itm0 eq-xt bool
    if
        drop 2drop false
        \ cr ." exit 6" cr
        exit
    then

    \ Test the two structs.
    execute                     \ bool
    \ cr ." exit 7" cr
;

\ Return true if an item is in a list, order does not matter.
\ Hopefully, this will work for lists within lists.
: structinfo-list-member? ( item list -- flag )
    \ Check arg.
    assert( tos is-list? )
    \ cr ." structinfo-list-member?: "
    \ over structinfo-list-print-struct
    \ space
    \ dup .struct-list
    \ cr

    foreach                         \ item link data
        \ Look for link item match.
        #2 pick swap                \ item link item link-data

        structinfo-list-items-eq?   \ item link bool
        if
            2drop
            true
            exit
        then
    next-item

    \ Cleanup, return.              \ item
    drop
    false
;

: structinfo-list-print-struct ( stc -- )
    dup get-structinfo              \ lst-link data, snf t | f
    if                              \ lst-link data snf
        \ Print a struct instance.
        structinfo-get-print-xt     \ lst-link data xt
        execute                     \ lst-link
    else                            \ lst-link data
        \ Print a number.
        .
    then
;

\ Given a list that has a token as its first item,
\ check structures to see if it can be turned into a struct.
: structinfo-list-list-to-struct ( lst1 snf-lst0 -- strct t | f )
    \ Check args.
    assert( tos is-structinfo-list? )
    assert( nos is-list? )
    \ cr ." structinfo-list-list-to-struct: start: " .stack cr

    foreach                                         \ lst1 snf-lnk snfx
        dup structinfo-get-valid-list?-xt           \ lst1 snf-lnk snfx is-valid?-xt
        [ ' noop ] literal =                        \ lst1 snf-lnk snfx bool
        if
            drop
        else
            #2 pick                                 \ lst1 snf-lnk snfx lst1
            over structinfo-get-valid-list?-xt      \ lst1 snf-lnk snfx lst1 is-valid?-xt
            execute                                 \ lst1 snf-lnk snfx bool
            if
                #2 pick                             \ lst1 snf-lnk snfx lst1
                over structinfo-get-from-list-xt    \ lst1 snf-lnk snfx lst1 from-list-xt
                execute                             \ lst1 snf-lnk snfx, strct t | f
                if
                    nip nip nip                     \ strct
                    true
                    \ cr ." structinfo-list-list-to-struct: end 1: " .stack cr
                    exit
                else
                    cr ." from list failed?: " #2 pick .struct-list cr
                    drop                            \ lst1 snf-lnk
                then
            else
                drop                                 \ lst1 snf-lnk
            then
        then
    next-item
                    \ lst1
    drop
    false
    \ cr ." structinfo-list-list-to-struct: end 2: " .stack cr
;

\ Given a list that has a token as its first item,
\ check structures to see if it can be turned into a struct.
: structinfo-list-store-list-to-struct ( lst1 -- strct t | f )
    structinfo-list-store           \ lst1 snf-lst
    structinfo-list-list-to-struct
;

' structinfo-list-store-list-to-struct to structinfo-list-store-list-to-struct-xt

\ Return true if two lists of mixed items, and lists, are equal.
\ This is meant to handle mixed type lists, and lists containing lists.
\ Order within a list does matter.
: struct-lists-eq-in-order? ( lst1 lst0 -- bool )
    \ Check args.
    assert( tos is-list? )
    assert( nos is-list? )

    \ Check lengths.
    over list-get-length    \ lst1 lst0 len1
    over list-get-length    \ lst1 lst0 len1 len0
    <>                      \ lst1 lst0 bool
    if
        2drop
        false
        exit
    then

    \ Check each list item.
    list-get-links          \ lst1 lst0-lnk
    swap list-get-links     \ lst0-lnk lst1-lnk

    begin
        ?dup
    while
        \ Check for sub-lists.
        over link-get-data  is-list?        \ lst0-lnk lst1-lnk bool
        if
            dup link-get-data  is-list?     \ lst0-lnk lst1-lnk bool
            if

                over link-get-data          \ lst0-lnk lst1-lnk itm0
                over link-get-data          \ lst0-lnk lst1-lnk itm0 itm1
                recurse                     \ lst0-lnk lst1-lnk bool
                ifnot
                    2drop
                    false
                    exit
                then
            else
                \ List and non-list.
                2drop
                false
                exit
            then
        else
            over link-get-data          \ lst0-lnk lst1-lnk itm0
            over link-get-data          \ lst0-lnk lst1-lnk itm0 itm1
            structinfo-list-items-eq?   \ lst0-lnk lst1-lnk bool
            ifnot
                2drop
                false
                exit
            then
        then

        link-get-next swap
        link-get-next swap
    repeat
                            \ lst0-lnk
    drop
    true
;

\ If both args are lists, recursively call to struct-lists-eq-any-order?
: struct-lists-eq-any-order2? ( lst1 lst0 -- bool )
    \ Check args.
    dup is-list?
    ifnot
        2drop
        false
        exit
    then

    over is-list?
    ifnot
        2drop
        false
        exit
    then

    struct-lists-eq-any-order?-xt execute
;

\ Return true if an item is a member of a list.
\ This is meant to handle mixed type lists, and lists containing lists.
: struct-list-member? ( item list -- flag )
    \ Check arg.
    assert( tos is-list? )

    list-get-links                                  \ item link
    begin
        ?dup
    while                                           \ item link
        dup link-get-data                           \ item link link-data
        #2 pick swap                                \ item link item link-data

        dup is-struct?-xt execute                   \ item link item link-data bool
        if
            over is-struct?-xt execute              \ item link item link-data bool
            if
                \ Both are structs.

                \ Check if they are the same struct.
                over struct-get-id                  \ item link item link-data id
                over struct-get-id                  \ item link item link-data id id
                =                                   \ item link item link-data bool
                if
                    \ They are the same struct types.
                    dup is-list?                    \ item link item link-data bool
                    if
                        struct-lists-eq-any-order2?     \ item link bool
                        if
                            2drop
                            true
                            exit
                        then
                    else
                        dup struct-get-id              \ item link item link-data id
                        structinfo-list-store           \ item link item link-data id snf-lst

                        structinfo-list-find            \ item link item link-data, snfx t | f
                        if
                            structinfo-get-eq-xt        \ item link item link-data xt
                            dup [ ' noop ] literal =    \ item link item link-data xt bool
                            if
                                2drop drop              \ item link
                            else
                                execute                 \ item link bool
                                if
                                    2drop
                                    true
                                    exit
                                then
                            then
                        else
                            2drop                       \ item link
                        then
                    then
                else
                    \ They are not the same struct types.
                    2drop                           \ item link
                then
            else
                \ One is a struct, one is not.
                2drop                               \ item link
            then
        else
            over is-struct?                         \ item link item link-data bool
            if
                \ One is a struct, one is not.
                2drop                               \ item link
            else
                \ None are a struct.
                =                                   \ item link bool
                if
                    2drop
                    true
                    exit
                then
            then
        then

        link-get-next                               \ item link-next
    repeat

    \ Cleanup, return.                              \ item
    drop
    false
;

\ Return true if two lists of mixed items, and lists, are equal.
\ This is meant to handle mixed type lists, and lists containing lists.
\ Order within a list does not matter.
: struct-lists-eq-any-order? ( lst1 lst0 -- bool )
    \ Check args.
    assert( tos is-list? )
    assert( nos is-list? )

    \ Check lengths.
    over list-get-length    \ lst1 lst0 len1
    over list-get-length    \ lst1 lst0 len1 len0
    <>                      \ lst1 lst0 bool
    if
        2drop
        false
        exit
    then

    \ Check each list item.
    list-get-links          \ lst1 lst0-lnk
    over list-get-links     \ lst1 lst0-lnk lst1-lnk

    begin
        ?dup
    while
        \ Check for sub-lists.
        over link-get-data                              \ lst1 lst0-lnk lst1-lnk itm0
        #3 pick                                         \ lst1 lst0-lnk lst1-lnk itm0 lst1
        struct-list-member?                             \ lst1 lst0-lnk lst1-lnk bool
        ifnot
            2drop drop
            false
            exit
        then

        link-get-next swap
        link-get-next swap
    repeat
                            \ lst1 lst0-lnk
    2drop
    true
;

' struct-lists-eq-any-order? to struct-lists-eq-any-order?-xt

