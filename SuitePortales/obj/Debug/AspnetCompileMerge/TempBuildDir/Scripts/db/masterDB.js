const urlProg = 'http://localhost/Suite/';


$(document).ready(function () {
    var servicio = '/Login/ValidaSesion';
    $.ajax({
        type: "POST",
        async: true,
        url: urlProg + servicio,
        dataType: 'JSON',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        data: JSON.stringify({ correo: localStorage["Correo"], IdSesion: localStorage["asp_SessionID"] })
    }).done(function (val) {
        

        if (val.Items.exito == false) {
            window.location.href = urlProg + 'Errores/Error401'
        }

        var algo = 0;

    })

});



async function CerrarSesion() {

    const correo = await rsa_component.importPublicKeyAndEncrypt(encodeHTML(localStorage["Correo"]));


    var servicio = '/Login/CerrarSesion';

    $.ajax({
        type: "POST",
        url: urlProg + servicio,
        data: JSON.stringify({ correo: correo }),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
    }).done(function (val) {
        var obj = val.Items;
        if (obj.exito) {
            MatarSesionStorage();
            window.location.replace(urlProg);

        } else {
            Swal.fire({
                icon: "error",
                title: "Oops...",
                text: obj.error
            });
        }

    });
}

async function MatarSesionStorage() {

    if (localStorage["ynexdarktheme"] == "true") {
        localStorage.clear();
        localStorage.setItem("ynexHeader", "dark");
        localStorage.setItem("ynexMenu", "dark");
        localStorage.setItem("ynexdarktheme", "true");
    } else {
        localStorage.clear();
    }

    
}