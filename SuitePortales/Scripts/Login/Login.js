async function Login() {

    const correo = await rsa_component.importPublicKeyAndEncrypt(encodeHTML($("#signin-correo").val()));
    const pass = await rsa_component.importPublicKeyAndEncrypt(encodeHTML($('#signin-password').val()));

    const EntUsurio = {
        'Correo': correo,
        'Pass': pass
    }

    var servicio = '/Login/Obtener_Usuario';

    $.ajax({
        type: "POST",
        url: 'https://localhost:44347/' + servicio,
        data: JSON.stringify(EntUsurio),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
    }).done(function (val) {

        var obj = val.Items;
     
        if (obj.exito) {
            localStorage.setItem("Nombre", obj.data.Nombre + " " + obj.data.APaterno + " " + obj.data.AMaterno);
            localStorage.setItem("ID_ROL", obj.data.IdRol);
            localStorage.setItem("Correo", obj.data.Correo);
            localStorage.setItem('asp_SessionID', obj.data.asp_SessionID);

            //if (localStorage["ynexMenu"] != "dark") {
            //    localStorage.setItem("ynexHeader", "color");
            //    localStorage.setItem("ynexMenu", "0, 107, 162");
            //}

            
            //localStorage.setItem("ynexMenu", "color");
            //localStorage.setItem("primaryRGB", "0, 107, 162");
            //localStorage.setItem("bodyBgRGB", "150.81015535566212, 150.81015535566212, 150.81015535566212");
            //localStorage.setItem("bodylightRGB", "164.81015535566212, 164.81015535566212, 164.81015535566212");
            localStorage.setItem('jwt', obj.data.JWT);
            window.location.href = logoutUrl;
        }
        else {
            if (obj.error == "4") {
                localStorage.setItem("Correo", obj.data.Correo);
                localStorage.setItem('jwt', obj.data.JWT);
                localStorage.setItem('asp_SessionID', obj.data.asp_SessionID);
                window.location = 'http://localhost/Suite/' +"Errores/SesionAbierta";
            }
            else {
                Swal.fire({
                    icon: "error",
                    title: "Oops...",
                    text: obj.error
                });
            }
        }

    });
}