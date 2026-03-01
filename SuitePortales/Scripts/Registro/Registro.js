async function Registro() {
  
    if ($("#signup-Correo").val().length == 0) {
        $("#signup-Correo").css('border', '1px solid #FF0000');
        return false;
    }
    if ($("#signup-password").val().length == 0) {
        $("#signup-password").css('border', '1px solid #FF0000');
        return false;
    }
    if ($("#signup-firstname").val().length == 0) {
        $("#signup-firstname").css('border', '1px solid #FF0000');
        return false;
    }
    if ($("#signup-Materno").val().length == 0) {
        $("#signup-Materno").css('border', '1px solid #FF0000');
        return false;
    }
    if ($("#signup-Paterno").val().length == 0) {
        $("#signup-Paterno").css('border', '1px solid #FF0000');
        return false;
    }
    debugger;

    if ($("#signup-confirmpassword").val() == $("#signup-password").val()) {
        const correo = await rsa_component.importPublicKeyAndEncrypt(encodeHTML($("#signup-Correo").val()));
        const pass = await rsa_component.importPublicKeyAndEncrypt(encodeHTML($('#signup-password').val()));
        const nombre = await rsa_component.importPublicKeyAndEncrypt(encodeHTML($('#signup-firstname').val()));
        const AMaterno = await rsa_component.importPublicKeyAndEncrypt(encodeHTML($('#signup-Materno').val()));
        const APaterno = await rsa_component.importPublicKeyAndEncrypt(encodeHTML($('#signup-Paterno').val()));
        const NombreUsuario = await rsa_component.importPublicKeyAndEncrypt(encodeHTML($('#signup-NomUsuario').val()));

        var idRol = $('#signup-Rol').val();
        const EntUsurio = {
            'Correo': correo,
            'Pass': pass,
            'Nombre': nombre,
            'AMaterno': AMaterno,
            'APaterno': APaterno,
            'IdRol': idRol,
            'NombreUsuario': NombreUsuario
        }

        $.ajax({
            type: "POST",
            url: '../Login/RegistroUser',
            data: JSON.stringify(EntUsurio),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
        }).done(function (info) {

            Swal.fire({
                position: 'top-end',
                icon: 'success',
                title: 'Your work has been saved',
                showConfirmButton: false,
                timer: 1500
            })

            var alerta = '<div class="alert alert-success" role="alert">' + info.Items.data + '</div > ';
            $("#alertas").htmlGS(alerta);


        });
    } else {
        var alerta = '<div class="alert alert-warning alert-dismissible fade show" role="alert"><strong> Contraseñas invalidas!</strong> Deberías verificar las contraseñas ya que no coinciden.</div>';
        $("#alertas").htmlGS(alerta);
    }

   


}