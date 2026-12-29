$(document).ready(function () {
    $("#UserDDL").change(function () {
        LoadMenu();
    });
});

function dt() {
    $("#tblMenu").DataTable({
        "order": [[2, "desc"]],
        "pageLength": 100
    });
}

function LoadMenu() {
    $("#update-panel").html("Loading data.....");
    $.ajax({
        url: '/UserMenu/GetUserMenu',
        type: 'GET',
        dataType: 'json',
        data: { userId: $("#UserDDL").val() },
        success: function (d) {
            if (d.length > 0) {
                $data = $('<table id="tblMenu"></table>').addClass('table table-striped table-bordered table-hover');

                $header = "<thead><tr><th style=display:none>Id</th><th>Menu Path</th><th>View Right</th><th>Create Right</th><th>Edit right</th><th>Delete Right</th></tr></thead>";
                $data.append($header);

                $.each(d, function (i, row) {
                    var $row = $('<tr/>');
                    $row.append($('<td style=display:none>').append(row.pk_intMenuId));
                    $row.append($('<td>').append(row.strMenuFullpath));
                    if (row.bitViewRight == 1)
                    {
                        $row.append($('<td>').append("<input class='clickMe' name='selectedMenuId' type='checkbox' checked='checked' onclick='return saveMenuRight(this);'  data-Id=" + row.pk_intMenuId + "  id=chk_" + row.pk_intMenuId + " />"));
                    }
                    else
                    {
                        $row.append($('<td>').append("<input class='clickMe' name='selectedMenuId' type='checkbox' onclick='return saveMenuRight(this);' data-Id=" + row.pk_intMenuId + " id=chk_" + row.pk_intMenuId + " />"));
                    }
                    if (row.bitViewRight == 1 && row.intMenuParentId != 0) {
                        if (row.bitCreateRight == 1) {
                            $row.append($('<td>').append("<input class='clickCreate' name='selectedCreateMenuId' type='checkbox' checked='checked' onclick='return updateMenuCreateRight(this);'  data-Id=" + row.pk_intMenuId + "  id=chkCreateRight_" + row.pk_intMenuId + " />"));
                        }
                        else {
                            $row.append($('<td>').append("<input class='clickCreate' name='selectedCreateMenuId' type='checkbox' onclick='return updateMenuCreateRight(this);'  data-Id=" + row.pk_intMenuId + "  id=chkCreateRight_" + row.pk_intMenuId + " />"));
                        }
                    }
                    else
                    {
                        $row.append($('<td>').append("<input disabled='disabled' class='clickCreate' name='selectedCreateMenuId' type='checkbox'  onclick='return updateMenuCreateRight(this);'  data-Id=" + row.pk_intMenuId + "  id=chkCreateRight_" + row.pk_intMenuId + " />"));
                    }
                  
                    if (row.bitViewRight == 1 && row.intMenuParentId != 0) {
                        if (row.bitEditRight == 1) {
                            $row.append($('<td>').append("<input class='clickEdit' name='selectedEditMenuId' type='checkbox' checked='checked' onclick='return updateMenuEditRight(this);'  data-Id=" + row.pk_intMenuId + "  id=chkEditRight_" + row.pk_intMenuId + " />"));
                        }

                        else {
                            $row.append($('<td>').append("<input class='clickEdit' name='selectedEditMenuId' type='checkbox' onclick='return updateMenuEditRight(this);'  data-Id=" + row.pk_intMenuId + "  id=chkEditRight_" + row.pk_intMenuId + " />"));
                        }
                    }
                    else {
                        $row.append($('<td>').append("<input disabled='disabled' class='clickEdit' name='selectedEditMenuId' type='checkbox' onclick='return updateMenuEditRight(this);'  data-Id=" + row.pk_intMenuId + "  id=chkEditRight_" + row.pk_intMenuId + " />"));
                    }
                    if (row.bitViewRight == 1 && row.intMenuParentId != 0) {
                        if (row.bitDeleteRight == 1) {
                            $row.append($('<td>').append("<input class='clickDelete' name='selectedDeleteMenuId' type='checkbox' checked='checked' onclick='return updateMenuDeleteRight(this);'  data-Id=" + row.pk_intMenuId + "  id=chkEditRight_" + row.pk_intMenuId + " />"));
                        }
                        else {
                            $row.append($('<td>').append("<input class='clickDelete' name='selectedDeleteMenuId' type='checkbox' onclick='return updateMenuDeleteRight(this);'  data-Id=" + row.pk_intMenuId + "  id=chkDeleteRight_" + row.pk_intMenuId + " />"));
                        }
                    }
                    else {
                        $row.append($('<td>').append("<input disabled='disabled' class='clickDelete' name='selectedDeleteMenuId' type='checkbox' onclick='return updateMenuDeleteRight(this);'  data-Id=" + row.pk_intMenuId + "  id=chkDeleteRight_" + row.pk_intMenuId + " />"));
                    }
                    //$row.append($('<td>').append("<input class='clickMe' name='selectedMenuId' type='checkbox' checked='checked' onclick='return saveMenuRight(this);'  data-Id=" + row.pk_intMenuId + "  id=chk_" + row.pk_intMenuId + " />"));
                    //$row.append($('<td>').append("<input class='clickMe' name='selectedMenuId' type='checkbox' checked='checked' onclick='return saveMenuRight(this);'  data-Id=" + row.pk_intMenuId + "  id=chk_" + row.pk_intMenuId + " />"));
                    //$row.append($('<td>').append("<input class='clickMe' name='selectedMenuId' type='checkbox' checked='checked' onclick='return saveMenuRight(this);'  data-Id=" + row.pk_intMenuId + "  id=chk_" + row.pk_intMenuId + " />"));


                        
                    $data.append($row);
                });
                $("#dynamicTable").html($data);
                dt();
            }
            else {
                $noData = "<div>No data Found</td>"
                $("#dynamicTable").html($noData);
            }

        },
        failure: function () {
            alert('something wrong happen');
        }
    });

}



