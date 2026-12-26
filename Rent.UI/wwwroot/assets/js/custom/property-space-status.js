$(function () {
    $('#property-switch').on('change', function () {
        var id = $(this).val();

        if (id > 0) {
            $.ajax({
                url: '/owner/PropertyData/' + id,
                type: 'GET',
                success: function (res) {
                    let html = '';
                    for (const floor of res.floors) {
                        html += floorHtml(floor,res);
                    }
                    document.getElementById('card').innerHTML = html;

                    console.log(res);
                },
                error: function () {
                    alert('Could not load floors');
                }
            });
        }
    }).trigger('change');
});


function floorHtml(floor, res) {
    let html = '' +
        '<div class="hidden" id="property-info" data-id="'+res.id+'" data-name="'+res.name+'" data-address="'+res.address+'" data-capacity="'+res.capacity+'" data-empty-spaces="0" data-people-staying="Ankit Jain" > </div > '+
        '<div class="floor">' +
        '<div class="floor-title"><svg class="icon" viewBox="0 0 24 24" aria-hidden="true"><use href="../assets/icons/icons.svg#layers"></use></svg>' + floor.name + '</div>';

    for (const flat of floor.flats) {
        html +=
            '<div class="unit-group">' +
            '<div class="unit-group-head"><strong>' + flat.name + '</strong><span class="tag"><svg class="icon" viewBox="0 0 24 24" aria-hidden="true"><use href="../assets/icons/icons.svg#users"></use></svg>Capacity ' + flat.capacity + '</span></div>' +
            '<div class="tiles">' +
            '<button type="button" class="tile tile-blocked"><span class="tile-top"><span class="tile-name">' + flat.name + '</span><svg class="icon" viewBox="0 0 24 24" aria-hidden="true"><use href="../assets/icons/icons.svg#lock"></use></svg></span><span class="tile-meta">Whole flat</span><span class="tile-meta fw-600">Blocked</span></button>';

        for (const room of flat.rooms) {
            if (room.status) {
                html +=
                    '<button type="button" class="tile tile-blocked"><span class="tile-top"><span class="tile-name">' + room.name + '</span><svg class="icon" viewBox="0 0 24 24" aria-hidden="true"><use href="../assets/icons/icons.svg#door"></use></svg></span><span class="tile-meta">Whole room, ' + flat.name + '</span><span class="tile-meta fw-600">Vacant</span></button>';
            } else {
                html +=
                    '<button type="button" class="tile tile-vacant"><span class="tile-top"><span class="tile-name">' + room.name + '</span><svg class="icon" viewBox="0 0 24 24" aria-hidden="true"><use href="../assets/icons/icons.svg#door"></use></svg></span><span class="tile-meta">Whole room, ' + flat.name + '</span><span class="tile-meta fw-600">Vacant</span></button>';
            }

            for (const bed of room.beds) {
                if (bed.rented) {
                    html +=
                        '<button type="button" class="tile tile-occupied" data-rented="'+bed.rented+'" data-floor="' + floor.name + '" data-flat="' + flat.name +'" data-key="bed-' + bed.id +'"><span class="tile-top"><span class="tile-name">' + bed.name + '</span><svg class="icon" viewBox="0 0 24 24" aria-hidden="true"><use href="../assets/icons/icons.svg#door"></use></svg></span><span class="tile-meta">' + room.name + '</span><span class="tile-meta tile-status fw-600">Occupied</span></button>';
                } else {
                    html +=
                        '<button type="button" class="tile tile-vacant" data-rented="' + bed.rented +'" data-floor="' + floor.name + '" data-flat="' + flat.name +'" data-key="bed-'+bed.id+'"><span class="tile-top"><span class="tile-name">' + bed.name + '</span><svg class="icon" viewBox="0 0 24 24" aria-hidden="true"><use href="../assets/icons/icons.svg#door"></use></svg></span><span class="tile-meta">' + room.name + '</span><span class="tile-meta tile-status fw-600">Vacant</span></button>';
                }
            }
        }

        html += '</div></div>'; // 
    }

    html += '</div>';  // floor tag closed
    return html;
}

// -- Bed Click

$('#card').on('click', '.tile', function () {
    const name = $(this).find('.tile-name').text();

    const status = $(this).find('.tile-status').text();

    
    const type = "Bed";
    const location = $('#property-info').attr('data-name') + ', ' + $(this).attr('data-floor') + ', ' + $(this).attr('data-flat') + ', ' + $(this).find('.tile-name').text();
    const capacity = 1;
    const rent = 8000;

    const rented = $(this).attr('data-rented');   // "true" or "false" (text, not a bool)
    const isRented = rented === 'true';

    const staying = "Ankit Jain";
    const since = "16 Oct 2026";

    const $box = $('#space-panel');
    $box.empty();

    if (isRented) {
        $box.append(rentedRoomDetailHtml({
            name: name, status: status, type: type, location: location,
            capacity: capacity, rent: rent, staying: staying, since: since, rented: rented
        }));
    } else {
        $box.append(roomDetailHtml({
            name: name, status: status, type: type, location: location,
            capacity: capacity, rent: rent, staying: staying, since: since
        }));
    }

    console.log(rented);
});


function roomDetailHtml(d) {
    return '' +
        '<div class="card-head" style="margin-bottom:12px">' +
            '<h2 class="card-title">'+ d.name +'</h2>' +
            '<span class="pill pill-red">'+d.status+'</span>' +
        '</div>' +
            '<dl class="dl" style="grid-template-columns:100px 1fr;font-size:13px;margin-bottom:18px">' +
            '<dt>Type</dt>' +
            '<dd>' + d.type +'</dd>' +
            '<dt>Location</dt>' +
            '<dd>'+d.location+'</dd>' +
            '<dt>Capacity</dt>' +
            '<dd>' + d.capacity + '</dd>' +
            '<dt>Monthly rent</dt>' +
            '<dd>' + d.rent+'</dd>' +
        '</dl>' +
        '<a class="btn btn-light btn-block" href="">Move tenant</a>'
}


function rentedRoomDetailHtml(d) {
    return '' +
        '<div class="card-head" style="margin-bottom:12px">' +
        '<h2 class="card-title">' + d.name + '</h2>' +
        '<span class="pill pill-red">' + d.status + '</span>' +
        '</div>' +
        '<dl class="dl" style="grid-template-columns:100px 1fr;font-size:13px;margin-bottom:18px">' +
        '<dt>Type</dt>' +
        '<dd>' + d.type + '</dd>' +
        '<dt>Location</dt>' +
        '<dd>' + d.location + '</dd>' +
        '<dt>Capacity</dt>' +
        '<dd>' + d.capacity + '</dd>' +
        '<dt>Monthly rent</dt>' +
        '<dd>' + d.rent + '</dd>' +
        '<dt>Staying</dt>' +
        '<dd>' + d.staying + '</dd>' +
        '<dt>Since</dt>' +
        '<dd>' + d.since + '</dd>' +
        '</dl>' +
        '<a class="btn btn-light btn-block" href="tenancy-detail.html">View tenant</a>'
}