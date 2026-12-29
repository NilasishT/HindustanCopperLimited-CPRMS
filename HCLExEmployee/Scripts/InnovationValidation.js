

$("#strInnovationSubject").keyup(function () {
    var strInnovationSubject = $("#strInnovationSubject").val();
    $("#strInnovationSubject").next("span").remove();
    if (strInnovationSubject == "") {
        $("#strInnovationSubject").after("<span style='color:Red'> This field is required</span>");
    }
    else {
        $("#strInnovationSubject").next("span").remove();
    }
});


$("#dtInnovationDate").keyup(function () {
    var dtInnovationDate = $("#dtInnovationDate").val();
    $("#dtInnovationDate").next("span").remove();
    if (dtInnovationDate == "") {
        $("#dtInnovationDate").after("<span style='color:Red'>This field is required</span>");
    }
    else {
        $("#dtInnovationDate").next("span").remove();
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


$("#strInnovationSubject").on("input", function () {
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

    var strInnovationSubject = $('#strInnovationSubject').val();
    var dtInnovationDate = $('#dtInnovationDate').val();
    var strImageUpload = $('#strImageUpload').val();




    if (strInnovationSubject == "") {
        $("#strInnovationSubject").next("span").remove();
        $("#strInnovationSubject").after("<span style='color:Red'> This field is required</span>");
        noerror = 0;
    }

    if (dtInnovationDate == "") {
        $("#dtInnovationDate").next("span").remove();
        $("#dtInnovationDate").after("<span style='color:Red'> This field is required</span>");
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