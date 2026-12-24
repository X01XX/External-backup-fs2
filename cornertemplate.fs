
\ Implement a struct, and functions, for a corner template, which may
\ be a superset of an actual corner.
\
\ With two partial corner clusters, one could be chosen to
\ fill out a corner template cluster, replacing the two partial corner clusters
\ with one complete corner cluster.

#17317 constant cornertemplate-struct-id
    #4 constant cornertemplate-struct-number-cells

\ Struct fields
0                                               constant cornertemplate-header-disp             \ 16-bits [0] struct id [1] use count
cornertemplate-header-disp              cell+   constant cornertemplate-defining-region-disp    \ A defining region.
cornertemplate-defining-region-disp     cell+   constant cornertemplate-congruent-regions-disp  \ Defining parts of a defining region, congruent with defining parts
                                                                                                \ of an adjacent defining region.
                                                                                                \ A region-list, with a common intersection.
cornertemplate-congruent-regions-disp   cell+   constant cornertemplate-intersection-disp       \ A region that is a common intersection of multiple congruent regions.

0 value cornertemplate-mma \ Storage for cornertemplate mma instance.

\ Init cornertemplate mma, return an address of allocated memory.
: cornertemplate-mma-init ( num-items -- ) \ sets cornertemplate-mma.
    dup 1 <
    abort" cornertemplate-mma-init: Invalid number of items."

    cr ." Initializing CornerTemplate store."
    cornertemplate-struct-number-cells swap mma-new to cornertemplate-mma
;

\ Check if tos is an allocated cornertemplate.
: is-cornertemplate? ( tos -- bool )
    \ Check arg type.
    dup cornertemplate-mma mma-is-item? \ tos bool
    if
        \ Check for use after deallocation.
        struct-get-id
        0<>                             \ bool
    else
        drop
        false                           \ f
    then
;

\ Return true if the passed list could be a ct list.
: is-cornertemplate-list? ( tos -- bool )
    dup is-list?            \ tos bool
    ifnot
        drop
        false
        \ cr ." is-cornertemplate-list?: exit 1" cr
        exit
    then

    dup list-is-empty?      \ tos bool
    if
        drop
        true
        \ cr ." is-cornertemplate-list?: exit 2" cr
        exit
    then

    list-get-links          \ link
    link-get-data           \ data
    is-cornertemplate?      \ bool
    \ cr ." is-cornertemplate-list?: end: " dup .bool cr
;

\ Start accessors.

\ Return the intersection field from a cornertemplate instance.
: cornertemplate-get-intersection ( ct0 -- reg )
    \ Check arg.
    assert( tos is-cornertemplate? )

    cornertemplate-intersection-disp +  \ Add offset.
    @                                   \ Fetch the field.
;

\ Set the intersection field from a cornertemplate instance, use only in this file.
: _cornertemplate-set-intersection ( reg1 ct0 -- )
    \ Check args.
    assert( tos is-cornertemplate? )
    assert( nos is-region? )
    assert( tos cornertemplate-intersection-disp + @ 0= )

    \ Store list
    cornertemplate-intersection-disp +  \ Add offset.
    !struct                             \ Set the field.
;

\ Return the congruent regions field from a cornertemplate instance.
: cornertemplate-get-congruent-regions ( ct0 -- reg-lst )
    \ Check arg.
    assert( tos is-cornertemplate? )

    cornertemplate-congruent-regions-disp + \ Add offset.
    @                                       \ Fetch the field.
;

\ Set the congruent regions field from a cornertemplate instance, use only in this file.
: _cornertemplate-set-congruent-regions ( reg-lst1 ct0 -- )
    \ Check args.
    assert( tos is-cornertemplate? )
    assert( nos is-region-list? )
    assert( tos cornertemplate-congruent-regions-disp + @ 0= )

    \ Store list
    cornertemplate-congruent-regions-disp + \ Add offset.
    !struct                                 \ Set the field.
;