var saveMenuRight = function (chkBox) {

    var operation = "";
    if ($(chkBox).is(':checked')) {
        operation = 'insert';
        $('.clickCreate').removeAttr('disabled');
        $('.clickEdit').removeAttr('disabled');
        $('.clickDelete').removeAttr('disabled');
        
    }
    else {
        operation = 'delete';
        $('.clickCreate').attr('disabled', 'disabled');
        $('.clickEdit').attr('disabled', 'disabled');
        $('.clickDelete').attr('disabled', 'disabled');
    }

    var _data = JSON.stringify({
        intUserId: parseInt($("#UserDDL").val()),
        intMenuId: $(chkBox).attr('data-Id'),
        operation: operation
    });

    $.ajax({
        type: 'POST',
        url: '/UserMenu/SaveMenuRight',
        dataType: 'json',
        data:_data,
        contentType: 'application/json; charset=utf-8',
        success: function (response) {
            if (response.status == "success") {
                alert("Menu Right Updated Successfully");
            }
            else {
                if (operation == "insert") {
                    $(chkBox).removeAttr('checked');
                }
                else {
                    $(chkBox).attr('checked', 'checked');
                }
                alert("Server Error.");
            }
        },
        error: function () {
            if (operation == "insert") {
                $(chkBox).removeAttr('checked');
            }
            else {
                $(chkBox).attr('checked', 'checked');
            }
            alert("Server Error.");
        }
    });
};

var updateMenuCreateRight = function (chkBox) {

    var operation = "";
    if ($(chkBox).is(':checked')) {
        operation = 'insert';
    }
    else {
        operation = 'delete';
    }

    var _data = JSON.stringify({
        intUserId: parseInt($("#UserDDL").val()),
        intMenuId: $(chkBox).attr('data-Id'),
        operation: operation
    });

    $.ajax({
        type: 'POST',
        url: '/UserMenu/UpdateCreateRight',
        dataType: 'json',
        data: _data,
        contentType: 'application/json; charset=utf-8',
        success: function (response) {
            if (response.status == "success") {
                alert("Add Access Right Updated Successfully");
            }
            else {
                if (operation == "insert") {
                    $(chkBox).removeAttr('checked');
                }
                else {
                    $(chkBox).attr('checked', 'checked');
                }
                alert("Server Error.");
            }
        },
        error: function () {
            if (operation == "insert") {
                $(chkBox).removeAttr('checked');
            }
            else {
                $(chkBox).attr('checked', 'checked');
            }
            alert("Server Error.");
        }
    });
};

var updateMenuEditRight = function (chkBox) {

    var operation = "";
    if ($(chkBox).is(':checked')) {
        operation = 'insert';
    }
    else {
        operation = 'delete';
    }

    var _data = JSON.stringify({
        intUserId: parseInt($("#UserDDL").val()),
        intMenuId: $(chkBox).attr('data-Id'),
        operation: operation
    });

    $.ajax({
        type: 'POST',
        url: '/UserMenu/UpdateEditRight',
        dataType: 'json',
        data: _data,
        contentType: 'application/json; charset=utf-8',
        success: function (response) {
            if (response.status == "success") {
                alert("Edit Access Right Updated Successfully");
            }
            else {
                if (operation == "insert") {
                    $(chkBox).removeAttr('checked');
                }
                else {
                    $(chkBox).attr('checked', 'checked');
                }
                alert("Server Error.");
            }
        },
        error: function () {
            if (operation == "insert") {
                $(chkBox).removeAttr('checked');
            }
            else {
                $(chkBox).attr('checked', 'checked');
            }
            alert("Server Error.");
        }
    });
};

var updateMenuDeleteRight = function (chkBox) {

    var operation = "";
    if ($(chkBox).is(':checked')) {
        operation = 'insert';
      
    }
    else {
        operation = 'delete';
       
    }

    var _data = JSON.stringify({
        intUserId: parseInt($("#UserDDL").val()),
        intMenuId: $(chkBox).attr('data-Id'),
        operation: operation
    });

    $.ajax({
        type: 'POST',
        url: '/UserMenu/UpdateDeleteRight',
        dataType: 'json',
        data: _data,
        contentType: 'application/json; charset=utf-8',
        success: function (response) {
            if (response.status == "success") {
                alert("Delete Access Right Updated Successfully");
            }
            else {
                if (operation == "insert") {
                    $(chkBox).removeAttr('checked');
                }
                else {
                    $(chkBox).attr('checked', 'checked');
                }
                alert("Server Error.");
            }
        },
        error: function () {
            if (operation == "insert") {
                $(chkBox).removeAttr('checked');
            }
            else {
                $(chkBox).attr('checked', 'checked');
            }
            alert("Server Error.");
        }
    });
};

