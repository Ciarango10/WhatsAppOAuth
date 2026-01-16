$(document).ready(function () {
    $("#whatsappForm").submit(function (event) {
        event.preventDefault(); // Evita el envío del formulario de forma tradicional

        // Obtener los datos del formulario
        var phoneNumber = $("#PhoneNumber").val();

        // Hacer la petición AJAX
        $.ajax({
            url: "/WhatsApp/SendMessage",
            method: "POST",
            data: {
                PhoneNumber: phoneNumber,
            },
            success: function (response) {
                // Mostrar el estado en la interfaz
                $("#statusText").html(response.statusMessage);
            },
            error: function () {
                // En caso de error
                $("#statusText").html("❌ Error al enviar el mensaje.");
            }
        });
    });
});