<%@ Page Title="" Language="C#" MasterPageFile="~/StudentDetails/Details.master" AutoEventWireup="true" CodeFile="ApplicantDetails.aspx.cs" Inherits="StudentDetails_ApplicantDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

   

<%--<div id="Parent" style='width:100%;padding:10px;'>
<div id='leftTab' style='width:20%;background-color:Green;float:left;'>aa</div>
<div id='centerTab' style='width:60%;background-color:blue;float:left;'>aa</div>
<div id='rightTab' style='width:20%;background-color:Yellow;float:left;'>a asa a</div>
</div>--%>


<style type="text/css">
    td
    {
    height:300;
    }    
}
</style>

<%--=============================================================JavaScript================================================================--%>


<script type="text/javascript">

    $(document).ready(function () {
        debugger;
       
        $('#myModal').modal('show');

        //$("#myModal").show();
        $("#trIsSpecialNeedYES").hide();

        $("#perstateOther").hide(); $("#perContryOther").hide();

        $("#TDtxtcurother").hide(); $("#tdttxtcuruntcontryeother").hide();


        //$("#txtDate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
        $("#txtDate")[0].value = fngetDate();

        $("#txtDate").keypress(function () {
            if ($(this).val().length == 2) {
                $(this).val($(this).val() + "/");
            } else if ($(this).val().length == 5) {
                $(this).val($(this).val() + "/");
            }
        });       
        GetState();
        GetReligion();
        GetCaste();
        GetIncome();
        GetOccupation();
    });
    function CheckOccupation() {
        if ($("#ddlOccupation option:selected").text() == "NONE OF ABOVE") {
            $("#txtEmployer").attr("disabled", true);
            $("#txtAddress").attr("disabled", true);
            $("#ddlIncome").attr("disabled", true);

            $("#txtEmployer")[0].value = "";
            $("#txtAddress")[0].value = "";
            $("#ddlIncome").val(0);
        }
        else {
            $("#txtEmployer").attr("disabled", false);
            $("#txtAddress").attr("disabled", false);
            $("#ddlIncome").attr("disabled", false);

        }
    }
    function fnNumericvalidation(control) {
        $(control).bind('keydown', function (e) {
            var key = e.which;
            if ((key >= 48 && key <= 57) && key != 192 && key != 187 && key != 189 ||
                (key >= 96 && key <= 105) || (key == 8) || (key == 9) ||
                (key == 12) || (key == 27) || (key == 37) || (key == 39) || (key == 46)) {
                return true;
            }
            else {
                return false;
            }
        });
    }
    function GetOccupation() {
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            data: "{}",
            url: "../DefaultMethods.aspx/DisplayOccupationfather",
            success: function (msg) {
                debugger;
                var data = JSON.parse(msg.d);
                //   $("#ddlOccupation").append("<option>--Select--</option>");
                $.each(data, function (index, obj) {
                    $("#ddlOccupation").append("<option>" + obj.Service + "</option>");
                });
            },
            error: function (msg) {
                jAlert("Error Occured Load", "Message", function (r) {
                });
            }
        });
    }

    function GetIncome() {
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            data: "{}",
            url: "../DefaultMethods.aspx/DisplayIncome",
            success: function (msg) {
                debugger;
                var data = JSON.parse(msg.d);
                $.each(data, function (index, obj) {
                    $("#ddlIncome").append("<option>" + obj.Income + "</option>");
                });
            },
            error: function (msg) {
                jAlert("Error Occured Load", "Message", function (r) {
                });
            }
        });
    }

    function GetOccupation() {
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            data: "{}",
            url: "../DefaultMethods.aspx/DisplayOccupation",
            success: function (msg) {
                debugger;
                var data = JSON.parse(msg.d);
                $.each(data, function (index, obj) {
                    $("#ddlOccupation").append("<option>" + obj.Service + "</option>");
                });
            },
            error: function (msg) {
                jAlert("Error Occured Load", "Message", function (r) {
                });
            }
        });
    }

    function GetState() {
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            data: "{}",
            url: "../DefaultMethods.aspx/DisplayState",
            success: function (msg) {
                debugger;
                var data = JSON.parse(msg.d);
                $.each(data, function (index, obj) {
                    $("#ddlPerState").append("<option>" + obj.States + "</option>");
                    $("#ddlCurState").append("<option>" + obj.States + "</option>");
                });
            },
            error: function (msg) {
                jAlert("Error Occured Load", "Message", function (r) {
                });
            }
        });
    }

    function GetReligion() {
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            data: "{}",
            url: "../DefaultMethods.aspx/DisplayReligion",
            success: function (msg) {
                debugger;
                var data = JSON.parse(msg.d);
                $.each(data, function (index, obj) {
                    $("#ddlRel").append("<option>" + obj.Religion + "</option>");
                });
            },
            error: function (msg) {
                jAlert("Error Occured Load", "Message", function (r) {
                });
            }
        });
    }


    function GetCaste() { 
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            data: "{}",
            url: "../DefaultMethods.aspx/DisplayCaste",
            success: function (msg) {
                debugger;
                var data = JSON.parse(msg.d);
                $.each(data, function (index, obj) {
                    $("#ddlCast").append("<option>" + obj.Caste + "</option>");
                });
            },
            error: function (msg) {
                jAlert("Error Occured Load", "Message", function (r) {
                });
            }
        });
    }


    function fnCheck(No) {
        if ($("#txtName")[0].value == "") { 
            jAlert("Please Enter Name", "Error Message", function (r) {
            });
            return false;
        }
        else if ($("#txtTeliNo")[0].value == "") {
            jAlert("Please Enter Contact No", "Error Message", function (r) {
            });
            return false;
        }

//        else if ($("#txtMName")[0].value == "") {
//            jAlert("Please Enter Father Name", "Error Message", function (r) {
//            });
//            return false;
//        }
        else if ($("#txtLName")[0].value == "") {
            jAlert("Please Enter Last Name", "Error Message", function (r) {
            });
            return false;
        }
        else if ($("#ddlGen option:selected").val() == "0") {
            jAlert("Please Select Gender", "Error Message", function (r) {
            });
            return false;
        }
        else if ($("#ddlClass option:selected").val() == "0") {
            jAlert("Please Select Class", "Error Message", function (r) {
            });
            return false;
        }
        else if ($("#txtDate")[0].value == "") {
            jAlert("Please Enter D.O.B", "Error Message", function (r) {
            });
            return false;
        }


//        else if ($("#ddlPerCountry option:selected").val() == "0") {
//            jAlert("Please Select Country", "Error Message", function (r) {
//            });
//            return false;
//        }
        else if ($("#txtPinCode")[0].value == "") {
            jAlert("Please Enter Pin Code", "Error Message", function (r) {
            });
            return false;
        }
//        else if ($("#ddlPerState option:selected").val() == "0") {
//            jAlert("Please Select Country", "Error Message", function (r) {
//            });
//            return false;
//        }
        else if ($("#txtPerCity")[0].value == "") {
            jAlert("Please Enter City", "Error Message", function (r) {
            });
            return false;
        }
        else if ($("#txtPerArea")[0].value == "") {
            jAlert("Please Enter Area", "Error Message", function (r) {
            });
            return false;
        }
        else if ($("#txtPerLocality")[0].value == "") {
            jAlert("Please Enter Locality", "Error Message", function (r) {
            });
            return false;
        }
        else if ($("#txtPerStreet")[0].value == "") {
            jAlert("Please Enter Street No", "Error Message", function (r) {
            });
            return false;
        }
        else if ($("#txtPerFlat")[0].value == "") {
            jAlert("Please Enter Flat No/Room No", "Error Message", function (r) {
            });
            return false;
        }




//        else if ($("#ddlCurCountry option:selected").val() == "0") {
//            jAlert("Please Select Country", "Error Message", function (r) {
//            });
//            return false;
//        }
        else if ($("#ddlCurPin")[0].value == "") {
            jAlert("Please Enter Pin Code", "Error Message", function (r) {
            });
            return false;
        }
 //       else if ($("#ddlCurState option:selected").val() == "0") {
//            jAlert("Please Select Country", "Error Message", function (r) {
//            });
//            return false;
//        }
        else if ($("#txtCurCity")[0].value == "") {
            jAlert("Please Enter City", "Error Message", function (r) {
            });
            return false;
        }
        else if ($("#txtCurArea")[0].value == "") {
            jAlert("Please Enter Area", "Error Message", function (r) {
            });
            return false;
        }
        else if ($("#txtCurLocality")[0].value == "") {
            jAlert("Please Enter Locality", "Error Message", function (r) {
            });
            return false;
        }
        else if ($("#txtCurStreet")[0].value == "") {
            jAlert("Please Enter Steet No", "Error Message", function (r) {
            });
            return false;
        }
        else if ($("#txtCurFlat")[0].value == "") {
            jAlert("Please Enter Flat No/Room No", "Error Message", function (r) {
            });
            return false;
        }
//        else if ($("#txtTeliNo")[0].value == "") {
//            jAlert("Please Enter Teliphone No", "Error Message", function (r) {
//            });
//            return false;
//        }





        else if ($("#ddlRel option:selected").val() == "0") {
            jAlert("Please Select Religion", "Error Message", function (r) {
            });
            return false;
        }
//        else if ($("#ddlCast option:selected").val() == "0") {
//            jAlert("Please Select Caste", "Error Message", function (r) {
//            });
//            return false;
//        }
        else if ($("#txtLan")[0].value == "") {
            jAlert("Please Enter Mother Tounge", "Error Message", function (r) {
            });
            return false;
        }
        else if ($("#ddlBlood option:selected").val() == "0") {
            jAlert("Please Select Blood Group", "Error Message", function (r) {
            });
            return false;
        }
        else if ($("#ddlCategory option:selected").val() == "0") {
            jAlert("Please Select Category", "Error Message", function (r) {
            });
            return false;
        }
        




        else if ($("#ApplicantPhoto")[0].value == "") {
            jAlert("Please Add Applicant Photo", "Error Message", function (r) {
            });
            return false;
        }
//        else if ($("#FamilyPhoto")[0].value == "") {
//            jAlert("Please Add Family Photo", "Error Message", function (r) {
//            });
//            return false;
//        }
        else if ($("#BirthCertificate")[0].value == "") {
            jAlert("Please Add Birth Certificate", "Error Message", function (r) {
            });
            return false;
        }
        else if ($("#txtFatherName")[0].value == "") {
            jAlert("Please Enter Father Name", "Error Message", function (r) {
            });
            return false;
        }
        else if ($("#ddlOccupation option:selected").val() == "0") {
            jAlert("Please Select Occupation", "Error Message", function (r) {
            });
            return false;
        }
        else if ($("#txtmothername")[0].value == "") {
            jAlert("Please Enter Mother Name", "Error Message", function (r) {
            });
            return false;       
        }      
        else if ($("#ddlIncome")[0].value == "") {
            jAlert("Please Select Income Name", "Error Message", function (r) {
            });
            return false;       
        }
        else if ($("#txtPhone")[0].value == "") {
            jAlert("Please Enter Phone Number", "Error Message", function (r) {
            });
            return false;
        }
        else if ($("#txtemail")[0].value == "") {
            jAlert("Please Enter Email ", "Error Message", function (r) {
            });
            return false;
        }
        else if ($("#FileAfileIdentityp")[0].value == "") {
            jAlert("Please Upload Father Photo", "Error Message", function (r) {
            });
            return false;
        }
        else if ($("#FileAddressProof")[0].value == "") {
            jAlert("Please Upload Mother Photo", "Error Message", function (r) {
            });
            return false;
        }
        else if ($("#txtmotherphone")[0].value == "") {
            jAlert("Please Enter Phone No.", "Error Message", function (r) {
            });
            return false;
        }
        else if ($("#txtmotheremail")[0].value == "") {
            jAlert("Please Enter Email Id.", "Error Message", function (r) {
            });
            return false;
        }
        fnSave(No);

    }
    
    function fnSave(No) {
        //window.location.replace('../StudentDetails/FatherDetails.aspx');

        var List = [
        $("#txtName")[0].value, //0
        $("#txtMName")[0].value,
        $("#txtLName")[0].value,
        $("#ddlGen option:selected").val(), //3
        $("input[name='nation']:checked").val(),
        $("#ddlClass option:selected").val(),
        $("#txtDate")[0].value, //6


        //   $("#ddlPerCountry option:selected").val(),  //7
       $("#ddlPerCountry")[0].value, //7
        $("#txtPinCode")[0].value,
        $("#ddlPerState option:selected").text(),
        $("#txtPerCity")[0].value,  //10
        $("#txtPerArea")[0].value,
        $("#txtPerLocality")[0].value,
        $("#txtPerStreet")[0].value,
        $("#txtPerFlat")[0].value,  //14


        //  $("#ddlCurCountry option:selected").val(),  //15
           $("#ddlCurCountry")[0].value, //15
        $("#ddlCurPin")[0].value,
        $("#ddlCurState option:selected").text(),
        $("#txtCurCity")[0].value,  //18
        $("#txtCurArea")[0].value,
        $("#txtCurLocality")[0].value,
        $("#txtCurStreet")[0].value,
        $("#txtCurFlat")[0].value,
        $("#txtTeliNo")[0].value,   //23


        $("#ddlRel option:selected").text(),  //24
        $("#ddlCast option:selected").text(),
        $("#txtLan")[0].value,  //26
        $("#ddlBlood option:selected").text(),
        $("input[name='Needs']:checked").val(), //28


        $("#ApplicantPhoto")[0].value,  //[29]
        $("#FamilyPhoto")[0].value,
        $("#BirthCertificate")[0].value,
        $("#txtAadhar")[0].value,   //[32]
        $("#ClassCertificate")[0].value,
        $("#DisabilityCertificate")[0].value,    //[34]
        $("#ddlCategory option:selected").val(),



          $("#txtperContryOther")[0].value,//36
           $("#txtperstateOther")[0].value, //37
            $("#txtcuruntcontryeother")[0].value, //38
           $("#txtcurstateother")[0].value,//39

              $("#txtIsSpecialNeedYES")[0].value,//40
 $("#AadharcardCertificate")[0].value,

 $("#txtFatherName")[0].value, //42
 $("#ddlOccupation option:selected").text(), //43
  $("#txtmothername")[0].value, //44
   $("#ddlIncome option:selected").text(), //45
   $("#guardiantxt")[0].value, //46
   $("#txtPhone")[0].value, //47
  $("#txtemail")[0].value, //48
   $("#FileAfileIdentityp")[0].value, //49  
   $("#FileAddressProof")[0].value,//50
    $("#txtmotherphone")[0].value,//51
    $("#txtmotheremail")[0].value  //52
        
   
 ]

        var jsonText = JSON.stringify({ ilist: List });
        debugger;
        $.ajax({
            type: "POST",
            data: jsonText,
            url: "ApplicantDetails.aspx/InsertOnline",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                if (msg.d == "100") {
                    if (No == "100") {
                        jAlert("Details Added Successfully", "Message", function (r) {
                            // window.location.replace('../login.aspx');
                            //  window.location.replace('ProcessComplete.aspx');
                            // window.location('../ProcessComplete.aspx');
                            window.location.href = "../ProcessComplete.aspx";
                        });
                        return false;
                    }
                    else {
                        jAlert("Details Added Successfully", "Message", function (r) {

                            window.location.href = "../ProcessComplete.aspx";


                            // window.location.replace('ProcessComplete.aspx');
                            /// window.location('../ProcessComplete.aspx');
                            //                           $('#Download').attr('disabled', false);
                            //                           $('#Save').attr('disabled', true);

                        });
                        return false;
                    }
                }
                else if (msg.d == "-100") {
                    jAlert("Student Already Exists. Contact Administrator", "Error Message", function (r) {
                        $('#Download').attr('disabled', false);
                        $('#Save').attr('disabled', true);
                    });
                    return false;
                }

            },
            error: function (msg) {
                jAlert("Error Occured Load", "Error Message", function (r) {
                });
                return false;
            }
        });
    }


    function changedImage(image, Id, st) {
        var Imagepath = "";
        if (st == 1) {
            Imagepath = image.files[0].name;
            if (image.files && image.files[0]) {
                var reader = new FileReader();
                reader.onload = function (e) {
                    $('#img_' + Id).attr('src', e.target.result);

                };
                reader.readAsDataURL(image.files[0]);
                $('#image_' + Id).css('display', 'none', 'background-color', 'yellow');
                fnSetImageid(Id, Imagepath);
            }
        }
    }
    function fnSetImage(Id) {

        $("#img_" + Id).on('click', function () {

            $("#image_" + Id).trigger("click");
        });
    }

    //for image
    function fnImagesave(image, Type) {
        debugger;
        var fileUpload = $("#" + image.id).get(0);
        var imgpath = fileUpload;
        var img = imgpath.files[0].size;
        var imgsize = img / 1024;
        debugger;
        if (imgsize > 10) {


            if (Type == 'Applicant') {
                jAlert("Image size is too large please, select image size less than <b>10 kb</b>", "Warning Message", function () {
                    $("#fileApplicant").val("");
                });
            }
            else if (Type == 'Birth') {
                jAlert("Image size is too large please, select image size less than <b>10 kb</b>", "Warning Message", function () {
                    $("#fileBirth").val("");
                });
            }
            else if(Type == 'fatherphoto') {
                jAlert("Image size is too large please, select image size less than <b>10 kb</b>", "Warning Message", function () {
                    $("#fileIdentity").val("");
                });
            }
            else if (Type == 'Address') {
                jAlert("Image size is too large please, select image size less than <b>10 kb</b>", "Warning Message", function () {
                    $("#fileAddress").val("");
                });
            }



        }

        var files = fileUpload.files;
        var imags = files[0].name;
        var data = new FormData();
        for (var i = 0; i < files.length; i++) {
            data.append(files[i].name, files[i]);
        }
        debugger;
        $.ajax({
            url: "ApplicantDetailsHandler.ashx",
            type: "POST",
            data: data,
            contentType: false,
            processData: false,
            success: function (file, response) {
                debugger;
                if (Type == "Applicant") {
                    $('#ApplicantPhoto')[0].value = "../Uploads/" + file;
                }
                else if (Type == "Family") {
                    $('#FamilyPhoto')[0].value = "../Uploads/" + file;
                }
                else if (Type == "Birth") {
                    $('#BirthCertificate')[0].value = "../Uploads/" + file;
                }
                else if (Type == "Class") {
                    $('#ClassCertificate')[0].value = "../Uploads/" + file;
                }
                else if (Type == "Disability") {
                    $('#DisabilityCertificate')[0].value = "../Uploads/" + file;
                }
                else if (Type == "aadharcardpp") {
                    $('#AadharcardCertificate')[0].value = "../Uploads/" + file;
                }
                else if (Type == "fatherphoto") {
                    $('#FileAfileIdentityp')[0].value = "../Uploads/" + file;
                }
                else if (Type == "Address") {
                    $('#FileAddressProof')[0].value = "../Uploads/" + file;
                }
            },
            error: function (err) {
                alert(err.statusText)
            }
        });
    }

    function fnradiopayment(ratio) {
        debugger;
        if (ratio.value == "1") {
            $("#trIsSpecialNeedYES").show();
        }
        else {
            $("#trIsSpecialNeedYES").hide();
        }

    }