\ Return the defining region field from a cornertemplate instance.
: cornertemplate-get-defining-region ( ct0 -- reg )
    \ Check arg.
    assert( tos is-cornertemplate? )

    cornertemplate-defining-region-disp +   \ Add offset.
    @                                       \ Fetch the field.
;

\ Set the defining region field from a cornertemplate instance, use only in this file.
: _cornertemplate-set-defining-region ( reg1 ct0 -- )
    \ Check args.
    assert( tos is-cornertemplate? )
    assert( nos is-region? )
    assert( tos cornertemplate-defining-region-disp + @ 0= )

    \ Store list
    cornertemplate-defining-region-disp +   \ Add offset.
    !struct                                 \ Set the field.
;

\ End accessors.

\ Allocate a new cornertemplate, field values will be zero.
: cornertemplate-allocate ( -- ct )
    cornertemplate-struct-id cornertemplate-mma \ id mma
    struct-allocate                             \ ct
;

\ Create a cornertemplate from a region and region-list.
: cornertemplate-new ( reg-lst2 int-reg1 def-reg0 -- ct t | f )
    \ Check args.
    assert( tos is-region? )
    assert( nos is-region? )
    assert( 3os is-region-list? )

    #2 pick region-list-common-intersection \ reg-lst2 int-reg1 def-reg0, int' t | f
    ifnot
        2drop
        false
        exit
    then

    #2 pick over regions-eq?                \ reg-lst2 int-reg1 def-reg0, int' bool
    swap region-deallocate                  \ reg-lst2 int-reg1 def-reg0 bool
    ifnot
        2drop
        false
        exit
    then

    \ Allocate instance.
    cornertemplate-allocate                     \ reg-lst2 int-reg1 def-reg0 ct

    \ Store fields.
    tuck _cornertemplate-set-defining-region    \ reg-lst2 int-reg1 ct
    tuck _cornertemplate-set-intersection       \ reg-lst2 ct
    tuck _cornertemplate-set-congruent-regions  \ ct
    true
;

\ Print a cornertemplate instance.
: .cornertemplate ( ct0 -- )
    \ Check arg.
    assert( tos is-cornertemplate? )

    ." (ct "
    dup cornertemplate-get-defining-region .region
    dup cornertemplate-get-intersection space .region
    cornertemplate-get-congruent-regions space .region-list
    ." )"
;

\ Deallocate the given cornertemplate, if its use count is 1 or 0.
: cornertemplate-deallocate ( ct0 -- )
    \ Check arg type, and double deallocation.
    assert( tos is-cornertemplate? )

    dup struct-get-use-count                \ ct0 count
    dup 0< abort" invalid use count"

    #2 <
    if
        \ Deallocate fields.
        dup cornertemplate-get-defining-region
        region-deallocate

        dup cornertemplate-get-intersection \ ct0 ct-lst
        region-deallocate

        dup cornertemplate-get-congruent-regions      \ ct0 ct-lst
        region-list-deallocate

        \ Deallocate instance.
        cornertemplate-mma mma-deallocate
    else
        struct-dec-use-count
    then
;

