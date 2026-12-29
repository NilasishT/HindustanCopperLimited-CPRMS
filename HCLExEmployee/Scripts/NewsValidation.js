

$("#strNewsSubject").keyup(function () {
    var strNewsSubject = $("#strNewsSubject").val();
    $("#strNewsSubject").next("span").remove();
    if (strNewsSubject == "") {
        $("#strNewsSubject").after("<span style='color:Red'> This field is required</span>");
    }
    else {
        $("#strNewsSubject").next("span").remove();
    }
});


$("#dtNewsDate").keyup(function () {
    var dtNewsDate = $("#dtNewsDate").val();
    $("#dtNewsDate").next("span").remove();
    if (dtNewsDate == "") {
        $("#dtNewsDate").after("<span style='color:Red'>This field is required</span>");
    }
    else {
        $("#dtNewsDate").next("span").remove();
    }
});

$("#strImageUpload").keyup(function () {
    var strImageUpload = $("#strImageUpload").val();
    $("#strImageUpload").next("span").remove();
    if (strImageUpload == "") {
        $("#strImageUpload").after("<span style='color:Red'>This field is required</span>");
    }
    else {
        $("#strImageUpload").next("span").remove();
    }
});


$("#strNewsSubject").on("input", function () {
    LimtCharacters(this, 400);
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

    var strNewsSubject = $('#strNewsSubject').val();
    var dtNewsDate = $('#dtNewsDate').val();
    var strImageUpload = $('#strImageUpload').val();
    



    if (strNewsSubject == "") {
        $("#strNewsSubject").next("span").remove();
        $("#strNewsSubject").after("<span style='color:Red'> This field is required</span>");
        noerror = 0;
    }

    if (dtNewsDate == "") {
        $("#dtNewsDate").next("span").remove();
        $("#dtNewsDate").after("<span style='color:Red'> This field is required</span>");
        noerror = 0;
    }

    if (strImageUpload == "") {
        $("#strImageUpload").next("span").remove();
        $("#strImageUpload").after("<span style='color:Red'> This field is required</span>");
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