//    function fncurrentaddress(ratio) {
//        debugger;
//        if (ratio.checked == true) {
//            $("#txtCurFlat")[0].value = $("#txtPerFlat")[0].value;
//            $("#txtCurStreet")[0].value = $("#txtPerStreet")[0].value;
//            $("#txtCurLocality")[0].value = $("#txtPerLocality")[0].value;
//            $("#txtCurArea")[0].value = $("#txtPerArea")[0].value;
//            $("#txtCurCity")[0].value = $("#txtPerCity")[0].value;
//            $("#ddlCurPin")[0].value = $("#txtPinCode")[0].value;
//            $("#ddlCurCountry")[0].value = $("#ddlPerCountry")[0].value;
//            $("#ddlCurState").empty();

//            $("#ddlCurState").append("<option value='" + ($("#ddlPerState option:selected").text()) + "'>" + ($("#ddlPerState option:selected").text()) + "</option>");
//         }
//        else {
//            $("#txtCurFlat")[0].value = "";
//            $("#txtCurStreet")[0].value = "";
//            $("#txtCurLocality")[0].value = "";
//            $("#txtCurArea")[0].value = "";
//            $("#txtCurCity")[0].value = "";
//            $("#ddlCurPin")[0].value = "";
//            // $("#ddlCurState")[0].value = "";
//            $("#ddlCurCountry")[0].value = "";
//            $("#ddlCurState").empty();

