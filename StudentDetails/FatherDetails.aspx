<%@ Page Title="" Language="C#" MasterPageFile="~/StudentDetails/Details.master" AutoEventWireup="true" CodeFile="FatherDetails.aspx.cs" Inherits="StudentDetails_FatherDetails" %>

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
    
    #txtMail
    {
    	text-transform:lowercase;
    }
</style>

<%--=====================================================================JavaScript===============================================================--%>

<script type="text/javascript">

    $(document).ready(function () {
     //   $('#myModal').modal('show');
        $("#ms1").hide();
        $("#ms2").hide();
        
        GetOccupation();
        Education();
        GetIncome();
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


    function Education() {
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            data: "{}",
            url: "../DefaultMethods.aspx/DisplayEducation",
            success: function (msg) {
                debugger;
                var data = JSON.parse(msg.d);
                $.each(data, function (index, obj) {
                    $("#ddlQualification").append("<option>" + obj.Education + "</option>");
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


    function fnCheck(No) {
        if ($("#txtName")[0].value == "") {
            jAlert("Please Enter Name", "Error Message", function (r) {
            });
            return false;
        }
        else if ($("#txtLName")[0].value == "") {
            jAlert("Please Enter Last Name", "Error Message", function (r) {
            });
            return false;
        }

        else if ($("#FileAfileIdentityp")[0].value == "") {
            jAlert("Please Add Father Photo", "Error Message", function (r) {
            });
            return false;
        }


//        else if ($("#txtAge")[0].value == "") {
//            jAlert("Please Enter Age", "Error Message", function (r) {
//            });
//            return false;
//        }


//        else if ($("#ddlQualification option:selected").val() == "0") {
//            jAlert("Please Select Qualification", "Error Message", function (r) {
//            });
//            return false;
//        }
//        else if ($("#txtInsti")[0].value == "") {
//            jAlert("Please Enter Institution Name", "Error Message", function (r) {
//            });
//            return false;
//        }
//        else if ($("#txtCity")[0].value == "") {
//            jAlert("Please Enter Institution City", "Error Message", function (r) {
//            });
//            return false;
//        }
//        else if ($("#txtSscFrom")[0].value == "") {
//            jAlert("Please Enter School Name", "Error Message", function (r) {
//            });
//            return false;
//        }
//        else if ($("#txtSscYear")[0].value == "") {
//            jAlert("Please Enter PassOut Year", "Error Message", function (r) {
//            });
//            return false;
//        }


        else if ($("#ddlOccupation option:selected").val() == "0") {
            jAlert("Please Select Occupation", "Error Message", function (r) {
            });
            return false;
        }
//        else if ($("#txtAddress")[0].value == "") {
//            jAlert("Please Enter Address", "Error Message", function (r) {
//            });
//            return false;
//        }
//        else if ($("#txtEmployer")[0].value == "") {
//            jAlert("Please Enter Employer Name", "Error Message", function (r) {
//            });
//            return false;
//        }
//        else if ($("#ddlIncome option:selected").val() == "0") {
//            jAlert("Please Select Income", "Error Message", function (r) {
//            });
//            return false;
//        }
//        else if ($("#txtDepend")[0].value == "") {
//            jAlert("Please Enter No of Dependent", "Error Message", function (r) {
//            });
//            return false;
//        }


        else if ($("#txtMail")[0].value == "") {
                    jAlert("Please Enter Email ID", "Error Message", function (r) {
                    });
                    return false;
                }

        else if ($("#txtPhone")[0].value == "") {
            jAlert("Please Enter Phone No", "Error Message", function (r) {
            });
            return false;
        }
        //        else if ($("#txtMail")[0].value == "") {
        //            jAlert("Please Enter Email ID", "Error Message", function (r) {
        //            });
        //            return false;
        //        }


//        else if ($("#ddlAddressType option:selected").val() == "0") {
//            jAlert("Please Select Address Proof", "Error Message", function (r) {
//            });
//            return false;
//        }
//        else if ($("#FileAddressProof")[0].value == "") {
//            jAlert("Please Upload Address Proof", "Error Message", function (r) {
//            });
//            return false;
//        }
        

        fnSave(No);
    }


    function fnSave(No) {
        var List = [
        $("input[name='decesed']:checked").val(),   //0
        $("input[name='relation']:checked").val(),
        $("input[name='status']:checked").val(),
        $("#txtName")[0].value,     //3
        $("#txtLName")[0].value,
        $("#txtAge")[0].value,      //5
        

        $("#ddlQualification option:selected").text(),  //6
        $("#txtInsti")[0].value,
        $("#txtCity")[0].value,
        $("#txtSscFrom")[0].value,
        $("#txtSscYear")[0].value,  //10


        $("#ddlOccupation option:selected").text(), //11
        $("#txtAddress")[0].value,
        $("#txtEmployer")[0].value,
        $("#ddlIncome option:selected").text(),
        $("#txtDepend")[0].value,   //15


        $("#txtPhone")[0].value,    //16
        $("#txtMail")[0].value,


        $("#FileAadhar")[0].value,  //18
        $("#txtAadhar")[0].value,
        $("#ddlAddressType option:selected").val(),
        $("#FileAddressProof")[0].value, //21
         $("#FileAfileIdentityp")[0].value
        
        ]


        var jsonText = JSON.stringify({ ilist: List });

        $.ajax({
            type: "POST",
            data: jsonText,
            url: "FatherDetails.aspx/InsertFather",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                if (msg.d == "100") {
                    if (No == "100") {
                        jAlert("Details Added Successfully", "Message", function (r) {
                            window.location.replace('../login.aspx');
                        });
                        return false;
                    }
                    else {
                        jAlert("Details Added Successfully", "Message", function (r) {
                            window.location.replace('MotherDetails.aspx');
                        });
                        return false;
                    }
                }
                else {
                    jAlert("Details Already Exists. Contact Administrator", "Error Message", function (r) {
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



    //for image
    function fnImagesave(image, Type) {
        debugger;
        //var fileUpload = $("#fileApplicant").get(0);
        var fileUpload = $("#" + image.id).get(0);
        var imgpath = fileUpload;
        var img = imgpath.files[0].size;
        var imgsize = img / 1024;
        debugger;
        if (imgsize > 10) {
//            jAlert("Image size is too large please, select image size less than <b>10 kb</b>", "Warning Message", function () {
//                //$('#image_' + Id)[0].value = "";
//            });
            //            return false;



            if (Type == 'fatherphoto') {
                jAlert("Image size is too large please, select image size less than <b>10 kb</b>", "Warning Message", function () {
                    $("#fileIdentity").val("");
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
                if (Type == "Address") {
                    $('#FileAddressProof')[0].value = "../Uploads/" + file;
                }
                else if (Type == "Aadhar") {
                    $('#FileAadhar')[0].value = "../Uploads/" + file;
                }
                else if (Type == "fatherphoto") {
                    $('#FileAfileIdentityp')[0].value = "../Uploads/" + file;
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
            $("#ms1").hide();
            $("#ms2").hide();
            $("#ms3").show();
            document.getElementById("f1").innerHTML = "Father's Personal Details :";
            document.getElementById("f2").innerHTML = "Father's Educational Details :";
            document.getElementById("f3").innerHTML = "Father's Employment Details :";
            document.getElementById("f4").innerHTML = "Father's Contact  Details :";
            document.getElementById("f5").innerHTML = "Father's Documents Details :";
        }
        else {
            $("#ms1").show();
            $("#ms2").show();
            $("#ms3").hide();
            document.getElementById("f1").innerHTML = "Guardian's Personal Details :";
            document.getElementById("f2").innerHTML = "Guardian's Educational Details :";
            document.getElementById("f3").innerHTML = "Guardian's Employment Details :";
            document.getElementById("f4").innerHTML = "Guardian's Contact  Details :";
            document.getElementById("f5").innerHTML = "Guardian's Documents Details :";
           
        }

    }

</script>

<%--=====================================================================HTML===============================================================--%>


<input type="hidden" id="FileAadhar" />
<input type="hidden" id="FileAddressProof" />
<input type="hidden" id="FileAfileIdentityp" />

    <div id="Parent" style='width: 100%; padding: 10px;'>
        <div id='leftTab' style='width: 20%; float: left; padding: 20px;'>
            <table class="data-table" style="    margin-top: -9%;width: 100%; font-size: medium; font-weight: bold;
                height: 200px;" id="table2">
                <tr>
                    <td>
                        Applicant Details &nbsp; &#10004;
                    </td>
                </tr>
                <tr>
                    <td style="background-color: #80ff80;">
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
            <table class="data-table" border='0' style="width: 100%; font-weight: bold; background-color: W;"
                id="table3">
                <tr>
                    <th id="f1" colspan='6' style=" color:Blue; padding: 10px;">
                        Father's Personal Details :
                    </th>
                </tr>
                <tr  style="display:none;">
                    <td>
                        Father Deceased <span style="color: Red;">*</span>
                    </td>
                     <td>
                        <input type="radio" name="decesed" value="1" checked />No &nbsp;&nbsp;&nbsp;
                        <input type="radio" name="decesed" value="2" />Yes
                    </td>
                    <td>
                        Relation With Child <span style="color: Red;">*</span>
                    </td>
                     <td>
                        <input type="radio" name="relation" value="1"  onclick="fnradiopayment(this)" checked />Father &nbsp;&nbsp;&nbsp;
                        <input type="radio" name="relation" value="2"   onclick="fnradiopayment(this)"/>Guardian
                    </td>
                    <td id="ms1" colspan='1'>
                        Martial Status <span style="color: Red;">*</span>
                    </td>
                     <td id="ms2" colspan='1'>
                        <input type="radio" name="status" value="1" checked />Married &nbsp;&nbsp;&nbsp;
                        <input type="radio" name="status" value="2" />Single <%--(Widowed/Seperated)--%>
                    </td>
                    <td id="ms3" colspan="2"></td>
                </tr>
              
               
               
                <tr>
                    <td>
                        First Name <span style="color: Red;">*</span>
                    </td>
                    <td>
                       <input type="text" id="txtName" class="form-control input-sm" placeholder="First Name" onkeypress="return isCharacter(event);" />
                    </td>
                    <td>
                        SurName <span style="color: Red;">*</span>
                    </td>
                      <td>
                        <input type="text" id="txtLName" class="form-control input-sm" placeholder="Last Name" onkeypress="return isCharacter(event);" />
                    </td>
                      <td style=" display:none;">
                        Age <span style="color: Red;">*</span>
                    </td>
                     <td  style=" display:none;">
                       <input type="text" id="txtAge" class="form-control input-sm" placeholder="Age" onkeypress="return isNumberKey(event);" />
                    </td>
                    <td colspan="2"></td>
                </tr>
               
              
              
            </table>

            <table class="data-table" border='0' style=" display:none;width: 100%; font-weight: bold; background-color:white;"
                id="table4">
                <tr>
                    <th id="f2" colspan="6" style=" color:blue;padding: 10px;">
                        Father's Educational Details
                    </th>
                </tr>

                <tr>
                    <td>
                        Highest Qualification  <span style="color: Red;">*</span>
                    </td>
                   <td>
                        <select class="form-control input-sm" id='ddlQualification'>
                            <option value="0">--Select--</option>
                        </select>
                    </td>
                          <td colspan="1">
                        Name Of Institute
                    </td>
                     <td colspan="3">
                        <input type="text" id="txtInsti" class="form-control input-sm" placeholder="Institute Name" <%--onkeypress="return isCharacter(event);" --%>/>
                    </td>
                </tr>


              


                <tr style=" display:none;">
                   <td>
                        Institute City 
                    </td>
                     <td>
                        <input type="text" id="txtCity" class="form-control input-sm" placeholder="Institute City" onkeypress="return isCharacter(event);" />
                    </td>
                    <td>
                       School Name
                    </td>
                    <td>
                        <input type="text" id="txtSscFrom" class="form-control input-sm" placeholder="School Name" />
                    </td>
                    <td>
                       School Completing
                    </td>
                     <td>
                        <input type="text" id="txtSscYear" class="form-control input-sm" placeholder="YYYY" maxlength='4' onkeypress="return isNumberKey(event);"  />
                    </td>
                </tr>
             
            </table>
           
            <table class="data-table" border='0' style="width: 100%; font-weight: bold; background-color: White"
                id="table5">
             <%--   <tr>
                    <th id="f3" colspan='6' style=" color: Blue; padding: 10px;">
                        Father's Employment Details :
                    </th>
                </tr>--%>


                <tr >
                 <td>
                        Occupation <span style="color: Red;">*</span>
                    </td>
                    <td>
                        <select class="form-control input-sm" id='ddlOccupation'  onchange="CheckOccupation();">
                            <option value="0">--Select--</option>
                        </select>
                    </td>

                     <td>
                        Annual Income <%--<span style="color: Red;">*</span>--%>
                    </td>
                     <td>
                        <select class="form-control input-sm" id='ddlIncome'>
                            <option value="0">--Select--</option>
                        </select>
                    </td>


                  <td colspan="2" style=" display:none;">
                        Employer's Name/Business Name <%--<span style="color: Red;">*</span>--%>
                    </td>
                     <td colspan="2" style=" display:none;">
                        <input type="text" id="txtEmployer" class="form-control input-sm" placeholder="Employer's Name" />
                    </td>
                </tr>

                
                <tr>
                    <td>
                        Mobile No <span style="color: Red;">*</span>
                    </td>
                     <td>
                        <input type="text" id="txtPhone" class="form-control input-sm" placeholder="Mobile No" maxlength="10" onkeypress="return isNumberKey(event);"  />
                    </td>
                    <td>
                        Email ID <span style="color: Red;">*</span>
                    </td>
                     <td>
                        <input type="text" id="txtMail" class="form-control input-sm" placeholder="Email ID" />
                    </td>
                </tr>



                <tr  style=" display:none;">
                   
                    <td>
                        Office Address <%--<span style="color: Red;">*</span>--%>
                    </td>
                    <td colspan="5">
                     <textarea rows='2' class="form-control input-sm" placeholder="Office Address" id="txtAddress"></textarea>
                    </td>
                    
                </tr>
              
                
                <tr  style=" display:none;">
                   
                    <td>
                        No of Dependants<%-- <span style="color: Red;">*</span>--%>
                    </td>
                       <td>
                        <input type="text" id="txtDepend" class="form-control input-sm" placeholder="No of Dependants" maxlength="2" onkeypress="return isNumberKey(event);" />
                    </td>
                    <td colspan="2"></td>
                </tr>
              
            </table>

            <table class="data-table" border='0' style=" display:none; width: 100%; font-weight: bold; background-color: White"
                id="table6">
                <tr>
                    <th id="f4" colspan='6' style=" color:Blue; padding: 10px;">
                        Father's Contact Details :
                    </th>
                </tr>


             
            </table>

            <table class="data-table" border='0' style=" width: 100%; font-weight: bold; background-color: white;"
                id="table7">
                <tr>
                    <th id="f5" colspan='6' style=" color: Blue; padding: 10px;">
                        Father's Documents <span style="    color: Red;">(Upload only jpg,jpeg files,max size allowed is 10KB)</span> 
                    </th>
                </tr>
                <tr>


                <td style="display:none;">
                        Aadhar Card Number
                    </td>
                       <td style="display:none;">
                        <input type="text" id="txtAadhar" class="form-control input-sm" placeholder="Aadhar Card Number" maxlength="12" onkeypress="return isNumberKey(event);" />
                    </td>
                    <td style=" display:none;">
                        Aadhar Card
                    </td>
                     <td style=" display:none;">
                        <input type='file' id='file1' onchange="fnImagesave(this,'Aadhar')" />
                    </td>

                    <td>Father Photo<span style="color: Red;">*</span></td>
                    <td>
                        <input type='file' id='fileIdentity'  onchange="fnImagesave(this,'fatherphoto')"/>
                    </td>
                    
                </tr>
              
                <tr style="display:none;">
                    <td>
                        Address Proof <span style="color: Red;">*</span>
                    </td>
                      <td>
                        <select class="form-control input-sm" id='ddlAddressType'>
                            <option value="0">--Select--</option>
                            <option value="Passport">Passport</option>
                            <option value="Voter ID">Voter ID</option>
                            <option value="Driving Licence">Driving Licence</option>
                            <option value="Electricity Bill">Electricity Bill</option>
                        </select>
                    </td>
                    <td>
                        Address Proof Document <span style="color: Red;">*</span>
                    </td>
                     <td>
                        <input type='file' id='fileAddress' onchange="fnImagesave(this,'Address')" />
                    </td>
                </tr>
               
                <tr style="display:none;">
                    <td>
                        Identity Proof <span style="color: Red;">*</span>
                    </td>
                    <td>
                        Identity Proof Document <span style="color: Red;">*</span>
                    </td>
                </tr>
                <tr style=" display:none;" >
                    <td style=" display:none;">
                        <select class="form-control input-sm" id='ddlIdentity' onchange="fnImagesave(this,'Identity')">
                            <option value="0">--Select--</option>
                        </select>
                    </td>
                    
                </tr>
            </table>
            <div style='margin-left: 30%;'>

              <input type='button' style='background-color: blue; width: 25%; float: left; color: White;'
                    class="form-control input-sm" value='Save & Proceed' onclick='fnCheck(200);' />

                <input type='button' style=' margin-left: 10px;background-color: Green; width: 25%; float: left; color: White;'
                    class="form-control input-sm" value='Save & Log Out' onclick='fnCheck(100);' />

              
            </div>
        </div>
     <%--   <div id='rightTab' style='width: 25%; float: left; padding: 20px;'>
            <table class="data-table" style="width: 100%; font-size: 11pt; font-weight: bold;"
                id="table1">
                <tr>
                    <td style="color: Green;" height="70">
                        HELP SECTION
                    </td>
                </tr>
                <tr>
                    <td style="color: Green;">
                        In this page you will have to fill the information about the Father of the child. 
                        Fields which are marked with asteric <span style="color: Red;">
                            *</span> are compulsory fields.
                        <br />
                        <br />
                        <span style="color: Blue;">इस पेज में आपको बच्चे के पिता के बारे में जानकारी भरनी होगी। तारांकन के साथ चिह्नित फ़ील्ड 
                        अनिवार्य फ़ील्ड हैं।</span>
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
                    <h4 class="modal-title">
                       Instructions</h4>
                </div>
                <div class="modal-body">
                   <p>One Passport size photo of the Student, Father and Mother. (Size not more than 100 KB)</p><br />
                       <p>Scanned copy of Signature of the Student. (not more than 100 KB)</p><br />
                       <p>Scanned copy of Student's Aadhar Card - Front and Copy.</p><br />
                       <p>Scanned copy of last pass exam result.</p><br />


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

