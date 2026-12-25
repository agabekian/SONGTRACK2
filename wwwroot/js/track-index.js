document.addEventListener("DOMContentLoaded", () => {

    const wrapper = document.getElementById("sortable_table_wrapper");

    if (!wrapper) return;

    const options = {
        valueNames: [
            'title',
            'artist',
            'filesize',
            'tools',
            'postdate',
            'versions',
            'comments',
            'nums'
        ]
    };

    const table = new List('sortable_table_wrapper', options);

    table.sort('title', { order: 'asc' });

});