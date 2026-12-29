\ For use outside of the GPL 3.0 license,
\ except for memory management functions,
\ contact the Wisconsin Alumni Research Foundation (WARF).

\ Struct IDs.
\
\ Each number is prime, 5 digits, and fits within 16 bits.
\ The digit pairs [0][1], [1][2], [2][3], and [3][4] are prime.
\ No digit appears consecutively.   (avoids 11)
\
\ Struct ids in use.
\ Link      List    Region  Rule    Square
\ 17137,    17971,  19317,  23131,  23197
\
\ Sample    Action  Session Domain  ActNeed
\ 23719,    29717,  31319,  31379,  19717
\
\ Group     RegionCorr  Mask    State
\ 43717,    47317       61719   61717
\
\ Corner  StructInfo Path
\ 53719,  53731      53197
\
\ Token StateCorr   MaskcCorr
\ 59797 61979       53717
\
\ Plan  actstep     PlanStep
\ 37379 61379       37171
\
\ Integer   SesNeed
\ 41719     23173
\
\ CornerTemplate    DefRegCTs
\ 17317             41737
\
\ DefRegDefParts    DefRegCongParts
\ 31973             53173
\
\ Changes   RulePath
\ 53171     47137


\ Start a clean vocabulary.
cr ." Starting vocabulary UES." cr
vocabulary UES

true constant debug

\ Put new words into the UES vocabulary.
UES definitions

decimal
\ #2 base !  \ Test all numbers GT 1, LT -1, have a base prefix. gforth main.fs, then all-tests

include xtindirect.fs
include globals.fs
include bool.fs
include tools.fs
include mm_array.fs
include struct.fs
include link.fs
include list.fs
include structlist.fs
include token.fs
include randompick.fs
include mask.fs
include masklist.fs
include integer.fs

include state.fs

include tokenlist.fs

include maskcorr.fs

include region.fs
include changes.fs
include statelist.fs

include statecorr.fs
include statecorrlist.fs

include regionlist.fs
include region2.fs
include state2.fs
include regionlist2.fs

include sample.fs
include samplelist.fs
include rule.fs
include rulelist.fs
include rulepath.fs
include rulepathlist.fs


include actneed.fs
include actneedlist.fs
include sesneed.fs
include sesneedlist.fs

include regioncorr.fs
include regioncorrlist.fs
include path.fs
include pathlist.fs

include actstep.fs
include actsteplist.fs

include structinfo.fs
include structinfolist.fs
include stackprint.fs
include list2.fs
include anyxofn.fs

include square.fs
include squarelist.fs

include group.fs
include grouplist.fs

include corner.fs
include cornerlist.fs

include planstep.fs
include plansteplist.fs
include plan.fs

include cornertemplate.fs
include defregcts.fs
include defregcongparts.fs
include defregdefparts.fs

include actionxts.fs
include action.fs

include actionlist.fs

include domain.fs
include domainlist.fs

include session.fs

include mask_t.fs
include state_t.fs
include statelist_t.fs
include statecorr_t.fs
include region_t.fs
include rule_t.fs
include sample_t.fs
include regionlist_t.fs
include regioncorr_t.fs
include regioncorrlist_t.fs
include square_t.fs
include corner_t.fs
include maskcorr_t.fs
include cornerlist_t.fs
include cornertemplate_t.fs
include squarelist_t.fs
include changes_t.fs

include action_t.fs
include group_t.fs
include domain_t.fs
include session_t.fs
include randompick_t.fs

\ Init array-stacks.
#2000 link-mma-init
#1302 list-mma-init
#1030 structinfo-mma-init
#1200 mask-mma-init
#2000 state-mma-init
#0020 integer-mma-init
#0200 statecorr-mma-init
#1400 region-mma-init
#1200 rule-mma-init
#1200 sample-mma-init
#1300 token-mma-init
#1200 square-mma-init
#0200 actstep-mma-init
#1010 action-mma-init
#1110 corner-mma-init
#0100 maskcorr-mma-init
#0100 actneed-mma-init
#0100 sesneed-mma-init
#1130 group-mma-init
#1600 regioncorr-mma-init
#0020 path-mma-init
#0100 planstep-mma-init
#0100 plan-mma-init
#1010 domain-mma-init
#0005 session-mma-init
#0100 cornertemplate-mma-init
#0050 defregcts-mma-init
#0050 defregdefparts-mma-init
#0050 defregcongparts-mma-init
#0500 changes-mma-init
#0500 rulepath-mma-init

