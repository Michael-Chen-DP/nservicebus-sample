"use strict";

(function () {
    const orderIdLabel = document.getElementById("orderId");
    if (orderIdLabel === null) {
        console.warn("No order ID label on the page!");
        return;
    }

    const connection = new signalR.HubConnectionBuilder()
        .withUrl("/hub")
        .build();

    connection.on("StatusUpdated", function (id, status) {
        console.log("Status updated:", id, status);
        if (id !== orderIdLabel.textContent)
            return;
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
