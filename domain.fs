\ Implement a Domain struct and functions.

#31379 constant domain-struct-id
    #6 constant domain-struct-number-cells

\ Struct fields
0                                   constant domain-header-disp         \ 16-bits [0] struct id, [1] use count, [2] instance id (8 bits), num-bits (8 bits)
domain-header-disp          cell+   constant domain-actions-disp        \ An action list.
domain-actions-disp         cell+   constant domain-current-state-disp  \ A state.
domain-current-state-disp   cell+   constant domain-max-region-disp     \ A region with all valid bits set to X.
domain-max-region-disp      cell+   constant domain-all-bits-mask-disp  \ A mask of all bits set to 1.
domain-all-bits-mask-disp   cell+   constant domain-ms-bit-mask-disp    \ A mask with the most significant bit set to one.


0 value domain-mma \ Storage for domain mma instance.

\ Init domain mma, return the addr of allocated memory.
: domain-mma-init ( num-items -- ) \ sets domain-mma.
    dup 1 <
    abort" domain-mma-init: Invalid number of items."

    cr ." Initializing Domain store."
    domain-struct-number-cells swap mma-new to domain-mma
;

\ Check if tos is an allocated domain.
: is-domain? ( addr -- bool )
    \ Check arg type.
    dup domain-mma mma-is-item? \ addr bool
    if
        \ Check for use after deallocation.
        struct-get-id
        0<>                     \ bool
    else
        drop
        false                   \ f
    then
;

' is-domain? to is-domain?-xt

\ Start accessors.

\ Return the action-list from an domain instance.
: domain-get-actions ( dom0 -- lst )
    \ Check arg.
    assert( tos is-domain? )

    domain-actions-disp +   \ Add offset.
    @                       \ Fetch the field.
;

\ Return the action-list from an domain instance.
: _domain-set-actions ( lst dom0 -- )
    \ Check arg.
    assert( tos is-domain? )
    assert( nos is-action-list? )
    assert( tos domain-actions-disp + @ 0= )

    domain-actions-disp +   \ Add offset.
    !struct                 \ Set the field.
;

\ Return the instance ID from an domain instance.
: domain-get-inst-id ( dom0 -- u)
    \ Check arg.
    assert( tos is-domain? )

    \ Get intst ID.
    4c@
;

' domain-get-inst-id to domain-get-inst-id-xt

\ Set the instance ID of an domain instance.
: domain-set-inst-id ( u1 dom0 -- )
    \ Check args.
    assert( tos is-domain? )
    \ cr ." domain-set-inst-id:" .stack cr

    over 0<
    abort" Invalid instance id"

    over #255 >
    abort" Invalid instance id"

    \ Set action 0 dom intstance id.
    2dup domain-get-actions list-get-first-item
    _action-set-dom-inst-id

    \ Set domain instance id.
    4c!
;

\ Return the number bits used by a domain instance.
: domain-get-num-bits ( dom0 -- u)
    \ Check arg.
    assert( tos is-domain? )

    \ Get intst ID.
    5c@
;

' domain-get-num-bits to domain-get-num-bits-xt

\ Set the number bits used by a domain instance, use only in this file.
: _domain-set-num-bits ( u1 dom0 -- )
    \ Check args.
    assert( tos is-domain? )

    over 1 <
    abort" Invalid number of bits."

    over cell #8 * >
    abort" Invalid number of bits."

    \ Set inst id.
    5c!
;

\ Return the current state from a domain instance.
: domain-get-current-state ( dom0 -- u)
    \ Check arg.
    assert( tos is-domain? )

    domain-current-state-disp +
    @
;

' domain-get-current-state to domain-get-current-state-xt

\ Set the current state of a domain instance.
: domain-set-current-state ( sta1 dom0 -- )
    \ Check args.
    assert( tos is-domain? )
    assert( nos is-state? )

    over state-get-num-bits     \ sta1 dom0 sta-num
    over domain-get-num-bits    \ sta1 dom0 sta-num dom-num
    <> abort" domain-set-current-state: invalid state number bits"

    \ Set inst id.
    domain-current-state-disp +
    !struct
;

\ Update the current state.
: domain-update-current-state ( sta1 dom0 -- )
    \ Check args.
    assert( tos is-domain? )
    assert( nos is-state? )

    dup domain-get-current-state    \ sta1 dom cur
    -rot                            \ cur sta1 dom
    domain-set-current-state        \ cur
    state-deallocate
