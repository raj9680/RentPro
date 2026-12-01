// Add Floor AJAX
$('#space-form-floor').on('submit', function (e) {
    e.preventDefault();
    var propId = parseInt($('#propId').val(), 10);

    $.ajax({
        url: '/owner/AddFloor?propId='+ propId,
        type: 'POST',
        data: $(this).serialize(),
        success: function (res) {
            if (res.success == false) {
                return 0;
            }
            var $row = $(buildFloorRow(res));
            var $last = $('.tree-row[data-depth="0"]').last();

            if ($last.length) {
                // put the new floor after the last floor AND its children
                var $after = $last.nextUntil('.tree-row[data-depth="0"]').last();
                ($after.length ? $after : $last).after($row);
            } else {
                $('.tree').append($row);   // replace with your list container
            }

            $('#space-form-floor')[0].reset();
            // close the modal using your own close mechanism, e.g.
            $('[data-modal-close]').first().click();
        },
        error: function () {
            alert('Something went wrong');
        }
    });
});

// Build Floor Function
function escapeHtml(s) {
    return $('<div>').text(s ?? '').html();
}

function buildFloorRow(f) {
    var iconBase = $('use[href*="#chevron-down"]').first().attr('href').split('#')[0];

    return '' +
        '<div class="tree-row" role="row" data-id="' + f.id + '" data-parent="" data-depth="0">' +
        '<div class="tree-name" role="cell">' +
        '<button type="button" class="tree-toggle" aria-label="Collapse ' + escapeHtml(f.name) + '" aria-expanded="true">' +
        '<svg class="icon" viewBox="0 0 24 24" aria-hidden="true"><use href="' + iconBase + '#chevron-down"></use></svg>' +
        '</button>' +
        '<span class="type-icon"><svg class="icon" viewBox="0 0 24 24" aria-hidden="true"><use href="' + iconBase + '#layers"></use></svg></span>' +
        '<span>' + escapeHtml(f.name) + '</span>' +
        '</div>' +
        '<div role="cell">' + escapeHtml(f.type) + '</div>' +
        '<div role="cell">' + f.capacity + '</div>' +
        '<div role="cell">' + f.monthlyRent + '</div>' +
        '<div role="cell"><span class="pill pill-grey">Not rentable</span></div>' +
        '<div class="tree-actions" role="cell">' +
        '<button type="button" class="btn-icon" title="Add space inside ' + escapeHtml(f.name) + '" data-modal-open="space-modal">' +
        '<svg class="icon" viewBox="0 0 24 24" aria-hidden="true"><use href="' + iconBase + '#plus"></use></svg>' +
        '</button>' +
        '<button type="button" class="btn-icon" aria-label="Edit ' + escapeHtml(f.name) + '" data-modal-open="space-modal">' +
        '<svg class="icon" viewBox="0 0 24 24" aria-hidden="true"><use href="' + iconBase + '#edit"></use></svg>' +
        '</button>' +
        '<button type="button" class="btn-icon" aria-label="Deactivate ' + escapeHtml(f.name) + '" ' +
        'data-confirm="Deactivate ' + escapeHtml(f.name) + '?" ' +
        'data-confirm-message="It will be hidden from search and cannot be rented. Its history is kept." ' +
        'data-confirm-text="Deactivate" data-confirm-danger>' +
        '<svg class="icon" viewBox="0 0 24 24" aria-hidden="true"><use href="' + iconBase + '#trash"></use></svg>' +
        '</button>' +
        '</div>' +
        '</div>';
}



// Add Flat AJAX
let floorId = null;
$(document).on('click', '[data-modal-open="space-modal-flat"]', function () {
    floorId = $(this).data('floor-id');
});

$('#space-form-flat').on('submit', function (e) {
    e.preventDefault();

    $.ajax({
        url: '/owner/AddFlat?floorId=' + floorId,
        type: 'POST',
        data: $(this).serialize(),

        success: function (res) {
            if (res.success == false) {
                return 0;
            }

            // Find specific floor
            var $floor = $('.tree-row[data-id="' + floorId + '"][data-depth="0"]');

            if (!$floor.length) {
                console.log('Floor not found:', floorId);
                return;
            }

            // Build Flat row with its parent Floor ID
            var $row = $(buildFlatRow(res, floorId));

            // Find the last row before the next Floor
            var $lastChild = $floor.nextUntil('.tree-row[data-depth="0"]').last();

            // Insert Flat under the selected Floor
            if ($lastChild.length) {
                $lastChild.after($row);
            } else {
                $floor.after($row);
            }

            // Expand Floor if collapsed
            var $toggle = $floor.find('.tree-toggle');

            if ($toggle.attr('aria-expanded') === 'false') {
                $toggle.trigger('click');
            }
        },
        error: function () {
            alert('Something went wrong');
        }
    });
});


// Build Flat Function
function buildFlatRow(f, floorId) {
    var iconBase = $('use[href*="#chevron-down"]').first().attr('href').split('#')[0];

    return '' +
        '<div class="tree-row" role="row" data-id="' + f.id + '" data-parent="' + floorId + '" data-depth="1">' +
        '<div class="tree-name" role="cell">' +
        '<button type="button" class="tree-toggle" aria-label="Collapse ' + escapeHtml(f.name) + '" aria-expanded="true">' +
        '<svg class="icon" viewBox="0 0 24 24" aria-hidden="true"><use href="' + iconBase + '#chevron-down"></use></svg>' +
        '</button>' +
        '<span class="type-icon">' +
        '<svg class="icon" viewBox="0 0 24 24" aria-hidden="true">' +
        '<use href="' + iconBase + '#apartment"></use>' +
        '</svg>' +
        '</span>' +
        '<span>' + escapeHtml(f.name) + '</span>' +
        '</div>' +
        '<div role="cell">' + escapeHtml(f.type) + '</div>' +
        '<div role="cell">' + escapeHtml(f.capacity) + ' people</div>' +
        '<div role="cell">' + escapeHtml(f.monthlyRent) + '</div>' +
        '<div role="cell"><span class="pill pill-grey">Blocked</span></div>' +
        '<div class="tree-actions" role="cell">' +
        '<button type="button" class="btn-icon" title="Add space inside ' + escapeHtml(f.name) + '" aria-label="Add space inside ' + escapeHtml(f.name) + '" data-modal-open="space-modal">' +
        '<svg class="icon" viewBox="0 0 24 24" aria-hidden="true"><use href="' + iconBase + '#plus"></use></svg>' +
        '</button>' +
        '<button type="button" class="btn-icon" aria-label="Edit ' + escapeHtml(f.name) + '" data-modal-open="space-modal">' +
        '<svg class="icon" viewBox="0 0 24 24" aria-hidden="true"><use href="' + iconBase + '#edit"></use></svg>' +
        '</button>' +
        '</div>' +
        '</div>';
}