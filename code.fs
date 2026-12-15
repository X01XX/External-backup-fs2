
\ Check if tos is an allocated region.
: is-region? ( tos -- flag )
    \ Check arg type.
    dup region-mma mma-is-item? \ addr bool
    if
        \ Check for use after deallocation.
        struct-get-id
        0<>                     \ bool
    else
        drop
        false                   \ f
    then
;

\ Deallocate a region.
: region-deallocate ( reg0 -- )
    \ Check arg type, and double deallocation.
    assert( tos is-region? )

