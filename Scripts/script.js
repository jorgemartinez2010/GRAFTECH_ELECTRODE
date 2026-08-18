
let PinPNOrd = ""; // PIN_PN_1_MONTERREY
let lblPrecetOrd = ""; // Precet
let lblUpdPin = ""; //Precet
let lblNiple = ""; //Niple
let lblFo = ""; //FO Number
let lblLect = ""; //Lecture
let lblTor = ""; //Torque
let lblord = ""; //Order
let lblOrdDet = ""; //Order Detail
let lblbos = ""; //BOS Number
let lblpallet = ""; //Pallet Number
let lbltruck = ""; //Truck Number
let PackageDunnage = ""; // Package_Dunnage_ID
let isSupervisorAuthenticated = false; // Bandera para indicar si el supervisor se ha autenticado
let idToDelete = null; //Id a eliminar
let intervalId = null; //Intervalo de timer
const baseUrl = globalThis.baseUrl;

$(document).ready(function () {

    $("#btnSave").prop('disabled', true);
    $("#btnReorderPallets").prop('disabled', true);
    $("#btnVerifyElectrodes").prop('disabled', true);

    sessionStorage.setItem("linea", "LINEA1");

    loadOrdersList();

    let connection = $.hubConnection();
    connection.qs = {
        linea: sessionStorage.getItem("linea")
    };
    let hub = connection.createHubProxy("TorqueHub");

    hub.on("receiveTorque", function (value) {
        console.log(value);
        $('#txtTorqueMP').val(value);
    });

    connection.start().done(function () {
        console.log("SignalR conectado");
    });

});

$(document).keydown(function (event) {
    if ($("#txtPwdSup").is(":focus")) {
        switch (event.key) {
            case "Enter":
                $("#confirmPwdSup").click();
                break;
            case "Escape":
                $('#cancelBtnPwdSup').click();
                break;
            default:
                break;
        }
    }
});


