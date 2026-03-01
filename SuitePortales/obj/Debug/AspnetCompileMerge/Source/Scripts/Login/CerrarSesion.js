async function Login() {

    const correo = await rsa_component.importPublicKeyAndEncrypt(encodeHTML(localStorage["Correo"]));

    const EntUsurio = {
        'Correo': correo,
        'Pass': pass
    }

    var servicio = '/Login/CerrarSesion';

    $.ajax({
        type: "POST",
        url: 'http://localhost/Suite/' + servicio,
        data: JSON.stringify(EntUsurio),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
    }).done(function (val) {
        var obj = val.Items;
        if (obj.exito) {
            

        } else {
            Swal.fire({
                icon: "error",
                title: "Oops...",
                text: obj.error
            });
        }
        
    });
}

function MatarSesion() {

}