// misc
$(function () {
    function syncRentFields($scope) {
        const on = $scope.find(".js-rentable").is(":checked");
        const $fields = $scope.find(".rent-field");
        const $inputs = $fields.find("input");

        $fields.toggle(on);
        $inputs.prop("disabled", !on);   // hidden fields are not posted
        if (!on) $inputs.val("");
    }

    function resetModal($modal) {
        const form = $modal.find("form")[0];
        if (form) form.reset();          // each modal goes back to its own default
        syncRentFields($modal);
    }

    $(document).on("change", ".js-rentable", function () {
        syncRentFields($(this).closest(".modal"));
    });

    $(document).on("click", ".modal [data-modal-close]", function () {
        resetModal($(this).closest(".modal"));
    });

    $(".modal").each(function () {
        resetModal($(this));
    });
});


// Dynamic append chips
$(document).on("click", '[data-modal-open="space-modal-flat"]', function () {
    const floorId = $(this).data("floor-id");
    const $modal = $("#space-modal-flat");
    const $group = $modal.find(".chip-group").empty();

    const $chips = $("#dynamic-amenities-" + floorId).find(".chip").clone();
    $group.append($chips.length ? $chips
        : '<span class="chip chip--empty">No amenities for this floor</span>');

    $modal.find('input[name="AddFlat.FloorId"]').val(floorId);
});

// Dynamic edit chips floor
$(document).on("click", '[data-modal-open="space-modal-floor-edit"]', function () {
    const floorId = $(this).data("floor-id");
    const $modal = $("#space-modal-floor-edit");
    const $group = $modal.find(".chip-group").empty();

    const $chips = $("#edit-dynamic-amenities-" + floorId).find(".chip").clone();
    $group.append($chips.length ? $chips
        : '<span class="chip chip--empty">No amenities for this floor</span>');

    $modal.find('input[name="AddFloor.Id"]').val(floorId);
});


// Edit chips AJAX
let checkbox;

$('#space-modal-floor-edit').on('change', 'input[type="checkbox"]', function () {
    checkbox = $(this);
});

$('#floor-submit-update').on('click', function (e) {
    e.preventDefault();

    if (!checkbox) return;

    let floorId = checkbox.data('floor-id');
    let amenityId = checkbox.val();

    if (checkbox.prop('checked')) {
        $.ajax({
            url: '/amenity/addamenity/' + floorId + '/' + amenityId,
            type: 'POST',
            success: function (res) {
                if (res) location.reload();
            },
            error: function () {
                alert("Something went wrong. Try later");
            }
        });
    }
    else {
        $.ajax({
            url: '/amenity/removeamenity/' + amenityId + '/' + floorId,
            type: 'DELETE',
            success: function (res) {
                if (res) location.reload();
            },
            error: function () {
                alert("Something went wrong. Try later");
            }
        });
    }
});