cr cr

\ Init structinfo list.
list-new to structinfo-list-store
' noop  ' noop  ' noop          ' noop                  ' link-deallocate       ' .link         s" Link"        link-mma        link-struct-id          structinfo-new structinfo-list-store-push
' noop  ' noop  ' lists-eq?     ' noop                  ' struct-list-deallocate ' .struct-list s" List"        list-mma        list-struct-id          structinfo-new structinfo-list-store-push-end
' noop  ' noop  ' noop          ' noop                  ' structinfo-deallocate ' .structinfo   s" StructInfo"  structinfo-mma  structinfo-struct-id    structinfo-new structinfo-list-store-push-end

\ The list, link, and StructInfo structs allow for the creation of the structinfo-list-store,

' noop  ' noop  ' masks-eq?     ' mask-from-string      ' mask-deallocate       ' .mask         s" Mask"        mask-mma        mask-struct-id          structinfo-new structinfo-list-store-push-end
' noop  ' noop  ' noop   ' noop      ' integer-deallocate       ' .integer         s" Integer"        integer-mma        integer-struct-id          structinfo-new structinfo-list-store-push-end
' noop  ' noop  ' states-eq?    ' state-from-string     ' state-deallocate      ' .state        s" State"       state-mma       state-struct-id         structinfo-new structinfo-list-store-push-end
' noop  ' noop  ' regions-eq?   ' region-from-string    ' region-deallocate     ' .region       s" Region"      region-mma      region-struct-id        structinfo-new structinfo-list-store-push-end
' noop  ' noop  ' tokens-eq?    ' noop                  ' token-deallocate      ' .token        s" Token"       token-mma       token-struct-id         structinfo-new structinfo-list-store-push-end
' noop  ' noop  ' rules-eq?     ' rule-from-string      ' rule-deallocate       ' .rule         s" Rule"        rule-mma        rule-struct-id          structinfo-new structinfo-list-store-push-end
' noop  ' noop  ' samples-eq?   ' sample-from-string    ' sample-deallocate     ' .sample       s" Sample"      sample-mma      sample-struct-id        structinfo-new structinfo-list-store-push-end
' noop  ' noop  ' noop          ' noop                  ' action-deallocate     ' .action       s" Action"      action-mma      action-struct-id        structinfo-new structinfo-list-store-push-end
' noop  ' noop  ' noop          ' noop                  ' actstep-deallocate    ' .actstep      s" ActStep"     actstep-mma     actstep-struct-id       structinfo-new structinfo-list-store-push-end
' noop  ' noop  ' noop          ' noop                  ' planstep-deallocate   ' .planstep     s" PlanStep"    planstep-mma    planstep-struct-id      structinfo-new structinfo-list-store-push-end
' noop  ' noop  ' noop          ' noop                  ' plan-deallocate       ' .plan         s" Plan"        plan-mma        plan-struct-id          structinfo-new structinfo-list-store-push-end
' noop  ' noop  ' noop          ' noop                  ' path-deallocate       ' .path         s" Path"        path-mma        path-struct-id          structinfo-new structinfo-list-store-push-end
' corner-from-list      ' corner-list-definition?        ' corners-eq?          ' noop  ' corner-deallocate     ' .corner       s" Corner"      corner-mma      corner-struct-id        structinfo-new structinfo-list-store-push-end
' regioncorr-from-list  ' regioncorr-list-definition?    ' regioncorrs-eq?  ' noop  ' regioncorr-deallocate ' .regioncorr   s" Regioncorr"  regioncorr-mma  regioncorr-struct-id    structinfo-new structinfo-list-store-push-end
' noop  ' noop  ' noop          ' noop                  ' actneed-deallocate       ' .actneed       s" ActNeed"        actneed-mma        actneed-struct-id          structinfo-new structinfo-list-store-push-end
' noop  ' noop  ' noop          ' noop                  ' sesneed-deallocate       ' .sesneed       s" SesNeed"        sesneed-mma        sesneed-struct-id          structinfo-new structinfo-list-store-push-end
' noop  ' noop  ' =             ' noop                  ' square-deallocate     ' .square       s" Square"      square-mma      square-struct-id        structinfo-new structinfo-list-store-push-end
' noop  ' noop  ' =             ' noop                  ' group-deallocate      ' .group        s" Group"       group-mma       group-struct-id         structinfo-new structinfo-list-store-push-end
' statecorr-from-list  ' statecorr-list-definition?    ' statecorrs-eq? ' noop  ' statecorr-deallocate ' .statecorr   s" StateCorr"  statecorr-mma  statecorr-struct-id structinfo-new structinfo-list-store-push-end
' maskcorr-from-list  ' maskcorr-list-definition?    ' maskcorrs-eq? ' noop  ' maskcorr-deallocate ' .maskcorr   s" MaskCorr"  maskcorr-mma  maskcorr-struct-id structinfo-new structinfo-list-store-push-end
' noop  ' noop  ' noop          ' noop                  ' domain-deallocate     ' .domain       s" Domain"      domain-mma      domain-struct-id        structinfo-new structinfo-list-store-push-end
' noop  ' noop  ' noop          ' noop                  ' session-deallocate    ' .session      s" Session"     session-mma     session-struct-id       structinfo-new structinfo-list-store-push-end