;

\ Return the max-region of the domain.
: domain-get-max-region ( dom0 -- reg )
    \ Check arg.
    assert( tos is-domain? )

    domain-max-region-disp +    \ Add offset.
    @                           \ Fetch the field.
;

' domain-get-max-region to domain-get-max-region-xt

\ Set the max region of the domain.
: _domain-set-max-region ( reg1 dom0 -- )
    \ Check args.
    assert( tos is-domain? )
    assert( tos domain-max-region-disp + @ 0= )

    domain-max-region-disp +    \ Add offset.
    !struct                     \ Set the field.
;

\ Return the all-bits-mask of the domain.
: domain-get-all-bits-mask ( dom0 -- msk )
    \ Check arg.
    assert( tos is-domain? )

    domain-all-bits-mask-disp +    \ Add offset.
    @                           \ Fetch the field.
;

' domain-get-all-bits-mask to domain-get-all-bits-mask-xt

\ Set the max region of the domain.
: _domain-set-all-bits-mask ( msk1 dom0 -- )
    \ Check args.
    assert( tos is-domain? )
    assert( tos domain-all-bits-mask-disp + @ 0= )

    domain-all-bits-mask-disp +    \ Add offset.
    !struct                        \ Set the field.
;

\ Return the ms-bit-mask of the domain.
: domain-get-ms-bit-mask ( dom0 -- msk )
    \ Check arg.
    assert( tos is-domain? )

    domain-ms-bit-mask-disp +   \ Add offset.
    @                           \ Fetch the field.
;

' domain-get-ms-bit-mask to domain-get-ms-bit-mask-xt

\ Set the max region of the domain.
: _domain-set-ms-bit-mask ( msk1 dom0 -- )
    \ Check args.
    assert( tos is-domain? )
    assert( tos domain-ms-bit-mask-disp + @ 0= )

    domain-ms-bit-mask-disp +   \ Add offset.
    !struct                     \ Set the field.
;

\ End accessors.

\ Allocate a new domain, field values will be zero.
: domain-allocate ( -- dom )
    domain-struct-id domain-mma \ id mma
    struct-allocate             \ dom
;

