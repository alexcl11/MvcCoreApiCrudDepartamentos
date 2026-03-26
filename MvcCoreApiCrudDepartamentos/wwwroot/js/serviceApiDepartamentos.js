let url = "https://apicorecruddepartamentosacl.azurewebsites.net/";
function getDepartamentosAsync(callBack) {
    let request = "api/departamentos"
    $.ajax({
        url: url + request,
        method: "GET",
        dataType: "json",
        success: function (data) {
            callBack(data);
        }
    })
}

function convertObjectToJson(id, nombre, localidad) {
    let departamento = new Object();
    departamento.idDepartamento = id;
    departamento.nombre  = nombre;
    departamento.localidad = localidad;
    var json = JSON.stringify(departamento);
    return json;
}

function createDepartamentoAsync(id, nombre, localidad, callBack) {
    let departamento = convertObjectToJson(id, nombre, localidad);
    let request = "api/departamentos";
    $.ajax({
        url: url + request,
        method: "POST",
        data: departamento, 
        contentType: "application/json",
        success: function (data) {
            callBack()
        }
    })
}

function updateDepartamentoAsync(id, nombre, localidad, callBack) {
    let departamento = convertObjectToJson(id, nombre, localidad);
    let request = "api/departamentos";
    $.ajax({
        url: url + request,
        method: "PUT",
        data: departamento,
        contentType: "application/json",
        success: function (data) {
            callBack()
        }
    })
}

function deleteDepartamentoAsync(id, callBack) {
    let request = "api/departamentos/" + id;
    $.ajax({
        url: url + request,
        method: "DELETE",
        success: function (data) {
            callBack();
        }
    })
}