globalThis.onerror = function (message, source, lineno, colno, error) {
    $.post(baseUrl + 'Home/LogJsError', {
        type: 'js',
        message: message,
        stack: error ? error.stack : '',
        url: source
    });
};
async function loadOrdersList() {

    try {
        const res = await fetch(baseUrl + "Home/GetOrdersSelect", {
            method: "GET",
            headers: {
                "Content-Type": "application/json"
            }
        });

        if (!res.ok) {
            let message = "Ocurrió un error inesperado";

            switch (res.status) {
                case 404:
                    message = "No se encontró el recurso";
                    break;
                case 500:
                    message = "Error interno del servidor";
                    break;
                case 401:
                    message = "No autorizado";
                    break;
                case 403:
                    message = "Acceso denegado";
                    break;
            }

            showToast(message, "error");
            return;
        }

        const result = await res.json();

        if (result.IsSuccess) {
            $.each(result.Data, function (i, item) {
                $("#orderSelect").append(
                    `<option value="${item.Order_ID}">${item.Order_Number}</option>`
                );
            });

            $("#orderSelect").select2({
                placeholder: {
                    id: "",
                    text: "Selecciona una opción"
                },
                allowClear: true
            });

            $("#orderSelect").val("").trigger("change");
        } else {
            showToast(result.Message, "error");
        }

    } catch (error) {
        let message = "Ocurrió un error inesperado";

        // Error de red (sin conexión, servidor caído, etc.)
        if (error instanceof TypeError) {
            message = "No hay conexión con el servidor";
        }

        showToast(message, "error");
    }
}
function reorderPallets() {
    let Order_ID = $('#orderSelect').val();
    $.ajax({
        url: baseUrl + 'Home/GetReorderPallets',
        type: 'GET',
        dataType: "json",
        data: { Order_ID: Order_ID },
        success: function (data) {
            if (data) {
                showToast("Se reordenaron los pallets");
                $('#OrderDetailsTable').DataTable().ajax.reload();
            }
        },
        error: function (xhr, status, error) {

            let message = "Ocurrió un error inesperado";

            if (xhr.status === 0) {
                message = "No hay conexión con el servidor";
            }
            else if (xhr.status === 500) {
                message = "Error interno del servidor";
            }
            else if (status === "timeout") {
                message = "La solicitud tardó demasiado";
            }

            showToast(message, "error");
            callback(false);
        }
    });
}
function validateOrderDeliveryStatus(Ship_Flag) {
    if (Ship_Flag === 3) {
        $(".print-electrode-btn").prop('disabled', true);
        $(".print-pallet-btn").prop('disabled', true);

        $("#btnSave").prop('disabled', true);
        $("#btnReorderPallets").prop('disabled', true);
        $("#btnVerifyElectrodes").prop('disabled', true);
    } else {
        $(".print-electrode-btn").prop('disabled', false);
        $(".print-pallet-btn").prop('disabled', false);

        $("#btnSave").prop('disabled', false);
        $("#btnReorderPallets").prop('disabled', false);
        $("#btnVerifyElectrodes").prop('disabled', false);
    }
}
function verifyElectrodes() {
    let Order_ID = $('#orderSelect').val();

    $.ajax({
        url: baseUrl + 'Home/VerifyElectrode',
        type: 'GET',
        dataType: 'json',
        data: {
            Order_ID: Order_ID
        },
        success: function (data) {
            if (data.IsSuccess) {
                showToast("Electrodos verificados correctamente");
            } else {
                showToast(data.Message, "error");
            }
        },
        error: function (xhr, status, error) {

            let message = "Ocurrió un error inesperado";

            if (xhr.status === 0) {
                message = "No hay conexión con el servidor";
            }
            else if (xhr.status === 500) {
                message = "Error interno del servidor";
            }
            else if (status === "timeout") {
                message = "La solicitud tardó demasiado";
            }

            showToast(message, "error");
            callback(false);
        }
    });
}
function clickBtnSave() {
    let Order_ID = $('#orderSelect').val();
    let NippleID = $('#txtNippleID').val();
    let BosNumber = $('#txtBosNumber').val();
    let TorqueMP = $('#txtTorqueMP').val();
    let MchLecture = $('#txtMchLecture').val();
    let Measure = $('#lblMeasure').text();

    if (TorqueMP.trim().length === 0 || MchLecture.trim().length === 0 && lblPrecetOrd !== "N") {
        showToast("Torque o lectura no puede estar vacio", "warning");
        return;
    }

    const regexNiple = /^([MmSs]{0,1})([0-9]{8})([0-9a-zA-Z]{0,10})$/;
    if (!regexNiple.test(NippleID)) {
        showToast("Favor de ingresar un Niple válido\n Ej: 85574032EP3174EZK", "warning");
        return;
    }
    const regexBos = /^([Mm]{1})([a-zA-Z]{1})([0-9]{6})([KkGg]{0,2})([.0-9]{0,8})/;
    if (!regexBos.test(BosNumber)) {
        showToast("Favor de ingresar un BOS Number válido\n Ej: MM725633", "warning");
        return;
    }

    saveElectrode(Order_ID, BosNumber, Measure, NippleID, TorqueMP, MchLecture);

}
function modalSupport() {
    let modalDelete = document.getElementById('Mp1');
    let modal = new bootstrap.Modal(modalDelete);
    modal.show();

    $('#Mp1').on('shown.bs.modal', function () {
        $('#txtPwdSup').focus();
    });
}
function loadDataTable(callback) {
    let idorder = $('#orderSelect').val();
    $('#OrderDetailsTable').DataTable({
        destroy: true,
        language: {
            //decimal: "",
            //info: "mostrando _start_ a _end_ de _total_ registros",
            //infoempty: "mostrando 0 a 0 de 0 registros",
            infofiltered: "(filtrado de _max_ registros totales)",
            lengthmenu: "mostrar _menu_ registros",
            loadingrecords: "Cargando...",
            //search: "buscar:",
            zeroRecords: "No se encontraron registros",
            paginate: {
                first: "Primero",
                last: "Ultimo",
                next: "Siguiente",
                previous: "Anterior"
            }
        },
        ajax: {
            url: baseUrl + 'Home/GetElectrodeDetail',
            type: 'post',
            contentType: 'application/json',
            processData: false,
            dataType: "json",
            data: function () {
                return JSON.stringify({ Order_ID: idorder });
            },
            dataSrc: function (json) {
                if (!json.IsSuccess) {
                    showToast(json.Message, "warning");
                    return [];
                }
                return json.Data;
            },
            beforeSend: function () {
                $('#tableLoader').removeClass('d-none');
            },
            complete: function () {
                $('#tableLoader').addClass('d-none');
                toggleTimer(true);
                callback(true);
            },
            error: function (xhr, status, error) {

                let message = "Ocurrió un error inesperado";

                if (xhr.status === 0) {
                    message = "No hay conexión con el servidor";
                }
                else if (xhr.status === 500) {
                    message = "Error interno del servidor";
                }
                else if (status === "timeout") {
                    message = "La solicitud tardó demasiado";
                }

                showToast(message, "error");
                callback(false);
            }
        },
        columns: [
            { data: 'FO_Number' },
            { data: 'BOS_Number' },
            { data: 'Mch_Pin_Number' },
            { data: 'Mch_Pin_Precet_Reading' },
            { data: 'Mch_Torque_Value' },
            { data: 'Pallet_Number' },
            { data: 'Truck_Number' },
            { data: 'Stencil_Id' },
            {
                data: 'Order_Detail_Id',
                render: function (data, type, row) {
                    return `<button class="btn btn-sm btn-primary edit-btn"><i class="bi bi-pencil-square" style="font-size: 0.9rem;"></i></button>`;
                }
            },
            {
                data: 'Order_Detail_Id',
                render: function (data) {
                    return `
                    <button class="btn btn-sm btn-danger delete-btn" data-id="${data}">
                        <i class="bi bi-trash"></i>
                    </button>
                `;
                }
            },
            {
                data: 'ElectPrint',
                render: function (data, type, row) {
                    if (data === "True") {
                        return `<button class="btn btn-sm btn-secondary print-electrode-btn"><i class="bi bi-printer-fill" style="font-size: 0.9rem;"></i><span class="spinner-border spinner-border-sm d-none" role="status" aria-hidden="true"></span></button>`;
                    }
                    return ``;

                }
            },
            {
                data: 'First_Piece_In_Pallet',
                render: function (data, type, row) {
                    if (data === "True") {
                        return `<button class="btn btn-sm btn-secondary print-pallet-btn"><i class="bi bi-printer-fill" style="font-size: 0.9rem;"></i><span class="spinner-border spinner-border-sm d-none" role="status" aria-hidden="true"></span></button>`;
                    }
                    return ``;
                }
            }
        ],
        columnDefs: [
            {
                targets: [0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11],
                className: "text-center"
            },
            {
                targets: [8, 9, 10, 11],
                orderable: false,
            }
        ],
        ordering: true,
        order: [[6, "asc"]],
        paging: false,
        searching: false,
        lengthchange: false
    });

}
function saveElectrode(Order_ID, BosNumber, Measure, NippleID, TorqueMP, MchLecture) {
    $.ajax({
        url: baseUrl + 'Home/SaveElectrode',
        type: 'GET',
        dataType: "json",
        data: {
            Order_ID: Order_ID,
            BosNumber: BosNumber,
            SizeCode: Measure,
            Package: PackageDunnage,
            NippleID: NippleID,
            Torque: TorqueMP,
            Lecture: MchLecture,
            Precet: lblPrecetOrd,
            PinPNOrd: PinPNOrd,
            isSupervisorAuthenticated: isSupervisorAuthenticated
        },
        beforeSend: function () {
            lblUpdPin = "N";
        },
        success: function (data) {
            if (data.IsSuccess) {
                //limpia textbox
                cleanTextBox();

                $('#OrderDetailsTable').DataTable().ajax.reload();

                showToast("Electrodo guardado correctamente");

            } else {
                if (data.Message === "ShowMp1") {
                    modalSupport();
                    return;
                }
                showToast(data.Message, "error");
            }
        },
        error: function (xhr, status, error) {

            let message = "Ocurrió un error inesperado";

            if (xhr.status === 0) {
                message = "No hay conexión con el servidor";
            }
            else if (xhr.status === 500) {
                message = "Error interno del servidor";
            }
            else if (status === "timeout") {
                message = "La solicitud tardó demasiado";
            }

            showToast(message, "error");
            callback(false);
        }
    });
}
function editElectrode(NippleID, BosNumber, TorqueMP, MchLecture, PalletNumber, TruckNumber) {
    $.ajax({
        url: baseUrl + 'Home/EditElectrode',
        type: 'GET',
        dataType: "json",
        data: {
            Order_Detail_Id: lblOrdDet,
            NippleID: NippleID,
            BosNumber: BosNumber,
            Torque: TorqueMP,
            Lecture: MchLecture,
            FO_Number: lblFo,
            PalletNumber: PalletNumber,
            TruckNumber: TruckNumber,
            PinPNOrd: PinPNOrd,
            isSupervisorAuthenticated: isSupervisorAuthenticated
        },
        beforeSend: function () {
            lblUpdPin = "Y";
        },
        success: function (data) {
            if (data.IsSuccess) {
                //limpia textbox
                // Cerrar modal
                let modalEdit = document.getElementById('ModalEditElectrode');
                let modal = bootstrap.Modal.getInstance(modalEdit);
                modal.hide();

                cleanTextBoxEdit();

                $('#OrderDetailsTable').DataTable().ajax.reload();
                showToast(data.Message);

            } else {
                if (data.Message === "ShowMp1") {
                    // Cerrar modal
                    let modalEdit = document.getElementById('ModalEditElectrode');
                    let modal = bootstrap.Modal.getInstance(modalEdit);
                    modal.hide();

                    modalSupport();
                    return;
                }
                showToast(data.Message, "error");
            }
        },
        error: function (xhr, status, error) {

            let message = "Ocurrió un error inesperado";

            if (xhr.status === 0) {
                message = "No hay conexión con el servidor";
            }
            else if (xhr.status === 500) {
                message = "Error interno del servidor";
            }
            else if (status === "timeout") {
                message = "La solicitud tardó demasiado";
            }

            showToast(message, "error");
            callback(false);
        }
    });
}
function deleteElectrode(Order_Detail_Id) {
    $.ajax({
        url: baseUrl + 'Home/SendToDeleteOrderDetail',
        type: 'POST',
        dataType: "json",
        data: {
            Order_Detail_ID: Order_Detail_Id
        },
        success: function (data) {
            if (data.IsSuccess) {
                $('#OrderDetailsTable').DataTable().ajax.reload();

            } else {
                showToast(data.Message, "error");
            }
        },
        error: function (xhr, status, error) {

            let message = "Ocurrió un error inesperado";

            if (xhr.status === 0) {
                message = "No hay conexión con el servidor";
            }
            else if (xhr.status === 500) {
                message = "Error interno del servidor";
            }
            else if (status === "timeout") {
                message = "La solicitud tardó demasiado";
            }

            showToast(message, "error");
            callback(false);
        }
    });
}
function toggleTimer(start) {
    if (start) {
        // Si ya existe, no crear otro
        if (intervalId !== null) return;
        intervalId = setInterval(() => {
            $('#OrderDetailsTable').DataTable().ajax.reload();
        }, 30000);
    }

    if (intervalId !== null && !start) {
        clearInterval(intervalId);
        intervalId = null;
    }
}
$('#orderSelect').on('change', function () {
    let Order_ID = $('#orderSelect').val();
    isSupervisorAuthenticated = false;
    if (Order_ID) {
        $.ajax({
            url: baseUrl + 'Home/GetOrderDetails',
            type: 'GET',
            dataType: "json",
            data: { Order_ID: Order_ID },
            beforeSend: function () {
                $('#orderLoader').removeClass('d-none');
            },
            complete: function () {
                $('#orderLoader').addClass('d-none');

                $('#txtNippleID').val('');
                $('#txtBosNumber').val('');
                $('#txtTorqueMP').val('');
                $('#txtMchLecture').val('');
            },
            success: function (data) {
                if (data.IsSuccess) {
                    $("#btnSave").prop('disabled', false);
                    $("#btnReorderPallets").prop('disabled', false);
                    $("#btnVerifyElectrodes").prop('disabled', false);

                    let OrderData = data.Data;
                    $('#lblMeasure').text(OrderData.Measure);
                    $('#lblSocket').text(OrderData.Socket);
                    $('#lblMeasurementSystemCode').text(OrderData.MeasurementSystemCode);
                    $('#lblPiecesPerTruck').text(OrderData.PiecesPerTruck);
                    $('#lblPiecesPerPallet').text(OrderData.PiecesPerPallet);
                    $('#lblLanguageCode').text(OrderData.Language_Code);
                    PackageDunnage = OrderData.Package_Dunnage_ID;
                    PinPNOrd = OrderData.PIN_PN_1_MONTERREY;
                    lblPrecetOrd = OrderData.Precet;

                    if (lblPrecetOrd === "N") {
                        //no pide campo lleno de Niple y Lecture
                    }

                    loadDataTable(
                        function (complete) {
                            if (complete) {
                                validateOrderDeliveryStatus(OrderData.Ship_Flag);
                                toggleTimer(true);
                            } else {
                                showToast("Error al cargar la tabla", "error");
                            }
                        }
                    );

                    if (OrderData.PiecesPerTruck === 0) {
                        $("#btnSave").prop('disabled', true);
                    } else {
                        $("#btnSave").prop('disabled', false);
                    }
                } else {
                    showToast(data.Message, "error");
                }
            },
            error: function (xhr, status, error) {

                let message = "Ocurrió un error inesperado";

                if (xhr.status === 0) {
                    message = "No hay conexión con el servidor";
                }
                else if (xhr.status === 500) {
                    message = "Error interno del servidor";
                }
                else if (status === "timeout") {
                    message = "La solicitud tardó demasiado";
                }

                showToast(message, "error");
                callback(false);
            }
        });
    }
});
//Click boton de editar
$(document).on('click', '.edit-btn', function () {
    let table = $('#OrderDetailsTable').DataTable();
    let rowData = table.row($(this).closest('tr')).data();

    lblOrdDet = rowData.Order_Detail_Id;
    lblFo = rowData.FO_Number;

    let modalEdit = document.getElementById('ModalEditElectrode');

    let modal = new bootstrap.Modal(modalEdit);
    modal.show();

    $('#txtEditNippleID').val(rowData.Mch_Pin_Number);
    $('#txtEditBosNumber').val(rowData.BOS_Number);
    $('#txtEditTorqueMP').val(rowData.Mch_Pin_Precet_Reading);
    $('#txtEditMchLecture').val(rowData.Mch_Torque_Value);
    $('#txtEditPallet_Number').val(rowData.Pallet_Number);
    $('#txtEditTruck_Number').val(rowData.Truck_Number);
});
//Click boton de eliminar
$(document).on('click', '.delete-btn', function () {
    let $btn = $(this);
    $btn.prop('disabled', true);

    idToDelete = $(this).data('id');

    // Cambiar mensaje dinámico
    $('#modalBodyDelete').html(`¿Seguro que deseas eliminar el registro <b>${idToDelete}</b>?`);

    let modalDelete = document.getElementById('staticBackdrop');

    modalDelete.addEventListener('shown.bs.modal', function () {
        document.getElementById('cancelButton').focus();
    });

    let modal = new bootstrap.Modal(modalDelete);
    modal.show();

    $('#staticBackdrop').on('hidden.bs.modal', function () {
        $btn.prop('disabled', false);
    });
});
//Print Pallet
$(document).on('click', '.print-pallet-btn', function () {
    toggleTimer(false);
    let $btn = $(this);

    // Evitar doble click
    if ($btn.prop('disabled')) return;

    $btn.prop('disabled', true);
    $btn.find('.spinner-border').removeClass('d-none');
    $btn.find('i').addClass('d-none');

    let table = $('#OrderDetailsTable').DataTable();
    let rowData = table.row($(this).closest('tr')).data();

    let Order_Pallet_Lang = rowData.ORDER_PALLET_LANG.split("|")[1];

    printPallet(
        rowData.Pallet_Number,
        Order_Pallet_Lang,
        function (success) {
            toggleTimer(true);
            $btn.find('.spinner-border').addClass('d-none');
            $btn.find('i').removeClass('d-none');
            $btn.prop('disabled', false);

            if (!success) {
                showToast("Error al imprimir", "error");
            }
        }
    );
});
//Print Electrode
$(document).on('click', '.print-electrode-btn', function () {
    toggleTimer(false);
    let $btn = $(this);

    // Evitar doble click
    if ($btn.prop('disabled')) return;

    $btn.prop('disabled', true);
    $btn.find('.spinner-border').removeClass('d-none');
    $btn.find('i').addClass('d-none');

    let table = $('#OrderDetailsTable').DataTable();
    let rowData = table.row($(this).closest('tr')).data();

    printElectrode(
        rowData.FO_Number,
        rowData.BOS_Number,
        rowData.Language_Code,
        function (success) {
            toggleTimer(true);

            $btn.find('.spinner-border').addClass('d-none');
            $btn.find('i').removeClass('d-none');
            $btn.prop('disabled', false);

            if (!success) {
                showToast("Error al imprimir", "error");
            }
        }
    );
});
//Click boton de confirmacion para eliminar electrodo
$('#confirmDelete').on('click', function () {
    $('#confirmDelete').prop('disabled', true);
    $('#cancelButton').prop('disabled', true);
    if (idToDelete !== null) {

        deleteElectrode(idToDelete);

        // Cerrar modal
        let modalEl = document.getElementById('staticBackdrop');
        let modal = bootstrap.Modal.getInstance(modalEl);
        modal.hide();

        idToDelete = null;
    }
    $('#confirmDelete').prop('disabled', false);
    $('#cancelButton').prop('disabled', false);
});
//Click boton de cancelar eliminar electrodo
$('#cancelButton').on('click', function () {
    let modalEl = document.getElementById('staticBackdrop');
    let modal = bootstrap.Modal.getInstance(modalEl);
    modal.hide();
});
$('#confirmEdit').on('click', function () {
    const $btn = $(this);
    $btn.prop('disabled', true);

    let NippleID = $('#txtEditNippleID').val();
    let BosNumber = $('#txtEditBosNumber').val();
    let TorqueMP = $('#txtEditTorqueMP').val();
    let MchLecture = $('#txtEditMchLecture').val();
    let PalletNumber = $('#txtEditPallet_Number').val();
    let TruckNumber = $('#txtEditTruck_Number').val();

    editElectrode(NippleID, BosNumber, TorqueMP, MchLecture, PalletNumber, TruckNumber);

    $btn.prop('disabled', false);
});
function printElectrode(FO_Number, BOS_Number, Language_Code, callback) {
    let Language = Language_Code === "en-us" ? "ENG" : "ESP";
    $.ajax({
        url: baseUrl + 'Home/SendPrintElectrode',
        type: 'POST',
        dataType: "json",
        data: {
            FO_Number: FO_Number,
            BOS_Number: BOS_Number,
            Language: Language
        },
        success: function (data) {
            if (data.IsSuccess) {
                showToast("Impresion enviada");
            } else {
                showToast(data.Message, "error");
            }
            callback(true);
        },
        error: function (xhr, status, error) {

            let message = "Ocurrió un error inesperado";

            if (xhr.status === 0) {
                message = "No hay conexión con el servidor";
            }
            else if (xhr.status === 500) {
                message = "Error interno del servidor";
            }
            else if (status === "timeout") {
                message = "La solicitud tardó demasiado";
            }

            showToast(message, "error");
            callback(false);
        }
    });
}
function printPallet(Pallet_Number, Order_Pallet_Lang, callback) {
    let Order_ID = $('#orderSelect').val();
    let Language = Order_Pallet_Lang === "en-us" ? "ENG" : "ESP";
    $.ajax({
        url: baseUrl + 'Home/SendPrintPallet',
        type: 'POST',
        dataType: "json",
        data: {
            Order_ID: Order_ID,
            Pallet_Number: Pallet_Number,
            Language: Language
        },
        success: function (data) {
            if (data.IsSuccess) {
                if (data.Data.LabelCode !== undefined && data.Data.LabelCode !== null) {
                    showToast("Se imprimio etiqueta");
                } else {
                    showToast("No se imprimio etiqueta", "error");
                }
            } else {
                showToast(data.Message, "error");
            }
            callback(true);

        },
        error: function (xhr, status, error) {

            let message = "Ocurrió un error inesperado";

            if (xhr.status === 0) {
                message = "No hay conexión con el servidor";
            }
            else if (xhr.status === 500) {
                message = "Error interno del servidor";
            }
            else if (status === "timeout") {
                message = "La solicitud tardó demasiado";
            }

            showToast(message, "error");
            callback(false);
        }
    });
}
//Clic boton aceptar contraseña de sup
$('#confirmPwdSup').on('click', function () {

    let Order_ID = $('#orderSelect').val();
    let NippleID = $('#txtEditNippleID').val() || $('#txtNippleID').val();
    let BosNumber = $('#txtEditBosNumber').val() || $('#txtBosNumber').val();
    let TorqueMP = $('#txtEditTorqueMP').val() || $('#txtTorqueMP').val();
    let MchLecture = $('#txtEditMchLecture').val() || $('#txtMchLecture').val();
    let Measure = $('#lblMeasure').text();
    let PasswordSup = $('#txtPwdSup').val();

    $.ajax({
        url: baseUrl + 'Home/VerifyPwdSup',
        type: 'POST',
        dataType: "json",
        data: {
            PwdSup: PasswordSup,
            UpdPin: lblUpdPin,
            BosNumber: BosNumber,
            NippleID: NippleID,
            Lecture: MchLecture,
            Torque: TorqueMP,
            Order_ID: Order_ID,
            SizeCode: Measure,
            Package: PackageDunnage,
            Precet: lblPrecetOrd,
            Order_Detail_ID: lblOrdDet,
            FO_Number: lblFo,
            PalletNumber: lblpallet,
            TruckNumber: lbltruck
        },
        success: function (data) {
            // Cerrar modal
            if (data.IsSuccess) {
                // Cerrar modal
                let modalEl = document.getElementById('Mp1');
                let modal = bootstrap.Modal.getInstance(modalEl);
                modal.hide();
                $('#OrderDetailsTable').DataTable().ajax.reload();

                showToast(data.Message, "success");
                cleanTextBox();
                isSupervisorAuthenticated = true;
            } else {
                showToast(data.Message, "warning");
            }
        },
        error: function (xhr, status, error) {

            let message = "Ocurrió un error inesperado";

            if (xhr.status === 0) {
                message = "No hay conexión con el servidor";
            }
            else if (xhr.status === 500) {
                message = "Error interno del servidor";
            }
            else if (status === "timeout") {
                message = "La solicitud tardó demasiado";
            }

            let modalEl = document.getElementById('Mp1');
            let modal = bootstrap.Modal.getInstance(modalEl);
            modal.hide();

            showToast(message, "error");
            callback(false);
        }
    });

    $('#txtPwdSup').val('');
});
//Clic boton de cancelar contraseña de sup
$('#cancelBtnPwdSup').on('click', function () {
    $('#txtPwdSup').val('');
})
function cleanTextBox() {
    $('#txtNippleID').val('');
    $('#txtBosNumber').val('');
    $('#txtTorqueMP').val('');
    $('#txtMchLecture').val('');
}
function cleanTextBoxEdit() {
    $('#txtEditNippleID').val('');
    $('#txtEditBosNumber').val('');
    $('#txtEditTorqueMP').val('');
    $('#txtEditMchLecture').val('');
    $('#txtEditPallet_Number').val('');
    $('#txtEditTruck_Number').val('');
}