\ Create a domain, given the number of bits to be used.
\
\ The domain instance ID defaults to zero.
\ The instance ID will likely be reset to match its position in a domain-list.
\
\ The current state defaults to zero, but can be set with domain-set-current-state.
: domain-new ( num-bits0 -- dom )
    \ Check args.
    \ cr ." domain-new: start: " .stack cr
    assert( tos is-valid-num-bits? )

    \ Allocate instance.
    domain-allocate                 \ nb0 dom

    \ Set num bits.
    2dup                            \ nb0 dom nb0 dom
    _domain-set-num-bits            \ nb0 dom

    \ Set actions list.
    list-new                        \ nb0 dom act-lst
    2dup swap                       \ nb0 dom act-lst act-lst dom
    _domain-set-actions             \ nb0 dom act-lst

    \ Add action 0.
    \ When making multi-step plans of all regions, a no-op for one domain preserves
    \ knowledge of all result states for subsequent steps.
    [ ' nip ] literal               \ nb0 dom act-lst xt
    #3 pick region-max-x            \ nb0 dom act-lst xt max-reg
    #3 pick                         \ nb0 dom act-lst xt max-reg dom
    domain-get-inst-id              \ nb0 dom act-lst xt max-reg dom-id
    action-new                      \ nb0 dom act-lst act

    \ Load action 0->0.
    0                               \ nb0 dom act-lst act 0s
    #4 pick state-new               \ nb0 dom act-lst act sta0s
    dup sample-new                  \ nb0 dom act-lst act smp0s
    over action-add-sample          \ nb0 dom act-lst act bool
    drop

    \ Load action all 1 -> all 1.
    #3 pick all-bits                \ nb0 dom act-lst act ones
    #4 pick state-new               \ nb0 dom act-lst act sta1s
    dup sample-new                  \ nb0 dom act-lst act smp1s
    over action-add-sample          \ nb0 dom act-lst act bool
    drop

    swap                            \ nb0 dom act act-lst
    action-list-push-end            \ nb0 dom

    \ Set instance ID to zero.
    0 over                          \ nb0 dom id0 dom
    domain-set-inst-id              \ nb0 dom

    \ Set all bits mask.
    over                            \ nb0 dom nb0
    dup all-bits                    \ nb0 dom nb0 all-bts
    swap mask-new                   \ nb0 dom msk
    over _domain-set-all-bits-mask  \ nb0 dom

    \ Set max region.
    over region-max-x               \ nb0 dom max-reg
    over _domain-set-max-region     \ nb0 dom

    \ Set the most significant bit mask.
    over                            \ nb0 dom nb0
    ms-bit                          \ nb0 dom msb
    #2 pick mask-new                \ nb0 dom mask
    over _domain-set-ms-bit-mask    \ nb0 dom

    \ Set mostly random current state.
    \ Don't use 2^n in case number bits is at maximum.
    over all-bits random            \ nb0 dom rnd
    rot state-new                   \ dom sta
    over                            \ dom sta dom
    domain-set-current-state        \ dom
;

: domain-valid-act-id? ( id dom -- bool )
    \ Check arg.
    assert( tos is-domain? )

    over 0< if 2drop false exit then

    domain-get-actions list-get-length
    <
;

: .domain-inst-id ( dom0 -- )
    \ Check arg.
    assert( tos is-domain? )

    domain-get-inst-id
    ." Dom: " dec.
;

\ Print a domain.
: .domain ( dom0 -- )
    \ Check arg.
    assert( tos is-domain? )

    cr cr dup .domain-inst-id

    dup domain-get-num-bits ." num-bits: " dec. space
    dup domain-get-actions
    list-get-length
    ."  num actions: " dec.
    dup domain-get-current-state ." cur: " .state
    cr
    domain-get-actions .action-list
;

\ Deallocate a domain.
: domain-deallocate ( dom0 -- )
    \ Check arg type, and double deallocation.
    assert( tos is-domain? )
    \ cr ." deallocating domain: " dup domain-get-inst-id dec. cr

    dup struct-get-use-count      \ act0 count
    dup 0< abort" invalid use count"

    #2 <
    if
        \ Clear fields.
        dup domain-get-actions action-list-deallocate
        dup domain-get-current-state state-deallocate
        dup domain-get-max-region region-deallocate
        dup domain-get-all-bits-mask mask-deallocate
        dup domain-get-ms-bit-mask mask-deallocate

        \ Deallocate instance.
        domain-mma mma-deallocate
    else
        struct-dec-use-count
    then
;

\ Add an action, using a given xt, to a domain.
: domain-add-action ( xt1 dom0 -- )
    \ Check args.
    assert( tos is-domain? )

    \ Save domain ref.
    tuck                            \ dom0 xt1 dom0

    \ Make action.
    dup domain-get-max-region swap  \ dom0 xt1 max-reg dom0
    domain-get-inst-id              \ dom0 xt1 max-reg dom-id
    action-new                      \ dom0 actx

    \ Add action to domain action list.
    swap                            \ actx dom0
    domain-get-actions              \ actx act-lst
    action-list-push-end            \
;

\ Take a sample from an action in a domain.
: domain-take-sample ( act1 dom0 -- )
     \ Check args.
    assert( tos is-domain? )
    assert( nos is-action? )

    \ Get action sample.
    dup domain-get-current-state    \ act1 dom0 | d-sta
    #2 pick                         \ act1 dom0 | d-sta act1
    action-get-sample               \ act1 dom0 | smpl'

    \ Set domain current state.
    dup sample-get-result           \ act1 dom0 | smpl sta
    #2 pick                         \ act1 dom0 | smpl sta dom
    domain-update-current-state     \ act1 dom0 | smpl

    sample-deallocate               \ act1 dom0
    2drop                           \
;

\ Return a action, given a action ID.
: domain-find-action ( u1 dom0 -- act t | f )
    \ cr ." domain-find-action: Dom: " dup domain-get-inst-id . space over . cr
    \ Check args.
    assert( tos is-domain? )
    over 0< if
        2drop
        false
        exit
    then

    tuck domain-get-actions \ dom0 u1 act-lst
    2dup list-get-length    \ dom0 u1 act-lst u1 len
    >= if                   \ dom0 u1 act-lst
        3drop
        false
        exit
    then

    list-get-item               \ dom0 act
    nip
    true
;

\ Take an actstep for a domain.
: domain-take-actstep ( actstp1 dom0 -- )
     \ Check args.
    assert( tos is-domain? )
    assert( nos is-actstep? )

    over actstep-get-act-inst-id    \ actstp1 dom0 act-id
    over domain-find-action         \ actstp1 dom0, actx t | f
    invert abort" action not found?"

    \ Get action sample.
    rot swap                        \ dom0 actstp1 actx
    action-take-step                \ dom0 smpl'

    \ Set domain current state.
    dup sample-get-result           \ dom0 smpl' sta-r
    #2 pick                         \ dom0 smpl' sta-r dom
    domain-update-current-state     \ dom0 smpl'

    sample-deallocate               \ dom0
    drop                            \
;

: domain-get-number-actions ( dom -- na )
    \ Check arg.
    assert( tos is-domain? )

    domain-get-actions      \ act-lst
    list-get-length         \ len
;

' domain-get-number-actions to domain-get-number-actions-xt

\ Return an act0 actstep.
: domain-calc-act0-actstep ( from-sta1 dom0 -- actstp )
    \ Check args.
    assert( tos is-domain? )
    assert( nos is-state? )

    over swap                   \ t-sta f-sta1 dom0
    0 swap                      \ t-sta f-sta1 act-id dom0
    domain-get-inst-id          \ t-sta f-sta1 act-id dom-id
    actstep-new                 \ actstp
;

\ Return a list of possible actsteps.
: domain-get-wanted-change-steps ( to-sta2 from-sta1 dom0 -- actstp-lst t | f )
    \ Check args.
    assert( tos is-domain? )
    assert( nos is-state? )
    assert( 3os is-state? )
    \ cr ." domain-get-wanted-change-steps: " dup .domain-inst-id space ." from: " over .state space ." to: " #2 pick .state cr
    assert( #2 pick #2 pick states-eq? invert )

    \ Init return list.
    list-new swap                       \ t-sta2 f-sta1 ret-lst' dom0

    domain-get-actions                  \ t-sta2 f-sta1 ret-lst' act-lst
    foreach                             \ t-sta2 f-sta1 ret-lst' act-lnk actx
        #4 pick swap                    \ t-sta2 f-sta1 ret-lst' act-lnk t-sta2 actx
        #4 pick swap                    \ t-sta2 f-sta1 ret-lst' act-lnk t-sta2 f-sta1 actx
        action-get-wanted-change-steps  \ t-sta2 f-sta1 ret-lst' act-lnk, act-stps' t | f
        if
            dup                         \ t-sta2 f-sta1 ret-lst' act-lnk act-stps' act-stps'
            #3 pick                     \ t-sta2 f-sta1 ret-lst' act-lnk act-stps' act-stps' ret-lst'
            list-append-struct          \ t-sta2 f-sta1 ret-lst' act-lnk act-stps'
            actstep-list-deallocate     \ t-sta2 f-sta1 ret-lst' act-lnk
        then
    next-item
                                        \ to-sta2 f-sta1 ret-lst'
    nip nip                             \ ret

    check-list-return
    \ cr ." domain-get-wanted-change-steps: end: " .stack cr
;

\ Return domain action needs, if any.
: domain-get-needs ( dom0 -- actned-lst t | f )
    \ Check arg.
    assert( tos is-domain? )

    dup domain-get-current-state    \ dom0 cur-sta
    swap                            \ cur-sta dom0
    domain-get-actions              \ cur-sta act-lst
    action-list-get-needs           \ ned-lst t | f
;

\ Take a sample of an arbitrary state.
: domain-take-arbitrary-sample ( sta2 act-id1 dom0 -- )
    \ Check args.
    assert( tos is-domain? )
    assert( 2dup domain-valid-act-id? )
    assert( 3os is-state? )

    \ Update domain current state.
    rot                             \ act-id1 dom0 sta2
    over                            \ act-id1 dom0 sta2 dom
    domain-update-current-state     \ act-id1 dom0

    \ Find action.
    tuck                            \ dom act-id1 dom0
    domain-find-action              \ dom, act t | f
    invert abort" action not found?"

    \ Get sample.
    swap                            \ act dom
    domain-take-sample              \
;

\ Return a list of forward steps from nos to 3os.
: domain-get-forward-steps ( to-sta2 from-sta1 dom0 -- stp-lst t | f )
    assert( tos is-domain? )
    assert( nos is-state? )
    assert( 3os is-state? )
    assert( #2 pick #2 pick states-eq? invert )

    domain-get-actions              \ to-sta2 from-sta1 act-lst
    action-list-get-forward-steps   \ stp-lst t | f
;
