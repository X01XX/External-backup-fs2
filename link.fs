#17137 constant link-struct-id
    #3 constant link-struct-number-cells

\ Link struct fields.
0                           constant link-header-disp   \ 16-bits [0] struct id, [1] use count.
link-header-disp    cell+   constant link-next-disp
link-next-disp      cell+   constant link-data-disp

0 value link-mma    \ Storage for the link mma instance addr.

\ Init link mma.
: link-mma-init ( num-items -- ) \ sets link-mma.
    dup 1 <
    abort" link-mma-init: Invalid number items."

    cr ." Initializing Link store."
    link-struct-number-cells swap mma-new to link-mma
;

\ Check if tos is an allocated link.
: is-link? ( link -- flag )
    \ Check arg type.
    dup link-mma mma-is-item?   \ addr bool
    if
        \ Check for use after deallocation.
        struct-get-id
        0<>                     \ bool
    else
        drop
        false                   \ f
    then
;

\ Start accessors.

\ Get link data cell.
: link-get-data ( link-addr -- link-data-value )
    \ Check arg.
    assert( tos is-link? )

    link-data-disp + @
;

\ Set link data cell, use only in this file.
: _link-set-data ( data-value link-addr -- )
    link-data-disp + !
;

\ Get link next cell.
: link-get-next ( link-addr -- link-next-value )
    \ Check arg.
    assert( tos is-link? )

    link-next-disp + @
;

\ Make simple loops, with next-item word, using less typing.
: foreach-link ( list-link -- next-link | end loop ) postpone begin postpone ?dup postpone while postpone dup postpone link-get-data ; immediate

\ Make simple loops, with foreach word, using less typing.
: next-item ( link -- next-link ) postpone link-get-next postpone repeat ; immediate

\ Set link next cell, use only in this file, and list.fs.
: _link-set-next ( next-value link-addr -- )
    link-next-disp + !
;
\ End accessors.

\ Allocate a new link, field values will be zero.
: link-allocate ( -- lnk )
    link-struct-id link-mma \ id mma
    struct-allocate         \ lnk
;

\ Return a new link struct instance address, with given data value, zero next-value.
: link-new ( data-val -- link-addr )
    link-allocate               \ data-val link

    tuck                        \ link data-val link
    _link-set-data              \ link

    0 over _link-set-next       \ link
;

\ Print a link in hex.
: .link ( link-addr -- )
    \ Check arg.
    assert( tos is-link? )

    ." Link: "
    dup hex.
    ." uc: " dup struct-get-use-count dec.
    ." data: "
    link-get-data dup hex.
    dup get-first-word
    if
        swap ." uc: " struct-get-use-count dec.
        ." id: " dec.
    else
        drop
    then
;

\ Deallocate a link.
: link-deallocate ( link-addr -- )
    \ Check arg type, and double deallocation.
    assert( tos is-link? )

    dup struct-get-use-count    \ link-addr count

    dup 0< abort" link-deallocate: Invalid use count"

    #2 <
    if
        \ Clear fields.
        0 over _link-set-next
        0 over _link-set-data
        link-mma mma-deallocate \ Deallocate link.
    else
        struct-dec-use-count
    then
;
