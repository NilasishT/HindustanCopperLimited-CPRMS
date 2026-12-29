

$("#strFullName").keyup(function () {
    var strFullName = $("#strFullName").val();
    $("#strFullName").next("span").remove();
    if (strFullName == "") {
        $("#strFullName").after("<span style='color:Red'> This field is required</span>");
    }
    else {
        $("#strFullName").next("span").remove();
    }
});

$("#strEmail").keyup(function () {
    var strEmail = $("#strEmail").val();
    $("#strEmail").next("span").remove();
    if (!emailReg.test(strEmail) && strEmail != "") {
        $("#strEmail").after("<span style='color:Red'> Please Enter a Valid Email Address</span>");
    }

    else {
        $("#strEmail").next("span").remove();
    }
});

$("#strPhoneNumber").keyup(function () {
    var strPhoneNumber = $("#strPhoneNumber").val();
    $("#strPhoneNumber").next("span").remove();
    if (strPhoneNumber == "") {
        $("#strMobileNoDfs").after("<span style='color:Red'>This field is required</span>");
    }
    else {
        $("#strMobileNoDfs").next("span").remove();
    }
});



$("#strFullName").on("input", function () {
    LimtCharacters(this, 200);
});

$("#strEmail").on("input", function () {
    LimtCharacters(this, 200);
});

$("#strPhoneNumber").on("input", function () {
    LimtCharacters(this, 20);
});



function LimtCharacters(txtMsg, CharLength) {
    $(txtMsg).next("span").remove();
    chars = txtMsg.value.length;
    if (chars > CharLength && chars > 0) {
        txtMsg.value = txtMsg.value.substring(0, CharLength);
        $(txtMsg).after("<span style='color:Red'> Max Length reached..</span>");
    }
}

function error() {

    var emailReg = /^([\w-\.]+@([\w-]+\.)+[\w-]{2,4})?$/;
    var PhoneReg = /[^0-9]+/g;
   
    var noerror = 1;

    var strFullName = $('#strFullName').val();
    var strEmail = $('#strEmail').val();
    var strPhoneNumber = $('#strPhoneNumber').val();
  


    if (strFullName == "") {
        $("#strFullName").next("span").remove();
        $("#strFullName").after("<span style='color:Red'> This field is required</span>");
        noerror = 0;
    }

    if (strEmail == "") {
        $("#strEmail").next("span").remove();
        $("#strEmail").after("<span style='color:Red'> This field is required</span>");
        noerror = 0;
    }

    if (!emailReg.test(strEmail) && strEmail != "") {
        $("#strEmail").next("span").remove();
        $("#strEmail").after("<span style='color:Red'> Please Enter a Valid Email Address</span>");
        noerror = 0;
    }


    if (strPhoneNumber == "") {
        $("#strPhoneNumber").next("span").remove();
        $("#strPhoneNumber").after("<span style='color:Red'> This field is required</span>");
        noerror = 0;
    }

//   

//    if (noerror == 1) {
//        if (confirm("Are you sure ?")) {

//            if ($('#tbl_mstRegistration')[0].checkValidity()) {
//                return true;
//            }
//        }
//        else {
//            return false;
//        }
//    }


    if (noerror == 0) {
        return false;
    }

}