//            GetState();

//          
//        }


    function fncurrentaddress(ratio) {
        debugger;
        if (ratio.checked == true) {
            $("#txtPerFlat")[0].value = $("#txtCurFlat")[0].value;
            $("#txtPerStreet")[0].value = $("#txtCurStreet")[0].value;
            $("#txtPerLocality")[0].value = $("#txtCurLocality")[0].value;
            $("#txtPerArea")[0].value = $("#txtCurArea")[0].value;
            $("#txtPerCity")[0].value = $("#txtCurCity")[0].value;
            $("#txtPinCode")[0].value = $("#ddlCurPin")[0].value;
            $("#ddlPerCountry")[0].value = $("#ddlCurCountry")[0].value;
            $("#ddlPerState").empty();

            $("#ddlPerState").append("<option value='" + ($("#ddlCurState option:selected").text()) + "'>" + ($("#ddlCurState option:selected").text()) + "</option>");
        }
        else {
            $("#txtPerFlat")[0].value = "";
            $("#txtPerStreet")[0].value = "";
            $("#txtPerLocality")[0].value = "";
            $("#txtPerArea")[0].value = "";
            $("#txtPerCity")[0].value = "";
            $("#txtPinCode")[0].value = "";
            $("#ddlPerCountry")[0].value = "";
            $("#ddlPerState").empty();

            GetState();


        }


    }


    function fnradiopaymentIndian(ratio) {
        debugger;
        if (ratio.value == "1") {

            $("#perstateIndia").show();
            $("#perstateOther").hide();


            $("#perContryIndia").show();
            $("#perContryOther").hide();

            //==========

            $("#TDddcullindia").show();
            $("#TDtxtcurother").hide();


            $("#tdddlcuruntcontryeother").show();
            $("#tdttxtcuruntcontryeother").hide();
        }
        else {
            $("#perstateIndia").hide(); 
            $("#perstateOther").show();


            $("#perContryIndia").hide();
            $("#perContryOther").show();

            //==========

            $("#TDddcullindia").hide();
            $("#TDtxtcurother").show();


            $("#tdddlcuruntcontryeother").hide();
            $("#tdttxtcuruntcontryeother").show();
        }

    }

    

