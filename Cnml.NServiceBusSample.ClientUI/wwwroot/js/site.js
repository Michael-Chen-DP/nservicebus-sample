"use strict";

(function () {
    const connection = new signalR.HubConnectionBuilder()
        .withUrl("/hub")
        .build();

    connection.on("StatusUpdated", function (id, status) {
        console.log("Status updated:", id, status);
        const name = status === 0 ? "Created" : (status === 1 ? "Placed" : "Unknown");
        Toastify({
            text: `Your order status changed to ${name.toLowerCase()}!`,
            close: true,
        }).showToast();
        const orderStatusLabel = document.getElementById("orderStatus");
        if (orderStatusLabel !== null) {
            orderStatusLabel.innerText = name;
        }
    });

    connection.start().then(function () {
        console.log("Connection established!");
    }).catch(function (err) {
        return console.error(err.toString());
    });
})();
