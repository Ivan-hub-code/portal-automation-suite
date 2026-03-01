$(document).ready(function () {

    $.ajax({
        type: "POST",
        async: true,
        url: '../Suite/obterSites',
        dataType: 'JSON',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
    }).done(function (val) {
        var html = '<div class="row">';
        $.each(val.Items.data, function (index, value) {
            html += value.htmlContenido;
        });
        html += '</div>';
        $("#contenidoSuite").htmlGS(html);
    })

});


function Redirect(IdAplicativo) {

    if (IdAplicativo == 1) {
        window.open("http://localhost/AplicativoWeb/Home/Index?jwt=" + localStorage["jwt"], '_blank');
    }


}