\ Deallocate a cornertemplate list.
: cornertemplate-list-deallocate ( crntmpl-lst -- )
    \ Check arg.
    assert( tos is-cornertemplate-list? )

    dup struct-get-use-count                    \ crntmpl-lst uc
    #2 < if
        [ ' cornertemplate-deallocate ] literal over     \ crntmpl-lst xt crntmpl-lst
        list-apply                              \ Deallocate cornertemplate instances in the list.

        list-deallocate                         \ Deallocate list and links.
    else
        struct-dec-use-count
    then
;

\ Return a list of cornerteplates connected to a given cornertemplate,
\ by having adjacent intersections.
: cornertemplate-list-connections ( crntmpl1 crntmpl-lst0 -- crntmpl-lst t | f )
    \ Check args.
    assert( tos is-cornertemplate-list? )
    assert( nos is-cornertemplate? )
    \ cr ." cornertemplate-list-connections: start: " over .cornertemplate space dup .struct-list cr
    \ Init return list.
    list-new -rot                       \ crntmpl-lst crntmpl1 crntmpl-lst0

    foreach                             \ crntmpl-lst crntmpl1 crntmpl-lnk crntmpl-x
        cornertemplate-get-intersection \ crntmpl-lst crntmpl1 crntmpl-lnk crnint-x
        #2 pick                         \ crntmpl-lst crntmpl1 crntmpl-lnk crnint-x crntmpl1
        cornertemplate-get-intersection \ crntmpl-lst crntmpl1 crntmpl-lnk crnint-x crnint1
        2dup regions-adjacent? -rot     \ crntmpl-lst crntmpl1 crntmpl-lnk bool crnint-x crnint1
        regions-intersect?              \ crntmpl-lst crntmpl1 crntmpl-lnk bool bool
        or                              \ crntmpl-lst crntmpl1 crntmpl-lnk bool
        if
            \ Get other cornertemplate.
            dup link-get-data           \ crntmpl-lst crntmpl1 crntmpl-lnk crntmpl-x

            \ Store cornertemplate.
            #3 pick                     \ crntmpl-lst crntmpl1 crntmpl-lnk crntmpl-x crntmpl-lst
            list-push-struct            \ crntmpl-lst crntmpl1 crntmpl-lnk
        then
    next-item
                                        \ crntmpl-lst crntmpl1
    drop
    \ cr ." cornertemplate-list-connections: end: " dup .struct-list cr
    check-list-return
;

\ Append nos cornertemplate list to the tos cornertemplate list end, no duplicates.
: cornertemplate-list-append-end-noeq (  crntmpl-lst1  crntmpl-lst0 -- )
    \ Check args.
    assert( tos is-cornertemplate-list? )
    assert( nos is-cornertemplate-list? )

    swap                                        \ crntmpl-lst0 crntmpl-lst1
    list-get-links                              \ crntmpl-lst0 crntmpl-lnk1
    begin
        ?dup
    while
        [ ' = ] literal                         \ crntmpl-lst0 crntmpl-lnk1 xt
        over link-get-data                      \ crntmpl-lst0 crntmpl-lnk1 xt crntmplx
        #3 pick                                 \ crntmpl-lst0 crntmpl-lnk1 xt crntmplx crntmpl-lst0
        list-member?                            \ crntmpl-lst0 crntmpl-lnk1 bool
        ifnot
            dup link-get-data                   \ crntmpl-lst0 crntmpl-lnk1 crntmplx
            #2 pick                             \ crntmpl-lst0 crntmpl-lnk1 crntmplx crntmpl-lst0
            list-push-end-struct                \ crntmpl-lst0 crntmpl-lnk1 bool
        then

        link-get-next
    repeat
                                                \  crntmpl-lst0
    drop
;

\ Check if a list could be a cornertemplate definintion.
: cornertemplate-list-definition? ( lst -- bool )
    \ Check arg.
    assert( tos is-list? )
    \ cr ." cornertemplate-list-definition?: start: " dup .struct-list cr

    \ Check list length.
    dup list-get-length #4 =
    ifnot
        drop false
        \ cr ." cornertemplate-list-definition?: exit 1: false" cr
        exit
    then

    \ Check hint token.
    dup list-get-first-item             \ lst first
    is-token?
    ifnot
        drop false
        \ cr ." cornertemplate-list-definition?: exit 2: false" cr
        exit
    then

    s" ct"                              \ lst c-addr u
    #2 pick list-get-first-item         \ lst c-addr u first
    token-eq-string                     \ lst bool
    ifnot
        drop false
        \ cr ." cornertemplate-list-definition?: exit 3: false" cr
        exit
    then

    \ Check intersection region.
    dup list-get-second-item            \ lst second
    is-region?
    ifnot
        drop false
        \ cr ." cornertemplate-list-definition?: exit 4: false" cr
        exit
    then

    \ Check defining region.
    dup list-get-third-item             \ lst third
    is-region?
    ifnot
        drop false
        \ cr ." cornertemplate-list-definition?: exit 5: false" cr
        exit
    then

    \ Check congruent regions.
    dup list-get-fourth-item            \ lst fourth
    is-region-list?
    ifnot
        drop false
        \ cr ." cornertemplate-list-definition?: exit 6: false" cr
        exit
    then

    \ Check regions have a common intersection, equal to the given intersection.
    dup list-get-fourth-item            \ lst fourth
    region-list-common-intersection     \ lst, int' t | f
    if
        over list-get-second-item       \ lst int' ct-reg
        over regions-eq?                \ lst int' bool
        swap region-deallocate          \ lst bool
        ifnot
            drop false
            \ cr ." cornertemplate-list-definition?: exit 7: false" cr
            exit
        then
    else
        drop false
        \ cr ." cornertemplate-list-definition?: exit 8: false" cr
        exit
    then

    drop
    true
    \ cr ." cornertemplate-list-definition?: end: true" cr
;

\ Return a cornertemplate from a list.
: cornertemplate-from-list ( lst -- crn t | f)
    \ Check arg.
    assert( tos is-list? )
    \ cr ." cornertemplate-from-list: start: " dup .struct-list cr

    dup cornertemplate-list-definition?     \ lst bool
    ifnot
        drop false exit
    then

    \ Allocate new cornertemplate.
    dup list-get-fourth-item                \ lst reg-lst
    swap dup list-get-second-item               \ reg-lst int-reg
    swap list-get-third-item                \ reg-lst int-reg def-reg
    cornertemplate-new                      \ crn t | f

    \ cr ." cornertemplate-from-list: end: " dup if over .cornertemplate else ." cornertemplate-new failed?" then cr
;
\ Return a cornertemplate from a string.
\ Like (ct r0011  (r0x11 r00x1))
: cornertemplate-from-string ( str-addr str-n -- crn t | f )
    \ cr ." cornertemplate-from-string: start: " 2dup type cr

    \ Convert string to list.
    list-from-string-xt execute             \ lst t | f
    ifnot
        false
        \ cr ." cornertemplate-from-string: exit 1: false" cr
        exit
    then

    dup list-get-length 1 <>
    if
        struct-list-deallocate
        false
        \ cr ." cornertemplate-from-string: exit 2: false" cr
        exit
    then
                                            \ lst
    dup list-get-first-item                 \ lst itm
    is-cornertemplate?                           \ lst bool
    if
        dup list-pop-struct                 \ lst itm
        invert abort" pop faled?"
        swap list-deallocate                \ itm
        true
    else
        struct-list-deallocate
        false
    then
    \ cr ." cornertemplate-from-string: end: " dup .bool cr
;

\ Return a cornertemplate from a string, or abort.
: cornertemplate-from-string-a ( str-addr str-n -- regc )
    cornertemplate-from-string    \ regc t | f
    false? abort" cornertemplate-from-string failed?"
;

\ Return true if a state is in any cornertemplate intersection region of a corner template list.
: cornertemplate-list-state-in-any-intersection? ( sta1 crntmpl-lst0 -- bool )
    \ Check args.
    assert( tos is-cornertemplate-list? )
    assert( nos is-state? )

    foreach                             \ sta1 crntmpl-lnk crntmpl-x
        cornertemplate-get-intersection \ sta1 crntmpl-lnk int-x
        #2 pick swap                    \ sta1 crntmpl-lnk sta1 int-x
        region-superset-of-state?       \ sta1 crntmpl-lnk bool
        if
            2drop
            true
            exit
        then
    next-item
                                        \ sta
    drop
    false
;

: cornertemplate-list-adjacent-intersections ( sta1 crntmpl-lst0 -- sta-lst t | f )
    \ Check args.
    assert( tos is-cornertemplate-list? )
    assert( nos is-state? )
    \ cr ." cornertemplate-list-adjacent-intersections: start: " over .state space dup .struct-list cr

    \ Init return list.
    list-new -rot                       \ ret-lst sta1 crntmpl-lst0
    foreach                             \ ret-lst sta1 crntmpl-lnk crntmpl-x
        \ Check if the given state is adjacent to the cornertemplate intersection region.
        cornertemplate-get-defining-region \ ret-lst sta1 crntmpl-lnk ireg
        #2 pick swap                    \ ret-lst sta1 crntmpl-lnk sta1 ireg
        region-xor-state                \ ret-lst sta1 crntmpl-lnk msk'
        dup mask-only-one-bit?          \ ret-lst sta1 crntmpl-lnk msk' bool
        if
            \ Calc adjacent state within the region.
            dup                         \ ret-lst sta1 crntmpl-lnk msk' msk'
            #3 pick                     \ ret-lst sta1 crntmpl-lnk msk' msk' sta1
            state-xor-mask              \ ret-lst sta1 crntmpl-lnk msk' sta2

            \ Store the state to return.
            #4 pick                     \ ret-lst sta1 crntmpl-lnk msk' sta2 ret-lst
            list-push-end-struct        \ ret-lst sta1 crntmpl-lnk msk'
        then
        mask-deallocate                 \ ret-lst sta1 crntmpl-lnk
    next-item
                                        \ ret-lst sta1
    drop
    \ cr ." cornertemplate-list-adjacent-intersections: end: " dup .state-list cr
;

\ Return a corner anchor list, given a state that is in one cornertemplate intersection,
\ of a corner template list-of-lists.
\ This allows seeking needed samples to assemble a minimun corner/sample list, from a possibly
\ non-optimal aggregation of corners that are partly the result of chance.
: cornertemplate-list-predict-all-states ( sta1 crntmpl-lst0 -- sta-lst t | f )
    \ Check args.
    assert( tos is-cornertemplate-list? )
    assert( nos is-state? )

    2dup cornertemplate-list-state-in-any-intersection?
    ifnot
        2drop
        false
        exit
    then

    \ Start state list.
    swap                    \ crntmpl-lst0 sta1
    list-new                \ crntmpl-lst0 sta1 sta-lst
    tuck list-push-struct   \ crntmpl-lst0 sta-lst

    \ Fill list with additional potential anchors.
    dup
    foreach                                         \ crntmpl-lst0 sta-lst sta-lnk stax
        #3 pick                                     \ crntmpl-lst0 sta-lst sta-lnk stax crntmpl-lst0
        cornertemplate-list-adjacent-intersections  \ crntmpl-lst0 sta-lst sta-lnk, sta-lst2'
        dup                                         \ crntmpl-lst0 sta-lst sta-lnk sta-lst2' sta-lst2'
        #3 pick                                     \ crntmpl-lst0 sta-lst sta-lnk sta-lst2' sta-lst2' sta-lst
        state-list-append-end-nodups                \ crntmpl-lst0 sta-lst sta-lnk sta-lst2'
        state-list-deallocate                       \ crntmpl-lst0 sta-lst sta-lnk
    next-item
                                                    \ crntmpl-lst0 sta-lst

    \ Verify all states cover all templates.
    over
    foreach                                         \ crntmpl-lst0 sta-lst crntmpl-lnk crntmpl
        cornertemplate-get-intersection             \ crntmpl-lst0 sta-lst crntmpl-lnk reg
        #2 pick                                     \ crntmpl-lst0 sta-lst crntmpl-lnk reg sta-lst
        state-list-none-in-region?                  \ crntmpl-lst0 sta-lst crntmpl-lnk bool
        if
            drop                                    \ crntmpl-lst0 sta-lst
            state-list-deallocate                   \ crntmpl-lst0
            drop
            false
            exit
        then
    next-item

    nip
    true
;

\ Return true if a state could be an anchor for any cornertemplate in a list.
: cornertemplate-list-state-is-anchor? ( sta1 crntmpl-lst0 -- bool )
    \ Check args.
    assert( tos is-cornertemplate-list? )
    assert( nos is-state? )

    foreach                             \ sta1 crntmpl-lnk crntmpl-x
        cornertemplate-get-intersection \ sta1 crntmpl-lnk int-x
        #2 pick swap                    \ sta1 crntmpl-lnk sta1 int-x
        region-superset-of-state?       \ sta1 crntmpl-lnk bool
        if
            2drop
            true
            exit
        then
    next-item
                                        \ sta1
    drop
    false
;

\ Print a cornertemplate-list
: .cornertemplate-list ( ct-lst0 -- )
    \ Check arg.
    assert( tos is-cornertemplate-list? )

    [ ' .cornertemplate ] literal swap .list
;

\ Return corner from a state that is a subset of a cornertemplate region.
: cornertemplate-corner-from-state ( sta1 crntmpl0 -- crn t | f )
    \ Check args.
    assert( tos is-cornertemplate? )
    assert( nos is-state? )
    \ cr ." cornertemplate-corner-from-state: start" cr

    2dup cornertemplate-get-intersection    \ sta1 crntmpl0 sta1 reg
    region-superset-of-state?               \ sta1 crntmpl0 bool
    if
        cornertemplate-get-defining-region  \ sta1 def-reg
        corner-new                          \ crn t | f
    else
        2drop
        false
        \ cr ." cornertemplate-corner-from-state: exit 1" cr
    then

    \ cr ." cornertemplate-corner-from-state: end" cr
;

\ Returna corner list from a state list and a corner template.
: cornertemplate-corners-from-states ( sta-lst1 crntmpl0 -- crn-lst t | f )
    \ Check args.
    assert( tos is-cornertemplate? )
    assert( nos is-state-list? )
    \ cr ." cornertemplate-corners-from-states : start" cr

    \ Init return list.
    list-new -rot                           \ ret-lst sta-lst1 crntmpl0

    swap                                    \ ret-lst crntmpl0 sta-lst1
    foreach                                 \ ret-lst crntmpl0 sta-lnk sta-x
        #2 pick                             \ ret-lst crntmpl0 sta-lnk sta-x crntmpl0
        cornertemplate-corner-from-state    \ ret-lst crntmpl0 sta-lnk, crn t | f
        if
            #3 pick                         \ ret-lst crntmpl0 sta-lnk crn ret-lst
            list-push-struct                \ ret-lst crntmpl0 sta-lnk
        then
    next-item
                                            \ ret-lst crntmpl0
    drop

    check-list-return
    \ cr ." cornertemplate-corners-from-states : end" cr
;

: cornertemplate-list-corners-from-states ( sta-lst1 crntmpl-lst0 -- crn-lst t | f )
    \ Check args.
    assert( tos is-cornertemplate-list? )
    assert( nos is-state-list? )
    \ cr ." cornertemplate-list-corners-from-states: start" cr

    \ Init return list.
    list-new -rot                               \ ret-lst sta-lst1 crntmpl-lst0

    foreach                                     \ ret-lst sta-lst1 crntmpl-lnk crntmpl-x
        #2 pick swap                            \ ret-lst sta-lst1 crntmpl-lnk sta-lst1 crntmpl-x
        cornertemplate-corners-from-states      \ ret-lst sta-lst1 crntmpl-lnk, crn-lst' t | f
        if
            \ Store the corners.
            dup                                 \ ret-lst sta-lst1 crntmpl-lnk crn-lst' crn-lst'
            #4 pick                             \ ret-lst sta-lst1 crntmpl-lnk crn-lst' crn-lst' ret-lst
            list-append-struct                  \ ret-lst sta-lst1 crntmpl-lnk cn-lst'

            corner-list-deallocate              \ ret-lst sta-lst1 crntmpl-lnk
        else
            2drop
            corner-list-deallocate
            false
            \ cr ." cornertemplate-list-corners-from-states: exit 1" cr
            exit
        then
    next-item
                                                \ ret-lst sta-lst1
    drop
    check-list-return
    \ cr ." cornertemplate-list-corners-from-states: end" cr
;