// Add Floor AJAX
$('#space-form-floor').on('submit', function (e) {
    e.preventDefault();
    var propId = parseInt($('#propId').val(), 10);
    console.log(propId);

    $.ajax({
        url: '/owner/AddFloor?propId='+ propId,
        type: 'POST',
        data: $(this).serialize(),
        success: function (res) {
            if (res.success == false || res.id == 0) {
                return 0;
            }
            var $row = $(buildFloorRow(res));
            var $last = $('.tree-row[data-depth="0"]').last();

            if ($last.length) {
                // put the new floor after the last floor AND its children
                var $after = $last.nextUntil('.tree-row[data-depth="0"]').last();
                ($after.length ? $after : $last).after($row); 
                location.reload();
            } else {
                $('.tree').append($row);   // replace with your list container
                location.reload();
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
        '<button type="button" class="btn-icon" data-floor-id="'+f.id+'" title="Add space inside ' + escapeHtml(f.name) + '" data-modal-open="space-modal-flat">' +
        '<svg class="icon" viewBox="0 0 24 24" aria-hidden="true"><use href="' + iconBase + '#plus"></use></svg>' +
        '</button>' +
        '<button type="button" class="btn-icon" aria-label="Edit ' + escapeHtml(f.name) + '" data-modal-open="space-modal-flat">' +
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
    console.log(floorId);
});

$('#space-form-flat').on('submit', function (e) {
    e.preventDefault();

    $.ajax({
        url: '/owner/AddFlat?floorId=' + floorId,
        type: 'POST',
        data: $(this).serialize(),

        success: function (res) {
            if (res.success == false || res.id == 0) {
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
        '<div class="tree-row" role="row" data-id="'+f.id+'" data-parent="'+floorId+'" data-depth="1">' +
        '<div class="tree-name" role="cell">' +
        '<button type="button" class="tree-toggle" aria-label="Collapse ' + escapeHtml(f.name) + '" aria-expanded="true">' +
        '<svg class="icon" viewBox="0 0 24 24" aria-hidden="true"><use href="' + iconBase + '#chevron-down"></use></svg>' +
        '</button>' +
        '<span class="type-icon">' +
        '<svg class="icon" viewBox="0 0 24 24" aria-hidden="true">' +
        '<use href="' + iconBase + '#apartment"></use>' +
        '</svg>' +
        '</span>' +
        '<span>' + escapeHtml(f.name) +'</span>' +
        '</div>' +
        '<div role="cell">' + escapeHtml(f.type) + '</div>' +
        '<div role="cell">' + escapeHtml(f.capacity) + ' people</div>' +
        '<div role="cell">' + escapeHtml(f.monthlyRent) + '</div>' +
        '<div role="cell"><span class="pill pill-grey">Blocked</span></div>' +
        '<div class="tree-actions" role="cell">' +
        '<button type="button" class="btn-icon" data-flat-id="'+f.id+'" title="Add space inside ' + escapeHtml(f.name) + '" aria-label="Add space inside ' + escapeHtml(f.name) + '" data-modal-open="space-modal-room">' +
        '<svg class="icon" viewBox="0 0 24 24" aria-hidden="true"><use href="' + iconBase + '#plus"></use></svg>' +
        '</button>' +
        '<button type="button" class="btn-icon" aria-label="Edit ' + escapeHtml(f.name) + '" data-modal-open="space-modal">' +
        '<svg class="icon" viewBox="0 0 24 24" aria-hidden="true"><use href="' + iconBase + '#edit"></use></svg>' +
        '</button>' +
        '</div>' +
        '</div>';
}




// Add Room AJAX
let flatId = null;

$(document).on('click', '[data-modal-open="space-modal-room"]', function () {
    flatId = String($(this).attr('data-flat-id') ?? '').trim();
    console.log(flatId);
});

$('#space-form-room').off('submit').on('submit', function (e) {
    e.preventDefault();
    const form = this;
    const currentId = flatId;

    $.ajax({
        url: '/owner/AddRoom?flatId=' + encodeURIComponent(currentId),
        type: 'POST',
        data: $(form).serialize(),
        success: function (res) {
            if (res.success === false || res.id == 0) {
                alert('Room was not added');
                return;
            }

            const $flat = $('.tree-row').filter(function () {
                return String($(this).attr('data-id')).trim() === currentId;
            }).first();

            if (!$flat.length) {
                console.log('ROOM v2: no row for', JSON.stringify(currentId),
                    'rows on page:', $('.tree-row[data-id]').map(function () {
                        return JSON.stringify($(this).attr('data-id'));
                    }).get().join(', '));
                window.location.reload(); // room is saved, so show it
                return;
            }

            const $row = $(buildRoomRow(res, currentId));
            const $last = $flat.nextUntil('.tree-row[data-depth="0"], .tree-row[data-depth="1"]').last();
            ($last.length ? $last : $flat).after($row);

            const $toggle = $flat.find('.tree-toggle');
            if ($toggle.attr('aria-expanded') === 'false') $toggle.trigger('click');

            form.reset();
            $('#space-modal-room [data-modal-close]')[0].click();
        },
        error: function () {
            alert('Something went wrong');
        }
    });
});


function buildRoomRow(f, flatId) {
    var iconBase = $('use[href*="#chevron-down"]').first().attr('href').split('#')[0];

    return '' +
        '<div class="tree-row" role="row" data-id="'+f.id+'" data-parent="'+flatId+'" data-depth="2">' +
        '<div class="tree-name" role="cell">' +
        '<button type="button" class="tree-toggle" aria-label="Collapse ' + escapeHtml(f.name) + '" aria-expanded="true">' +
        '<svg class="icon" viewBox="0 0 24 24" aria-hidden="true"><use href = "' + iconBase + '#chevron-down"></use ></svg >' +
        '</button>' +
        '<span class="type-icon"><svg class="icon" viewBox="0 0 24 24" aria-hidden="true"><use href="' + iconBase + '#door"></use></svg></span>' +
        '<span>' + escapeHtml(f.name) + '</span>' +
        '</div>' +
        '<div role="cell">' + escapeHtml(f.type) + '</div>' +
        '<div role="cell">' + f.capacity + ' people</div>' +
        '<div role="cell">' + f.monthlyRent + '</div>' +
        '<div role="cell">' +
        '<span class="pill pill-grey">Blocked</span>' +
        '</div>' +
        '<div class="tree-actions" role="cell">' +
        '<button type="button" class="btn-icon" data-room-id="'+f.id+'" title="Add space inside ' + f.name + '" aria-label="Add space inside ' + f.name + '" data-modal-open="space-modal-bed">' +
        '<svg class="icon" viewBox="0 0 24 24" aria-hidden="true"><use href="' + iconBase + '#plus"></use></svg>' +
        '</button>' +
        '<button type="button" class="btn-icon" aria-label="Edit ' + f.name + '" data-modal-open="space-modal">' +
        '<svg class="icon" viewBox="0 0 24 24" aria-hidden="true"><use href="' + iconBase + '#edit"></use></svg>' +
        '</button>' +
        '</div>' +
        '</div>'
};



// Add Bed AJAX
let roomId = null;

$(document).on('click', '[data-modal-open="space-modal-bed"]', function () {
    roomId = String($(this).attr('data-room-id') ?? '').trim();
});

$('#space-form-bed').off('submit').on('submit', function (e) {
    e.preventDefault();
    const form = this;
    const currentId = roomId;

    $.ajax({
        url: '/owner/AddBed?roomId=' + encodeURIComponent(currentId),
        type: 'POST',
        data: $(form).serialize(),
        success: function (res) {
            if (res.success === false || res.id == 0) {
                alert('Bed was not added');
                return;
            }

            const $room = $('.tree-row[data-id="' + currentId + '"][data-depth="2"]');

            if (!$room.length) {
                window.location.reload(); // bed is saved, so show it
                return;
            }
             
            const $row = $(buildBedRow(res, currentId));

            // last row belonging to this room
            const $last = $room.nextUntil('.tree-row[data-depth="0"], .tree-row[data-depth="1"], .tree-row[data-depth="2"]').last();
            ($last.length ? $last : $room).after($row);

            const $toggle = $room.find('.tree-toggle');
            if ($toggle.attr('aria-expanded') === 'false') $toggle.trigger('click');

            form.reset();
            $('#space-modal-bed [data-modal-close]')[0].click();
        },
        error: function () {
            alert('Something went wrong');
        }
    });
});

function buildBedRow(b, roomId) {
    const iconBase = $('use[href*="#chevron-down"]').first().attr('href').split('#')[0];
    const name = escapeHtml(b.name);

    return '' +
        '<div class="tree-row" role="row" data-id="' + escapeHtml(b.id) + '" data-parent="' + escapeHtml(roomId) + '" data-depth="3">' +
        '<div class="tree-name" role="cell">' +
        '<span class="tree-spacer"></span>' +
        '<span class="type-icon"><svg class="icon" viewBox="0 0 24 24" aria-hidden="true"><use href="' + iconBase + '#bed"></use></svg></span>' +
        '<span>' + name + '</span>' +
        '</div>' +
        '<div role="cell">' + escapeHtml(b.type) + '</div>' +
        '<div role="cell">' + escapeHtml(b.capacity) + ' people</div>' +
        '<div role="cell">₹' + escapeHtml(b.monthlyRent) + '</div>' +
        '<div role="cell"><span class="pill pill-red">' + escapeHtml(b.status) + '</span></div>' +
        '<div class="tree-actions" role="cell">' +
        '<button type="button" class="btn-icon" aria-label="Edit ' + name + '" data-modal-open="space-modal">' +
        '<svg class="icon" viewBox="0 0 24 24" aria-hidden="true"><use href="' + iconBase + '#edit"></use></svg>' +
        '</button>' +
        '</div>' +
        '</div>';
}