\ Implement an Action struct and functions.

#29717 constant action-struct-id
   #12 constant action-struct-number-cells

\ Struct fields
0                                       constant action-header-disp             \ 16 bits, [0] Struct id, [1] Use count [2] Number bits ( 8 bits )
                                                                                \ Action instance ID ( 8 bits ) [3] Domain instance ID ( 8 bits )
                                                                                \ flags ( 8 one-bit flags, initially zero ).

action-header-disp              cell+   constant action-max-region-disp         \ Maximum region.

action-max-region-disp          cell+   constant action-squares-disp            \ A square list.

action-squares-disp             cell+   constant action-adj-pairs-disp          \ A region list.
                                                                                \ Adjacent, incompatible, states, define the regions.

action-adj-pairs-disp           cell+   constant action-adj-regions-disp        \ A region list.
                                                                                \ By calculating ~A + ~B from adj pairs.

action-adj-regions-disp         cell+   constant action-nadj-pairs-disp         \ A region list.
                                                                                \ Not Adjacent, Incompatible, states, define the regions.
                                                                                \ Both states of a region are within at least one region
                                                                                \ in action-ai-regions.

action-nadj-pairs-disp          cell+   constant action-nadj-regions-disp       \ A region list.
                                                                                \ By calculating ~A + ~B from nadj pairs.

action-nadj-regions-disp        cell+   constant action-possible-regions-disp   \ A region list.
                                                                                \ By intersecting action-ai-regions and action-nai-regions

action-possible-regions-disp    cell+   constant action-defining-regions-disp   \ A list of possible regions that are defining regions.
                                                                                \ Developed from square states that are only in one region,
                                                                                \ instead of doing a lot of region subtractions.

action-defining-regions-disp    cell+   constant action-corner-clusters-disp    \ A list of corner clusters, a list of lists of corners.
action-corner-clusters-disp     cell+   constant action-groups-disp             \ A group list.

action-groups-disp              cell+   constant action-function-disp           \ A function to run to get a sample for a state.


0 value action-mma \ Storage for action mma instance.

\ Init action mma, return the addr of allocated memory.
: action-mma-init ( num-items -- ) \ sets action-mma.
    dup 1 <
    abort" action-mma-init: Invalid number of items."

    cr ." Initializing Action store."
    action-struct-number-cells swap mma-new to action-mma
;

\ Check if tos is an allocated action.
: is-action? ( addr -- bool )
    dup action-mma mma-is-item? \ addr bool
    if
        struct-get-id
        action-struct-id =      \ bool
    else
        drop
        false                   \ f
    then
;

' is-action? to is-action?-xt

\ Start accessors.

\ Return the action domain id.
: action-get-dom-inst-id ( act0 -- id )
    \ Check arg.
    assert( tos is-action? )

    6c@                 \ Fetch the field.
;

\ Set the action domain id.
: _action-set-dom-inst-id ( id1 act0 -- )
    6c!
;

\ Get the action id.
: action-get-inst-id ( act0 -- id )
    \ Check arg.
    assert( tos is-action? )

    5c@
;

' action-get-inst-id to action-get-inst-id-xt

\ Set the action id.
: action-set-inst-id ( id act0 -- )
    5c!
;

\ Return the action flags.
: action-get-flags ( act0 -- char )
    \ Check arg.
    assert( tos is-action? )

    7c@                 \ Fetch the field.
;

\ Set the action flags.
: _action-set-flags ( char1 act0 -- )
    7c!
;

\ Return the maximum region from an action instance.
: action-get-max-region ( act0 -- max-reg )
    \ Check arg.
    assert( tos is-action? )

    action-max-region-disp +    \ Add offset.
    @                           \ Fetch the field.
;

\ Set the maximum region of an action instance.
: _action-set-max-region ( max-reg1 act0 -- )
    \ Check args.
    assert( tos is-action? )
    assert( nos is-region? )

    action-max-region-disp +    \ Add offset.
    !struct                     \ Set the field.
;

\ Return the square-list from an action instance.
: action-get-squares ( act0 -- sqr-lst )
    \ Check arg.
    assert( tos is-action? )

    action-squares-disp +   \ Add offset.
    @                       \ Fetch the field.
;

\ Set the square-list of an action instance, use only in this file.
: _action-set-squares ( sqr-lst1 act0 -- )
    \ Check args.
    assert( tos is-action? )
    assert( nos is-square-list? )

    action-squares-disp +   \ Add offset.
    !struct                 \ Set the field.
;

\ Return the adjacent incompatible pairs list from an action instance.
: action-get-adj-pairs ( act0 -- reg-lst )
    \ Check arg.
    assert( tos is-action? )

    action-adj-pairs-disp + \ Add offset.
    @                       \ Fetch the field.
;

\ Set the adjacent incompatible pairs list of an action instance, use only in this file.
: _action-set-adj-pairs ( reg-lst1 act0 -- )
    \ Check args.
    assert( tos is-action? )
    assert( nos is-region-list? )

    action-adj-pairs-disp + \ Add offset.
    !struct                 \ Set the field.
;

\ Return the non-adjacent incompatible pairs list from an action instance.
: action-get-nadj-pairs ( act0 -- reg-lst )
    \ Check arg.
    assert( tos is-action? )

    action-nadj-pairs-disp + \ Add offset.
    @                       \ Fetch the field.
;

\ Set the non-adjacent incompatible pairs list of an action instance, use only in this file.
: _action-set-nadj-pairs ( reg-lst1 act0 -- )
    \ Check args.
    assert( tos is-action? )
    assert( nos is-region-list? )

    action-nadj-pairs-disp + \ Add offset.
    !struct                 \ Set the field.
;

\ Return the adjacent regions list from an action instance.
: action-get-adj-regions ( act0 -- reg-lst )
    \ Check arg.
    assert( tos is-action? )

    action-adj-regions-disp +   \ Add offset.
    @                           \ Fetch the field.
;

\ Set the adjacent regions list of an action instance, use only in this file.
: _action-set-adj-regions ( reg-lst1 act0 -- )
    \ Check args.
    assert( tos is-action? )
    assert( nos is-region-list? )

    action-adj-regions-disp +   \ Add offset.
    !struct                     \ Set the field.
;

\ Return the non-adjacent regions list from an action instance.
: action-get-nadj-regions ( act0 -- reg-lst )
    \ Check arg.
    assert( tos is-action? )

    action-nadj-regions-disp +  \ Add offset.
    @                           \ Fetch the field.
;

\ Set the nnon-adjacent regions list of an action instance, use only in this file.
: _action-set-nadj-regions ( reg-lst1 act0 -- )
    \ Check args.
    assert( tos is-action? )
    assert( nos is-region-list? )

    action-nadj-regions-disp +  \ Add offset.
    !struct                     \ Set the field.
;

\ Return the possible-regions list from an action instance.
: action-get-possible-regions ( act0 -- reg-lst )
    \ Check arg.
    assert( tos is-action? )

    action-possible-regions-disp +  \ Add offset.
    @                               \ Fetch the field.
;

\ Set the possible-regions list of an action instance, use only in this file.
: _action-set-possible-regions ( reg-lst1 act0 -- )
    \ Check args.
    assert( tos is-action? )
    assert( nos is-region-list? )

    action-possible-regions-disp +  \ Add offset.
    !struct                         \ Set the field.
;

\ Return the defining-regions list from an action instance.
: action-get-defining-regions ( act0 -- reg-lst )
    \ Check arg.
    assert( tos is-action? )

    action-defining-regions-disp +  \ Add offset.
    @                               \ Fetch the field.
;

\ Set the defining-regions list of an action instance, use only in this file.
: _action-set-defining-regions ( reg-lst1 act0 -- )
    \ Check args.
    assert( tos is-action? )
    assert( nos is-region-list? )

    action-defining-regions-disp +  \ Add offset.
    !struct                         \ Set the field.
;

\ Return the group-list from an action instance.
: action-get-groups ( act0 -- grp-lst )
    \ Check arg.
    assert( tos is-action? )

    action-groups-disp +    \ Add offset.
    @                       \ Fetch the field.
;

\ Set the group-list of an action instance, use only in this file.
: _action-set-groups ( grp-lst1 act0 -- )
    \ Check args.
    assert( tos is-action? )
    assert( nos is-group-list? )

    action-groups-disp +    \ Add offset.
    !struct                 \ Set the field.
;

\ Return the function xt that implements the action.
: action-get-function ( act0 -- xt )
    \ Check arg.
    assert( tos is-action? )

    action-function-disp +  \ Add offset.
    @                       \ Fetch the field.
;

\ Set the function xt that implements an action.
: _action-set-function ( xt act0 -- )
    \ Check args.
    assert( tos is-action? )

    action-function-disp +  \ Add offset.
    !                       \ Set the field.
;

\ Return the corner-cluster-list from an action instance.
: action-get-corner-clusters ( act0 -- crn-lol )
    \ Check arg.
    assert( tos is-action? )

    action-corner-clusters-disp +   \ Add offset.
    @                               \ Fetch the field.
;

\ Set the corner-cluster-list of an action instance, use only in this file.
: _action-set-corner-clusters ( crn-lol1 act0 -- )
    \ Check args.
    \ cr ." _action-set-corner-clusters: start: " .stack cr
    assert( tos is-action? )
    assert( nos is-corner-lol? )

    action-corner-clusters-disp +   \ Add offset.
    !struct                         \ Set the field.
;

\ Return the delete excess data flag.
: action-get-delete-excess-data-flag ( act0 -- bool )
    \ Check arg.
    assert( tos is-action? )

    action-get-flags        \ char
    %10000000 and           \ 128 or 0

    if
        true
    else
        false
    then
    \ cr ." action-get-delete-excess-data-flag: " dup .bool cr
;

: _action-set-delete-excess-data-flag ( bool act0 -- )
    \ Check arg.
    assert( tos is-action? )
    assert( nos is-bool? )
    \ cr ." _action-set-delete-excess-data-flag: " over .bool cr

    dup action-get-flags        \ bool act0 char

    rot                         \ act0 char bool

    if
        %10000000 or
    else
        %01111111 and
    then

    swap                        \ char act0
    _action-set-flags
;

\ End accessors

\ Start update functions.

\ Update possible regions from adjacent incompatible pairs.
: _action-update-adj-regions ( reg-lst1 act0 -- )
    \ Check args.
    assert( tos is-action? )
    assert( nos is-region-list? )
    \ cr ." _action-update-adj-regions: " over .region-list cr

    dup action-get-adj-regions          \ reg-lst1 act0 pos-regs
    -rot                                \ pos-regs reg-lst1 act0
    _action-set-adj-regions             \ pos-regs
    region-list-deallocate
;

\ Update possible regions from non-adjacent incompatible pairs.
: _action-update-nadj-regions ( reg-lst1 act0 -- )
    \ Check args.
    assert( tos is-action? )
    assert( nos is-region-list? )
    \ cr ." _action-update-nadj-regions: " over .region-list cr

    dup action-get-nadj-regions         \ reg-lst1 act0 pos-regs
    -rot                                \ pos-regs reg-lst1 act0
    _action-set-nadj-regions            \ pos-regs
    region-list-deallocate
;