</script>

<%--===============================================================HTML==================================================================--%>

<input type="hidden" id="ApplicantPhoto" />
<input type="hidden" id="FamilyPhoto" />
<input type="hidden" id="BirthCertificate" />
<input type="hidden" id="ClassCertificate" />
<input type="hidden" id="DisabilityCertificate" />
<input type="hidden" id="AadharcardCertificate" />
<input type="hidden" id="FileAfileIdentityp" />
<input type="hidden" id="FileAddressProof" />

    <div id="Parent" style='width: 100%; padding: 10px;'>       
        <div id='leftTab' style='width: 20%; float: left; padding: 20px;'>
            <table class="data-table" style="  display:none;  margin-top: -9%;width: 100%; font-size: medium; font-weight: bold;
                height: 200px;" id="table2">
                <tr>
                    <td style="background-color: #80ff80;">
                        Applicant Details   
                    </td>
                </tr>
                <tr>
                    <td>
                         Father Details
                    </td>
                </tr>
                <tr>
                    <td>
                        Mother Details
                    </td>
                </tr>
                <tr>
                    <td>
                       Sibling Details
                    </td>
                </tr>
            </table>

             <table class="data-table" style="width: 100%; font-size: 11pt; font-weight: bold;"
                id="table1">
                <tr>
                    <td style="color: red;" height="70">
                        HELP SECTION
                    </td>
                </tr>
                <tr>
                    <td style="color: Green;">
                        Fill in the applicants information. Fields Marked with asteric <span style="color: Red;">
                            *</span> are compulsory. Your Application will only be considered complete when
                        all the asteric marked fields are filled correctly.
                        <br />
                        <br />
                        <span style="color: Blue;">आवेदकों की जानकारी भरें।<span style="color: Red;">
                            *</span> लाल निसान के साथ चिह्नित फ़ील्ड
                            अनिवार्य हैं। आपके आवेदन को केवल तभी पूरा माना जाएगा जब सभी तारांकित चिह्नित फ़ील्ड
                            सही ढंग से भरे गए हों।</span>
                             <br />
                        <br />
                             <span style="color: Blue;">अर्जदारांची माहिती भरा. एस्टरिक <span style="color: Red;">
                            *</span> सह चिन्हांकित केलेली फील्ड अनिवार्य आहेत.
                              जेव्हा सर्व अ‍ॅस्ट्रिक चिन्हांकित फील्ड योग्य प्रकारे भरली जातात तेव्हाच आपला अर्ज पूर्ण मानला जाईल.</span>
                    </td>
                </tr>
            </table>

        </div>
        <div id='centerTab' style='width: 80%; float: left;'>


            <table class="data-table" border='0' style="width: 100%; font-weight: bold; background-color: white;"
                id="table3">
                <tr>
                    <th colspan='6' style="    color: blue;padding: 10px;">
                       Student's Applicant's Details : &emsp;  <span style="color:Red;"> Note: Student Name Must Be As Per Birth Certificate.</span>
                    </th>
                </tr>


                <tr>
                    <td style="    width: 17%;">
                       Student's Name <span style="color: Red;">*</span>
                    </td>
                     <td colspan="2">
                        <input type="text" id="txtName" class="form-control input-sm" placeholder="Student's Name" onkeypress="return isCharacter(event);" />
                    </td>
                    <td style=" display:none;">
                        Middle Name
                    </td>
                    <td style=" display:none;">
                        <input type="text" id="txtMName" class="form-control input-sm" placeholder="Middle Name" onkeypress="return isCharacter(event);"/>
                    </td>
                    <td align="center">
                        SurName <span style="color: Red;">*</span>
                    </td>
                       <td colspan="2" style="width: 26%;">
                        <input type="text" id="txtLName" class="form-control input-sm" placeholder="SurName" onkeypress="return isCharacter(event);"/>
                    </td>
                </tr>

                <tr>
                    <td>
                        Gender <span style="color: Red;">*</span>
                    </td>
                     <td>
                        <select class="form-control input-sm" id='ddlGen'>
                            <option value="0">--Select--</option>
                            <option value="BOY">BOY</option>
                            <option value="GIRL">GIRL</option>
                        </select>
                    </td>

                     <td style="    width: 14%;">
                        Date of Birth <span style="color: Red;">*</span>
                    </td>
                    <td>
                        <input type="text" id="txtDate" class="form-control input-sm" placeholder="DOB" maxlength="10" />
                    </td>
                   <td style="    width: 13%;">
                        Blood Group <span style="color: Red;">*</span>
                    </td>
                        <td>
                        <select class="form-control input-sm" id='ddlBlood'>
                            <option value="0">--Select--</option>
                            <option value="A+">A+</option>
                            <option value="A-">A-</option>
                            <option value="B+">B+</option>
                            <option value="B-">B-</option>
                            <option value="O+">O+</option>
                            <option value="O-">O-</option>
                            <option value="AB+">AB+</option>
                            <option value="AB-">AB-</option>
                        </select>
                    </td>
                    
                </tr>


               
                <tr>
                 <td>
                        Applying To Class <span style="color: Red;">*</span>
                    </td>
                    <td>
                        <select class="form-control input-sm" id='ddlClass'>
                            <option value="0">--Select--</option>
                            <%-- <option value="13">PG</option>--%>
                            <option value="14">NR</option>
                            <option value="15">JR</option>
                            <option value="16">SR</option>

                            <option value="1">I</option>
                            <option value="2">II</option>
                            <option value="3">III</option>
                            <option value="4">IV</option>
                            <option value="5">V</option>
                            <option value="6">VI</option>
                            <option value="7">VII</option>
                            <option value="8">VIII</option>
                            <option value="9">IX</option>
                            <option value="10">X</option>
                           <%-- <option value="11">XI- SCIENCE</option>
                            <option value="12">XII-SCIENCE</option>
                            <option value="17">XI- COMMERCE</option>
                            <option value="18">XII-COMMERCE</option>--%>
                        </select>
                    </td>
                    <td>
                        Aadhar Card No.
                    </td>
                        <td>
                        <input type="text" id="txtAadhar" class="form-control input-sm" onkeydown="fnNumericvalidation(this);" placeholder="Aadhar Card Number" class="input100" maxlength="12" />
                    </td>
                 <td colspan='1'>
                        Nationality <span style="color: Red;">*</span>
                    </td>
                    <td style="width: 37%;" colspan='1'>
                        <input type="radio" name="nation" onclick="fnradiopaymentIndian(this)"  value="1" checked /><span style="display:inline;">Indian &nbsp;&nbsp;&nbsp;</span>
                        <input type="radio" name="nation" onclick="fnradiopaymentIndian(this)" value="2"  style="display:inline;"/><span style="display:inline;">Other</span>
                    </td>
                   <%-- <td colspan="2"></td>--%>
                </tr>
               
                <%--=========================--%>

                   <tr>
                    <th colspan='6' style="    color: blue;padding: 10px;">
                        Parent's Information :
                    </th>
                </tr>

                  <tr>
                    <td>
                        Father's Name <span style="color: Red;">*</span>
                    </td>
                    <td colspan="1">
                       <input type="text" id="txtFatherName" class="form-control input-sm" placeholder="Father's Name" onkeypress="return isCharacter(event);" />
                    </td>

                       <td style="width:15%;">
                        Father's Occupation <span style="color: Red;">*</span>
                    </td>
                       <td>
                        <select class="form-control input-sm" id='ddlOccupation'  onchange="CheckOccupation();">
                            <option value="0">--Select--</option>
                        </select>
                    </td>
                       <td>
                        Father Contact No <span style="color: Red;">*</span>
                    </td>
                     <td colspan="1">
                        <input type="text" id="txtPhone" class="form-control input-sm" placeholder="Contact No" maxlength="10" onkeypress="return isNumberKey(event);"  />
                    </td> 
                  


                </tr>
                    <tr>
                      <td style="width:15%;">
                        Family Annual Income <span style="color: Red;">*</span>
                    </td>
                       <td>
                        <select class="form-control input-sm" id='ddlIncome'>
                            <option value="0">--Select--</option>
                        </select>
                    </td>

                  <td >
                       Guardian's Name
                    </td>
                     <td colspan="1" >
                        <input type="text" id="guardiantxt" class="form-control input-sm" placeholder="Guardian's Name" />
                    </td>

                   <td style="">
                      Father Email  ID <span style="color: Red;">*</span>
                    </td>
                 <td colspan="1" style="">
                        <input type="text" id="txtemail" class="form-control input-sm" placeholder="Email ID" />
                    </td>


                                    
                </tr>
                <tr>
                      <td>
                        Mother Name <span style="color: Red;">*</span>
                    </td>
                    <td colspan="1">
                       <input type="text" id="txtmothername" class="form-control input-sm" placeholder="Mother's Name" onkeypress="return isCharacter(event);" />
                    </td>
                     <td>
                       Mother Contact <span style="color: Red;">*</span>
                    </td>
                    <td colspan="1">
                        <input type="text" id="txtmotherphone" class="form-control input-sm" placeholder="Contact No" maxlength="10" onkeypress="return isNumberKey(event);"  />                       
                    </td>
                     <td>
                        Mother Email ID  <span style="color: Red;">*</span>
                    </td>
                    <td colspan="1">
                      <input type="text" id="txtmotheremail" class="form-control input-sm" placeholder="Email ID" />
                    </td>
                </tr>

                <%--==================================--%>
                         <tr>
                    <th colspan='6' style="color:Blue;padding: 10px;">
                        Current Address :
                    </th>
                </tr>


                <tr>
                 <td>
                        Flat/Building No <span style="color: Red;">*</span>
                    </td>
                      <td>
                        <input type="text" id="txtCurFlat" class="form-control input-sm" placeholder="Flat/Building No" />
                    </td>
                       <td>
                        Street Address <span style="color: Red;">*</span>
                    </td>
                      <td>
                        <input type="text" id="txtCurStreet" class="form-control input-sm" placeholder="Street Address" />
                    </td>
                        <td>
                            Landmark <span style="color: Red;">*</span>
                    </td>
                      <td>
                        <input type="text" id="txtCurLocality" class="form-control input-sm" placeholder="Landmark" />
                    </td>
                
                </tr>

                <tr>
            
               

                       <td>
                        Area <span style="color: Red;">*</span>
                    </td>
                    <td>
                        <input type="text" id="txtCurArea" class="form-control input-sm" placeholder="Area" />
                    </td>


                     <td >
                        City <span style="color: Red;">*</span>
                    </td>
                     <td style="    width: 25%;">
                        <input type="text" id="txtCurCity" class="form-control input-sm" placeholder="City" />
                    </td>
                      <td>
                        Pin Code <span style="color: Red;">*</span>
                    </td>
                    <td>
                        <input type="text" id="ddlCurPin" class="form-control input-sm" placeholder="Pin Code" onkeypress="return isNumberKey(event);"
                            maxlength='6' style='width: 100%;' />
                    </td>
                
                </tr>

                <tr>
                 <td>
                        State <span style="color: Red;">*</span>
                    </td>
                     <td id="TDddcullindia">
                        <select class="form-control input-sm" id='ddlCurState'>
                            <option >MAHARASHTRA</option>
                        </select>
                    </td>
                      <td id="TDtxtcurother">
                      <input type="text" id="txtcurstateother" class="form-control input-sm" placeholder="State" />
                   
                     </td>

                    <td >
                        Country <span style="color: Red;">*</span>
                    </td>
                      <td  id="tdddlcuruntcontryeother">
                        <%--<select class="form-control input-sm" id='ddlCurCountry'>
                            <option value="0">--Select--</option>
                            <option value="INDIA">INDIA</option>
                            <option value="OTHER">OTHER</option>
                        </select>--%>
                          <input type="text" id="ddlCurCountry" class="form-control input-sm" value="India" placeholder="State" />
                    </td>
                    
                  <td  id="tdttxtcuruntcontryeother">
                      <input type="text" id="txtcuruntcontryeother" class="form-control input-sm" placeholder="Country" />
                   
                     </td>
                
                      <td >
                       Contact No<span style="color: Red;">*</span>
                        </td>
                    <td style="display: none;">
                        <input type="text" style='width: 25%; ' id="txtPrefix"  maxlength="10" class="form-control input-sm"
                            value='+91' disabled="disabled" />
                    </td>
                    <td>
                        <input type="text" style='float: left;' id="txtTeliNo" class="form-control input-sm"   maxlength="10"onkeypress="return isNumberKey(event);"
                            placeholder="Res. Teli No" />
                    </td>
                   
                </tr>



                <tr>
                    <th colspan='6' style=" color:Blue; padding: 10px;">
                        Native Address :  <span style=" color:Red;"> Same as Above</span>  <input type="checkbox"  onclick="fncurrentaddress(this)" id="chk1"   />
                    </th>
                </tr>

                <tr>
                  <td>
                        Flat/Building No <span style="color: Red;">*</span>
                    </td>
                     <td style="width: 16%;">
                        <input type="text" id="txtPerFlat" class="form-control input-sm" placeholder="Flat/Building No" />
                    </td>
                      <td>
                        Street Address <span style="color: Red;">*</span>
                    </td>
                    <td>
                        <input type="text" id="txtPerStreet" class="form-control input-sm" placeholder="Street Address" />
                    </td>
                   
                   <td>
                        Landmark <span style="color: Red;">*</span>
                    </td>
                      <td>
                        <input type="text" id="txtPerLocality" class="form-control input-sm" placeholder="Landmark" />
                    </td>

                </tr>

                <tr>
             
                     <td>
                        Area <span style="color: Red;">*</span>
                    </td>
                    <td>
                        <input type="text" id="txtPerArea" class="form-control input-sm" placeholder="Area" />
                    </td>


                    <td >
                        City <span style="color: Red;">*</span>
                    </td>
                      <td style="    width: 25%;">
                        <input type="text" id="txtPerCity" class="form-control input-sm" placeholder="City" />
                    </td>
                        <td>
                        Pin Code <span style="color: Red;">*</span>
                    </td>
                     <td>
                        <input type="text" id="txtPinCode" class="form-control input-sm" placeholder="Pin Code" onkeypress="return isNumberKey(event);"
                            maxlength='6' style='width: 100%;' />
                    </td>
                </tr>



                <tr>
                 <td>
                        State <span style="color: Red;">*</span>
                    </td>
                     <td id="perstateIndia">
                        <select class="form-control input-sm" id='ddlPerState'>
                            <option>MAHARASHTRA</option>
                        </select>
                    </td>

                     <td id="perstateOther">
                      <input type="text" id="txtperstateOther" class="form-control input-sm" placeholder="State" />
                   
                     </td>

                    <td>
                        Country <span style="color: Red;">*</span>
                    </td>
                    <td colspan="1" id="perContryIndia">
                       <%-- <select class="form-control input-sm" id='ddlPerCountry'>
                            <option value="0">--Select--</option>
                            <option value="INDIA">INDIA</option>
                            <option value="OTHER">OTHER</option>
                        </select>--%>

                          <input type="text" id="ddlPerCountry" class="form-control input-sm" value="India" placeholder="State" />
                    </td>

                     <td colspan="1" id="perContryOther">
                      <input type="text" id="txtperContryOther" class="form-control input-sm" placeholder="Country" />
                   
                     </td>
                    <td colspan="2"></td>
                      
                    
                    </tr>


             






                <tr>
                    <th colspan='6' style="    color: blue;padding: 10px;">
                        Other Details :
                    </th>
                </tr>

                

                <tr>
                    <td>
                        Religion <span style="color: Red;">*</span>
                    </td>
                     <td>
                        <select class="form-control input-sm" id='ddlRel'>
                            <option value="0">--Select--</option>
                        </select>
                    </td>
                    <td>
                        Caste
                    </td>
                      <td>
                        <select class="form-control input-sm" id='ddlCast'>
                            <option value="0">--Select--</option>
                        </select>
                    </td>

                     <td>Category <span style="color: Red;">*</span></td>
                       <td>
                    <select class="form-control input-sm" id='ddlCategory'>
                            <option value="0">--Select--</option>
                            <option value="GEN">GEN</option>
                            <option value="SC">SC</option>
                            <option value="ST">ST</option>
                            <option value="OBC">OBC</option>
                        </select>
                    </td>
                </tr>
               



                <tr>
                    <td>
                        Mother Tongue <span style="color: Red;">*</span>
                    </td>
                     <td>
                        <input type="text" id="txtLan" class="form-control input-sm" placeholder="Mother Tongue" />
                    </td>
                      <td colspan="2">
                        Does your child have special Need? <span style="color: Red;">*</span>
                    </td>
                     <td colspan="2">
                        <input type='radio' id="SpeclNeedYES" name='Needs' onclick="fnradiopayment(this)" value='1' />YES &nbsp;&nbsp;
                        <input type='radio' id="SpeclNeedno" name='Needs' onclick="fnradiopayment(this)" value='2' checked />NO
                    </td>
                   
                </tr>

                <tr id="trIsSpecialNeedYES">
                  <td colspan="2">
                       Special Need you want.
                    </td>
                    <td colspan="4">
                        <input type="text" id="txtIsSpecialNeedYES" class="form-control input-sm" placeholder="Special Needs" />
                    </td>
                </tr>
                
               
            </table>
         
         
   
    




             <table class="data-table" border='0' style="width: 100%; font-weight: bold; background-color: white"
                id="table7">
                <tr>
                    <th colspan='6' style="    color: blue;padding: 10px;">
                      Upload Student Photo & Birth Certificate : <span style="    color: Red;">(Upload only jpg,jpeg files,max size allowed is 10KB)</span> 
                    </th>
                </tr>


                <tr>
                    <td>
                        Student Photo <span style="color: Red;">*</span>
                    </td>
                     <td >
                        <input type='file' id='fileApplicant' onchange="fnImagesave(this,'Applicant')" />
                    </td>

                     <td>
                        Student Birth Certificate <span style="color: Red;">*</span>
                    </td>
                      <td>
                        <input type='file' id='fileBirth' onchange="fnImagesave(this,'Birth')" />
                    </td>
                  
                </tr>
               
                  <tr>
                    <th colspan='6' style="    color: blue;padding: 10px;">
                        Upload Parent's Photo : <span style="    color: Red;">(Upload only jpg,jpeg files,max size allowed is 10KB)</span> 
                    </th>
                </tr>
                  <tr>
                    <td>
                        Father Photo <span style="color: Red;">*</span>
                    </td>
                     <td >
                        <input type='file' id='fileIdentity'  onchange="fnImagesave(this,'fatherphoto')"/>
                    </td>                     
                   <td>
                         Mother Photo <span style="color: Red;">*</span>
                    </td>
                      <td>
                        <input type='file' id='fileAddress' onchange="fnImagesave(this,'Address')" />
                    </td>
                </tr>
                <tr style=" display:none; ">
                   

                      <td>
                        Aadhar Card(Front) <%--<span style="color: Red;">*</span>--%>
                    </td>
                     <td>
                        <input type='file' id='fileFamily'  onchange="fnImagesave(this,'Family')" />
                    </td>

                     <td>
                        Aadhar Card(Back) <%--<span style="color: Red;">*</span>--%>
                    </td>
                      <td>
                        <input type='file' id='fileaadharCardpp' onchange="fnImagesave(this,'aadharcardpp')" />
                    </td>
                    
                </tr>
               
                <tr  style=" display:none; " >
                    <td>
                        Previous Result Card 
                    </td>
                       <td>
                        <input type='file' id='fileClass' onchange="fnImagesave(this,'Class')" />
                    </td>
                    <td>
                        Leaving Certificate
                    </td>
                     <td>
                        <input type='file' id='fileDisability' onchange="fnImagesave(this,'Disability')" />
                    </td>
                </tr>
               
            </table>




                  <%--   <table class="data-table" border='0' style="width: 100%; font-weight: bold; background-color: #D4D4D4;"
                id="table4">
                <tr>
                    <th colspan='2' style="padding: 10px;">
                        Date and Place of Birth :
                    </th>
                </tr>
                <tr>
                    <td>
                        Date <span style="color: Red;">*</span>
                    </td>
                    <td>
                        Country <span style="color: Red;">*</span>
                    </td>
                </tr>
                <tr>
                    <td>
                        <input type="text" id="txtDate" class="form-control input-sm" placeholder="CalendarControl" maxlength="10" />
                    </td>
                    <td>
                        <select class="form-control input-sm" id='ddlCountry'>
                            <option value="0">--Select--</option>
                            <option value="INDIA">INDIA</option>
                            <option value="OTHER">OTHER</option>
                        </select>
                    </td>
                </tr>
                <tr>
                    <td>
                        State <span style="color: Red;">*</span>
                    </td>
                    <td>
                        City <span style="color: Red;">*</span>
                    </td>
                </tr>
                <tr>
                    <td>
                        <select class="form-control input-sm" id='ddlState' style='width: 50%;'>
                            <option value="0">--Select--</option>
                        </select>
                    </td>
                    <td>
                       <input type="text" id="txtCity" class="form-control input-sm" placeholder="City" />
                    </td>
                </tr>
            </table>
         --%>
             <div style='margin-left: 30%;'>
             <input type='button' style='background-color: green; width: 25%; float: left; color: White;'
                    class="form-control input-sm" value='Save & Confirm' id="Save" onclick='fnCheck(200);'/>

            <%--<div style='margin-left: 30%;'>
                <input type='button' style='background-color: blue; width: 25%; float: left; color: White;'
                    class="form-control input-sm" value='Save & Proceed' onclick='fnCheck(200);'/>

                <input type='button' style='    margin-left: 10px;background-color: Green; width: 25%; float: left; color: White;'
                    class="form-control input-sm" value='Save & Log Out' onclick='fnCheck(100);' />--%>

                        

              
            </div>
        </div>



      <%--  <div id='rightTab' style='width: 25%; float: left; padding: 20px;'>
            <table class="data-table" style="width: 100%; font-size: 11pt; font-weight: bold;"
                id="table1">
                <tr>
                    <td style="color: Green;" height="70">
                        HELP SECTION
                    </td>
                </tr>
                <tr>
                    <td style="color: Green;">
                        Fill in the applicants information. Fields Marked with asteric <span style="color: Red;">
                            *</span> are compulsory. Your Application will only be considered complete when
                        all the asteric marked fields are filled correctly.
                        <br />
                        <br />
                        <span style="color: Blue;">आवेदकों की जानकारी भरें। लाल निसान के साथ चिह्नित फ़ील्ड
                            अनिवार्य हैं। आपके आवेदन को केवल तभी पूरा माना जाएगा जब सभी तारांकित चिह्नित फ़ील्ड
                            सही ढंग से भरे गए हों।</span>
                    </td>
                </tr>
            </table>
        </div>--%>
    </div>

        <div class="modal fade" id="myModal" role="dialog">
        <div class="modal-dialog modal-sm" style="margin-right: 60%;">
            <!-- Modal content-->
            <div class="modal-content" style="width: 260%;">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal">
                        &times;</button>
                    <h4 style=" text-align:center; color:Blue;" class="modal-title">
                       Instructions</h4>
                       <h4><b>Documents to be kept ready while filling the admission form:</b></h4>
                </div>

                <div class="modal-body">
                       <p>1.&emsp;One Passport size photo of the Student, Father and Mother. (Size not more than 10 KB)</p><br />
                       <%--<p>2.&emsp;Scanned copy of Signature of the Student. (Size not more than 100 KB)</p><br />
                       <p>3.&emsp;Scanned copy of Student's Aadhar Card - <span style=" color:Black; font-weight:bold;" >Front & Back</span>.</p><br />--%>
                       <p>2.&emsp;Scanned copy of last pass exam result.</p><br />
                       <p>3.&emsp;<b>Fill the compolsory fileds marked<span style="color: Red;">*</span>.</b></p>

                    <%--<input type="text" class="form-control input-md" id="txtBankName" />--%>
                   <%-- <div id="lblBankError" class="text-danger" style="font-weight: bold; text-transform: uppercase;">
                    </div>--%>
                </div>
             <%--   <div class="modal-footer">
                    <button type="button" id="btnAddBank" class="btn btn-success" data-dismiss="modal">
                        Add utey</button>
                </div>--%>
            </div>
        </div>
    </div>


</asp:Content>