' cornertemplate-from-list  ' cornertemplate-list-definition?  ' noop          ' noop                  ' cornertemplate-deallocate    ' .cornertemplate      s" CornerTemplate"     cornertemplate-mma     cornertemplate-struct-id       structinfo-new structinfo-list-store-push-end
' noop  ' noop  ' noop          ' noop                  ' defregcts-deallocate    ' .defregcts      s" DefRegCts"     defregcts-mma     defregcts-struct-id       structinfo-new structinfo-list-store-push-end
' noop  ' noop  ' noop          ' noop                  ' defregdefparts-deallocate    ' .defregdefparts      s" DefRegDefParts"     defregdefparts-mma     defregdefparts-struct-id       structinfo-new structinfo-list-store-push-end
' noop  ' noop  ' noop          ' noop                  ' defregcongparts-deallocate    ' .defregcongparts      s" DefRegCongParts"     defregcongparts-mma     defregcongparts-struct-id       structinfo-new structinfo-list-store-push-end
' noop  ' noop  ' noop          ' changes-from-string   ' changes-deallocate    ' .changes      s" Changes"     changes-mma     changes-struct-id       structinfo-new structinfo-list-store-push-end
' noop  ' noop  ' noop          ' noop                  ' rulepath-deallocate   ' .rulepath     s" RulePath"    rulepath-mma    rulepath-struct-id      structinfo-new structinfo-list-store-push-end

: main
    \ Make valued-regioncorrs list.
    list-new                        \ regc-lst

    \ Make domain-list.
    list-new                        \ regc-lst dom-lst
    #4 domain-new                   \ regc-lst dom-lst dom

    \ Add actions to domain.
    [ ' dom-0-act1-get-result ] literal over domain-add-action
    [ ' dom-0-act2-get-result ] literal over domain-add-action
    [ ' dom-0-act3-get-result ] literal over domain-add-action
    [ ' dom-0-act4-get-result ] literal over domain-add-action
    [ ' dom-0-act5-get-result ] literal over domain-add-action
    [ ' dom-0-act6-get-result ] literal over domain-add-action

    over domain-list-push-end       \ regc-lst dom-lst
    #6 domain-new                   \ regc-lst dom-lst dom
    over domain-list-push-end       \ regc-lst dom-lst

    session-new                     \ sess

    cr dup .session cr

    true
    begin
    while
                                                        \ sess
        \ Print header.
        cr ." ***************************"
        cr ." Step: " dup session-get-step-num dec.
        space ." Current state: "
        dup .session-current-states                     \ sess

        dup session-get-user-input                      \ sess bool ( t  = continue )
    repeat

    \ Finish.
    cr .memory-use cr

    \ Clean up.
    cr ." Deallocating ..."
    session-deallocate

    \ Finish.
    cr .memory-use cr

    \ Check for memory leaks.
    check-project-deallocated
;

: free-heap
    \ Free heap memory before exiting.
    ." Freeing heap memory"
    structinfo-list-store structinfo-list-free-heap
    bye
;

: all-tests
    check-project-deallocated

    random-pick-test

    mask-tests
    maskcorr-tests

    state-tests
    state-list-tests
    statecorr-tests
    sample-tests

    region-tests
    region-list-tests
    changes-tests
    regioncorr-tests
    regioncorr-list-tests

    rule-tests

    square-tests
    square-list-tests

    group-tests

    corner-tests
    corner-list-tests
    cornertemplate-tests
\    need-tests

    action-tests
    domain-tests
    session-tests
    cr
    .memory-use
    cr ." base: " base @ dec. cr
;