\ Update the possible-regions list of an action instance, use only in this file.
: _action-update-possible-regions ( reg-lst1 act0 -- )
    \ Check args.
    assert( tos is-action? )
    assert( nos is-region-list? )
    \ cr ." _action-update-possible-regions " over .region-list cr

    dup action-get-possible-regions     \ reg-lst1 act0 pos-regs

    \ Check difference with old list.
    [ ' regions-eq? ] literal           \ reg-lst1 act0 pos-regs xt
    over                                \ reg-lst1 act0 pos-regs xt pos-regs
    #4 pick                             \ reg-lst1 act0 pos-regs xt pos-regs reg-lst1
    list-difference-struct              \ reg-lst1 act0 pos-regs, dif-lst'

    dup list-is-empty?
    if
        cr ." Unneeded possible region update?" cr
        abort
    else
        \ cr ." old: " over .region-list cr
        \ cr ." new: " #3 pick .region-list cr
        cr ." possible regions deleted: " dup .region-list cr
    then
    region-list-deallocate

    -rot                                \ pos-regs reg-lst1 act0
    _action-set-possible-regions        \ pos-regs
    region-list-deallocate
;

\ Update the corner-cluster list of an action instance, use only in this file.
: _action-update-corner-clusters ( crn-lol1 act0 -- )
    \ Check args.
    assert( tos is-action? )
    assert( nos is-corner-lol? )

    dup action-get-corner-clusters  \ crn-lol1 act0 crn-lol
    -rot                            \ crn-lol crn-lol1 act0
    _action-set-corner-clusters     \ crn-lol

    dup list-get-length             \ crn-lol len
    0= if
        list-deallocate
    else
        corner-lol-deallocate
    then
;

\ Update the defining-regions list of an action instance, use only in this file.
: _action-update-defining-regions ( reg-lst1 act0 -- )
    \ Check args.
    assert( tos is-action? )
    assert( nos is-region-list? )

    dup action-get-defining-regions     \ reg-lst1 act0 pos-regs
    -rot                                \ pos-regs reg-lst1 act0
    _action-set-defining-regions        \ pos-regs
    region-list-deallocate
;

\ End update functions.

\ Get the number of bits.
: action-get-num-bits ( act0 -- nb )
    \ Check arg.
    assert( tos is-action? )

    action-get-max-region
    region-get-num-bits
;

\ Return a new action, given a function to run to get a sample,
\ and the number of bits being used.
: action-new ( xt2 max-region1 dom-id0 -- addr)
    \ cr ." action-new: start: " .stack cr
    assert( tos is-valid-inst-id? )
    assert( nos is-region? )
    assert( nos region-all-x? )

    \ Allocate instance.
    action-struct-id action-mma         \ xt2 mr1 dom-id0 struct-id mma
    struct-allocate                     \ xt2 mr1 dom-id0 act

    \ Set parent domain intance id.
    tuck _action-set-dom-inst-id        \ xt2 mr1 act

    \ Set action instance id.
    0 over action-set-inst-id           \ xt2 mr1 act

    \ Init adj regions list.
    list-new                            \ xt2 mr1 act lst
    #2 pick                             \ xt2 mr1 act lst mr1
    over list-push-struct               \ xt2 mr1 act lst
    over                                \ xt2 mr1 act lst act
    _action-set-adj-regions             \ xt2 mr1 act

    \ Init non-adj regions list.
    list-new                            \ xt2 mr1 act lst1
    #2 pick                             \ xt2 mr1 act lst mr1
    over list-push-struct               \ xt2 mr1 act lst
    over                                \ xt2 mr1 act lst act
    _action-set-nadj-regions            \ xt2 mr1 act

    \ Init possible-regions list.
    list-new                            \ xt2 mr1 act lst
    #2 pick                             \ xt2 mr1 act lst mr1
    over list-push-struct               \ xt2 mr1 act lst
    over                                \ xt2 mr1 act lst act
    2dup _action-set-possible-regions   \ xt2 mr1 act
    _action-set-defining-regions        \ xt2

    \ Set maximum region.
    tuck _action-set-max-region         \ xt2 act

    \ Set function.
    tuck _action-set-function           \ act

    \ Init empty list fields.
    list-new over _action-set-squares
    list-new over _action-set-adj-pairs
    list-new over _action-set-nadj-pairs
    list-new over _action-set-groups
    list-new over _action-set-corner-clusters
    0 over _action-set-flags
;

\ Print parent domain id.
: .action-parent-inst-id ( act0 -- )
   \ Check arg.
    assert( tos is-action? )

    action-get-dom-inst-id
    ." Dom: " dec.
;

\ Print id.
: .action-inst-id ( act0 -- )
   \ Check arg.
    assert( tos is-action? )

    action-get-inst-id
    ." Act: " dec.
;

\ Print both inst ids.
: .action-inst-ids ( act0 -- )
   \ Check arg.
    assert( tos is-action? )

    dup .action-parent-inst-id
    .action-inst-id
;

\ Print a action.
: .action ( act0 -- )
    \ cr ." .action: start: " .stack cr
    \ Check arg.
    assert( tos is-action? )

    cr dup .action-parent-inst-id space dup .action-inst-id
    cr
    s"     Squares:              " #2 pick action-get-squares .struct-list-prefix
    cr
    #4 spaces ." Adjacent pairs:       " dup action-get-adj-pairs
    dup list-is-empty?
    if
        drop
        ." None"
    else
        .region-list
    then
    cr
    #4 spaces ." Adj pair regions:     " dup action-get-adj-regions .region-list
    cr cr
    #4 spaces ." Non-adjacent pairs:   " dup action-get-nadj-pairs
    dup list-is-empty?
    if
        drop
        ." None"
    else
        .region-list
    then
    cr
    #4 spaces ." Non-adj pair regions: " dup action-get-nadj-regions .region-list
    cr cr
    #4 spaces ." Possible regions:     " dup action-get-possible-regions .region-list
    cr cr
    #4 spaces ." Defining regions:     " dup action-get-defining-regions
    dup list-is-empty?
    if
        drop
        ." None"
    else
        .region-list
    then
    cr
    dup action-get-corner-clusters list-get-length
    0>
    if
        dup action-get-corner-clusters
        foreach
            s"     Corner cluster:       " #2 pick .struct-list-prefix
            drop
        next-item
    then
    s"     Groups:               " #2 pick action-get-groups .struct-list-prefix
    drop
    cr
;

\ Deallocate a action.
: action-deallocate ( act0 -- )
    \ Check arg.
    assert( tos is-action? )
    \ cr ." deallocating action: " dup action-get-inst-id dec. cr

    dup struct-get-use-count      \ act0 count
    dup 0< abort" invalid use count"

    #2 <
    if
        \ Clear fields.
        dup action-get-max-region region-deallocate
        dup action-get-squares square-list-deallocate
        dup action-get-adj-pairs region-list-deallocate
        dup action-get-adj-regions region-list-deallocate
        dup action-get-nadj-pairs region-list-deallocate
        dup action-get-nadj-regions region-list-deallocate
        dup action-get-possible-regions region-list-deallocate
        dup action-get-groups group-list-deallocate
        dup action-get-defining-regions region-list-deallocate
        dup action-get-corner-clusters corner-lol-deallocate

        \ Deallocate instance.
        action-mma mma-deallocate
    else
        struct-dec-use-count
    then
;

\ Find a square, given a state.
: action-find-square ( sta1 act0 -- sqr t | f )
    \ Check args.
    assert( tos is-action? )
    assert( nos is-state? )

    action-get-squares      \ sta1 sqr-lst
    square-list-find        \ sqr t | f
;



\ Return a list of defining regions in the possible regions.
: action-defining-regions ( act0 -- reg-lst )
    \ Check arg.
    assert( tos is-action? )

    \ Init result list.
    list-new                                \ act0 rslt-lst

    \ Get possible-regions.
    over action-get-possible-regions        \ act0 rslt-lst pos-lst

    \ Get states in one region.
    #2 pick action-get-squares              \ act0 rslt-lst pos-lst sqr-lst

    foreach                                 \ act0 rslt-lst pos-lst sqr-lnk sqrx
        square-get-state                    \ act0 rslt-lst pos-lst sqr-lnk stax
        \ Get region state is in.
        #2 pick                             \ act0 rslt-lst pos-lst sqr-lnk stax pos-lst
        region-list-state-in                \ act0 rslt-lst pos-lst sqr-lnk regs-in'

        \ Check result.
        dup list-get-length                 \ act0 rslt-lst pos-lst sqr-lnk regs-in' len
        1 =                                 \ act0 rslt-lst pos-lst sqr-lnk regs-in' bool
        if
            \ Check if its already in the list.
            [ ' = ] literal                     \ act0 rslt-lst pos-lst sqr-lnk regs-in' xt
            over list-get-first-item            \ act0 rslt-lst pos-lst sqr-lnk regs-in' xt regx
            #5 pick                             \ act0 rslt-lst pos-lst sqr-lnk regs-in' xt regx rslt-lst
            list-member?                        \ act0 rslt-lst pos-lst sqr-lnk regs-in' bool
            ifnot
                \ Add to result list.
                dup list-get-first-item         \ act0 rslt-lst pos-lst sqr-lnk regs-in' regx
                #4 pick                         \ act0 rslt-lst pos-lst sqr-lnk regs-in' regx rslt-lst
                list-push-struct                \ act0 rslt-lst pos-lst sqr-lnk regs-in'
            then
        then
        region-list-deallocate              \ act0 rslt-lst pos-lst sqr-lnk
    next-item
                                            \ act0 rslt-lst pos-lst
    drop nip
;

\ Get both action, and domain, instance ids.
: action-get-inst-ids ( act0 -- act-id dom-id )
    assert( tos is-action? )

    dup action-get-inst-id          \ act0 act-id
    swap action-get-dom-inst-id     \ act-id dom-id
;

\ **********************
\ * Start group logic. *
\ **********************

\ Add a group to the group list.
: action-add-group ( grp1 act0 -- )
    \ Check args.
    assert( tos is-action? )
    assert( nos is-group? )
    \ cr dup .action-parent-inst-id dup .action-inst-id ." : Adding group: " over .group cr

    action-get-groups   \ act0 grp1 grp-lst
    list-push-struct    \
;

\ Return a group, given a matchig region.
: action-find-group ( reg1 act0 -- grp t | f )
    \ Check args.
    assert( tos is-action? )
    assert( nos is-region? )

    action-get-groups           \ reg1 grp-lst
    group-list-find             \ grp t | f
;

\ Return true if a region is covererd by defining regions.
: action-region-covered-by-defining-regions? ( reg1 act0 -- bool )
    \ Check args.
    assert( tos is-action? )
    assert( nos is-region? )
    \ cr ." action-region-covered-by-defining-regions?: " over .region cr

    action-get-defining-regions         \ reg1 def-regs
    dup list-is-empty?
    if
        2drop
        false
        exit
    then

    swap                                \ def-regs reg1
    region-subtract-list                \ regs-left'

    dup list-is-empty?                  \ regs-left' bool
    if
        list-deallocate
        true
    else
        region-list-deallocate
        false
    then
;

\ Return true if a region, in the possible regions list, can be used as a group.
\ This does not check the compatibility of the squares in the group.
: action-possible-region-can-be-group? ( reg1 act0 -- bool )
    \ Check args.
    assert( tos is-action? )
    assert( nos is-region? )
    \ cr ." action-possible-region-can-be-group? start: " over .region cr

    \ Check if reg1 is in the defining regions list.
    [ ' regions-eq? ] literal       \ reg1 act0 xt
    #2 pick #2 pick                 \ reg1 act0 xt reg1 act0
    action-get-defining-regions     \ reg1 act0 xt reg1 def-regs
    list-member?                    \ reg1 act0 bool
    if
        2drop
        true
        \ cr ." action-possible-region-can-be-group? exit 1 " cr
        exit
    then

    action-region-covered-by-defining-regions?  \ bool
    invert
    \ cr ." action-possible-region-can-be-group? end: " dup .bool cr
;

\ Return true if a region can be used as a group.
\ This does not check the compatibility of the squares in the group.
: action-region-can-be-group? ( reg1 act0 -- bool )
    \ Check args.
    assert( tos is-action? )
    assert( nos is-region? )
    \ cr ." action-region-can-be-group? start" cr

    \ Check if region is in the possible regions list.
    [ ' regions-eq? ] literal       \ reg1 act0 xt
    #2 pick #2 pick                 \ reg1 act0 xt reg1 act0
    action-get-possible-regions     \ reg1 act0 xt reg1 pos-regs
    list-member?                    \ reg1 act0 bool
    ifnot
        2drop
        false
        exit
    then

    action-possible-region-can-be-group?     \ bool
;

\ Scan the group list to delete groups that have a region
\ that is not in the possible regions list.
: _action-delete-orphaned-groups ( act0 -- )
    \ Check arg.
    assert( tos is-action? )
    \ cr ." _action-delete-orphaned-groups: start: " .stack cr

    \ Init group list to delete.
    list-new                            \ act0 del-grps

    \ Scan group list, gathering groups to remove from the list.
    over action-get-groups              \ act0 del-grps grp-lst

    foreach                             \ act0 del-grps grp-lnk grpx
        group-get-region                \ act0 del-grps grp-lnk regx
        #3 pick                         \ act0 del-grps grp-lnk regx act0
        action-region-can-be-group?     \ act0 del-grps grp-lnk bool
        ifnot
            dup link-get-data           \ act0 del-grps grp-lnk grpx
            #2 pick                     \ act0 del-grps grp-lnk grpx del-grps
            list-push-struct            \ act0 del-grps grp-lnk
        then
    next-item

    \ Remove the groups from the action group list.
                                        \ act0 del-grps
    dup list-is-empty?
    if
        list-deallocate
        drop
        exit
    then

    over action-get-groups              \ act0 del-grps grps-lst
    over                                \ act0 del-grps grps-lst del-grps

    cr #3 pick .action-inst-ids space ." Deleting orphaned groups: "
    foreach                             \ act0 del-grps grp-lst del-lnk grpx
        space dup group-get-region .region
        #2 pick                         \ act0 del-grps grp-lst del-lnk grpx grp-lst
        group-list-remove               \ act0 del-grps grp-lst del-lnk
    next-item

    cr                                  \ act0 del-grps grp-lst
    drop                                \ act0 del-grps
    group-list-deallocate               \ act0      The groups are deallocated here.
    drop
    \ cr ." _action-delete-orphaned-groups: end: " .stack cr
;

\ To save memory, scan corners in the corner clusters, insure groups
\ based on a defining region, start with the square/state of a corner anchor.
: action-update-groups-from-corner-clusters ( act0 -- )
    \ Check arg.
    assert( tos is-action? )
    \ cr ." : action-update-groups-from-corner-clusters: start: " .stack cr

    dup action-get-corner-clusters              \ act0 crnc-lst

    dup list-is-empty?
    if
        2drop
        \ cr ." : action-update-groups-from-corner-clusters: exit 1: "
        exit
    then

    over action-get-groups                      \ act0 crnc-lst grp-lst
    foreach                                     \ act0 crnc-lst grp-lnk grpx
        group-get-region                        \ act0 crnc-lst grp-lnk g-reg
        #2 pick                                 \ act0 crnc-lst grp-lnk g-reg crnc-lst
        corner-cluster-list-anchors-in-region   \ act0 crnc-lst grp-lnk, sta-lst' t | f
        if
            over link-get-data                  \ act0 crnc-lst grp-lnk sta-lst' grpx
            group-get-squares                   \ act0 crnc-lst grp-lnk sta-lst' sqr-lst
            list-get-first-item                 \ act0 crnc-lst grp-lnk sta-lst' sqr
            square-get-state                    \ act0 crnc-lst grp-lnk sta-lst' sta
            over state-list-state-in?           \ act0 crnc-lst grp-lnk sta-lst' bool
            if
                state-list-deallocate           \ act0 crnc-lst grp-lnk
            else
                \ Change the first square in the group's square list.
                dup list-get-first-item         \ act0 crnc-lst grp-lnk sta-lst' sta
                #2 pick link-get-data           \ act0 crnc-lst grp-lnk sta-lst' sta grpx
                group-change-first-square       \ act0 crnc-lst grp-lnk sta-lst'
                state-list-deallocate           \ act0 crnc-lst grp-lnk
            then
        then
    next-item
                                                \ act0 crnc-lst
    2drop

    \ cr ." : action-update-groups-from-corner-clusters: end: " .stack cr
;

\ Check square with groups, possibly invalidating and removing some.
: action-update-groups-with-new-square ( sqr1 act0 -- )
    \ Check args.group-new failed
    assert( tos is-action? )
    assert( nos is-square? )
    \ cr ." action-update-groups-with-new-square: start" cr

    \ Init list for groups to be deleted.
    list-new                            \ sqr1 act0 d-lst'

    over action-get-groups              \ sqr1 act0 d-lst' grp-lst

    foreach                             \ sqr1 act0 d-lst' grp-lnk grpx
        \ Check if square is in group.
        #4 pick square-get-state        \ sqr1 act0 d-lst' grp-lnk grpx sta1
        swap group-get-region           \ sqr1 act0 d-lst' grp-lnk sta1 g-reg
        region-superset-of-state?       \ sqr1 act0 d-lst' grp-lnk bool
        if
            \ Add square to group.
            dup link-get-data           \ sqr1 act0 d-lst' grp-lnk grpx
            #4 pick                     \ sqr1 act0 d-lst' grp-lnk grpx sqr1
            swap                        \ sqr1 act0 d-lst' grp-lnk sqr1 grp
            group-add-new-square        \ sqr1 act0 d-lst' grp-lnk bool
            ifnot
                \ Ad square invalidated the group.
                dup link-get-data       \ sqr1 act0 d-lst' grp-lnk grpx
                #2 pick                 \ sqr1 act0 d-lst' grp-lnk grpx d-lst'
                list-push-struct        \ sqr1 act0 d-lst' grp-lnk
            then
        then
    next-item
                                        \ sqr1 act0 d-lst'
    dup list-is-empty?                  \ sqr1 act0 d-lst' bool
    if
        list-deallocate                 \ sqr1 act0
    else
        cr over .action-inst-ids ." Deleting groups: " dup .group-list-regions cr

        \ Delete groups that were invalidated.
        over action-get-groups          \ sqr1 act0 d-lst' grp-lst
        over                            \ sqr1 act0 d-lst' grp-lst d-lst'

        foreach                         \ sqr1 act0 d-lst' grp-lst d-lnk grpx
            [ ' = ] literal swap        \ sqr1 act0 d-lst' grp-lst d-lnk xt grpx
            #3 pick                     \ sqr1 act0 d-lst' grp-lst d-lnk xt grpx grp-lst
            list-remove-struct          \ sqr1 act0 d-lst' grp-lst d-lnk, grpx t | f
            invert abort" group not found?"
            drop
        next-item
                                        \ sqr1 act0 d-lst' grp-lst
        drop                            \ sqr1 act0 d-lst'
        group-list-deallocate           \ sqr1 act0  Invalidated groups deallocated here.
    then

    \ Check for new square in corner clusters.
    action-update-groups-from-corner-clusters   \ sqr1
    drop

    \ cr ." action-update-groups-with-new-square: end: " .stack cr
;

\ Scan the possible regions list, when a region is not represented in the
\ group list, try to add the group.
: action-add-possible-groups ( act0 -- )
    \ Check arg.
    assert( tos is-action? )
    \ cr ." action-add-possible-groups: start" cr

    \ Scan group list.
    dup action-get-groups               \ act0 grp-lst
    over action-get-possible-regions    \ act0 grp-lst pos-regs

    foreach                             \ act0 grp-lst pos-lnk pos-reg
        \ Check if the square is in the group.
        \ cr ." check pos reg: " dup .region cr
        #2 pick                         \ act0 grp-lst pos-lnk pos-reg grp-lst
        group-list-member?              \ act0 grp-lst pos-lnk bool
        ifnot
            dup link-get-data                       \ act0 grp-lst pos-lnk pos-reg
            #3 pick                                 \ act0 grp-lst pos-lnk pos-reg act0
            action-possible-region-can-be-group?    \ act0 grp-lst pos-lnk bool
            if
                \ Get squares in region.
                dup link-get-data           \ act0 grp-lst pos-lnk pos-reg
                #3 pick                     \ act0 grp-lst pos-lnk pos-reg act0
                action-get-squares          \ act0 grp-lst pos-lnk pos-reg sqr-lst
                square-list-in-region       \ act0 grp-lst pos-lnk, in-lst' t | f
                if
                    dup                     \ act0 grp-lst pos-lnk in-lst' in-lst'
                    #2 pick link-get-data   \ act0 grp-lst pos-lnk in-lst' in-lst' pos-reg
                    #5 pick                 \ act0 grp-lst pos-lnk in-lst' in-lst' pos-reg act0
                    action-get-inst-ids     \ act0 grp-lst pos-lnk in-lst' in-lst' pos-reg actsid dom-id
                    group-new               \ act0 grp-lst pos-lnk in-lst', grp t | f
                    if
                        nip                         \ act0 grp-lst pos-lnk grp
                        cr #3 pick .action-inst-ids space ." Adding group: " dup .group cr
                        #3 pick                     \ act0 grp-lst pos-lnk grp act0
                        action-add-group            \ act0 grp-lst pos-lnk
                    else
                        \ cr ." group-new failed" cr
                        square-list-deallocate      \ act0 grp-lst pos-lnk
                    then
                then
            then
        then
    next-item
                                        \ act0 pos-regs
    2drop
    \ cr ." action-add-possible-groups: end" cr
;

\ Inform groups of changed square.
: action-update-groups-with-changed-square ( sqr1 act0 -- )
    \ Check args.
    assert( tos is-action? )
    assert( nos is-square? )
    \ cr ." action-update-groups-with-changed-square: start" cr

    \ Init delete list.
    list-new -rot                       \ sqr1 act0 d-lst'
    dup action-get-groups               \ sqr1 act0 d-lst' grp-lst
    foreach                             \ sqr1 act0 d-lst' grp-lnk grpx
        #3 pick swap                    \ sqr1 act0 d-lst' grp-lnk sqr1 grpx
        group-check-changed-square      \ sqr1 act0 d-lst' grp-lnk bool
        ifnot
            dup link-get-data           \ sqr1 act0 d-lst' grp-lnk grpx
            #4 pick                     \ sqr1 act0 d-lst' grp-lnk grpx d-lst'
            list-push-struct            \ sqr1 act0 d-lst' grp-lnk
        then
    next-item
                                        \ sqr1 act0 d-lst'

    #2 pick list-is-empty?
    if
        2drop
        list-deallocate
        exit
    then

    cr dup .action-inst-ids ." Deleting groups: " #2 pick .group-list-regions cr

    \ Delete groups that were invalidated.
    nip dup action-get-groups           \ sqr1 act0 d-lst' grp-lst
    #2 pick                             \ sqr1 act0 d-lst' grp-lst d-lst'

    foreach                             \ sqr1 act0 d-lst' grp-lst d-lnk grpx
        \ cr ." Deleting group: " dup group-get-region .region cr
        [ ' = ] literal swap            \ sqr1 act0 d-lst' grp-lst d-lnk xt grpx
        #3 pick                         \ sqr1 act0 d-lst' grp-lst d-lnk xt grpx grp-lst
        list-remove-struct              \ sqr1 act0 d-lst' grp-lst d-lnk, grpx t | f
        invert abort" group not found?"

        drop
    next-item
                                        \ sqr1 act0 d-lst' grp-lst
    2drop                               \ d-lst'
    group-list-deallocate               \ Groups deallocated here.
;

\ ********************
\ * End group logic. *
\ ********************

\ ***********************
\ * Start corner logic. *
\ ***********************

\ Return true if a corner is confirmed.
\ This is very strict, while action-corner-possible? is very permissive.
\ They both require the corner anchor state to be in only one possible region.
: action-corner-confirmed? ( crn1 act0 -- bool )
    \ Check args.
    assert( tos is-action? )
    assert( nos is-corner? )

    \ Check corner is in exactly one possible group.
    over corner-get-anchor-state        \ crn1 act0 sta1
    over action-get-possible-regions    \ crn1 act0 sta1 pos-lst
    region-list-num-state-in            \ crn1 act0 num-in
    1 <>
    if
        2drop
        false
        exit
    then

    \ Get action squares.
    dup action-get-squares              \ crn1 act0 sqr-lst

    \ Get anchor, done if not found.
    #2 pick corner-get-anchor-state     \ crn1 act0 sqr-lst anc-sta
    over square-list-find               \ crn1 act0 sqr-lst, anc-sqr t | f
    ifnot
        2drop drop
        false
        exit
    then

    \ Check anchor square pnc value, done if false.
    dup square-get-pnc                  \ crn1 act0 sqr-lst anc-sqr pnc
    ifnot
        2drop 2drop
        false
        exit
    then

    \ Check adjacent squares.
    #3 pick corner-get-adjacent-states  \ crn1 act0 sqr-lst anc-sqr adj-stas

    \ Check each adjacent square.
    foreach                             \ crn1 act0 sqr-lst anc-sqr adj-stas-lnk adj-sta
        #3 pick square-list-find        \ crn1 act0 sqr-lst anc-sqr adj-stas-lnk, sqr t | f
        if
            \ Check square pnc.
            dup square-get-pnc          \ crn1 act0 sqr-lst anc-sqr adj-stas-lnk sqr pnc
            if
                #2 pick                 \ crn1 act0 sqr-lst anc-sqr adj-stas-lnk sqr anc-sqr
                squares-compatible?     \ crn1 act0 sqr-lst anc-sqr adj-stas-lnk char
                [char] F =
                ifnot
                    \ Square not incompatible.
                    2drop 2drop drop
                    false
                    exit
                then
            else
                \ Square not pnc.
                2drop 2drop drop
                false
                exit
            then
        else
            \ Square not found.
            2drop 2drop drop
            false
            exit
        then
    next-item

    2drop 2drop
    true
;

\ Return true, if a corner has an anchor in only one possible region
\ and an external, adjacent, square is not compatible.
\ This is very permissive, while action-corner-confirmed? is very strict.
\ They both require the corner anchor state to be in only one possible region.
: action-corner-possible? ( crn1 act0 -- bool )
    \ Check args.
    assert( tos is-action? dup ifnot cr ." Invalid tos action: " .stack cr then )
    assert( nos is-corner? dup ifnot cr ." Invalid nos corner: " .stack cr then )

    \ Check corner is in exactly one possible group.
    over corner-get-anchor-state        \ crn1 act0 sta1
    over action-get-possible-regions    \ crn1 act0 sta1 pos-lst
    region-list-num-state-in            \ crn1 act0 num-in
    1 <>
    if
        2drop
        false
        exit
    then

    \ Get action squares.
    dup action-get-squares              \ crn1 act0 sqr-lst

    \ Get anchor, done if not found.
    #2 pick corner-get-anchor-state     \ crn1 act0 sqr-lst anc-sta
    over square-list-find               \ crn1 act0 sqr-lst, anc-sqr t | f
    ifnot
        2drop drop
        true
        exit
    then

    \ Check anchor square pnc value, done if false.
    dup square-get-pnc                  \ crn1 act0 sqr-lst anc-sqr pnc
    ifnot
        2drop 2drop
        true
        exit
    then

    \ Check adjacent squares.
    #3 pick corner-get-adjacent-states  \ crn1 act0 sqr-lst anc-sqr adj-stas

    \ Check each adjacent square.
    foreach                             \ crn1 act0 sqr-lst anc-sqr adj-stas-lnk adj-sta
        #3 pick square-list-find        \ crn1 act0 sqr-lst anc-sqr adj-stas-lnk, sqr t | f
        if
            \ Check square pnc.
            dup square-get-pnc          \ crn1 act0 sqr-lst anc-sqr adj-stas-lnk sqr pnc
            if
                #2 pick                 \ crn1 act0 sqr-lst anc-sqr adj-stas-lnk sqr anc-sqr
                squares-compatible?     \ crn1 act0 sqr-lst anc-sqr adj-stas-lnk char
                [char] T =
                if
                    2drop 2drop drop
                    false
                    exit
                then
            else
                drop
            then
        then
    next-item

    2drop 2drop
    true
;

\ For use with list function, having xt signature is ( item link-data -- flag )
: corner-test-rate ( val corner -- bool ) corner-get-rate = ;

\ Return a list of defining parts, per defining region.
: action-defining-region-parts-per-region ( act0 -- defregdefparts-lst t | f )
    \ Check args.
    assert( tos is-action? )

    action-get-defining-regions                 \ def-lst

    \ Init return list.
    list-new swap                               \ ret-lst def-lst
    dup                                         \ ret-lst def-lst def-lst

    foreach                                     \ ret-lst def-lst reg-lnk regx

        \ Init temp list.
        list-new swap                           \ ret-lst def-lst reg-lnk tmp-lst' regx

        \ Create target list.
        2dup swap                               \ ret-lst def-lst reg-lnk tmp-lst' regx regx tmp-lst'
        list-push-struct                        \ ret-lst def-lst reg-lnk tmp-lst' regx
        swap                                    \ ret-lst def-lst reg-lnk regx tmp-lst'

        \ Subtract all regions, except itself.
        #3 pick                                 \ ret-lst def-lst reg-lnk regx tmp-lst' def-lst

        foreach                                 \ ret-lst def-lst reg-lnk regx tmp-lst' reg-lnk regy

            #3 pick                             \ ret-lst def-lst reg-lnk regx tmp-lst' reg-lnk regy regx
            <>                                  \ ret-lst def-lst reg-lnk regx tmp-lst' reg-lnk bool
            if
                \ Region is not the target region.
                dup link-get-data               \ ret-lst def-lst reg-lnk regx tmp-lst' reg-lnk regy
                #2 pick                         \ ret-lst def-lst reg-lnk regx tmp-lst' reg-lnk regy tmp-lst'
                region-list-any-intersection?   \ ret-lst def-lst reg-lnk regx tmp-lst' reg-lnk bool

                if
                    \ There is a reason to subtract.
                    dup link-get-data           \ ret-lst def-lst reg-lnk regx tmp-lst' reg-lnk regy
                    #2 pick                     \ ret-lst def-lst reg-lnk regx tmp-lst' reg-lnk regy tmp-lst'
                    region-list-subtract-region \ ret-lst def-lst reg-lnk regx tmp-lst' reg-lnk rslt-lst'

                    \ Replace the temp list with the new result.
                    rot                         \ ret-lst def-lst reg-lnk regx reg-lnk rslt-lst' tmp-lst'
                    region-list-deallocate      \ ret-lst def-lst reg-lnk regx reg-lnk rslt-lst'
                    swap                        \ ret-lst def-lst reg-lnk regx rslt-lst' reg-lnk
                then

            then

        next-item
                                                \ ret-lst def-lst reg-lnk regx tmp-lst'
        dup list-is-empty?
        if
            list-deallocate
            drop
        else
            \ Build list item.
            swap defregdefparts-new             \ ret-lst def-lst reg-lnk dfrgprts

            \ Store item.
            #3 pick                             \ ret-lst def-lst reg-lnk dfrgprts ret-lst
            list-push-struct                    \ ret-lst def-lst reg-lnk
        then
    next-item
                                                \ ret-lst def-lst
    drop
    check-list-return
;

\ Return a list of lists of possible anchor states.
: action-get-possible-corners-from-cornertemplate-list ( crntmpl-lst1 act0 -- crn-lst t | f )
    \ Check args.
    assert( tos is-action? )
    assert( nos is-cornertemplate-list? )

    \ Save ref to action.
    tuck                                                \ act0 crntmpl-lst1 act0

    \ Init corner list-of-lists.
    list-new -rot                                       \ act0 sta-lol' crntmpl-lst1 act0

    \ Get list of states to try starting an anchor list.
    action-get-adj-pairs region-list-states             \ act0 sta-lol' crntmpl-lst1 sta-lst'

    dup                                                 \ act0 sta-lol'  crntmpl-lst1 sta-lst' sta-lst'
    foreach                                             \ act0 sta-lol' crntmpl-lst1 sta-lst' sta-lnk sta-x
        \ Check if the state is already used in an anchor list.
        [ ' states-eq? ] literal swap                   \ act0 sta-lol' crntmpl-lst1 sta-lst' sta-lnk xt sta-x
        #5 pick                                         \ act0 sta-lol' crntmpl-lst1 sta-lst' sta-lnk xt sta-x sta-lol'
        list-member-recursive?                          \ act0 sta-lol' crntmpl-lst1 sta-lst' sta-lnk bool
        ifnot
            dup link-get-data                           \ act0 sta-lol' crntmpl-lst1 sta-lst' sta-lnk xt sta-x

            #3 pick                                     \ act0 sta-lol' crntmpl-lst1 sta-lst' sta-lnk sta-x crntmpl-lst1
            cornertemplate-list-predict-all-states      \ act0 sta-lol' crntmpl-lst1 sta-lst' sta-lnk, sta-lst2' t | f
            if
                \ cr ." sta set found: " dup .state-list cr
                #4 pick                                 \ act0 sta-lol' crntmpl-lst1 sta-lst' sta-lnk sta-lst2' sta-lol'
                list-push-struct                        \ act0 sta-lol' crntmpl-lst1 sta-lst' sta-lnk
            then
        then
    next-item
                                                        \ act0 sta-lol' crntmpl-lst1 sta-lst'
    state-list-deallocate                               \ act0 sta-lol' crntmpl-lst1

                                                        \ act0 sta-lol' crntmpl-lst1

    \ cr ." state lists: "  dup .struct-list cr

    \ Find max number states already sampled, for any state list.
    0                                                   \ act0 sta-lol' crntmpl-lst1 max-smpld
    #2 pick                                             \ act0 sta-lol' crntmpl-lst1 max-smpld sta-lol'
    foreach                                             \ act0 sta-lol' crntmpl-lst1 max-smpld sta-lol-lnk sta-lst-x
        \ cr ." sta lst: " dup .state-list
        #5 pick action-get-squares                      \ act0 sta-lol' crntmpl-lst1 max-smpld sta-lol-lnk sta-lst-x sqr-lst
        square-list-number-samples-in                   \ act0 sta-lol' crntmpl-lst1 max-smpld sta-lol-lnk num
        rot                                             \ act0 sta-lol' crntmpl-lst1 sta-lol-lnk num max-smpld
        max swap                                        \ act0 sta-lol' crntmpl-lst1 max-smpld sta-lol-lnk
    next-item
                                                        \ act0 sta-lol' crntmpl-lst1 max-smpld
    \ cr ." max num: " dup dec. cr

    \ Find first state list with the max number of states already sampled,
    \ and return a corner list.
    #2 pick                                             \ act0 sta-lol' crntmpl-lst1 max-smpld sta-lol'
    foreach                                             \ act0 sta-lol' crntmpl-lst1 max-smpld sta-lol-lnk sta-lst-x
        #5 pick action-get-squares                      \ act0 sta-lol' crntmpl-lst1 max-smpld sta-lol-lnk sta-lst-x sqr-lst
        square-list-number-samples-in                   \ act0 sta-lol' crntmpl-lst1 max-smpld sta-lol-lnk num
        #2 pick =                                       \ act0 sta-lol' crntmpl-lst1 max-smpld sta-lol-lnk bool
        if
            dup link-get-data                           \ act0 sta-lol' crntmpl-lst1 max-smpld sta-lol-lnk sta-lst-x
            \ cr ." selected: " dup .state-list cr
            #3 pick                                     \ act0 sta-lol' crntmpl-lst1 max-smpld sta-lol-lnk sta-lst-x crntmpl-lst1
            \ cr ." crn tmplts: " dup .struct-list cr
            cornertemplate-list-corners-from-states     \ act0 sta-lol' crntmpl-lst1 max-smpld sta-lol-lnk, crn-lst t | f
            if
                \ cr ." corners found: " dup .struct-list cr
                2nip                                    \ act0 sta-lol' sta-lol-lnk crn-lst
                nip                                     \ act0 sta-lol' crn-lst
                swap struct-list-deallocate             \ act0 crn-lst
                nip                                     \ crn-lst
                true
                exit
            then
        then
    next-item
                                                        \ act0 sta-lol' crntmpl-lst1 max-smpld
    2drop                                               \ act0 sta-lol'
    struct-list-deallocate                              \ act0
    drop
    false
;

: action-calc-minimum-corner-clusters ( act0 -- crn-clstrs t | f )
    \ Check arg.
    assert( tos is-action? )
    \ cr ." action-calc-minimum-corner-clusters: start" cr

    dup action-get-adj-pairs list-is-empty?
    if
        drop
        false
        \ cr ." action-calc-minimum-corner-clusters: exit 0.1" cr
        exit
    then

    dup action-get-defining-regions list-is-empty?
    if
        drop
        false
        \ cr ." action-calc-minimum-corner-clusters: exit 0.2" cr
        exit
    then

    dup action-get-defining-regions list-get-length #2 <
    if
        drop
        false
        \ cr ." action-calc-minimum-corner-clusters: exit 0.3" cr
        exit
    then

    dup action-defining-region-parts-per-region                     \ act0, defregdefparts-lst' t | f
    ifnot
        drop
        false
        \ cr ." action-calc-minimum-corner-clusters: exit 1" cr
        exit
    then

    \ cr s" def reg def prts: " #2 pick .struct-list-prefix

    dup defregdefparts-list-to-defreg-cong-parts-list               \ act0 defregdefparts-lst', defregcongparts-lst' t | f
    ifnot
        struct-list-deallocate
        drop
        false
        \ cr ." action-calc-minimum-corner-clusters: exit 2" cr
        exit
    then

    \ cr s" def reg cong prts: " #2 pick .struct-list-prefix

    dup defregcongparts-list-to-defregcts-list                      \ act0 defregdefparts-lst', defregcongparts-lst', defregcts-lst' t | f
    ifnot
        struct-list-deallocate
        struct-list-deallocate
        drop
        false
        \ cr ." action-calc-minimum-corner-clusters: exit 3" cr
        exit
    then

    \ cr s" def reg cts: " #2 pick .struct-list-prefix

    dup
    defregcts-list-cornertemplate-clusters                          \ act0 defregdefparts-lst', defregcongparts-lst', defregcts-lst', crntmpl-clstrs' t | f
    ifnot
        struct-list-deallocate
        struct-list-deallocate
        struct-list-deallocate
        drop
        false
        \ cr ." action-calc-minimum-corner-clusters: exit 4" cr
        exit
    then

    \ cr s" Corner template clusters: " #2 pick .struct-list-prefix

    swap struct-list-deallocate                                     \ act0 defregcongparts-lst' defregcts-lst' crntmpl-clstrs'
    swap struct-list-deallocate                                     \ act0 defregcongparts-lst' crntmpl-clstrs'
    swap struct-list-deallocate                                     \ act0 crntmpl-clstrs'

    \ Develop corner cluster from incompatible pair states and cornertemplate list.

    \ Init corner cluster list.
    list-new                                                        \ act0 crntmpl-clstrs' crnclstr-lst'

    over                                                            \ act0 crntmpl-clstrs' crnclstr-lst' crntmpl-clstrs'
    foreach                                                         \ act0 crntmpl-clstrs' crnclstr-lst' crntmpl-clstrs-lnk crtnmpl-lst-x
        \ cr ." process cornertemplates: " dup .cornertemplate-list cr

        \ Test incompatible pair states.
        #5 pick                                                     \ act0 crntmpl-clstrs' crnclstr-lst' crntmpl-clstrs-lnk crtnmpl-lst-x act0
        action-get-possible-corners-from-cornertemplate-list        \ act0 crntmpl-clstrs' crnclstr-lst' crntmpl-clstrs-lnk, crn-lst' t | f
        if
            #2 pick                                                 \ act0 crntmpl-clstrs' crnclstr-lst' crntmpl-clstrs-lnk crn-lst' crnclstr-lst'
            list-push-struct                                        \ act0 crntmpl-clstrs' crnclstr-lst' crntmpl-clstrs-lnk
        then
    next-item
                                                                    \ act0 defregcts-lst' crnclstr-lst'

    swap struct-list-deallocate                                     \ act0 crnclstr-lst'

    nip
    true
    \ cr ." action-calc-minimum-corner-clusters: end" cr
;

\ Calc corners, from action-defining-regions.
\
\ Sets action-corners and action-corner-clusters.
\
\ When incompatible pairs change:
\   Possible regions change
\   Defining regions change
\   States only in one region change.
\   Corners change.
\   Corner clusters change.
: action-calc-corners ( act0 -- )
    \ Check arg.
    assert( tos is-action? )
    \ cr ." action-calc-corners: start: " cr

    \ Calc and store corner clusters.
    dup action-calc-minimum-corner-clusters \ act0, crn-clstrs t | f
    if
       \ ." replacing clusters: " over action-get-corner-clusters .struct-list
       \ space ." with: " dup .struct-list cr
        over _action-update-corner-clusters
    then
    drop
    \ cr ." action-calc-corners: end: " cr
;

\ Evaluate possible regions, to generate corners and corner clusters.
: _action-evaluate-possible-regions ( act0 -- )
    \ cr ." _action-evaluate-possible-regions: start"
    \ Check arg.
    assert( tos is-action? )

    \ Update defining regions.
    dup action-defining-regions                         \ act0 reg-lst
    over _action-update-defining-regions                \ act0

    \ Update action-corners and action-corner-clusters.
    dup action-calc-corners                             \ act0

    drop
    \ cr ." _action-evaluate-possible-regions: end"
;

\ *********************
\ * End corner logic. *
\ *********************

\ **********************************
\ * Start incompatible pair logic. *
\ **********************************

\ Check the effect on incompatible pairs, of a square.
\ Return a list of pairs that use a given square and are no longer compatible.
: action-remove-pairs-no-longer-incompatible ( sqr2 pr-lst1 act0 -- bool )
    \ Check args.
    assert( tos is-action? )
    assert( nos is-region-list? )
    assert( 3os is-square? )
    \ cr ." action-remove-pairs-no-longer-incompatible: start: " .stack cr

    \ Check each pair, accumulate pairs to delete.

    \ Bring region list forward.
    swap                                \ sqr2 act0 pr-lst1

    \ Init delete list.
    list-new                            \ sqr2 act0 pr-lst1 del-lst'

    \ Prep for loop.
    #3 pick square-get-state            \ sqr2 act0 pr-lst1 del-lst' sta2
    #2 pick                             \ sqr2 act0 pr-lst1 del-lst' sta2 pr-lst1

    foreach                             \ sqr2 act0 pr-lst1 del-lst' sta2 pr-lnk regx
        #2 pick swap                    \ sqr2 act0 pr-lst1 del-lst' sta2 pr-lnk sta2 regx

        region-uses-state?              \ sqr2 act0 pr-lst1 del-lst' sta2 pr-lnk bool
        if
            dup link-get-data           \ sqr2 act0 pr-lst1 del-lst' sta2 pr-lnk regx
            dup region-get-state-0      \ sqr2 act0 pr-lst1 del-lst' sta2 pr-lnk regx r-sta0
            #3 pick                     \ sqr2 act0 pr-lst1 del-lst' sta2 pr-lnk regx r-sta0 sta2
            states-eq?                  \ sqr2 act0 pr-lst1 del-lst' sta2 pr-lnk regx bool
            \ Get the other state.
            if
                \ Check state 1
                region-get-state-1      \ sqr2 act0 pr-lst1 del-lst' sta2 pr-lnk r-sta
            else
                \ Check state 0
                region-get-state-0      \ sqr2 act0 pr-lst1 del-lst' sta2 pr-lnk r-sta
            then
            \ Compare with sqr2.
            #5 pick                     \ sqr2 act0 pr-lst1 del-lst' sta2 pr-lnk r-sta2 act0
            action-find-square          \ sqr2 act0 pr-lst1 del-lst' sta2 pr-lnk, sqr t | f
            invert abort" square not found?"

            #6 pick                     \ sqr2 act0 pr-lst1 del-lst' sta2 pr-lnk sqr sqr2
            squares-compatible?         \ sqr2 act0 pr-lst1 del-lst' sta2 pr-lnk char
            [char] F =
            ifnot
                \ Save pair for deletion.
                dup link-get-data       \ sqr2 act0 pr-lst1 del-lst' sta2 pr-lnk regx
                #3 pick                 \ sqr2 act0 pr-lst1 del-lst' sta2 pr-lnk regx del-lst'
                list-push-struct        \ sqr2 act0 pr-lst1 del-lst' sta2 pr-lnk
            then
        then
    next-item
                                        \ sqr2 act0 pr-lst1 del-lst' sta2
    drop                                \ sqr2 act0 pr-lst1 del-lst'

    \ Check delete list.
    dup list-is-empty?                  \ sqr2 act0 pr-lst1 del-lst' bool
    if
        list-deallocate                 \ sqr2 act0 pr-lst1
        2drop drop
        false
        exit
    then

    \ Remove pairs.
    dup                                 \ sqr2 act0 pr-lst1 del-lst' del-lst'
    foreach                             \ sqr2 act0 pr-lst1 del-lst' del-lnk regx
        cr #4 pick .action-inst-ids ." Deleting adjacent incompatible pair: " dup .region cr
        [ ' = ] literal swap            \ sqr2 act0 pr-lst1 del-lst' del-lnk xt regx
        #4 pick                         \ sqr2 act0 pr-lst1 del-lst' del-lnk xt regx pr-lst1
        list-remove-struct              \ sqr2 act0 pr-lst1 del-lst' del-lnk, regx t | f
        invert abort" group not found?"
        drop
    next-item
                                        \ sqr2 act0 pr-lst1 del-lst'
    region-list-deallocate              \ sqr2 act0 pr-lst1
    2drop drop
    true

    \ cr ." action-remove-pairs-no-longer-incompatible: end: " .stack cr
;

\ Intersect adj and nadj regions, check groups.
: action-recalc-possible-regions ( act0 -- )
    \ Check arg.
    assert( tos is-action? )
    \ cr ." action-recalc-possible-regions: start: " .stack cr

    dup action-get-adj-regions              \ act0 adj-regs
    over action-get-nadj-regions            \ act0 adj-regs nadj-regs

    region-list-intersections-nosubs        \ act0 reg-lst'
    cr over .action-inst-ids space ." new possible regions: " dup .region-list cr
    over _action-update-possible-regions    \ act0

    _action-evaluate-possible-regions

    \ cr ." action-recalc-possible-regions: end: " .stack cr
;

\ Return ~a + ~b regions from a pair list.
: action-calc-possible-regions-from-dis-pairs ( pr-lst1 act0 -- reg-lst )
    list-new                                \ pr-lst1 act0 def-regs
    over action-get-num-bits                \ pr-lst1 act0 def-regs nb
    region-max-x                            \ pr-lst1 act0 def-regs reg-max
    over list-push-struct                   \ pr-lst1 act0 def-regs

    rot                                     \ act0 def-regs pr-lst1

    foreach                                 \ act0 def-regs pr-lnk regx
        region-get-states                   \ act0 def-regs pr-lnk sta1 sta1
        state-~a+~b                         \ act0 def-regs pr-lnk reg-lst'
        dup                                 \ act0 def-regs pr-lnk reg-lst' reg-lst'
        #3 pick                             \ act0 def-regs pr-lnk reg-lst' reg-lst' def-regs
        region-list-intersections-nosubs    \ act0 def-regs pr-lnk reg-lst' def-regs2

        \ Clean up.
        swap region-list-deallocate         \ act0 def-regs pr-lnk def-regs2
        rot region-list-deallocate          \ act0 pr-lnk def-regs2
        swap                                \ act0 def-regs2 pr-lnk
    next-item
                                            \ act0 def-regs
    nip                                     \ def-regs
;

\ Recalc possible regions, from adjacent, incmpatible pairs.
: action-recalc-adj-pair-regions ( act0 -- )
    \ Check args.
    assert( tos is-action? )

    \ Calc new regions.
    dup action-get-adj-pairs                    \ act0 pr-lst
    over                                        \ act0 pr-lst act0
    action-calc-possible-regions-from-dis-pairs \ act0 reg-lst
    cr over .action-inst-ids space ." new adj regions: " dup .region-list cr

    \ Update regions.
    swap                                        \ adj-new act0
    _action-update-adj-regions
;

\ Recalc possible regions, from non-adjacent, incompatible pairs.
: action-recalc-nadj-pair-regions ( act0 -- )
    \ Check args.
    assert( tos is-action? )
    \ cr ." action-recalc-nadj-pair-regions: start: " cr

    \ Calc new regions.
    dup action-get-nadj-pairs                   \ act0 pr-lst
    over                                        \ act0 pr-lst act0
    action-calc-possible-regions-from-dis-pairs \ act0 reg-lst
    cr over .action-inst-ids space ." new nadj regions: " dup .region-list cr

    \ Update regions.
    swap                                        \ adj-new act0
    _action-update-nadj-regions
;

\ Remove any nadj pairs that are no longer within an adj region.
\ Return true if any pairs deleted.
: action-remove-orphaned-nadj-pairs ( act0 -- bool )
    \ Check arg.
    assert( tos is-action? )
    \ cr ." action-remove-orphaned-nadj-pairs: start" cr

    \ Init delete list.
    list-new swap                           \ del-lst' act0

    \ Check each pair.
    dup action-get-adj-regions              \ del-lst' act0 adj-regs
    over action-get-nadj-pairs              \ del-lst' act0 adj-regs nadj-prs

    foreach                                 \ del-lst' act0 adj-regs nadj-lnk prx
        #2 pick                             \ del-lst' act0 adj-regs nadj-lnk prx adj-regs
        region-list-any-superset-of?        \ del-lst' act0 adj-regs nadj-lnk bool
        ifnot
            dup link-get-data               \ del-lst' act0 adj-regs nadj-lnk prx
            #4 pick                         \ del-lst' act0 adj-regs nadj-lnk prx del-lst
            region-list-push                \ del-lst' act0 adj-regs nadj-lnk
        then
    next-item
                                            \ del-lst' act0 adj-regs
    drop                                    \ del-lst' act0

    over list-is-empty?
    if
        drop                                \ del-lst'
        list-deallocate
        false
        \ cr ." action-remove-orphaned-nadj-pairs: exit 1: f" cr
        exit
    then

    \ Delete selected non-adjacent pairs.
    cr dup .action-inst-ids space ." Deleting orphaned non-adjacent pairs: " over .region-list cr
    dup action-get-nadj-pairs               \ del-lst' act0 nadj-prs
    #2 pick                                 \ del-lst' act0 nadj-prs del-lst'
    foreach                                 \ del-lst' act0 nadj-prs del-lnk prx
        \ Remove region.
        #2 pick                             \ del-lst' act0 nadj-prs del-lnk prx nadj-prs
        region-list-remove                  \ del-lst' act0 nadj-prs del-lnk
    next-item
                                            \ del-lst' act0 nadj-prs
    2drop                                   \ del-lst'

    \ Return.
    region-list-deallocate
    true
    \ cr ." action-remove-orphaned-nadj-pairs: end: t" cr
;

\ Check for, adjacent, dissimilar, pairs, of a given square,
: action-check-square-for-new-adj-pairs2 ( sqr1 act0 -- pr-lst t | f )
    \ Check args.
    assert( tos is-action? )
    assert( nos is-square? )
    \ cr ." action-check-square-for-new-adj-pairs2: start: " .stack cr

    \ Init return list.
    list-new -rot                                   \ pr-lst sqr1 act0

    dup action-get-adj-regions                      \ pr-lst sqr1 act0 adj-regs

    foreach                                         \ pr-lst sqr1 act0 adj-lnk adj-regx
        \ Check if given square is within the adjacent region.
        #3 pick                                     \ pr-lst sqr1 act0 adj-lnk adj-regx sqr1
        square-get-state                            \ pr-lst sqr1 act0 adj-lnk adj-regx sta1
        swap region-superset-of-state?              \ pr-lst sqr1 act0 adj-lnk bool
        if
            \ Check if any squares in the region are adjacent the given square.
            dup link-get-data                       \ pr-lst sqr1 act0 adj-lnk adj-regx
            #2 pick action-get-squares              \ pr-lst sqr1 act0 adj-lnk adj-regx sqr-lst
            square-list-in-region                   \ pr-lst sqr1 act0 adj-lnk, sqr-lst' t | f
            invert abort" no squares is adjacent pair region?" \ s/b at least one, the given square.

            \ Check each square against the given square.
            dup                                     \ pr-lst sqr1 act0 adj-lnk sqr-lst' sqr-lst'
            foreach                                 \ pr-lst sqr1 act0 adj-lnk sqr-lst' sqr-lnk sqrx
                \ Check if square is adjacent to the given square.
                #5 pick                             \ pr-lst sqr1 act0 adj-lnk sqr-lst' sqr-lnk sqrx sqr1
                squares-adjacent?                   \ pr-lst sqr1 act0 adj-lnk sqr-lst' sqr-lnk bool
                if
                    dup link-get-data               \ pr-lst sqr1 act0 adj-lnk sqr-lst' sqr-lnk sqrx
                    #5 pick                         \ pr-lst sqr1 act0 adj-lnk sqr-lst' sqr-lnk sqrx sqr1
                    squares-compatible?             \ pr-lst sqr1 act0 adj-lnk sqr-lst' sqr-lnk char
                    [char] F =                      \ pr-lst sqr1 act0 adj-lnk sqr-lst' sqr-lnk bool
                    if
                        \ Make region from pair.
                        dup link-get-data           \ pr-lst sqr1 act0 adj-lnk sqr-lst' sqr-lnk sqrx
                        square-get-state            \ pr-lst sqr1 act0 adj-lnk sqr-lst' sqr-lnk stax
                        #5 pick                     \ pr-lst sqr1 act0 adj-lnk sqr-lst' sqr-lnk stax sqr1
                        square-get-state            \ pr-lst sqr1 act0 adj-lnk sqr-lst' sqr-lnk stax sta1
                        \ cr ." pair: " over .state space dup .state cr
                        region-new                  \ pr-lst sqr1 act0 adj-lnk sqr-lst' sqr-lnk prx

                        \ Check new pair.
                        [ ' regions-eq? ] literal   \ pr-lst sqr1 act0 adj-lnk sqr-lst' sqr-lnk prx xt
                        over                        \ pr-lst sqr1 act0 adj-lnk sqr-lst' sqr-lnk prx xt prx
                        #6 pick                     \ pr-lst sqr1 act0 adj-lnk sqr-lst' sqr-lnk prx xt prx act0
                        action-get-adj-pairs        \ pr-lst sqr1 act0 adj-lnk sqr-lst' sqr-lnk prx xt prx adj-prs
                        list-member?                \ pr-lst sqr1 act0 adj-lnk sqr-lst' sqr-lnk prx bool
                        if
                            region-deallocate
                        else
                            \ Store pair.
                            dup                     \ pr-lst sqr1 act0 adj-lnk sqr-lst' sqr-lnk prx prx
                            #7 pick                 \ pr-lst sqr1 act0 adj-lnk sqr-lst' sqr-lnk prx prx pr-lst
                            region-list-push-nosubs \ pr-lst sqr1 act0 adj-lnk sqr-lst' sqr-lnk prx bool
                            if
                                drop
                            else
                                region-deallocate
                            then
                        then
                    then
                then
            next-item
            square-list-deallocate                  \ pr-lst sqr1 act0 adj-lnk
        then
    next-item

                                                    \ pr-lst sqr1 act0
    \ Return.
    2drop                                           \ pr-lst

    check-list-return
    \ cr ." action-check-square-for-new-adj-pairs2: end:   " .stack cr
;

\ Processes to run after a change occured in the incompatible pairs,
\ which will have changed the adjacent pair regions, and/or
\ the non-adjacent pair regions.
: action-incompatible-pairs-changed ( act0 -- )
    \ Check args.
    assert( tos is-action? )
    \ cr ." action-incompatible-pairs-changed: start: " cr

    dup action-recalc-possible-regions                  \ act0
    dup _action-delete-orphaned-groups                  \ act0
    dup action-add-possible-groups                      \ act0
    action-update-groups-from-corner-clusters           \ act0
    \ cr ." action-incompatible-pairs-changed: end: " cr
;

\ Check for, adjacent, dissimilar, pairs, of a given square,
\ where the pair is in an adj-pair derived region.
\ If any found, recalculate a few things.
: action-check-square-for-new-adj-pairs  ( sqr1 act0 -- bool )
    \ Check args.
    assert( tos is-action? )
    assert( nos is-square? )
    \ cr ." action-check-square-for-new-adj-pairs: start: " .stack cr

    2dup action-check-square-for-new-adj-pairs2 \ sqr1 act0, pr-lst' t | f
    ifnot
        2drop
        false
        \ cr ." action-check-square-for-new-adj-pairs: exit 1: " .stack cr
        exit
    then

    cr over .action-inst-ids ." Adding adjacent pairs: " dup .region-list space ." cur: " over action-get-adj-pairs .region-list cr

    \ Add adjacent pairs, update adjacent pair regions with incremental calculations.
    over action-get-adj-pairs                   \ sqr1 act0 pr-lst' adj-prs
    over                                        \ sqr1 act0 pr-lst' adj-prs pr-lst'
    foreach                                     \ sqr1 act0 pr-lst' adj-prs pr-lnk prx
        \ Add pair to pair list.
        #2 pick                                 \ sqr1 act0 pr-lst' adj-prs pr-lnk prx adj-prs
        region-list-push-nosups                 \ sqr1 act0 pr-lst' adj-prs pr-lnk bool
        if
            \ Update adjacent pair regions.
            dup link-get-data                       \ sqr1 act0 pr-lst' adj-prs pr-lnk prx
            region-get-states                       \ sqr1 act0 pr-lst' adj-prs pr-lnk sta-1 sta-0
            state-~a+~b                             \ sqr1 act0 pr-lst' adj-prs pr-lnk reg-lst'
            #4 pick action-get-adj-regions          \ sqr1 act0 pr-lst' adj-prs pr-lnk reg-lst' adj-regs
            over region-list-intersections-nosubs   \ sqr1 act0 pr-lst' adj-prs pr-lnk reg-lst' adj-regs'
            #5 pick _action-update-adj-regions      \ sqr1 act0 pr-lst' adj-prs pr-lnk reg-lst'
            region-list-deallocate                  \ sqr1 act0 pr-lst' adj-prs pr-lnk
        else
            cr #3 pick .action-inst-ids ." Unneeded add of adj pair: " dup link-get-data .region cr
            abort
        then
    next-item
                                                \ sqr1 act0 pr-lst' adj-prs
    drop region-list-deallocate                 \ sqr1 act0

    \ Recalc.
    dup action-remove-orphaned-nadj-pairs       \ sqr1 act0 bool
    if
        dup action-recalc-nadj-pair-regions     \ sqr1 act0
    then

   \  action-incompatible-pairs-changed           \ sqr1

    \ Return.
    2drop
    true
    \ cr ." action-check-square-for-new-adj-pairs: end: " .stack cr
;

\ Check for, non-adjacent, dissimilar, pairs, of a given square,
\ where the pair is in a possible region.
: action-check-square-for-new-nadj-pairs2 ( sqr1 act0 -- pr-lst t | f )
    \ Check args.
    assert( tos is-action? )
    assert( nos is-square? )
    \ cr ." action-check-square-for-new-nadj-pairs2: start: " cr

    \ Init return list.
    list-new -rot                                   \ pr-lst sqr1 act0

    dup action-get-adj-regions                      \ pr-lst sqr1 act0 adj-regs

    foreach                                         \ pr-lst sqr1 act0 adj-lnk adj-regx
        \ Check if given square is within the adjacent region.
        #3 pick square-get-state                    \ pr-lst sqr1 act0 adj-lnk adj-regx sta1
        swap region-superset-of-state?              \ pr-lst sqr1 act0 adj-lnk bool
        if
            \ Check if any squares in the region are adjacent the given square.
            dup link-get-data                       \ pr-lst sqr1 act0 adj-lnk adj-regx
            #2 pick action-get-squares              \ pr-lst sqr1 act0 adj-lnk adj-regx sqr-lst
            square-list-in-region                   \ pr-lst sqr1 act0 adj-lnk, sqr-lst' t | f
            invert abort" no squares is adjacent pair region?" \ s/b at least one, the given square.

            \ Check each square against the given square.
            dup                                     \ pr-lst sqr1 act0 adj-lnk sqr-lst' sqr-lst'
            foreach                                 \ pr-lst sqr1 act0 adj-lnk sqr-lst' sqr-lnk sqrx
                \ Check if square is adjacent to the given square.
                #5 pick                             \ pr-lst sqr1 act0 adj-lnk sqr-lst' sqr-lnk sqrx sqr1
                squares-adjacent?                   \ pr-lst sqr1 act0 adj-lnk sqr-lst' sqr-lnk bool
                ifnot
                    dup link-get-data               \ pr-lst sqr1 act0 adj-lnk sqr-lst' sqr-lnk sqrx
                    #5 pick                         \ pr-lst sqr1 act0 adj-lnk sqr-lst' sqr-lnk sqrx sqr1
                    squares-compatible?             \ pr-lst sqr1 act0 adj-lnk sqr-lst' sqr-lnk char
                    [char] F =                      \ pr-lst sqr1 act0 adj-lnk sqr-lst' sqr-lnk bool
                    if
                        \ Make region of pair.
                        dup link-get-data           \ pr-lst sqr1 act0 adj-lnk sqr-lst' sqr-lnk sqrx
                        square-get-state            \ pr-lst sqr1 act0 adj-lnk sqr-lst' sqr-lnk stax
                        #5 pick square-get-state    \ pr-lst sqr1 act0 adj-lnk sqr-lst' sqr-lnk stax sta1
                        region-new                  \ pr-lst sqr1 act0 adj-lnk sqr-lst' sqr-lnk prx

                        \ Check against current nadj pairs.
                        dup                         \ pr-lst sqr1 act0 adj-lnk sqr-lst' sqr-lnk prx prx
                        #5 pick                     \ pr-lst sqr1 act0 adj-lnk sqr-lst' sqr-lnk prx prx act0
                        action-get-nadj-pairs       \ pr-lst sqr1 act0 adj-lnk sqr-lst' sqr-lnk prx prx nadj-prs
                        region-list-any-subset-of?  \ pr-lst sqr1 act0 adj-lnk sqr-lst' sqr-lnk prx bool
                        if
                            region-deallocate       \ pr-lst sqr1 act0 adj-lnk sqr-lst' sqr-lnk
                        else
                            \ Store new pair.
                            dup                     \ pr-lst sqr1 act0 adj-lnk sqr-lst' sqr-lnk prx prx
                            #7 pick                 \ pr-lst sqr1 act0 adj-lnk sqr-lst' sqr-lnk prx prx pr-lst
                            region-list-push-nosups \ pr-lst sqr1 act0 adj-lnk sqr-lst' sqr-lnk prx bool
                            if
                                drop
                            else
                                region-deallocate
                            then
                        then
                    then
                then
            next-item
            square-list-deallocate                  \ pr-lst sqr1 act0 adj-lnk
        then
    next-item

                                                    \ pr-lst sqr1 act0
    \ Return.
    2drop                                           \ pr-lst

    check-list-return
    \ cr ." action-check-square-for-new-nadj-pairs2: end: " cr
;

\ Check for, non-adjacent, dissimilar, pairs, of a given square,
\ where the pair is in an adj-pair derived region.
\ If any found, recalculate a few things.
: action-check-square-for-new-nadj-pairs  ( sqr1 act0 -- bool )
    \ Check args.
    assert( tos is-action? )
    assert( nos is-square? )

    2dup action-check-square-for-new-nadj-pairs2    \ sqr1 act0, pr-lst' t | f
    ifnot
        2drop
        false
        exit
    then

    \ cr over .action-inst-ids space ." Adding non-adjacent pairs: " dup .region-list cr
    cr ." Adding non-adjacent pairs: " dup .region-list space ." cur: " over action-get-nadj-pairs .region-list cr

                                                \ sqr1 act0 pr-lst' bool

    \ Add new non-adjacent pairs, update non-adjacent regions with incremental calculations.
    over action-get-nadj-pairs                  \ sqr1 act0 pr-lst' nadj-prs
    over                                        \ sqr1 act0 pr-lst' nadj-prs pr-lst'
    foreach                                     \ sqr1 act0 pr-lst' nadj-prs pr-lnk prx
        \ Add pair to pair list.
        #2 pick                                 \ sqr1 act0 pr-lst' nadj-prs pr-lnk prx nadj-prs
        region-list-push-nosups                 \ sqr1 act0 pr-lst' nadj-prs pr-lnk bool
        if
            \ Update adjacent pair regions.
            dup link-get-data                       \ sqr1 act0 pr-lst' nadj-prs pr-lnk prx
            region-get-states                       \ sqr1 act0 pr-lst' nadj-prs pr-lnk sta-1 sta-0
            state-~a+~b                             \ sqr1 act0 pr-lst' nadj-prs pr-lnk reg-lst'
            #4 pick action-get-nadj-regions         \ sqr1 act0 pr-lst' nadj-prs pr-lnk reg-lst' nadj-regs
            over region-list-intersections-nosubs   \ sqr1 act0 pr-lst' nadj-prs pr-lnk reg-lst' nadj-regs'
            #5 pick _action-update-nadj-regions     \ sqr1 act0 pr-lst' nadj-prs pr-lnk reg-lst'
            region-list-deallocate                  \ sqr1 act0 pr-lst' nadj-prs pr-lnk
        else
            dup link-get-data cr ." Unneeded add of nadj pair: " .region cr
            abort
        then
    next-item
                                                \ sqr1 act0 pr-lst' nadj-prs
    drop region-list-deallocate                 \ sqr1 act0

    \ Return.
    2drop
    true
;

\ Check incompatible adjacent pairs for a changed square.
\ Return true if anything changed.
: action-check-adj-pairs-changed-square ( sqr1 act0 -- bool )
    \ Check args.
    assert( tos is-action? )
    assert( nos is-square? )

    \ Init bool to return.
    false                                       \ sqr1 act0 bool

    \ Remove invalidated adjacent pairs.
    #2 pick #2 pick action-get-adj-pairs        \ sqr1 act0 bool sqr1 adj-prs
    #3 pick                                     \ sqr1 act0 bool sqr1 adj-prs act0
    action-remove-pairs-no-longer-incompatible  \ sqr1 act0 bool bool

    dup                                         \ sqr1 act0 bool bool bool
    if
        #2 pick                                 \ sqr1 act0 bool bool act0
        action-recalc-adj-pair-regions          \ sqr1 act0 bool bool
    then
    or                                          \ sqr1 act0 bool

    #2 pick #2 pick                             \ sqr1 act0 bool sqr1 act0
    action-check-square-for-new-adj-pairs       \ sta1 act0 bool bool

    \ Combine bools.
    or                                          \ sta1 act0 bool
    nip nip
;

\ Check incompatible non-adjacent pairs for a changed square.
\ Return true if anything changed.
: action-check-nadj-pairs-changed-square ( sqr1 act0 -- bool )
    \ Check args.
    assert( tos is-action? )
    assert( nos is-square? )

    \ Init return bool.
    false                                       \ sqr1 act0 bool
    \ Remove invalidated non-adjacent pairs.
    #2 pick #2 pick action-get-nadj-pairs       \ sqr1 act0 bool sqr1 nadj-prs
    #3 pick                                     \ sqr1 act0 bool sqr1 nadj-prs act0
    action-remove-pairs-no-longer-incompatible  \ sqr1 act0 bool bool

    dup                                         \ sqr1 act0 bool bool bool
    if
        #2 pick                                 \ sqr1 act0 bool bool act0
        action-recalc-nadj-pair-regions         \ sqr1 act0 bool bool
    then

    or                                          \ sqr1 act0 bool

    #2 pick #2 pick                             \ sqr1 act0 bool sqr1 act0
    action-check-square-for-new-nadj-pairs      \ sta1 act0 bool bool

    \ Combine bools.
    or                                          \ sta1 act0 bool
    nip nip
;

\ Check incompatible pairs with a new, or updated, square.
: action-check-incompatible-pairs-changed-square ( sqr1 act0 -- )
    \ Check args.
    assert( tos is-action? )
    assert( nos is-square? )
    \ cr ." action-check-incompatible-pairs-changed-square: start: " .stack cr

    2dup action-check-adj-pairs-changed-square              \ sqr1 act0 bool

    #2 pick #2 pick action-check-nadj-pairs-changed-square  \ sqr1 act0 bool bool

    or                                                      \ sqr1 act0 bool

    if
        action-incompatible-pairs-changed                   \ sqr1
        drop
    else
        2drop
    then
;

\ Check incompatible pairs with a new, or updated, square.
: action-check-incompatible-pairs-new-square ( sqr1 act0 -- )
    \ Check args.
    assert( tos is-action? )
    assert( nos is-square? )
    \ cr ." action-check-incompatible-pairs-new-square: start: " cr

    2dup action-check-square-for-new-adj-pairs      \ sqr1 act0 bool

    #2 pick #2 pick                                 \ sqr1 act0 bool sqr1 act0
    action-check-square-for-new-nadj-pairs          \ sqr1 act0 bool bool

    or                                                  \ sqr1 act0 bool

    if
        action-incompatible-pairs-changed               \ sqr1
        drop
        \ cr ." action-check-incompatible-pairs-new-square: end 1: " cr
    else
        2drop
        \ cr ." action-check-incompatible-pairs-new-square: end 2: " cr
    then
;

\ ********************************
\ * End incompatible pair logic. *
\ ********************************

\ Add a sample, return true if the sample changed
\ a square.
: action-add-sample ( smpl1 act0 -- bool )
    \ Check args.
    assert( tos is-action? )
    assert( nos is-sample? )
    \ cr ." action-add-sample: start: " cr

    over sample-get-initial     \ smpl1 act0 initial
    over action-find-square     \ smpl1 act0, sqr t | f
    if
        \ Update square.
        rot                     \ act0 sqr smpl1
        over                    \ act0 sqr smpl1 sqr
        square-add-sample       \ act0 sqr bool
        cr #2 pick .action-inst-ids ." : Updated square: " over .square cr
        if
            \ Square changed.
            swap                \ sqr act0

            2dup action-update-groups-with-changed-square

            action-check-incompatible-pairs-changed-square  \
            true
            \ cr ." action-add-sample: exit 1: " cr
            exit
        then

        \ Square did not change.
        2drop                   \
        false
        \ cr ." action-add-sample: exit 2: " cr
        exit
    then

    \ Make new square.
    swap                        \ act0 smpl1
    square-new                  \ act0 sqr
    cr over .action-inst-ids ." : Adding new square: " dup .square cr

    \ Add new square.
    swap 2dup                   \ sqr act0 sqr act0
    action-get-squares          \ sqr act0 sqr sqr-lst
    list-push-struct            \ sqr act0

    2dup action-update-groups-with-new-square

    dup action-add-possible-groups

    action-check-incompatible-pairs-new-square  \
    true
    \ cr ." action-add-sample: end: " cr
;

\ Get a sample from an action.
\ The passed state s/b the domain current state.
: action-get-sample ( sta1 act0 -- smpl )
    \ cr ." action-get-sample: start" cr
    \ Check args.
    assert( tos is-action? )
    assert( nos is-state? )

    2dup                    \ sta1 act0 sta1 act0
    action-get-function     \ sta1 act0 sta1 xt
    execute                 \ sta1 act0 r-sta
    rot                     \ act0 r-sta sta1
    sample-new              \ act0 smpl'

    cr over .action-inst-ids space dup .sample cr

    tuck                    \ smpl' act0 smpl'
    swap                    \ smpl' smpl' act0

    action-add-sample       \ smpl bool
    drop sample-copy        \ smpl'
;

\ Get a sample from an action, for an actionstep/planstep.
\ The passed state s/b the domain current state.
\ If a square exists foc the state, update it,
\ else do not create a new square.
: action-get-sample-step ( sta1 act0 -- smpl )
    \ cr ." action-get-sample: start" cr
    \ Check args.
    assert( tos is-action? )
    assert( nos is-state? )

    2dup                    \ sta1 act0 sta1 act0
    action-get-function     \ sta1 act0 sta1 xt
    execute                 \ sta1 act0 r-sta
    rot                     \ act0 r-sta sta1
    sample-new              \ act0 smpl'

    cr over .action-inst-ids space dup .sample cr

    \ Upate square, if it exists.
    dup sample-get-initial      \ act0 smpl' initial
    #2 pick action-find-square  \ act0 smpl', sqr t | f
    if
        \ Update square.
        2dup                    \ act0 smpl' sqr smpl' sqr
        square-add-sample       \ act0 smpl sqr bool
        cr #3 pick .action-inst-ids ." : Updated square: " over .square cr
        if
            \ Square changed.
            rot                \ smpl sqr act0

            2dup action-update-groups-with-changed-square   \ smpl sqr act0

            action-check-incompatible-pairs-changed-square  \ smpl
            sample-copy                                     \ smpl'
        else
            drop nip            \ smpl
            sample-copy         \ smpl'
        then
        exit
    then

    nip                         \ smpl'
;

\ Take an actionstep.
\ Avoid creating a new square, unless the result is not as expected.
: action-take-step ( actstp1 act0 -- smpl' )
     \ Check args.
    assert( tos is-action? )
    assert( nos is-actionstep? )

    over actionstep-get-from    \ actstp1 act0 sta-f
    over                        \ actstp1 act0 sta-f act0
    action-get-sample-step      \ actstp1 act0 smpl'

    \ Check results.
    dup sample-get-result       \ actstp1 act0 smpl' smpl-t
    #3 pick actionstep-get-to   \ actstp1 act0 smpl' smpl-t actstp-t
    states-eq?                  \ actstp1 act0 smpl' bool

    \ Check possible alt results.
    #3 pick                     \ actstp1 act0 smpl' bool actstp1
    actionstep-get-alt-to       \ actstp1 act0 smpl' bool alt-t
    ?dup if
        #2 pick                 \ actstp1 act0 smpl' bool alt-t smpl'
        sample-get-result       \ actstp1 act0 smpl' bool alt-t sta-t
        states-eq?              \ actstp1 act0 smpl' bool bool
        or                      \ actstp1 act0 smpl' bool
    then

    if
        \ Result is expected.
        nip nip                 \ smpl'
        exit
    then

    \ Results not as expected. Add new square if needed.
    dup sample-get-initial      \ actstp1 act0 smpl' smpl-f
    #2 pick action-get-squares  \ actstp1 act0 smpl' smpl-f sqr-lst
    square-list-find            \ actstp1 act0 smpl', sqr t | f
    if
        \ Square exists, it has already been updated.
        drop                    \ actstp1 act0 smpl'
        nip nip
        exit
    then

    \ Make new square.          \ actstp1 act0 smpl'
    tuck  square-new            \ actstp1 smpl act0 sqr

    \ Add new square.
    cr over .action-inst-ids ." : Adding new square: " dup .square cr
    swap 2dup                   \ actstp1 smpl sqr act0 sqr act0
    action-get-squares          \ actstp1 smpl sqr act0 sqr sqr-lst
    list-push-struct            \ actstp1 smpl sqr act0

    2dup action-update-groups-with-new-square

    dup action-add-possible-groups

    action-check-incompatible-pairs-new-square  \ actstp1 smpl
    nip                                         \ smpl
    sample-copy                                 \ smpl'
;

: action-get-forward-steps ( from-sta1 act0 -- actstp-lst t | f )
    \ Check args.
    assert( tos is-action? )
    assert( nos is-state? )

    \ cr ." action-get-forward-steps: start: " .stack cr

    \ Init return list.
    list-new swap                       \ f-sta1 ret act0

    action-get-groups                   \ f-sta1 ret grp-lst
    foreach                             \ f-sta1 ret grp-lnk grpx
        #3 pick swap                    \ f-sta1 ret grp-lnk f-sta1 grpx
        group-get-forward-step          \ f-sta1 ret grp-lnk, actstp t | f
        if
            #2 pick                     \ f-sta1 ret grp-lnk actstp ret
            list-push-struct            \ f-sta1 ret grp-lnk
        then
    next-item
                                        \ f-sta1 ret
    nip                                 \ ret

    check-list-return
    \ cr ." action-get-forward-steps: end: " .stack cr
;

\ Set the action and domain ids of a list of needs.
: action-set-ids ( ned-lst1 act0 -- )
    \ Check args.
    assert( tos is-action? )
    assert( nos is-actneed-list? )

    action-get-inst-ids     \ ned-lst1 act-id dom-id    Corners:              (crn s0110 rXX1X (s0100))

    rot                     \ act-id dom-id ned-lst1

    foreach                 \ act-id dom-id ned-lnk actnedx
        #3 pick             \ act-id dom-id ned-lnk actnedx act-id
        over actneed-set-act-inst-id
        #2 pick             \ act-id dom-id ned-lnk actnedx dom-id
        swap actneed-set-dom-inst-id
    next-item
                            \ act-id dom-id
    2drop
;

: action-make-need-dis ( tkn3 sta2 typ1 act0 -- actned )
    \ Check args.
    assert( tos is-action? )
    assert( nos dup actneed-type-cls = swap actneed-type-ils = or )
    assert( 3os is-state? )
    assert( 4os sb-token? )

    action-get-inst-ids         \ tkn3 sta2 typ1 act-id dom-id

    actneed-new
;

\ Return a list of squares in a region, that have a region-local maximum pn value.
: action-max-pn-squares-in-region ( reg1 act0 -- sqr-lst t | f )
    \ Check args.
    assert( tos is-action? )
    \ cr ." action-max-pn-squares-in-region: start" cr

    \ Get squares in reg2.
    action-get-squares          \ reg1 sqr-lst
    square-list-in-region       \ sqr-lst1' t | f
    ifnot
        false
        \ cr ." action-max-pn-squares-in-region: exit 1" cr
        exit
    then

    dup                         \ sqr-lst1' sqr-lst1'
    square-list-max-pn-squares  \ sqr-lst1' max-lst

    swap square-list-deallocate \ max-lst
    \ cr ." action-max-pn-squares-in-region: end" cr
;

\ Return a list of squares in a region.
: action-squares-in-region ( reg1 act0 -- sqr-lst t | f )
    \ Check args.
    assert( tos is-action? )
    \ cr ." action-squares-in-region: start" cr

    \ Get squares in reg2.
    action-get-squares          \ reg1 sqr-lst
    square-list-in-region       \ sqr-lst1' t | f

    \ cr ." action-squares-in-region: end" cr
;

\ Compare the squares in two regions.
\ If there is any incompatible pair, return true.
: action-regions-squares-compatible? ( reg2 reg1 act0 -- bool )
    \ Check args.
    assert( tos is-action? )
    assert( nos is-region? )
    assert( 3os is-region? )
    \ cr ." action-regions-squares-compatible?: start " #2 pick .region space over .region cr

    \ Get squares for reg1.
    tuck                            \ reg2 act0 reg1 act0
    action-squares-in-region        \ reg2 act0, sqr-lst1' t | f
    ifnot
        2drop
        true
        \ cr ." action-regions-squares-compatible?: exit 1" cr
        exit
    then

    \ Get squares for reg2.
    -rot                            \ sqr-lst1' reg2 act0
    action-squares-in-region        \ sqr-lst1', sqr-lst2' t | f
    ifnot
        square-list-deallocate
        true
        \ cr ." action-regions-squares-compatible?: exit 2" cr
        exit
    then

    \ Compare the two lists.
    2dup                                    \ sqr-lst1' sqr-lst2' sqr-lst1' sqr-lst2'
    square-lists-union-ok?                  \ sqr-lst1' sqr-lst2' bool

    \ Return.
    swap square-list-deallocate \ sqr-lst1' bool
    swap square-list-deallocate \ bool
    \ cr ." action-regions-squares-compatible?: end: " dup .bool cr
;

\ Return needs that will decrease possible region uncertainty,
\ Given the current domain state and an action.
: action-calc-resolve-uncertainty-needs ( sta1 act0 -- ned-lst t | f)
    \ Check arg.
    assert( tos is-action? )
    assert( nos is-state? )
    \ cr ." action-calc-resolve-uncertainty-needs: start" cr

    \ Init return list.
    list-new -rot                           \ ret-lst sta1 act0
    dup action-get-squares                  \ ret-lst sta1 act0 sqr-lst
    over action-get-defining-regions        \ ret-lst sta1 act0 sqr-lst def-regs
    list-get-links                          \ ret-lst sta1 act0 sqr-lst def-lnk
    begin
        ?dup
    while
        dup link-get-next                  \ ret-lst sta1 act0 sqr-lst def-lnk lnk-nxt
        begin
            ?dup
        while
            over link-get-data              \ ret-lst sta1 act0 sqr-lst def-lnk lnk-nxt pos-reg
            over link-get-data              \ ret-lst sta1 act0 sqr-lst def-lnk lnk-nxt pos-reg nxt-reg
            region-intersection             \ ret-lst sta1 act0 sqr-lst def-lnk lnk-nxt, reg-int' t | f
            if
                \ cr ." intersection found: "
                \ #2 pick link-get-data .region
                \ space ." and: "
                \ over link-get-data .region
                \ space ." at: "
                \ dup .region

                #2 pick                 \ ret-lst sta1 act0 sqr-lst def-lnk lnk-nxt reg-int' def-lnk
                link-get-data           \ ret-lst sta1 act0 sqr-lst def-lnk lnk-nxt reg-int' def-reg

                #2 pick                 \ ret-lst sta1 act0 sqr-lst def-lnk lnk-nxt reg-int' def-lnk lnk-nxt
                link-get-data           \ ret-lst sta1 act0 sqr-lst def-lnk lnk-nxt reg-int' def-reg nxt-reg

                #6 pick                 \ ret-lst sta1 act0 sqr-lst def-lnk lnk-nxt reg-int' def-reg nxt-reg act0
                action-regions-squares-compatible?
                ifnot
                    \ Make token for need.
                    dup region-string token-new \ ret-lst sta1 act0 sqr-lst def-lnk lnk-nxt reg-int' tkn
                    invert abort" token-new failed?"

                    s"  intersection of "       \ ret-lst sta1 act0 sqr-lst def-lnk lnk-nxt reg-int' tkn c-addr u
                    #2 pick token-concatenate   \ ret-lst sta1 act0 sqr-lst def-lnk lnk-nxt reg-int' tkn bool
                    invert abort" token-concatenate failed?"

                    #3 pick link-get-data region-string \ ret-lst sta1 act0 sqr-lst def-lnk lnk-nxt reg-int' tkn c-addr u
                    #2 pick token-concatenate   \ ret-lst sta1 act0 sqr-lst def-lnk lnk-nxt reg-int' tkn bool
                    invert abort" token-concatenate failed?"

                    s"  and "                   \ ret-lst sta1 act0 sqr-lst def-lnk lnk-nxt reg-int' tkn c-addr u
                    #2 pick token-concatenate   \ ret-lst sta1 act0 sqr-lst def-lnk lnk-nxt reg-int' tkn bool
                    invert abort" token-concatenate failed?"

                    #2 pick link-get-data region-string \ ret-lst sta1 act0 sqr-lst def-lnk lnk-nxt reg-int' tkn c-addr u
                    #2 pick token-concatenate   \ ret-lst sta1 act0 sqr-lst def-lnk lnk-nxt reg-int' tkn bool
                    invert abort" token-concatenate failed?"

                    \ Check for squares, presumably non-pnc, in the intersection.
                    over                        \ ret-lst sta1 act0 sqr-lst def-lnk lnk-nxt reg-int' tkn reg-int'
                    #6 pick                     \ ret-lst sta1 act0 sqr-lst def-lnk lnk-nxt reg-int' tkn reg-int' act0
                    action-get-squares          \ ret-lst sta1 act0 sqr-lst def-lnk lnk-nxt reg-int' tkn reg-int' sqr-lst
                    square-list-in-region       \ ret-lst sta1 act0 sqr-lst def-lnk lnk-nxt reg-int' tkn, sqr-lst' t | f
                    if                          \ ret-lst sta1 act0 sqr-lst def-lnk lnk-nxt reg-int' tkn, sqr-lst'
                        \ Make need for each square state.
                        dup                         \ ret-lst sta1 act0 sqr-lst def-lnk lnk-nxt reg-int' tkn sqr-lst' sqr-lst'
                        square-list-max-samples     \ ret-lst sta1 act0 sqr-lst def-lnk lnk-nxt reg-int' tkn sqr-lst', sqr-max-lst' t | f
                        invert abort" no max sample squares found?"
                        swap square-list-deallocate \ ret-lst sta1 act0 sqr-lst def-lnk lnk-nxt reg-int' tkn sqr-max-lst'
                        dup                         \ ret-lst sta1 act0 sqr-lst def-lnk lnk-nxt reg-int' tkn sqr-max-lst' sqr-max-lst'
                        foreach                     \ ret-lst sta1 act0 sqr-lst def-lnk lnk-nxt reg-int' tkn sqr-max-lst' sqr-max-lnk sqrx
                            \ Make need.
                            #3 pick swap            \ ret-lst sta1 act0 sqr-lst def-lnk lnk-nxt reg-int' tkn sqr-max-lst' sqr-max-lnk tkn sqrx
                            square-get-state        \ ret-lst sta1 act0 sqr-lst def-lnk lnk-nxt reg-int' tkn sqr-max-lst' sqr-max-lnk tkn sta
                            actneed-type-resunc     \ ret-lst sta1 act0 sqr-lst def-lnk lnk-nxt reg-int' tkn sqr-max-lst' sqr-max-lnk tkn sta typ
                            #10 pick                \ ret-lst sta1 act0 sqr-lst def-lnk lnk-nxt reg-int' tkn sqr-max-lst' sqr-max-lnk tkn sta typ act0
                            action-get-inst-ids     \ ret-lst sta1 act0 sqr-lst def-lnk lnk-nxt reg-int' tkn sqr-max-lst' sqr-max-lnk tkn sta typ act-id dom-id
                            actneed-new             \ ret-lst sta1 act0 sqr-lst def-lnk lnk-nxt reg-int' tkn sqr-max-lst' sqr-max-lnk aned

                            \ Store need.
                            #10 pick                \ ret-lst sta1 act0 sqr-lst def-lnk lnk-nxt reg-int' tkn sqr-max-lst' sqr-max-lnk aned ret-lst
                            list-push-struct        \ ret-lst sta1 act0 sqr-lst def-lnk lnk-nxt reg-int' tkn sqr-max-lst' sqr-max-lnk
                        next-item

                        square-list-deallocate      \ ret-lst sta1 act0 sqr-lst def-lnk lnk-nxt reg-int' tkn
                        drop                        \ ret-lst sta1 act0 sqr-lst def-lnk lnk-nxt reg-int'
                    else                            \ ret-lst sta1 act0 sqr-lst def-lnk lnk-nxt reg-int' tkn
                        \ Make need.

                        \ Get state in region, if needed.
                        #6 pick #2 pick                 \ ret-lst sta1 act0 sqr-lst def-lnk lnk-nxt reg-int' tkn sta1 reg-int'
                        region-superset-of-state?       \ ret-lst sta1 act0 sqr-lst def-lnk lnk-nxt reg-int' tkn bool
                        if
                            #6 pick state-copy          \ ret-lst sta1 act0 sqr-lst def-lnk lnk-nxt reg-int' tkn sta1
                        else
                            #6 pick #2 pick swap        \ ret-lst sta1 act0 sqr-lst def-lnk lnk-nxt reg-int' tkn reg-int' sta1
                            state-translate-to-region   \ ret-lst sta1 act0 sqr-lst def-lnk lnk-nxt reg-int' tkn sta
                        then

                        actneed-type-resunc             \ ret-lst sta1 act0 sqr-lst def-lnk lnk-nxt reg-int' tkn sta typ
                        #7 pick action-get-inst-ids     \ ret-lst sta1 act0 sqr-lst def-lnk lnk-nxt reg-int' tkn sta typ act-id dom-id
                        actneed-new                     \ ret-lst sta1 act0 sqr-lst def-lnk lnk-nxt reg-int' aned'

                        \ Store need.
                        #7 pick list-push-struct        \ ret-lst sta1 act0 sqr-lst def-lnk lnk-nxt reg-int'
                    then
                then
                                                        \ ret-lst sta1 act0 sqr-lst def-lnk lnk-nxt reg-int'
                region-deallocate
            then
            link-get-next
        repeat
                                            \ ret-lst sta1 act0 sqr-lst def-lnk
        link-get-next
    repeat
                                            \ ret-lst sta1 act0 sqr-lst
    2drop drop                              \ ret-lst

    check-list-return
    \ cr ." action-calc-resolve-uncertainty-needs: end" cr
;

\ Make a Confirm Corner need, given a state and corner.
: action-make-need-cc ( sta2 crn1 act0 -- ned )
    \ Check args.
    assert( tos is-action? )
    assert( nos is-corner? )
    assert( 3os is-state? )

    \ Make token, describing the corners
    swap corner-string          \ sta2 act0 c-addr n
    token-new                   \ sta2 act0 tkn t | f
    invert abort" token-new failed?"
    -rot                        \ tkn sta2 act0

    actneed-type-cc swap        \ tkn sta2 typ act0
    action-get-inst-ids         \ tkn sta2 typ act-id dom-id

    actneed-new
;

\ Return needs to confirm corner clusters.
: action-get-corner-clusters-needs ( act0 -- ned-lst t | f )
    \ Check arg.
    assert( tos is-action? )

    dup action-get-corner-clusters              \ act0 crn-clstrs
    list-is-empty?
    if
        drop
        false
        exit
    then

    \ Init need-list, to return.
    list-new swap                               \ ned-lst act0

    \ Init state list, to avoid duplicate needs.
    list-new swap                               \ ned-lst sta-lst' act0

    \ Get corner clusters.
    dup action-get-corner-clusters              \ ned-lst sta-lst' act0 crn-clstrs

    \ For each cluster.
    foreach                                         \ ned-lst sta-lst' act0 crn-clstrs-lnk crn-clstr-x
        \ For each corner of the current clsuter.
        foreach                                     \ ned-lst sta-lst' act0 crn-clstrs-lnk crn-clstr-lnk crn-x
            \ Check the anchor state.
            corner-get-anchor-state                 \ ned-lst sta-lst' act0 crn-clstrs-lnk crn-clstr-lnk anc-sta

            \ Check if the state has not been processed yet.
            #4 pick                                 \ ned-lst sta-lst' act0 crn-clstrs-lnk crn-clstr-lnk anc-sta sta-lst'
            state-list-state-in?                    \ ned-lst sta-lst' act0 crn-clstrs-lnk crn-clstr-lnk bool
            ifnot
                dup link-get-data                   \ ned-lst sta-lst' act0 crn-clstrs-lnk crn-clstr-lnk crn-x

                \ Save state to state list.
                dup corner-get-anchor-state         \ ned-lst sta-lst' act0 crn-clstrs-lnk crn-clstr-lnk crn-x anc-sta
                #5 pick                             \ ned-lst sta-lst' act0 crn-clstrs-lnk crn-clstr-lnk crn-x anc-sta sta-lst'
                list-push-struct                    \ ned-lst sta-lst' act0 crn-clstrs-lnk crn-clstr-lnk crn-x

                \ Check state for need.
                corner-get-anchor-state             \ ned-lst sta-lst' act0 crn-clstrs-lnk crn-clstr-lnk anc-sta

                #3 pick                             \ ned-lst sta-lst' act0 crn-clstrs-lnk crn-clstr-lnk anc-sta act0
                action-find-square                  \ ned-lst sta-lst' act0 crn-clstrs-lnk crn-clstr-lnk, sqr t | f
                if
                    square-get-pnc                  \ ned-lst sta-lst' act0 crn-clstrs-lnk crn-clstr-lnk sqr bool
                    ifnot
                        \ Make a need for the state.
                        dup link-get-data           \ ned-lst sta-lst' act0 crn-clstrs-lnk crn-clstr-lnk crn-x
                        dup corner-get-anchor-state \ ned-lst sta-lst' act0 crn-clstrs-lnk crn-clstr-lnk crn-x sta-x
                        swap                        \ ned-lst sta-lst' act0 crn-clstrs-lnk crn-clstr-lnk sta-x crn-x
                        #4 pick                     \ ned-lst sta-lst' act0 crn-clstrs-lnk crn-clstr-lnk sta-x crn-x act0
                        action-make-need-cc         \ ned-lst sta-lst' act0 crn-clstrs-lnk crn-clstr-lnk actned

                        \ Store the need.
                        #5 pick                     \ ned-lst sta-lst' act0 crn-clstrs-lnk crn-clstr-lnk actned ned-lst
                        list-push-struct            \ ned-lst sta-lst' act0 crn-clstrs-lnk crn-clstr-lnk
                    then
                else
                    \ Make a need for the state.
                    dup link-get-data               \ ned-lst sta-lst' act0 crn-clstrs-lnk crn-clstr-lnk crn-x
                    dup corner-get-anchor-state     \ ned-lst sta-lst' act0 crn-clstrs-lnk crn-clstr-lnk crn-x sta-x
                    swap                            \ ned-lst sta-lst' act0 crn-clstrs-lnk crn-clstr-lnk sta-x crn-x
                    #4 pick                         \ ned-lst sta-lst' act0 crn-clstrs-lnk crn-clstr-lnk sta-x crn-x act0
                    action-make-need-cc             \ ned-lst sta-lst' act0 crn-clstrs-lnk crn-clstr-lnk actned

                    \ Store the need.
                    #5 pick                         \ ned-lst sta-lst' act0 crn-clstrs-lnk crn-clstr-lnk actned ned-lst
                    list-push-struct                \ ned-lst sta-lst' act0 crn-clstrs-lnk crn-clstr-lnk
                then
            then
                                                    \ ned-lst sta-lst' act0 crn-clstrs-lnk crn-clstr-lnk
            \ Check the adjacent, external states.
            dup link-get-data                       \ ned-lst sta-lst' act0 crn-clstrs-lnk crn-clstr-lnk crn-x

            corner-get-adjacent-states              \ ned-lst sta-lst' act0 crn-clstrs-lnk crn-clstr-lnk sta-lst
            foreach                                 \ ned-lst sta-lst' act0 crn-clstrs-lnk crn-clstr-lnk sta-lnk sta-x
                \ Check if the state has not been processed yet.
                #5 pick                             \ ned-lst sta-lst' act0 crn-clstrs-lnk crn-clstr-lnk sta-lnk sta-x sta-lst'
                state-list-state-in?                \ ned-lst sta-lst' act0 crn-clstrs-lnk crn-clstr-lnk sta-lnk bool
                ifnot
                    \ Save state to state list.
                    dup link-get-data               \ ned-lst sta-lst' act0 crn-clstrs-lnk crn-clstr-lnk sta-lnk sta-x
                    #5 pick                         \ ned-lst sta-lst' act0 crn-clstrs-lnk crn-clstr-lnk sta-lnk sta-x sta-lst'
                    list-push-struct                \ ned-lst sta-lst' act0 crn-clstrs-lnk crn-clstr-lnk sta-lnk

                    \ Check state for need.
                    dup link-get-data               \ ned-lst sta-lst' act0 crn-clstrs-lnk crn-clstr-lnk sta-lnk sta-x
                    #4 pick                         \ ned-lst sta-lst' act0 crn-clstrs-lnk crn-clstr-lnk sta-lnk sta-x act0
                    action-find-square              \ ned-lst sta-lst' act0 crn-clstrs-lnk crn-clstr-lnk sta-lnk, sqr t | f
                    if
                        square-get-pnc          \ ned-lst sta-lst' act0 crn-clstrs-lnk crn-clstr-lnk sta-lnk bool
                        ifnot
                            \ Make a need for the state.
                            dup link-get-data       \ ned-lst sta-lst' act0 crn-clstrs-lnk crn-clstr-lnk sta-lnk sta-x
                            #2 pick link-get-data   \ ned-lst sta-lst' act0 crn-clstrs-lnk crn-clstr-lnk sta-lnk sta-x crn-x
                            #5 pick                 \ ned-lst sta-lst' act0 crn-clstrs-lnk crn-clstr-lnk sta-lnk sta-x crn-x act0
                            action-make-need-cc     \ ned-lst sta-lst' act0 crn-clstrs-lnk crn-clstr-lnk sta-lnk actned

                            \ Store the need.
                            #6 pick                 \ ned-lst sta-lst' act0 crn-clstrs-lnk crn-clstr-lnk sta-lnk actned ned-lst
                            list-push-struct        \ ned-lst sta-lst' act0 crn-clstrs-lnk crn-clstr-lnk sta-lnk
                        then
                    else
                        \ Make a need for the state.
                        dup link-get-data           \ ned-lst sta-lst' act0 crn-clstrs-lnk crn-clstr-lnk sta-lnk sta-x
                        #2 pick link-get-data       \ ned-lst sta-lst' act0 crn-clstrs-lnk crn-clstr-lnk sta-lnk sta-x crn-x
                        #5 pick                     \ ned-lst sta-lst' act0 crn-clstrs-lnk crn-clstr-lnk sta-lnk sta-x crn-x act0
                        action-make-need-cc         \ ned-lst sta-lst' act0 crn-clstrs-lnk crn-clstr-lnk sta-lnk actned

                        \ Store the need.
                        #6 pick                     \ ned-lst sta-lst' act0 crn-clstrs-lnk crn-clstr-lnk sta-lnk actned ned-lst
                        list-push-struct            \ ned-lst sta-lst' act0 crn-clstrs-lnk crn-clstr-lnk sta-lnk
                    then
                then
            next-item
                                                \ ned-lst sta-lst' act0 crn-clstrs-lnk crn-clstr-lnk
        next-item
                                                \ ned-lst sta-lst' act0 crn-clstrs-lnk
    next-item

                                                \ ned-lst sta-lst' act0
    drop state-list-deallocate
    check-list-return
;

\ Delete excess data, after there are no more needs.
: action-delete-excess-data ( act0 -- )
    \ Check arg.
    assert( tos is-action? )
    cr ." action-delete-excess-data: start" cr

    \ Check nadj pairs.
    dup action-get-nadj-pairs           \ act0 nadj-prs
    list-is-not-empty? abort" nadj pairs?"

    \ Init list for states that must be kept.
    list-new swap                       \ kep-stas' act0

    \ Check groups for required states.
    dup action-get-groups               \ kep-stas' act0 grp-lst
    foreach                             \ kep-stas' act0 grp-lnk grpx
        \ Get state of first square in group square list.
        dup group-get-squares           \ kep-stas' act0 grp-lnk grpx sqr-lst
        list-get-first-item             \ kep-stas' act0 grp-lnk grpx sqr-0
        square-get-state                \ kep-stas' act0 grp-lnk grpx sta-0

        \ Get far state from first square state.
        dup                             \ kep-stas' act0 grp-lnk grpx sta-0 sta-0
        #2 pick group-get-region        \ kep-stas' act0 grp-lnk grpx sta-0 sta-0 reg
        region-far-state                \ kep-stas' act0 grp-lnk grpx sta-0 sta-f'

        \ Store far state.
        dup                             \ kep-stas' act0 grp-lnk grpx sta-0 sta-f' sta-f'
        #6 pick state-list-state-in?    \ kep-stas' act0 grp-lnk grpx sta-0 sta-f' bool
        if
            state-deallocate            \ kep-stas' act0 grp-lnk grpx sta-0
        else
            #5 pick list-push-struct    \ kep-stas' act0 grp-lnk grpx sta-0
        then

        \ Store first square state.
        dup                             \ kep-stas' act0 grp-lnk grpx sta-0 sta-0
        #5 pick state-list-state-in?    \ kep-stas' act0 grp-lnk grpx sta-0 bool
        if
            drop                        \ kep-stas' act0 grp-lnk grpx
        else
            #4 pick list-push-struct    \ kep-stas' act0 grp-lnk grpx
        then

        drop                            \ kep-stas' act0 grp-lnk
    next-item

    \ Check corner clusters for required states.
    dup action-get-corner-clusters              \ kep-stas' act0 crn-clstrs
    list-is-empty?                              \ kep-stas' act0 bool
    ifnot
        dup action-get-corner-clusters          \ kep-stas' act0 crn-clstrs
        \ Process each corner cluster in the corner cluster list.
        foreach                                 \ kep-stas' act0 crn-clstrs-lnk crn-clstr
            \ Process each corner in the current corner cluster.
            foreach                             \ kep-stas' act0 crn-clstrs-lnk crn-clstr-lnk crn-x
                \ Check corner anchor state.
                dup corner-get-anchor-state     \ kep-stas' act0 crn-clstrs-lnk crn-clstr-lnk crn-x sta
                #5 pick state-list-state-in?    \ kep-stas' act0 crn-clstrs-lnk crn-clstr-lnk crn-x bool
                ifnot
                    dup corner-get-anchor-state \ kep-stas' act0 crn-clstrs-lnk crn-clstr-lnk crn-x sta
                    #5 pick list-push-struct    \ kep-stas' act0 crn-clstrs-lnk crn-clstr-lnk crn-x
                then

                \ Check corner adjacent states.
                corner-get-adjacent-states          \ kep-stas' act0 crn-clstrs-lnk crn-clstr-lnk kep-stas'
                foreach                             \ kep-stas' act0 crn-clstrs-lnk crn-clstr-lnk sta-lnk sta-x
                    #5 pick state-list-state-in?    \ kep-stas' act0 crn-clstrs-lnk crn-clstr-lnk sta-lnk bool
                    ifnot
                        dup link-get-data           \ kep-stas' act0 crn-clstrs-lnk crn-clstr-lnk sta-lnk sta-x
                        #5 pick list-push-struct    \ kep-stas' act0 crn-clstrs-lnk crn-clstr-lnk sta-lnk
                    then
                next-item
                                                    \ kep-stas' act0 crn-clstrs-lnk crn-clstr-lnk
            next-item
                                                    \ kep-stas' act0 crn-clstrs-lnk
        next-item
                                                    \ kep-stas' act0
    then

    cr ." states to keep: " over .struct-list cr

    \ Get states to not keep.
    dup action-get-squares                          \ kep-stas' act0 sqr-lst
    square-list-states                              \ kep-stas' act0 all-stas'
    [ ' states-eq? ] literal                        \ kep-stas' act0 all-stas' xt
    over                                            \ kep-stas' act0 all-stas' xt all-stas'
    #4 pick                                         \ kep-stas' act0 all-stas' xt all-stas' kep-stas'
    list-difference-struct                          \ kep-stas' act0 all-stas' del-stas'

    dup list-is-empty?
    if
        list-deallocate
        state-list-deallocate
        drop
        state-list-deallocate
        exit
    then

    cr ." states to delete: " dup .struct-list cr

    \ Delete unneeded squares from groups.

    #2 pick                                         \ kep-stas' act0 all-stas' del-stas' act0
    action-get-groups                               \ kep-stas' act0 all-stas' del-stas' grp-lst
    foreach                                         \ kep-stas' act0 all-stas' del-stas' grp-lnk grp-x
        #2 pick                                     \ kep-stas' act0 all-stas' del-stas' grp-lnk grp-x del-stas'
        swap group-get-squares                      \ kep-stas' act0 all-stas' del-stas' grp-lnk del-stas' grp-sqrs
        square-list-remove-matching-squares         \ kep-stas' act0 all-stas' del-stas' grp-lnk num
        drop                                        \ kep-stas' act0 all-stas' del-stas' grp-lnk
    next-item
                                                    \ kep-stas' act0 all-stas' del-stas'

    \ Delete unneeded squares from action square list.
    dup                                             \ kep-stas' act0 all-stas' del-stas' del-stas'
    #3 pick action-get-squares                      \ kep-stas' act0 all-stas' del-stas' del-stas' act-sqrs
    square-list-remove-matching-squares             \ kep-stas' act0 all-stas' del-stas' num
    drop

    \ Delete unneeded adj pairs.
    dup #3 pick                                     \ kep-stas' act0 all-stas' del-stas' del-stas' act0
    action-get-adj-pairs                            \ kep-stas' act0 all-stas' del-stas' del-stas' adj-prs
    region-list-states-in                           \ kep-stas' act0 all-stas' del-stas', del-prs' t | f
    if
        cr ." pairs to delete: " dup .struct-list cr

        dup                                         \ kep-stas' act0 all-stas' del-stas' del-prs' del-prs'
        foreach                                     \ kep-stas' act0 all-stas' del-stas' del-prs' del-lnk del-pr-x
            #5 pick action-get-adj-pairs            \ kep-stas' act0 all-stas' del-stas' del-prs' del-lnk del-pr-x adj-prs
            region-list-remove                      \ kep-stas' act0 all-stas' del-stas' del-prs' del-lnk
        next-item
                                                    \ kep-stas' act0 all-stas' del-stas' del-prs'
        region-list-deallocate                      \ kep-stas' act0 all-stas' del-stas'

        #2 pick action-recalc-nadj-pair-regions     \ kep-stas' act0 all-stas' del-stas'
    then

    state-list-deallocate
    state-list-deallocate
    drop
    state-list-deallocate
;

\ Given a group, look for adjacent, incompatible, groups.
: ?_action-discover-corner-needs2 ( grp1 act0 -- )
    \ Check args.
    assert( tos is-action? )
    assert( nos is-group? )

    cr ." check group " over group-get-region .region space ." against"
    dup action-get-groups               \ grp1 act0 grp-lst
    foreach                             \ grp1 act0 grp-lnk grp-y
        \ Check if group-y is the same as group-x.
        #3 pick =                       \ grp1 act0 grp-lnk bool
        ifnot
            dup link-get-data           \ grp1 act0 grp-lnk grp-y
            \ Check if group is adjcent
            #3 pick                     \ grp1 act0 grp-lnk grp-y grp-x
            groups-adjacent?            \ grp1 act0 grp-lnk bool
            if
                dup link-get-data       \ grp1 act0 grp-lnk grp-y
                dup group-get-region space .region

                group-get-squares       \ grp1 act0 grp-lnk sqrs-y
                #3 pick                 \ grp1 act0 grp-lnk sqrs-y grp-x
                group-get-squares       \ grp1 act0 grp-lnk sqrs-y sqrs-x
                square-lists-union-ok?  \ grp1 act0 grp-lnk bool
                if
                    space ." C"
                else
                    space ." I"
                then
            then
        then
    next-item
    cr
                                        \ grp1 act0
    2drop
;

\ Return an corner discovery need.
: action-make-need-dc ( targ-sta3 anc-sta2 reg1 act0 -- ned )
    \ Check args.
    assert( tos is-action? )
    assert( nos is-region? )
    assert( 3os is-state? )
    assert( 4os is-state? )

    \ Make token.
    rot state-string                        \ targ-sta3 reg1 act0 c-addr u
    token-new                               \ targ-sta3 reg1 act0, tkn t | f
    invert abort" token-new failed?"

    s"  in group " #2 pick token-concatenate \ targ-sta3 reg1 act0 tkn bool
    invert abort" token-concatonate failed?"

    rot region-string                       \ targ-sta3 act0 tkn c-addr u
    #2 pick token-concatenate               \ targ-sta3 act0 tkn bool
    invert abort" token-concatonate failed?"

    -rot                                    \ tkn targ-sta3 act0

    actneed-type-dc swap                    \ tkn targ-sta3 typ act0
    action-get-inst-ids                     \ tkn targ-sta3 typ act-id dom-id

    actneed-new                             \ ned
;

\ Given a group, look for adjacent, incompatible pairs, with different bit masks,
\ that add up to the group region edge mask.
: _action-discover-corner-needs2 ( grp1 act0 -- ned-lst t | f )
    \ Check args.
    assert( tos is-action? )
    assert( nos is-group? )

    \ cr ." check group " over group-get-region .region

    \ Get adjacent pairs that intersect the region.
    over group-get-region           \ grp1 act0 g-reg
    over action-get-adj-pairs       \ grp1 act0 g-reg adj-lst
    region-list-all-intersections   \ grp1 act0, ints' t | f
    ifnot
        cr
        2drop
        false
        exit
    then

    \ space ." pairs: " dup .region-list

    \ Check that the number of adj pairs in GE the number of region edges.
    #2 pick group-get-region        \ grp1 act0 ints' g-reg
    region-edge-mask                \ grp1 act0 ints' g-edg-msk'
    dup mask-num-bits-set           \ grp1 act0 ints' g-edg-msk' nb
    #2 pick list-get-length         \ grp1 act0 ints' g-edg-msk' nb len
    <                               \ grp1 act0 ints' g-edg-msk' bool
    if
        mask-deallocate
        region-list-deallocate
        2drop
        false
        exit
    then

    \ Check if all region edges are defined by adjacent pairs.
    over region-list-agg-x-mask     \ grp1 act0 ints' g-edg-msk' ag-x-msk'
    2dup masks-eq?                  \ grp1 act0 ints' g-edg-msk' ag-x-msk' bool
    ifnot
        mask-deallocate
        mask-deallocate
        region-list-deallocate
        2drop
        false
        exit
    then

    \ Generate a list of single bit edge positions.
    mask-deallocate                 \ grp1 act0 ints' g-edg-msk'
    dup mask-split                  \ grp1 act0 ints' g-edg-msk' edg-msks'
    swap mask-deallocate            \ grp1 act0 ints' edg-msks'

    \ Get a state from the adjacent pairs, that is in the region, it can be an anchor.
    over list-get-first-item        \ grp1 act0 ints' edg-msks' adj-reg
    dup region-get-state-0          \ grp1 act0 ints' edg-msks' adj-reg sta-0
    #5 pick group-get-region        \ grp1 act0 ints' edg-msks' adj-reg sta-0 g-reg
    region-superset-of-state?       \ grp1 act0 ints' edg-msks' adj-reg bool
    if
        region-get-state-0          \ grp1 act0 ints' edg-msks' anc-sta
    else
        region-get-state-1          \ grp1 act0 ints' edg-msks' anc-sta
    then

    \ Init need-list.
    list-new                        \ grp1 act0 ints' edg-msks' anc-sta ned-lst'

    \ Make needs.
    #2 pick                         \ grp1 act0 ints' edg-msks' anc-sta ned-lst' edg-msks'
    foreach                         \ grp1 act0 ints' edg-msks' anc-sta ned-lst' edg-msks-lnk msk-x
        \ Calc target state, adjacent to the anchor state, outside of the region.
        #3 pick                     \ grp1 act0 ints' edg-msks' anc-sta ned-lst' edg-msks-lnk msk-x anc-sta
        state-xor-mask              \ grp1 act0 ints' edg-msks' anc-sta ned-lst' edg-msks-lnk targ-sta'

        \ If there does not exist a pnc square for the state, make a need.
        dup                         \ grp1 act0 ints' edg-msks' anc-sta ned-lst' edg-msks-lnk targ-sta' targ-sta'
        #7 pick                     \ grp1 act0 ints' edg-msks' anc-sta ned-lst' edg-msks-lnk targ-sta' targ-sta' act0
        action-find-square          \ grp1 act0 ints' edg-msks' anc-sta ned-lst' edg-msks-lnk targ-sta', sqr t | f
        if
            square-get-pnc          \ grp1 act0 ints' edg-msks' anc-sta ned-lst' edg-msks-lnk targ-sta' bool
        else
            false                   \ grp1 act0 ints' edg-msks' anc-sta ned-lst' edg-msks-lnk targ-sta' bool
        then

        if
                                    \ pnc square found.
            state-deallocate        \ grp1 act0 ints' edg-msks' anc-sta ned-lst' edg-msks-lnk
        else
            \ Make need.
            #3 pick                     \ grp1 act0 ints' edg-msks' anc-sta ned-lst' edg-msks-lnk targ-sta' anc-sta
            #8 pick group-get-region    \ grp1 act0 ints' edg-msks' anc-sta ned-lst' edg-msks-lnk targ-sta' anc-sta g-reg
            #8 pick                     \ grp1 act0 ints' edg-msks' anc-sta ned-lst' edg-msks-lnk targ-sta' anc-sta g-reg act0
            action-make-need-dc         \ grp1 act0 ints' edg-msks' anc-sta ned-lst' edg-msks-lnk ned'

            \ Store need.
            #2 pick list-push-struct    \ grp1 act0 ints' edg-msks' anc-sta ned-lst' edg-msks-lnk
        then
    next-item
                                    \ grp1 act0 ints' edg-msks' anc-sta ned-lst'
    nip                             \ grp1 act0 ints' edg-msks' ned-lst'
    swap mask-list-deallocate       \ grp1 act0 ints' ned-lst'
    swap region-list-deallocate     \ grp1 act0 ned-lst'
    nip nip                         \ ned-lst'
    true
;

: action-discover-corner-needs ( act0 -- ned-lst t | f )
    \ Check arg.
    assert( tos is-action? )
    \ cr dup .action-inst-ids space ." action-discover-corner-needs" cr

    \ Init return list.
    list-new swap                           \ ret-lst act0

    dup action-get-defining-regions         \ ret-lst act0 def-regs
    over action-get-groups                  \ ret-lst act0 def-regs grp-lst
    foreach                                 \ ret-lst act0 def-regs grp-lnk grp-x
        \ Check if group region is in the defined regions list.
        group-get-region                    \ ret-lst act0 def-regs grp-lnk reg-x
        #2 pick                             \ ret-lst act0 def-regs grp-lnk reg-x def-regs
        region-list-member?                 \ ret-lst act0 def-regs grp-lnk bool
        ifnot
            dup link-get-data               \ ret-lst act0 def-regs grp-lnk grp-x
            #3 pick                         \ ret-lst act0 def-regs grp-lnk grp-x act0
            _action-discover-corner-needs2  \ ret-lst act0 def-regs grp-lnk, ned-lst' t | f
            if
                dup                         \ ret-lst act0 def-regs grp-lnk ned-lst' ned-lst'
                #5 pick                     \ ret-lst act0 def-regs grp-lnk ned-lst' ned-lst' ret-lst
                list-append-struct          \ ret-lst act0 def-regs grp-lnk ned-lst'
                actneed-list-deallocate     \ ret-lst act0 def-regs grp-lnk
            then
        then
    next-item
                                            \ ret-lst act0 def-regs
    2drop
    check-list-return
;


\ Return true if there are any compatible squares,
\ adjacent to a square, external to a region ( atsetr ), the square is in.
: action-any-atsetr-compatible-squares? ( reg2 sqr1 act0 -- bool )
    \ Check args.
    assert( tos is-action? )
    assert( nos is-square? )
    assert( 3os is-region? )
    assert( over square-get-state #3 pick region-superset-of-state? )

    \ Get masks for each edge bit position.
    #2 pick region-edge-mask        \ reg2 sqr1 act0 edg-msk'
    dup mask-is-zero?               \ reg2 sqr1 act0 edg-msk' bool
    if
        mask-deallocate             \ reg2 sqr1 act0
        2drop drop
        true
        exit
    then

    dup mask-split                  \ reg2 sqr1 act0 edg-msk' edg-bt-msks'
    swap mask-deallocate            \ reg2 sqr1 act0 edg-bt-msks'

    dup                             \ reg2 sqr1 act0 edg-bt-msks' edg-bt-msks'
    foreach                         \ reg2 sqr1 act0 edg-bt-msks' edg-bt-msk-lnk msk-x
        \ Calc adjacent, external, state.
        #4 pick square-get-state    \ reg2 sqr1 act0 edg-bt-msks' edg-bt-msk-lnk msk-x sta-1
        state-xor-mask              \ reg2 sqr1 act0 edg-bt-msks' edg-bt-msk-lnk ext-sta'
        dup                         \ reg2 sqr1 act0 edg-bt-msks' edg-bt-msk-lnk ext-sta' ext-sta'
        #4 pick action-find-square  \ reg2 sqr1 act0 edg-bt-msks' edg-bt-msk-lnk ext-sta', ext-sqr t | f
        if
            #5 pick squares-compatible? \ reg2 sqr1 act0 edg-bt-msks' edg-bt-msk-lnk ext-sta' char
            [char] T =                  \ reg2 sqr1 act0 edg-bt-msks' edg-bt-msk-lnk ext-sta' bool
            if
                state-deallocate    \ reg2 sqr1 act0 edg-bt-msks' edg-bt-msk-lnk
                drop
                mask-list-deallocate
                2drop drop
                true
                exit
            then
        then
        state-deallocate
    next-item
                                    \ reg2 sqr1 act0 edg-bt-msks'
    mask-list-deallocate
    2drop drop
    false
;

\ Return true if all squares
\ adjacent to a square, external to a region ( atsetr ), the square is in,
\ are incompatible.
: action-all-atsetr-incompatible-squares? ( reg2 sqr1 act0 -- bool )
    \ Check args.
    assert( tos is-action? )
    assert( nos is-square? )
    assert( 3os is-region? )
    assert( over square-get-state #3 pick region-superset-of-state? )

    \ Get masks for each edge bit position.
    #2 pick region-edge-mask        \ reg2 sqr1 act0 edg-msk'
    dup mask-is-zero?               \ reg2 sqr1 act0 edg-msk' bool
    if
        mask-deallocate             \ reg2 sqr1 act0
        2drop drop
        true
        exit
    then

    dup mask-split                  \ reg2 sqr1 act0 edg-msk' edg-bt-msks'
    swap mask-deallocate            \ reg2 sqr1 act0 edg-bt-msks'

    dup                             \ reg2 sqr1 act0 edg-bt-msks' edg-bt-msks'
    foreach                         \ reg2 sqr1 act0 edg-bt-msks' edg-bt-msk-lnk msk-x
        \ Calc adjacent, external, state.
        #4 pick square-get-state    \ reg2 sqr1 act0 edg-bt-msks' edg-bt-msk-lnk msk-x sta-1
        state-xor-mask              \ reg2 sqr1 act0 edg-bt-msks' edg-bt-msk-lnk ext-sta'
        dup                         \ reg2 sqr1 act0 edg-bt-msks' edg-bt-msk-lnk ext-sta' ext-sta'
        #4 pick action-find-square  \ reg2 sqr1 act0 edg-bt-msks' edg-bt-msk-lnk ext-sta', ext-sqr t | f
        if
            #5 pick squares-compatible? \ reg2 sqr1 act0 edg-bt-msks' edg-bt-msk-lnk ext-sta' char
            [char] F =                  \ reg2 sqr1 act0 edg-bt-msks' edg-bt-msk-lnk ext-sta' bool
        else
            false                   \ reg2 sqr1 act0 edg-bt-msks' edg-bt-msk-lnk ext-sta' bool
        then

        ifnot
            state-deallocate
            drop
            mask-list-deallocate
            2drop drop
            false    \ Check args.
            exit
        then

        state-deallocate
    next-item
                                    \ reg2 sqr1 act0 edg-bt-msks'
    mask-list-deallocate
    2drop drop
    true
;

\ Check if a square is an anchor for a region.
\ Return chars T = true, F = false, or M = more samples needed.
: action-square-is-anchor-for-region? ( reg2 sqr1 act0 -- char )
    \ Check args.
    assert( tos is-action? )
    assert( nos is-square? )
    assert( 3os is-region? )
    assert( over square-get-state #3 pick region-superset-of-state? )

    #2 pick #2 pick #2 pick                 \ reg2 sqr1 act0 reg2 sqr1 act0
    action-any-atsetr-compatible-squares?   \ reg2 sqr1 act0 bool
    if
        2drop drop
        [char] F
        exit
    then

    action-all-atsetr-incompatible-squares? \ bool
    if
        [char] T
    else
        [char] M
    then
;

\ Return a list of incompatible square states,
\ adjacent to a square, external to a region ( atsetr ), the square is in.
: action-find-atsetr-incompatible-states ( reg2 sqr1 act0 -- sta-lst t | f )
    \ Check args.
    assert( tos is-action? )
    assert( nos is-square? )
    assert( 3os is-region? )
    assert( over square-get-state #3 pick region-superset-of-state? )

    \ Get masks for each edge bit position.
    #2 pick region-edge-mask        \ reg2 sqr1 act0 edg-msk'
    dup mask-is-zero?               \ reg2 sqr1 act0 edg-msk' bool
    if
        mask-deallocate             \ reg2 sqr1 act0
        2drop drop
        0
        exit
    then

    dup mask-split                  \ reg2 sqr1 act0 edg-msk' edg-bt-msks'
    swap mask-deallocate            \ reg2 sqr1 act0 edg-bt-msks'

    dup                             \ reg2 sqr1 act0 edg-bt-msks' edg-bt-msks'

    \ Init return state list.
    list-new swap                   \ reg2 sqr1 act0 edg-bt-msks' sta-lst edg-bt-msks'

    foreach                         \ reg2 sqr1 act0 edg-bt-msks' sta-lst edg-bt-msk-lnk msk-x
        \ Calc adjacent, external, state.
        #5 pick square-get-state    \ reg2 sqr1 act0 edg-bt-msks' sta-lst edg-bt-msk-lnk msk-x sta-1
        state-xor-mask              \ reg2 sqr1 act0 edg-bt-msks' sta-lst edg-bt-msk-lnk ext-sta'
        dup                         \ reg2 sqr1 act0 edg-bt-msks' sta-lst edg-bt-msk-lnk ext-sta' ext-sta'
        #5 pick action-find-square  \ reg2 sqr1 act0 edg-bt-msks' sta-lst edg-bt-msk-lnk ext-sta', ext-sqr t | f
        if
            #6 pick squares-compatible? \ reg2 sqr1 act0 edg-bt-msks' sta-lst edg-bt-msk-lnk ext-sta' char
            [char] F =                  \ reg2 sqr1 act0 edg-bt-msks' sta-lst edg-bt-msk-lnk exn-sta' bool
            if
                \ Save state.
                #2 pick                 \ reg2 sqr1 act0 edg-bt-msks' sta-lst edg-bt-msk-lnk exn-sta' sta-lst
                list-push-struct        \ reg2 sqr1 act0 edg-bt-msks' sta-lst edg-bt-msk-lnk
            else
                state-deallocate        \ reg2 sqr1 act0 edg-bt-msks' sta-lst edg-bt-msk-lnk
            then
        else
            state-deallocate        \ reg2 sqr1 act0 edg-bt-msks' sta-lst edg-bt-msk-lnk
        then
    next-item
                                    \ reg2 sqr1 act0 edg-bt-msks' sta-lst
    swap mask-list-deallocate       \ reg2 sqr1 act0 sta-lst
    2nip nip
    true
;

\ Return the number of incompatible squares
\ adjacent to a square, external to a region ( atsetr ), the square is in.
: action-num-atsetr-incompatible-states ( reg2 sqr1 act0 -- u )
    \ Check args.
    assert( tos is-action? )
    assert( nos is-square? )
    assert( 3os is-region? )
    assert( over square-get-state #3 pick region-superset-of-state? )

    action-find-atsetr-incompatible-states  \ sta-lst' t | f
    if
        dup list-get-length             \ sta-lst' len
        swap state-list-deallocate
    else
        0
    then
;

\ Return a more-samples-needed ( msn ) square state,
\ adjacent to a square, external to a region ( atsetr ), the square is in.
: action-find-atsetr-msn-state ( reg2 sqr1 act0 -- sta t | f )
    \ Check args.
    assert( tos is-action? )
    assert( nos is-square? )
    assert( 3os is-region? )
    assert( over square-get-state #3 pick region-superset-of-state? )

    \ Get masks for each edge bit position.
    #2 pick region-edge-mask        \ reg2 sqr1 act0 edg-msk'
    dup mask-is-zero?               \ reg2 sqr1 act0 edg-msk' bool
    if
        mask-deallocate             \ reg2 sqr1 act0
        2drop drop
        0
        exit
    then

    dup mask-split                  \ reg2 sqr1 act0 edg-msk' edg-bt-msks'
    swap mask-deallocate            \ reg2 sqr1 act0 edg-bt-msks'

    dup                             \ reg2 sqr1 act0 edg-bt-msks' edg-bt-msks'

    \ Process each edge bit mask.
    foreach                         \ reg2 sqr1 act0 edg-bt-msks' edg-bt-msk-lnk msk-x
        \ Calc adjacent, external, state.
        #4 pick square-get-state    \ reg2 sqr1 act0 edg-bt-msks' edg-bt-msk-lnk msk-x sta-1
        state-xor-mask              \ reg2 sqr1 act0 edg-bt-msks' edg-bt-msk-lnk ext-sta'

        \ Find square.
        dup                         \ reg2 sqr1 act0 edg-bt-msks' edg-bt-msk-lnk ext-sta' ext-sta'
        #4 pick action-find-square  \ reg2 sqr1 act0 edg-bt-msks' edg-bt-msk-lnk ext-sta', ext-sqr t | f
        if
            \ Check if square and potential anchor are more samples needed.
            #5 pick squares-compatible? \ reg2 sqr1 act0 edg-bt-msks' edg-bt-msk-lnk ext-sta' char
            [char] M =                  \ reg2 sqr1 act0 edg-bt-msks' edg-bt-msk-lnk exn-sta' bool
            if
                \ Return state.
                nip                         \ reg2 sqr1 act0 edg-bt-msks' exn-sta'
                swap mask-list-deallocate   \ reg2 sqr1 act0 exn-sta'
                2nip nip                    \ exn-sta'
                true
                exit
            else
                state-deallocate        \ reg2 sqr1 act0 edg-bt-msks' edg-bt-msk-lnk
            then
        else
            state-deallocate        \ reg2 sqr1 act0 edg-bt-msks' edg-bt-msk-lnk
        then
    next-item
                                    \ reg2 sqr1 act0 edg-bt-msks'
    mask-list-deallocate            \ reg2 sqr1 act0
    2drop drop
    false
;

\ Return an unsampled state,
\ adjacent to a square, external to a region ( atsetr ), the square is in.
: action-find-atsetr-unsampled-state ( reg2 sqr1 act0 -- sta t | f )
    \ Check args.
    assert( tos is-action? )
    assert( nos is-square? )
    assert( 3os is-region? )
    assert( over square-get-state #3 pick region-superset-of-state? )

    cr ." action-find-atsetr-unsampled-state: start: " over square-get-state .state space #2 pick .region cr

    \ Get masks for each edge bit position.
    #2 pick region-edge-mask        \ reg2 sqr1 act0 edg-msk'
    dup mask-is-zero?               \ reg2 sqr1 act0 edg-msk' bool
    if
        mask-deallocate             \ reg2 sqr1 act0
        2drop drop
        0
        exit
    then

    dup mask-split                  \ reg2 sqr1 act0 edg-msk' edg-bt-msks'
    swap mask-deallocate            \ reg2 sqr1 act0 edg-bt-msks'

    dup                             \ reg2 sqr1 act0 edg-bt-msks' edg-bt-msks'

    \ Process each edge bit mask.
    foreach                         \ reg2 sqr1 act0 edg-bt-msks' edg-bt-msk-lnk msk-x
        \ Calc adjacent, external, state.
        #4 pick square-get-state    \ reg2 sqr1 act0 edg-bt-msks' edg-bt-msk-lnk msk-x sta-1
        state-xor-mask              \ reg2 sqr1 act0 edg-bt-msks' edg-bt-msk-lnk ext-sta'

        \ Find square.
        dup                         \ reg2 sqr1 act0 edg-bt-msks' edg-bt-msk-lnk ext-sta' ext-sta'
        #4 pick action-find-square  \ reg2 sqr1 act0 edg-bt-msks' edg-bt-msk-lnk ext-sta', ext-sqr t | f
        if
            drop
            state-deallocate        \ reg2 sqr1 act0 edg-bt-msks' edg-bt-msk-lnk
        else
            \ No square found, return state.
            nip                         \ reg2 sqr1 act0 edg-bt-msks' ext-sta'
            swap mask-list-deallocate   \ reg2 sqr1 act0 ext-sta'
            2nip nip                    \ ext-sta'
            true
            exit
        then
    next-item
                                    \ reg2 sqr1 act0 edg-bt-msks'
    mask-list-deallocate            \ reg2 sqr1 act0
    2drop drop
    false
;

\ Fusction used to sort a list of ( state num ) in descending num order.
: action-compare-sta-num ( sta-num1 sta-num0 --bool )
    list-get-second-item        \ sta-num1 num0
    swap list-get-second-item   \ num0 num1
    >
;

\ Return a need, to discover an anchor among non-defining regions.
: action-discover-anchor-needs ( act0 -- ned t | f )
    \ Check arg.
    assert( tos is-action? )

    \ Get states not in defining regions.
    dup action-get-squares          \ act0 sqr-lst
    square-list-states              \ act0 sta-lst1'
    dup                             \ act0 sta-lst1' sta-lst1'
    #2 pick                         \ act0 sta-lst1' sta-lst1' act0
    action-get-defining-regions     \ act0 sta-lst1' sta-lst1' def-regs
    region-list-states-not-in       \ act0 sta-lst1' sta-lst2'
    swap state-list-deallocate      \ act0 sta-lst2'

    dup list-is-empty?
    if
        list-deallocate
        drop
        false
        exit
    then

    cr ." states not in defining regions: " dup .state-list cr

    \ Get max num incompatible, adjacent, square states.
    list-new                            \ act0 sta-lst2' sta-num-lst'
    over                                \ act0 sta-lst2' sta-num-lst' sta-lst2'
    foreach                             \ act0 sta-lst2' sta-num-lst' sta-lnk sta-x
        \ Get number adjacent, incompatible, squares.
        dup                             \ act0 sta-lst2' sta-num-lst' sta-lnk sta-x sta-x
        #5 pick action-get-adj-pairs    \ act0 sta-lst2' sta-num-lst' sta-lnk sta-x sta-x adj-prs
        region-list-num-state-in        \ act0 sta-lst2' sta-num-lst' sta-lnk sta-x n-in

        \ Make state num pair.
        list-new                        \ act0 sta-lst2' sta-num-lst' sta-lnk sta-x n-in sta-num
        tuck list-push                  \ act0 sta-lst2' sta-num-lst' sta-lnk sta-x sta-num
        tuck list-push-struct           \ act0 sta-lst2' sta-num-lst' sta-lnk sta-num

        \ Store pair.
        #2 pick                         \ act0 sta-lst2' sta-num-lst' sta-lnk sta-num sta-num-lst'
        list-push-struct                \ act0 sta-lst2' sta-num-lst' sta-lnk
    next-item
                                        \ act0 sta-lst2' sta-num-lst'

    \ Sort states into descending number order.
    [ ' action-compare-sta-num ] literal    \ act0 sta-lst2' sta-num-lst' xt
    over list-sort                          \ act0 sta-lst2' sta-num-lst'
    cr ." pairs: " dup .struct-list cr

    \ Replace state list with states in sort order.
    swap state-list-deallocate              \ act0 sta-num-lst'
    list-new                                \ act0 sta-num-lst' sta-lst3'
    over                                    \ act0 sta-num-lst' sta-lst3' sta-num-lst'
    foreach                                 \ act0 sta-num-lst' sta-lst3' sta-num-lnk sta-num
        list-get-first-item                 \ act0 sta-num-lst' sta-lst3' sta-num-lnk sta
        #2 pick list-push-end-struct        \ act0 sta-num-lst' sta-lst3' sta-num-lnk
    next-item
                                            \ act0 sta-num-lst' sta-lst3'
    cr ." states sorted: " dup .state-list cr
    swap struct-list-deallocate             \ act0 sta-lst3'

    \ Get possible regions, not are not defining regions.
    [ ' regions-eq? ] literal           \ act0 sta-lst3' xt
    #2 pick action-get-possible-regions \ act0 sta-lst3' xt pos-regs
    #3 pick action-get-defining-regions \ act0 sta-lst3' xt pos-regs def-regs
    list-difference-struct              \ act0 sta-lst3' non-def-regs'

    dup list-is-empty?
    if
        list-deallocate
        state-list-deallocate
        drop
        false
        exit
    then
    cr ." non-def-regs: " dup .region-list cr

    \ Check states against non-defining regions.
    over                                \ act0 sta-lst3' non-def-regs' sta-lst3'
    foreach                             \ act0 sta-lst3' non-def-regs' sta-lnk sta-x
        \ Get non-defining regions the square is in.
        dup                             \ act0 sta-lst3' non-def-regs' sta-lnk sta-x sta-x
        #3 pick                         \ act0 sta-lst3' non-def-regs' sta-lnk sta-x sta-x non-def-regs'
        region-list-state-in            \ act0 sta-lst3' non-def-regs' sta-lnk sta-x sta-regs'

        \ Get square that matches the state.
        over                            \ act0 sta-lst3' non-def-regs' sta-lnk sta-x sta-regs' sta-x
        #6 pick                         \ act0 sta-lst3' non-def-regs' sta-lnk sta-x sta-regs' sta-x act0
        action-find-square              \ act0 sta-lst3' non-def-regs' sta-lnk sta-x sta-regs', sqr-x t | f
        invert abort" square not found?"

        over                                    \ act0 sta-lst3' non-def-regs' sta-lnk sta-x sta-regs' sqr-x sta-regs'
        foreach                                 \ act0 sta-lst3' non-def-regs' sta-lnk sta-x sta-regs' sqr-x sta-regs-lnk reg-x
            #2 pick                             \ act0 sta-lst3' non-def-regs' sta-lnk sta-x sta-regs' sqr-x sta-regs-lnk reg-x sqr-x
            #9 pick                             \ act0 sta-lst3' non-def-regs' sta-lnk sta-x sta-regs' sqr-x sta-regs-lnk reg-x sta-x act0
            action-square-is-anchor-for-region? \ act0 sta-lst3' non-def-regs' sta-lnk sta-x sta-regs' sqr-x sta-regs-lnk char
            [char] M =                          \ act0 sta-lst3' non-def-regs' sta-lnk sta-x sta-regs' sqr-x sta-regs-lnk bool
            if
                cr ." check sqr " #3 pick .state space ." and region " dup link-get-data .region cr

                \ Look for msn state.
                dup link-get-data               \ act0 sta-lst3' non-def-regs' sta-lnk sta-x sta-regs' sqr-x sta-regs-lnk reg-x
                #2 pick                         \ act0 sta-lst3' non-def-regs' sta-lnk sta-x sta-regs' sqr-x sta-regs-lnk reg-x sqr-x
                #9 pick                         \ act0 sta-lst3' non-def-regs' sta-lnk sta-x sta-regs' sqr-x sta-regs-lnk reg-x sta-x act0
                action-find-atsetr-msn-state    \ act0 sta-lst3' non-def-regs' sta-lnk sta-x sta-regs' sqr-x sta-regs-lnk, sta t | f
                ifnot
                    \ Look for msn state.
                    dup link-get-data               \ act0 sta-lst3' non-def-regs' sta-lnk sta-x sta-regs' sqr-x sta-regs-lnk reg-x
                    #2 pick                         \ act0 sta-lst3' non-def-regs' sta-lnk sta-x sta-regs' sqr-x sta-regs-lnk reg-x sqr-x
                    #9 pick                         \ act0 sta-lst3' non-def-regs' sta-lnk sta-x sta-regs' sqr-x sta-regs-lnk reg-x sta-x act0
                    action-find-atsetr-unsampled-state  \ act0 sta-lst3' non-def-regs' sta-lnk sta-x sta-regs' sqr-x sta-regs-lnk, sta t | f
                    invert abort" unsampled state not found?"
                then

                \ Make need.
                #4 pick                     \ act0 sta-lst3' non-def-regs' sta-lnk sta-x sta-regs' sqr-x sta-regs-lnk sta sta-x
                #2 pick link-get-data       \ act0 sta-lst3' non-def-regs' sta-lnk sta-x sta-regs' sqr-x sta-regs-lnk sta sta-x reg-x
                #10 pick                    \ act0 sta-lst3' non-def-regs' sta-lnk sta-x sta-regs' sqr-x sta-regs-lnk sta sta-x reg-x act0
                action-make-need-dc         \ act0 sta-lst3' non-def-regs' sta-lnk sta-x sta-regs' sqr-x sta-regs-lnk ned

                \ Return.
                nip nip                     \ act0 sta-lst3' non-def-regs' sta-lnk sta-x sta-regs' ned
                swap region-list-deallocate \ act0 sta-lst3' non-def-regs' sta-lnk sta-x ned
                nip nip                     \ act0 sta-lst3' non-def-regs' ned
                swap region-list-deallocate \ act0 sta-lst3' ned
                swap state-list-deallocate  \ act0 ned
                nip                         \ ned
                true
                exit
            then
        next-item
                                        \ act0 sta-lst3' non-def-regs' sta-lnk sta-x sta-regs' sqr-x
        drop                            \ act0 sta-lst3' non-def-regs' sta-lnk sta-x sta-regs'
        region-list-deallocate          \ act0 sta-lst3' non-def-regs' sta-lnk sta-x
        drop                            \ act0 sta-lst3' non-def-regs' sta-lnk
    next-item
                                        \ act0 sta-lst3' non-def-regs'

    region-list-deallocate
    state-list-deallocate
    drop
    false
;

\ Return action needs, if any.
: action-get-needs ( cur-sta1 act0 -- ned-lst t | f )
    \ Check args.
    assert( tos is-action? )
    assert( nos is-state? )

    \ Init return list.
    list-new -rot                   \ ret-lst cur-sta1 act0

    \ Check if the state is in any group.
    2dup action-get-groups          \ ret-lst cur-sta1 act0 cur-sta1 grp-lst
    group-list-get-needs            \ ret-lst cur-sta1 act0, ned-lst' t | f
    if
        dup                         \ ret-lst cur-sta1 act0 ned-lst' ned-lst'
        #2 pick                     \ ret-lst cur-sta1 act0 ned-lst' ned-lst' act0
        action-set-ids              \ ret-lst cur-sta1 act0 ned-lst'

        dup                         \ ret-lst cur-sta1 act0 ned-lst' ned-lst'
        #4 pick                     \ ret-lst cur-sta1 act0 ned-lst' ned-lst' ret-lst
        list-append-struct          \ ret-lst cur-sta1 act0 ned-lst'

        actneed-list-deallocate     \ ret-lst cur-sta1 act0
    then
                                    \ ret-lst cur-sta1 act0

    #2 pick list-is-not-empty?
    if
        2drop
        true
        exit
    then

    \ Check adjacent dissimilar pairs for confirmation need.
    dup action-get-adj-pairs        \ ret-lst cur-sta1 act0 nadj-lst
    foreach                         \ ret-lst cur-sta1 act0 nadj-lnk regx
        \ Get square from state zero.
        dup region-get-state-0 dup  \ ret-lst cur-sta1 act0 nadj-lnk regx sta-0 sta-0
        #4 pick                     \ ret-lst cur-sta1 act0 nadj-lnk regx sta-0 sta-0 act0
        action-find-square          \ ret-lst cur-sta1 act0 nadj-lnk regx sta-0, sqrx t | f
        invert abort" square find failed?"

        \ Check if not pnc.
        square-get-pnc              \ ret-lst cur-sta1 act0 nadj-lnk regx sta-0 bool
        if
            drop                    \ ret-lst cur-sta1 act0 nadj-lnk regx
        else
            \ Make need.
            over region-token swap  \ ret-lst cur-sta1 act0 nadj-lnk regx tkn sta-0
            actneed-type-cls        \ ret-lst cur-sta1 act0 nadj-lnk regx tkn sta-0 typ
            #5 pick                 \ ret-lst cur-sta1 act0 nadj-lnk regx tkn sta-0 typ act0
                action-make-need-dis    \ ret-lst cur-sta1 act0 nadj-lnk regx actned

            \ Store need.
            #5 pick                 \ ret-lst cur-sta1 act0 nadj-lnk regx actned ret-lst
            list-push-struct        \ ret-lst cur-sta1 act0 nadj-lnk regx
        then

        \ Get square from state one.
        dup region-get-state-1 dup  \ ret-lst cur-sta1 act0 nadj-lnk regx sta-1 sta-1
        #4 pick                     \ ret-lst cur-sta1 act0 nadj-lnk regx sta-1 sta-1 act0
        action-find-square          \ ret-lst cur-sta1 act0 nadj-lnk regx sta-1, sqrx t | f
        invert abort" square find failed?"

        \ Check if not pnc.get-needs
        square-get-pnc              \ ret-lst cur-sta1 act0 nadj-lnk regx sta-1 bool
        if
            2drop                   \ ret-lst cur-sta1 act0 nadj-lnk
        else
            \ Make need.
            swap region-token swap  \ ret-lst cur-sta1 act0 nadj-lnk tkn sta-1
            actneed-type-cls        \ ret-lst cur-sta1 act0 nadj-lnk tkn sta-1 typ
            #4 pick                 \ ret-lst cur-sta1 act0 nadj-lnk tkn sta-1 typ act0
            action-make-need-dis    \ ret-lst cur-sta1 act0 nadj-lnk actned

            \ Store need.
            #4 pick                 \ ret-lst cur-sta1 act0 nadj-lnk actned ret-lst
            list-push-struct        \ ret-lst cur-sta1 act0 nadj-lnk
        then
    next-item

    #2 pick list-is-not-empty?
    if
        true
        swap _action-set-delete-excess-data-flag    \ ret-lst cur-sta1
        drop                                        \ ret-lst
        true
        exit
    then

    \ Check focrr dissimilar defining regions intersections.
    2dup action-calc-resolve-uncertainty-needs  \ ret-lst cur-sta1 act0, ned-lst' t | f
    if
        dup                                     \ ret-lst cur-sta1 act0 ned-lst' ned-lst'
        #4 pick                                 \ ret-lst cur-sta1 act0 ned-lst' ned-lst' ret-lst
        list-append-struct                      \ ret-lst cur-sta1 act0 ned-lst'
        actneed-list-deallocate                 \ ret-lst cur-sta1 act0
        2drop                                   \ ret-lst
        true
        exit
    then

    #2 pick list-is-not-empty?
    if
        true
        swap _action-set-delete-excess-data-flag    \ ret-lst cur-sta1
        drop                                        \ ret-lst
        true
        exit
    then

    \ Check non-adjacent dissimilar pairs for confirmation need.
    dup action-get-nadj-pairs       \ ret-lst cur-sta1 act0 nadj-lst
    foreach                         \ ret-lst cur-sta1 act0 nadj-lnk regx
        \ Get square from state zero.
        dup region-get-state-0 dup  \ ret-lst cur-sta1 act0 nadj-lnk regx sta-0 sta-0
        #4 pick                     \ ret-lst cur-sta1 act0 nadj-lnk regx sta-0 sta-0 act0
        action-find-square          \ ret-lst cur-sta1 act0 nadj-lnk regx sta-0, sqrx t | f
        invert abort" square find failed?"

        \ Check if not pnc.
        square-get-pnc              \ ret-lst cur-sta1 act0 nadj-lnk regx sta-0 bool
        if
            drop                    \ ret-lst cur-sta1 act0 nadj-lnk regx
        else
            \ Make need.
            over region-token swap  \ ret-lst cur-sta1 act0 nadj-lnk regx tkn sta-0
            actneed-type-cls        \ ret-lst cur-sta1 act0 nadj-lnk regx tkn sta-0 typ
            #5 pick                 \ ret-lst cur-sta1 act0 nadj-lnk regx tkn sta-0 typ act0
            action-make-need-dis    \ ret-lst cur-sta1 act0 nadj-lnk regx actned

            \ Store need.
            #5 pick                 \ ret-lst cur-sta1 act0 nadj-lnk regx actned ret-lst
            list-push-struct        \ ret-lst cur-sta1 act0 nadj-lnk regx
        then

        \ Get square from state one.
        dup region-get-state-1 dup  \ ret-lst cur-sta1 act0 nadj-lnk regx sta-1 sta-1
        #4 pick                     \ ret-lst cur-sta1 act0 nadj-lnk regx sta-1 sta-1 act0
        action-find-square          \ ret-lst cur-sta1 act0 nadj-lnk regx sta-1, sqrx t | f
        invert abort" square find failed?"

        \ Check if not pnc.
        square-get-pnc              \ ret-lst cur-sta1 act0 nadj-lnk regx sta-1 bool
        if
            2drop                   \ ret-lst cur-sta1 act0 nadj-lnk
        else
            \ Make need.
            swap region-token swap  \ ret-lst cur-sta1 act0 nadj-lnk tkn sta-1
            actneed-type-cls        \ ret-lst cur-sta1 act0 nadj-lnk tkn sta-1action-calc-possible-regions-from-dis-pairs typ
            #4 pick                 \ ret-lst cur-sta1 act0 nadj-lnk tkn sta-1 typ act0
            action-make-need-dis    \ ret-lst cur-sta1 act0 nadj-lnk actned

            \ Store need.
            #4 pick                 \ ret-lst cur-sta1 act0 nadj-lnk actned ret-lst
            list-push-struct        \ ret-lst cur-sta1 act0 nadj-lnk
        then
    next-item
                                    \ ret-lst cur-sta1 act0

    #2 pick list-is-not-empty?
    if
        true
        swap _action-set-delete-excess-data-flag    \ ret-lst cur-sta1
        drop                                        \ ret-lst
        true
        exit
    then

    \ Check non-adjacent dissimilar pairs for sample-between need.
    dup action-get-nadj-pairs       \ ret-lst cur-sta1 act0 nadj-lst
    foreach                         \ ret-lst cur-sta1 act0 nadj-lnk regxaction-calc-possible-regions-from-dis-pairs
        dup #3 pick                 \ ret-lst cur-sta1 act0 nadj-lnk regx regx act0
        action-get-squares          \ ret-lst cur-sta1 act0 nadj-lnk regx regx sqr-lst
        square-list-in-region       \ ret-lst cur-sta1 act0 nadj-lnk regx, sqr-lst' t | f
        invert abort" no squares found?"

        dup list-get-length         \ ret-lst cur-sta1 act0 nadj-lnk regx sqr-lst' len
        #2 =                        \ ret-lst cur-sta1 act0 nadj-lnk regx sqr-lst' bool
        if
            \ No squares between, get first sample.

            \ Get state between, by randomly selecting half the region X bits.
            square-list-deallocate  \ ret-lst cur-sta1 act0 nadj-lnk regx
            dup                     \ ret-lst cur-sta1 act0 nadj-lnk regx regx
            region-get-state-0 swap \ ret-lst cur-sta1 act0 nadj-lnk sta-0 regx
            region-calc-x-mask      \ ret-lst cur-sta1 act0 nadj-lnk sta-0 xmsk'
            dup mask-half-bits      \ ret-lst cur-sta1 act0 nadj-lnk sta-0 xmsk' hmsk'
            swap mask-deallocate    \ ret-lst cur-sta1 act0 nadj-lnk sta-0 hmsk'
            tuck swap               \ ret-lst cur-sta1 act0 nadj-lnk hmsk' hmsk' sta-0
            state-xor-mask          \ ret-lst cur-sta1 act0 nadj-lnk hmsk' sta-b'
            swap mask-deallocate    \ ret-lst cur-sta1 act0 nadj-lnk sta-b'

            \ Make need.
            over link-get-data      \ ret-lst cur-sta1 act0 nadj-lnk sta-b' regx
            region-token swap       \ ret-lst cur-sta1 act0 nadj-lnk tkn sta-b'
            actneed-type-ils        \ ret-lst cur-sta1 act0 nadj-lnk tkn sta-b' typ
            #4 pick                 \ ret-lst cur-sta1 act0 nadj-lnk tkn sta-b' typ act0
            action-make-need-dis    \ ret-lst cur-sta1 act0 nadj-lnk actneed

            \ Store need.
            #4 pick                 \ ret-lst cur-sta1 act0 nadj-lnk actneed ret-lst
            list-push-struct        \ ret-lst cur-sta1 act0 nadj-lnk
        else
            \ Squares between, get additional samples.

            \ Isolate squares between.
            dup                         \ ret-lst cur-sta1 act0 nadj-lnk regx sqr-lst' sqr-lst'
            square-list-non-pnc-squares \ ret-lst cur-sta1 act0 nadj-lnk regx sqr-lst', sqr-non-lst' t | f
            ifnot
                cr #3 pick .action cr
                invert abort" action-get-needs: pnc squares between non-adjacent, dissimilar, squares?"
            then
            \ cr ." non-pnc squares: " dup .struct-list cr

            swap square-list-deallocate \ ret-lst cur-sta1 act0 nadj-lnk regx sqr-non-lst'

            \ Get squares with highest number of samples.
            dup square-list-max-samples \ ret-lst cur-sta1 act0 nadj-lnk regx sqr-non-lst', sqr-max-lst' t | f
            invert abort" max samples failed?"
            \ cr ." max num samples squares: " dup .struct-list cr

            swap square-list-deallocate \ ret-lst cur-sta1 act0 nadj-lnk regx sqr-max-lst'

            \ Generate needs.
            dup                         \ ret-lst cur-sta1 act0 nadj-lnk regx sqr-max-lst' sqr-max-lst'
            foreach                     \ ret-lst cur-sta1 act0 nadj-lnk regx sqr-max-lst' sqr-max-lnk sqrx
                \ Make need.
                square-get-state        \ ret-lst cur-sta1 act0 nadj-lnk regx sqr-max-lst' sqr-max-lnk stax
                #3 pick region-token    \ ret-lst cur-sta1 act0 nadj-lnk regx sqr-max-lst' sqr-max-lnk stax tkn
                swap                    \ ret-lst cur-sta1 act0 nadj-lnk regx sqr-max-lst' sqr-max-lnk tkn stax
                actneed-type-ils        \ ret-lst cur-sta1 act0 nadj-lnk regx sqr-max-lst' sqr-max-lnk tkn stax typ
                #7 pick                 \ ret-lst cur-sta1 act0 nadj-lnk regx sqr-max-lst' sqr-max-lnk tkn stax typ act0
                action-make-need-dis    \ ret-lst cur-sta1 act0 nadj-lnk regx sqr-max-lst' sqr-max-lnk actned

                \ Store need.
                #7 pick                 \ ret-lst cur-sta1 act0 nadj-lnk regx sqr-max-lst' sqr-max-lnk actned ret-lst
                list-push-struct        \ ret-lst cur-sta1 act0 nadj-lnk regx sqr-max-lst' sqr-max-lnk
            next-item
                                        \ ret-lst cur-sta1 act0 nadj-lnk regx sqr-max-lst'
            square-list-deallocate      \ ret-lst cur-sta1 act0 nadj-lnk regx
            drop                        \ ret-lst cur-sta1 act0 nadj-lnk
        then
    next-item
                                        \ ret-lst cur-sta1 act0

    #2 pick list-is-not-empty?
    if
        true
        swap _action-set-delete-excess-data-flag    \ ret-lst cur-sta1
        drop                                        \ ret-lst
        true
        exit
    then

    \ Get more needs, per defining, non-pnc, group.
    \ Filling out defining groups can sometimes remove possible regions.
    dup action-get-defining-regions \ ret-lst cur-sta1 act0 def-lst
    foreach                         \ ret-lst cur-sta1 act0 def-lnk regx
        #2 pick                     \ ret-lst cur-sta1 act0 def-lnk regx act0
        action-find-group           \ ret-lst cur-sta1 act0 def-lnk, grpx t | f
        if
            dup group-get-pnc       \ ret-lst cur-sta1 act0 def-lnk grpx bool
            if
                drop
            else
                group-get-needs         \ ret-lst cur-sta1 act0 def-lnk, ned-lst' t | f
                if
                    dup #3 pick             \ ret-lst cur-sta1 act0 def-lnk ned-lst' ned-lst' act0
                    action-set-ids          \ ret-lst cur-sta1 act0 def-lnk ned-lst'

                    dup                     \ ret-lst cur-sta1 act0 def-lnk ned-lst' ned-lst'
                    #5 pick                 \ ret-lst cur-sta1 act0 def-lnk ned-lst' ned-lst' ret-lst
                    list-append-struct      \ ret-lst cur-sta1 act0 def-lnk ned-lst'
                    actneed-list-deallocate \ ret-lst cur-sta1 act0 def-lnk
                then
            then
        then
    next-item
                                    \ ret-lst cur-sta1 act0

    #2 pick list-is-not-empty?
    if
        true
        swap _action-set-delete-excess-data-flag    \ ret-lst cur-sta1
        drop                                        \ ret-lst
        true
        exit
    then

    \ Get corner confirmation needs.
    dup action-get-corner-clusters-needs            \ ret-lst cur-sta1 act0, ned-lst' t | f
    if
        dup #4 pick                                 \ ret-lst cur-sta1 act0 ned-lst' ned-lst' ret-lst
        list-append-struct                          \ ret-lst cur-sta1 act0 ned-lst'
        actneed-list-deallocate                     \ ret-lst cur-sta1 act0
    then

    #2 pick list-is-not-empty?
    if
        true
        swap _action-set-delete-excess-data-flag    \ ret-lst cur-sta1
        drop                                        \ ret-lst
        true
        exit
    then

    \ Check if defining regions cover everythitg.
    dup action-get-max-region                       \ ret-lst cur-sta1 act0 reg-max
    over action-region-covered-by-defining-regions? \ ret-lst cur-sta1 act0 bool
    ifnot
        dup action-discover-anchor-needs            \ ret-lst cur-sta1 act0, ned' t | f
        if
            #3 pick                                 \ ret-lst cur-sta1 act0 ned' ret-lst
            list-push-struct                        \ ret-lst cur-sta1 act0
        then
    then

    #2 pick list-is-not-empty?
    if
        true
        swap _action-set-delete-excess-data-flag    \ ret-lst cur-sta1
        drop                                        \ ret-lst
        true
        exit
    then

    \ Check if defining regions cover everythitg.
    dup action-get-max-region                       \ ret-lst cur-sta1 act0 reg-max
    over action-region-covered-by-defining-regions? \ ret-lst cur-sta1 act0 bool
    if
        nip                                             \ ret-lst act0
        over list-is-empty?
        if
            dup action-get-delete-excess-data-flag      \ ret-lst act0 bool
            if
                false over                              \ ret-lst act0 bool act0
                _action-set-delete-excess-data-flag     \ ret-lst act0
                dup action-delete-excess-data           \ ret-lst act0
            then

            drop                                        \ ret-lst
            list-deallocate
            false
        else
            true                                        \ ret-lst act0 bool
            swap _action-set-delete-excess-data-flag    \ ret-lst
            true
        then
    else
        2drop
        list-deallocate
        false
    then
;

