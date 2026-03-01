var Nombre = localStorage["Nombre"];
var IDROL = localStorage["ID_ROL"];

var html = '<p class="fw-semibold mb-0 lh-1">' + Nombre + '</p><span class="op-7 fw-normal d-block fs-11" > Rol Asignado ' + IDROL + '</span >';

$("#nomIdrol").htmlGS(html);

var servicio = '/Login/Obtener_Menu';

$(document).ready(function () {

    $.ajax({
        type: "POST",
        async: true,
        url: urlProg + servicio,
        dataType: 'JSON',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        data: JSON.stringify({ jwt: localStorage["jwt"] })
    }).done(function (val) {
        var menu = val.Items
        $("#menu-User").htmlGS(menu.data);
    })

});