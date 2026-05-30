<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="ApplicantRegistration.aspx.cs" Inherits="HR_ApplicantRegistration" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
 <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
   <%-- <link href="../Content/css/JAlertUI.css" rel="stylesheet" type="text/css" />--%>
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <%--   <link href="//ajax.googleapis.com/ajax/libs/jqueryui/1.11.1/themes/ui-darkness/jquery-ui.min.css" rel="stylesheet">--%>
    <style type="text/css">
        .style1
        {
            width: 18%;
        }
        .style2
        {
            text-transform: uppercase;
            width: 10%;
            }
        .style3
        {
            position: relative;
            min-height: 1px;
            float: left;
            text-transform: uppercase;
            width: 18%;
            padding-left: 15px;
            padding-right: 15px;
            margin-left: 20px;
        }
        
        .ui-menu
        {
            list-style: none;
            padding: 2px;
            margin: 0;
            display: block;
            float: left;
        }
        .ui-menu .ui-menu
        {
            margin-top: -3px;
        }
        .ui-menu .ui-menu-item
        {
            margin: 0;
            padding: 0;
            zoom: 1;
            float: left;
            clear: left;
            width: 100%;
        }
        .ui-menu .ui-menu-item a
        {
            text-decoration: none;
            display: block;
            padding: .2em .4em;
            line-height: 1.5;
            zoom: 1;
        }
        .ui-menu .ui-menu-item a.ui-state-hover, .ui-menu .ui-menu-item a.ui-state-active
        {
            font-weight: normal;
            margin: -1px;
        }
          .data-table
        {
            font-family:Book Antiqua;
        }
   
      .table table-condensed
        {
            font-family:Book Antiqua;
        }

.table table-bordered
{
            font-family:Book Antiqua;
        }
    </style>
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript">
        $(document).ready(function () {
            debugger; 
            $("#hiddendemo").hide();
            //            var elementName = $('.pageHead').val();
            //            $('#pageHead').text(elementName).attr("href", "../MENUS/HRMenu.aspx");
            //            $('#subHead').text('INTERVIEW');
            $("#txtDateofBirth").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });


            //----------------------------------------------------

            $("#Text1").mask("9?9.99").blur(function () {
                var rg = /\.+\d/g;
                if (!rg.test(this.value)) {
                    this.value = this.value.split('.')[0];
                }                                       
            });


            $("#Text2").mask("9?9.99").blur(function () {
                var rg = /\.+\d/g;
                if (!rg.test(this.value)) {
                    this.value = this.value.split('.')[0];
                }
            });

            $("#Text3").mask("9?9.99").blur(function () {
                var rg = /\.+\d/g;
                if (!rg.test(this.value)) {
                    this.value = this.value.split('.')[0];
                }
            });

            $("#Text4").mask("9?9.99").blur(function () {
                var rg = /\.+\d/g;
                if (!rg.test(this.value)) {
                    this.value = this.value.split('.')[0];
                }
            });

            $("#txtHSC").mask("9?9.99").blur(function () {
                var rg = /\.+\d/g;
                if (!rg.test(this.value)) {
                    this.value = this.value.split('.')[0];
                }
            });
            //----------------------------------------------------

            
            //$("#Text1").mask("99.99", { placeholder: '__.__' });

//            $("#Text2").mask("99.99", { placeholder: '__.__' });

//            $("#Text4").mask("99.99", { placeholder: '__.__' });

//            $("#Text3").mask("99.99", { placeholder: '__.__' });

            //$("#txtHSC").mask("99.99", { placeholder: '__.__' });

            $('#txtdate')[0].value = fngetDate();

            $("#txtdate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

            $("#txtdate").click(function () {
                return validateDate($("#txtdate")[0].value, "#txtdate");
            });
            $("#txtdate").blur(function () {

                if ($("#txtdate")[0].value != "")
                    return validateDate($("#txtdate")[0].value, "#txtdate");
                else
                    $("#txtdate").focus();
            });
            $("#ddlPost").append("<option value='0'>--SELECT--</option>");

            $("#ddlDept").append("<option value='0'>----SELECT----</option>");

            $("#rbtAddition").attr("selected", true);
            $("#rbtUpdation").attr("selected", false);
            $("#txtName").focus();

            $("#txtDateofBirth").blur(function () {
                //return validateDate($("#txtdate")[0].value, "#txtdate");
                getAge(this);
            });

            if ($("#rbtAddition").is(":checked")) {
                //                window.location.reload();
                $('#txtoutof').attr('disabled', 'disabled');
                //                $("#txtoutof").hide();
                $("#btnUpdate").hide();
                $("#btnSubmit").show();
                $("#txtbankname").focus();
                $("#tableUpdate").hide();
                $("#tableAdd").show();
                
            }
            else {
                $('#txtoutof').prop('disabled', false);
                $("#btnUpdate").show();
                $("#btnSubmit").hide();
                //                $("#txtoutof").show();
                $("#tableUpdate").show();
                $("#tableAdd").hide();
            }

            //            $("#txtPost").on("keyup", function () {
            //                if ($('#txtPost')[0].value != "") {
            //                    if ($('#txtPost')[0].value.length >= 1) {
            //                        GetPostAutocomplete($("#txtPost"));
            //                    }
            //                }
            //            });

            $("#rbtAddition").on("click", function () {

                if ($("#rbtAddition").is(":checked")) {
                    $("#btnUpdate").hide();
                    $("#btnSubmit").show();
                    $("#txtbankname").focus();
                    $("#hiddendemo").hide();
                    $("#tableUpdate").hide();
                    $("#tableAdd").show();
                    window.location.reload();
                }

                else {
                    $("#btnUpdate").show();
                    $("#btnSubmit").hide();
                    $("#txtbankname").focus();
                    $("#tableUpdate").show();
                    $("#tableAdd").hide();
                }
            });

            $("#rbtUpdation").on("click", function () {
                if ($("#rbtUpdation").is(":checked")) {
                    $("#btnUpdate").show();
                    $("#btnSubmit").hide();
                    $("#tableUpdate").show();
                    $("#tableAdd").hide();

                    DisplayHRInformation();

                }
                else {
                    $("#btnUpdate").hide();
                    $("#btnSubmit").show();
                    $("#txtbankname").focus();
                    $("#tableUpdate").hide();
                    $("#tableAdd").show();
                }
            });


            $("#btnSubmit").click(function () {
                debugger;

                if ($("#txtdate").val() == "" || $("#txtdate").val().toLowerCase() == "dd/mm/yyyy") {
                    jAlert('Enter Application date', 'Information Message', function (r) {
                        $("#txtdate").focus();
                    });
                    return;
                }

                else if ($("#txtName").val() == "") {
                    jAlert('Enter candidate Name.', 'Information Message', function (r) {
                        $("#txtName").focus();
                    });
                    return;
                }
                else if ($("#ddlMaritalStatus").val() == "0") {
                    jAlert('Please select Marital Status', 'Information Message', function (r) {
                        $("#ddlMaritalStatus").focus();
                    });
                    return;
                }
                else if ($("#txtDateofBirth").val() == "" || $("#txtDateofBirth").val().toLowerCase() == "dd/mm/yyyy") {
                    jAlert('Enter Date of Birth', 'Information Message', function (r) {
                        $("#txtDateofBirth").focus();
                    });
                    return;
                }
                else if ($("#txtAddress").val() == "") {
                    jAlert('Enter Address.', 'Information Message', function (r) {
                        $("#txtAddress").focus();
                    });
                    return;
                }
                
                else if ($("#txtstation").val() == "") {
                    jAlert('Enter Station.', 'Information Message', function (r) {
                        $("#txtstation").focus();
                    });
                    return;
                }

                else if ($("#ddlDept").val() == "0") {
                    jAlert('Please Specify Department', 'Information Message', function (r) {
                        $("#ddlDept").focus();
                    });
                    return;
                }
                else if ($("#txtPost").val() == "") {
                    jAlert('Please select post', 'Information Message', function (r) {
                        $("#txtPost").focus();
                    });
                    return;
                }
                else if ($("#ddlPost").val() == "0") {
                    jAlert('Please select Designation', 'Information Message', function (r) {
                        $("#ddlPost").focus();
                    });
                    return;
                }

                else if ($("#ddlappointmentmode").val() == "0") {
                    jAlert('Please select Nature of Apointment', 'Information Message', function (r) {
                        $("#ddlappointmentmode").focus();
                    });
                    return;
                }
                else if ($("#txtContact").val() == "") {
                    jAlert('Enter Contact Number', 'Information Message', function (r) {
                        $("#txtContact").focus();
                    });
                    return;
                }

                //                else if ($("#txtContact1").val() == "") {
                //                    jAlert('Enter Contact Number', 'Error Message', function (r) {
                //                        $("#txtContact1").focus();
                //                    });
                //                    return;
                //                }

                //                else if ($("#txtContact2").val() == "") {
                //                    jAlert('Enter Contact Number', 'Error Message', function (r) {
                //                        $("#txtContact2").focus();
                //                    });
                //                    return;
                //                }


                else if ($("#ddlGender").val() == "0") {
                    jAlert('Please select Gender', 'Information Message', function (r) {
                        $("#ddlGender").focus();
                    });
                    return;

                }

                else if ($("#txtEmail").val() == "") {
                    jAlert('Please Enter Email Id', 'Information Message', function (r) {
                        $("#txtEmail").focus();
                    });
                    return;
                }
                //                else if ($("#ddlTeach").val() == "0") {
                //                    jAlert('Please Specify Staff Type', 'Error Message', function (r) {
                //                        $("#ddlTeach").focus();
                //                    });
                //                    return;
                //                }
                


                //                else if ($("#txtEmail").val() == "") {
                //                    jAlert('Please enter email_id', 'Error Message', function (r) {
                //                        $("#txtEmail").focus();
                //                    });
                //                    return;
                //                }

                
                //                else if ($("#txtExperience").val() == "") {
                //                    jAlert('Enter experience.\n\'0\' (zero) for fresher.', 'Error Message', function (r) {
                //                        $("#txtExperience").focus();
                //                    });
                //                    return;
                //                }
                //                else if ($("#txtEducation").val() == "") {
                //                    jAlert('Enter the Education.', 'Error Message', function (r) {
                //                        $("#txtEducation").focus();
                //                    });
                //                    return;
                //                }
                //                
                
                else if ($("#ddlTeach").val() == "0") {
                    jAlert('Please select Staff Type', 'Information Message', function (r) {
                        $("#ddlTeach").focus();
                    });
                    return;
                }
                else if ($("#Select1").val() == "0") {
                    jAlert('Please select Medium', 'Information Message', function (r) {
                        $("#Select1").focus();
                    });
                    return;
                }
                
                
                else {


                    var Name = $('#txtName')[0].value;

                    //                                     Name = Name.replace("'", "''");






                    debugger;
                    $.ajax({
                        type: "POST",
                        url: "ApplicantRegistration.aspx/NewInterviewDetails",
                        data: "{Interview_Date: '" + $("#txtdate").val() + "', Name: '" + Name.toString() + "',Address: '" + $("#txtAddress").val() + "', ContactNo: '" + $("#txtContact").val() + "' , Email: '" + $("#txtEmail").val() + "' ,  Reference: '" + $("#txtReference").val() + "',Post: '" + $("#ddlPost option:selected").text() + "',Experience: '" + $("#txtExperience").val() + "',Education: '" + $("#txtEducation").val() + "',  Remark: '" + $("#txtRemark").val() + "',Gender: '" + $("#ddlGender").val() + "', MarritalStatus: '" + $("#ddlMaritalStatus").val() + "',val:'" + $('input[name=Chknewupdate]:checked').val() + "',apointmentmode:'" + $("#ddlappointmentmode option:selected").text() + "',StaffType: '" + $("#ddlTeach option:selected").val() + "',Dept: '" + $("#ddlDept option:selected").text() + "', ContactNo1: '" + $("#txtContact1").val() + "', ContactNo2: '" + $("#txtContact2").val() + "', SSC: '" + $("#Select1").val() + "',SSCPER: '" + $("#Text1").val() + "',GRADUATION: '" + $("#Text5").val() + "',GRADPER: '" + $("#Text2").val() + "',POSRGRADUATION: '" + $("#Text6").val() + "',GRADPOSTGRAD: '" + $("#Text3").val() + "',SPECIALIZATION: '" + $("#Text7").val() + "',GRADSPEC: '" + $("#Text4").val() + "', DOB: '" + $("#txtDateofBirth").val() + "', Age: " + $("#txtage").val() + " , station: '" + $("#txtstation").val() + "',HSC: '" + $("#txtHSC").val() + "',HSCper: '" + $("#Text8").val() + "', outof: " + $("#txtoutof").val() + ", BloodGroup: '" + $("#ddlBloodGroup option:selected").text() + "'}",

                        //   data: "{Interview_Date: '" + $("#txtdate").val() + "', Name: '" + $("#txtName").text() + "',Address: '" + $("#txtAddress").val() + "', ContactNo: '" + $("#txtContact").val() + "' , Email: '" + $("#txtEmail").val() + "' ,  Reference: '" + $("#txtReference").val() + "',Post: '" + $("#ddlPost option:selected").text() + "',Experience: '" + $("#txtExperience").val() + "',Education: '" + $("#txtEducation").val() + "',  Remark: '" + $("#txtRemark").val() + "',Gender: '" + $("#ddlGender").val() + "', MarritalStatus: '" + $("#ddlMaritalStatus").val() + "',val:'" + $('input[name=Chknewupdate]:checked').val() + "',apointmentmode:'" + $("#ddlappointmentmode option:selected").text() + "',StaffType: '" + $("#ddlTeach option:selected").val() + "',Dept: '" + $("#ddlDept option:selected").text() + "', ContactNo1: '" + $("#txtContact1").val() + "', ContactNo2: '" + $("#txtContact2").val() + "', SSC: '" + $("#Select1").val() + "',SSCPER: '" + $("#Text1").val() + "',GRADUATION: '" + $("#Text5").val() + "',GRADPER: '" + $("#Text2").val() + "',POSRGRADUATION: '" + $("#Text6").val() + "',GRADPOSTGRAD: '" + $("#Text3").val() + "',SPECIALIZATION: '" + $("#Text7").val() + "',GRADSPEC: '" + $("#Text4").val() + "', DOB: '" + $("#txtDateofBirth").val() + "', Age: " + $("#txtage").val() + " , station: '" + $("#txtstation").val() + "',HSC: '" + $("#txtHSC").val() + "',HSCper: '" + $("#Text8").val() + "', outof: " + $("#txtoutof").val() + " }",


                        //  data: "{Interview_Date: '" + $("#txtdate").val() + "', Name: '" + Name + "',Address: '" + $("#txtAddress").val() + "', ContactNo: '" + $("#txtContact").val() + "' , Email: '" + $("#txtEmail").val() + "' ,  Reference: '" + $("#txtReference").val() + "',Post: '" + $("#ddlPost option:selected").text() + "',Experience: '" + $("#txtExperience").val() + "',Education: '" + $("#txtEducation").val() + "',  Remark: '" + $("#txtRemark").val() + "',Gender: '" + $("#ddlGender").val() + "', MarritalStatus: '" + $("#ddlMaritalStatus").val() + "',val:'" + $('input[name=Chknewupdate]:checked').val() + "',apointmentmode:'" + $("#ddlappointmentmode option:selected").text() + "',StaffType: '" + $("#ddlTeach option:selected").val() + "',Dept: '" + $("#ddlDept option:selected").text() + "', ContactNo1: '" + $("#txtContact1").val() + "', ContactNo2: '" + $("#txtContact2").val() + "', SSC: '" + $("#Select1").val() + "',SSCPER: '" + $("#Text1").val() + "',GRADUATION: '" + $("#Text5").val() + "',GRADPER: '" + $("#Text2").val() + "',POSRGRADUATION: '" + $("#Text6").val() + "',GRADPOSTGRAD: '" + $("#Text3").val() + "',SPECIALIZATION: '" + $("#Text7").val() + "',GRADSPEC: '" + $("#Text4").val() + "', DOB: '" + $("#txtDateofBirth").val() + "', Age: " + $("#txtage").val() + " , station: '" + $("#txtstation").val() + "',HSC: '" + $("#txtHSC").val() + "',HSCper: '" + $("#Text8").val() + "', outof: " + $("#txtoutof").val() + " }",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {

                            if (msg.d == "-1") {
                                jAlert('HR Interview Details already exists', 'Information Message', function (r) {

                                });
                                return;
                            }
                            else if (msg.d == "-100") {
                                jAlert('Error Occured Please Try Again', 'Error Message', function (r) {
                                    window.location.reload();
                                });
                                return;
                            }
                            else {
                                jAlert('Applicant Details Added', 'Information Message', function (r) {
                                    $("#txtName").attr("disabled", true);
                                    $("#TxtApplicantId")[0].value = msg.d;
                                    Clear(); window.location.reload();
                                });
                                return;
                            }
                        },
                        error: function () {
                            jAlert('Loading Error', 'Error Message', function (r) {
                                // $('#txtbatchcode').focus(); window.location.reload();
                            });
                        }
                    });
                }
            });

            $("#btnUpdate").click(function () {
                debugger;
                $.ajax({
                    type: "POST",
                    url: "ApplicantRegistration.aspx/UpdateHRInterview",
                    data: "{Interview_Date: '" + $("#txtdate").val() + "', Name: '" + $("#txtName").val() + "',Address: '" + $("#txtAddress").val() + "', ContactNo: '" + $("#txtContact").val() + "' , Email: '" + $("#txtEmail").val() + "' ,  Reference: '" + $("#txtReference").val() + "',Post: '" + $("#ddlPost option:selected").text() + "',Experience: '" + $("#txtExperience").val() + "',Education: '" + $("#txtEducation").val() + "',  Remark: '" + $("#txtRemark").val() + "',Gender: '" + $("#ddlGender").val() + "', MarritalStatus: '" + $("#ddlMaritalStatus").val() + "', val:'" + $('input[name=Chknewupdate]:checked').val() + "', Id: '" + $("#txtid").val() + "',apointmentmode:'" + $("#ddlappointmentmode option:selected").text() + "',StaffType: '" + $("#ddlTeach option:selected").text() + "',Dept: '" + $("#ddlDept option:selected").text() + "', ContactNo1: '" + $("#txtContact1").val() + "', ContactNo2: '" + $("#txtContact2").val() + "', SSC: '" + $("#Select1").val() + "',SSCPER: '" + $("#Text1").val() + "',GRADUATION: '" + $("#Text5").val() + "',GRADPER: '" + $("#Text2").val() + "',POSRGRADUATION: '" + $("#Text6").val() + "',GRADPOSTGRAD: '" + $("#Text3").val() + "',SPECIALIZATION: '" + $("#Text7").val() + "',GRADSPEC: '" + $("#Text4").val() + "', DOB: '" + $("#txtDateofBirth").val() + "', Age: " + $("#txtage").val() + ", station: '" + $("#txtstation").val() + "', HSC: '" + $("#txtHSC").val() + "', HSCper: '" + $("#Text8").val() + "',outof: " + $("#txtoutof").val() + ",BloodGroup: '" + $("#ddlBloodGroup option:selected").text() + "'}",

                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {

                        if (msg.d == "-1") {
                            jAlert('HR details already exists', 'Information Message', function (r) {
                                $('#txtName').focus();
                                window.location.reload();
                            });
                            return;
                        }
                        else {
                            jAlert('HR Details updated', 'Information Message', function (r) {
                                Clear(); window.location.reload();
                            });
                            return;
                        }
                    },
                    error: function (msg) {
                        jAlert('HR Details not updated', 'Information Message', function (r) {
                            $('#txtName').focus(); window.location.reload();
                        });
                    }
                });
            });


        });



        function EditHR(Id) {
            debugger;
            jConfirm('Edit?', 'Confirm Action', function (r) {
                if (r) {
                    EditHR2(Id);
                }
            });
        }
        function EditHR2(Id) {
            debugger;
            $("#rbtUpdation").attr("checked", true);
            $("#tableAdd").show();
            $("#tableUpdate").hide();
            $("#txtdate").attr("disabled", true);
            $("#btnsubmit").val('Update');
            EditHR3(Id);
        }

        function DeleteHR(Id) {
            debugger;
            jConfirm('Delete?', 'Confirm Action', function (r) {
                if (r) {
                    DeleteHR2(Id);
                }
            });
        }

        function getAge(control) {
            debugger;
            var dte = control.value.split('/');
            var dtnow = new Date();
            var currentyear = dtnow.getFullYear();
            var age = parseFloat(currentyear) - parseFloat(dte[2]);
            if (control.value.split('/').length < 3 ) {
                $("#txtage")[0].value = 0;
            }
            else {
                $("#txtage")[0].value = age;
            }
            
        }

        function GetPostAutocomplete(control) {
            if ($(control)[0].value != "") {
                $.ajax({
                    type: "POST",
                    url: "ApplicantRegistration.aspx/GetPostAutocomplete",
                    data: "{PostName:'" + $(control)[0].value + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        $(control).autocomplete({ source: msg.d, selectFirst: true,
                            select: function (event, ui) {
                                var loc_array = ui.item.value.split('|');
                                $(control)[0].value = LTrim(RTrim(loc_array[0]));
                                return false;
                            }
                        });
                    },
                    error: function (msg) {
                        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                            control.focus();
                        });
                        return;
                    }
                });
            }
        }

        function EditHR3(Id) {
            // string str=msg.d[0].Post;
            debugger;
            $.ajax({
                type: "POST",
                data: "{Id: '" + Id + "'}",
                url: "ApplicantRegistration.aspx/EditHR2",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;

                    $("#txtdate").val(JSON.parse(msg.d)[0].Interview_Date);
                    $("#txtName").val(JSON.parse(msg.d)[0].Name);
                    $("#txtAddress").val(JSON.parse(msg.d)[0].Address);
                    $("#txtContact").val(JSON.parse(msg.d)[0].ContactNo);
                    $("#ddlGender").val(JSON.parse(msg.d)[0].Gender);
                    $("#txtEmail").val(JSON.parse(msg.d)[0].Email);
                    $("#txtReference").val(JSON.parse(msg.d)[0].Reference);
                    $("#txtPost").val(JSON.parse(msg.d)[0].Post);
                    $("#txtExperience").val(JSON.parse(msg.d)[0].Experience);
                    $("#txtEducation").val(JSON.parse(msg.d)[0].Education);
                    $("#txtRemark").val(JSON.parse(msg.d)[0].Remark);
                    $("#ddlMaritalStatus").val(JSON.parse(msg.d)[0].MarritalStatus);
                    $("#txtid").val(JSON.parse(msg.d)[0].Id);
                    $('#hiddenCode').val(JSON.parse(msg.d)[0].Id);
                    $("#txtContact1").val(JSON.parse(msg.d)[0].ContactNo1);
                    $("#txtContact2").val(JSON.parse(msg.d)[0].ContactNo2);
                    debugger;
                    $("#Select1").val(JSON.parse(msg.d)[0].SSC);
                    var a = "", b = "", c = "",d="";
                    a=JSON.parse(msg.d)[0].SSCPER;
                    b=JSON.parse(msg.d)[0].GRADPER;
                    c = JSON.parse(msg.d)[0].GRADPOSTGRAD;
                    d = JSON.parse(msg.d)[0].GRADSPEC;

                    $("#Text1").val(a);
                    $("#txtHSC").val(JSON.parse(msg.d)[0].hsc);
                    $("#Text8").val(JSON.parse(msg.d)[0].hscdesc);
                    $("#Text5").val(JSON.parse(msg.d)[0].GRADUATION);
                    $("#Text2").val(b);
                    $("#Text6").val(JSON.parse(msg.d)[0].POSRGRADUATION);
                    $("#Text3").val(c);
                    $("#Text7").val(JSON.parse(msg.d)[0].SPECIALIZATION);
                    $("#Text4").val(d);
                    $("#txtDateofBirth").val(JSON.parse(msg.d)[0].DOB);
                    $("#txtage").val(JSON.parse(msg.d)[0].Age);
                    $("#txtstation").val(JSON.parse(msg.d)[0].station);
                    $("#txtoutof").val(JSON.parse(msg.d)[0].outof);

                    $("#txtoutof").attr("disabled", false);

                    // $('#ddlPost').children('option').remove();
                    $("#ddlPost").empty();
                    $("#ddlPost").append("<option value='NA'>" + (JSON.parse(msg.d)[0].Post) + "</option>").attr("selected", "selected");
                    GetPostList();

                    //For Staff TYpe

                    $("#ddlTeach").empty();
                    $("#ddlTeach").append("<option value='NA'>" + (JSON.parse(msg.d)[0].StaffType) + "</option>").attr("selected", "selected");
                    $("#ddlTeach").append("<option value='NA'>TEACHING</option>").attr("selected", "selected");
                    $("#ddlTeach").append("<option value='NA'>NON-TEACHING</option>").attr("selected", "selected");


                    $("#ddlDept").empty();
                    $("#ddlDept").append("<option value='NA'>" + (JSON.parse(msg.d)[0].Department) + "</option>").attr("selected", "selected");
                    GetDepartment();

                    $('#ddlappointmentmode').children('option').remove();
                    $("#ddlappointmentmode").append("<option>" + (JSON.parse(msg.d)[0].Appointmentmode) + "</option>").attr("disabled", "disabled");

                    $("#ddlBloodGroup").empty();
                    $("#ddlBloodGroup").append("<option value='" + (JSON.parse(msg.d)[0].BloodGroup) + "'>" + (JSON.parse(msg.d)[0].BloodGroup) + "</option>").attr("selected", "selected");                    
                    Fntblbloodgroup();
                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        }

        function DeleteHR2(Id) {
            // string str=msg.d[0].Post;
            debugger;
            $.ajax({
                type: "POST",
                data: "{Id: '" + Id + "'}",
                url: "ApplicantRegistration.aspx/DeleteHR2",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    window.location.reload();

                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        }


        function DisplayHRInformation() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "ApplicantRegistration.aspx/DisplayHRInformation",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $("#tableUpdate").find("tbody").empty();
                    var data = JSON.parse(msg.d);
                    $.each(data, function (index, obj) {

                      //  $("#tableUpdate").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td align='left'>" + obj.Id + "</td> <td align='left'>" + obj.Name + "</td> <td>" + obj.ContactNo + " </td><td>" + obj.Department + "</td><td>" + obj.Post + "</td><td>" + obj.GRADUATION + " - " + obj.GRADPER + "</td><td>" + obj.POSRGRADUATION + " - " + obj.GRADPOSTGRAD + "</td><td>" + obj.SPECIALIZATION + " - " + obj.GRADSPEC + "</td><td><a href='javascript:void(0);' style='text-decoration: none;' onclick=EditHR('" + obj.Id + "') class='btn btn-info btn-xs'>Edit<span class='glyphicon glyphicon-edit'></span></a></td> <td> <a href='javascript:void(0);' style='text-decoration: none;' onclick=DeleteHR('" + obj.Id + "') class='btn btn-info btn-xs'>Delete<span class='glyphicon glyphicon-edit'></span></a>&nbsp; </td></tr>");

                        $("#tableUpdate").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td align='left'>" + obj.Interview_Date + "</td><td align='left'>" + obj.Id + "</td>  <td align='left'>" + obj.Name + "</td> <td>" + obj.ContactNo + " </td><td>" + obj.Gender + " </td><td>" + obj.Department + "</td><td>" + obj.Post + "</td><td><a href='javascript:void(0);' style='text-decoration: none;' onclick=EditHR('" + obj.Id + "') class='btn btn-info btn-xs'>Edit<span class='glyphicon glyphicon-edit'></span></a></td> <td> <a href='javascript:void(0);' style='text-decoration: none;' onclick=DeleteHR('" + obj.Id + "') class='btn btn-info btn-xs'>Delete<span class='glyphicon glyphicon-edit'></span></a>&nbsp; </td></tr>");

                    });
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;

                }
            });
        }




        function Clear() {
            $("#txtdate").val('');
            $("#txtName").val('');
            $("#txtAddress").val('');
            $("#txtContact").val('');
            $("#ddlGender").val('');
            $("#txtEmail").val('');
            $("#txtReference").val('');
            $("#txtExperience").val('');
            $("#txtEducation").val('');
            $("#isSelected").val('');
            $("#ddlMaritalStatus").val('');
            $("#txtPost").val('');
            $("#txtRemark").val('');
            $("#txtContact1").val('');
            $("#txtContact2").val('');
            $("#Select1").val('');
            $("#Text1").val('');
            $("#Text5").val('');
            $("#Text2").val('');
            $("#Text6").val('');
            $("#Text3").val('');
            $("#Text7").val('');
            $("#Text4").val('');
            $("#txtDateofBirth").val('');
            $("#txtage").val('');
            $("#ddlTeach").val('');
            $("#ddlDept").val('');
            $("#txtstation").val('');
            $("#txtoutof").val('');
        }

        function validatecontact(control) {
            debugger;
            var len = control.value.length;
            if (len != '10') {
                jAlert('Contact No is invalid', 'Information Message', function (r) {
                    $("#txtContact").focus();
                });
            }
        }

        function GetPostList() {
            $.ajax({
                type: "POST",
                data: "{}",
                url: "ApplicantRegistration.aspx/GetPostList",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    //   $("#ddlPost").empty();
                    // $("#ddlPost").append("<option value='0'>--SELECT--</option>");
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        $("#ddlPost").append("<option value='" + obj.GroupID + "'>" + obj.Designation + "</option>");
                    });
                },
                error: function (msg) {
                    jAlert('Post cannot be added. Try again.', 'Information Message', function (r) {
                    });
                }
            });
        }

        function GetDepartment() {
            $.ajax({
                type: "POST",
                data: "{}",
                url: "ApplicantRegistration.aspx/GetDepartment",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    $.each(JSON.parse(msg.d), function (index, obj) {
                        $("#ddlDept").append("<option value='" + obj.Department + "'>" + obj.Department + "</option>");
                    });
                },
                error: function (msg) {
                    jAlert('Post cannot be added. Try again.', 'Information Message', function (r) {
                    });
                }
            });
        }

        GetPostList();
        GetDepartment();
        Fntblbloodgroup();
        function Fntblbloodgroup() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "ApplicantRegistration.aspx/GetDatabloodgroup",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    debugger;
                    //$("#ddlhandicap").empty();
                    // $("#ddlhandicap").append("<option value='0'>SELECT</option>");
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        debugger;
                        $("#ddlBloodGroup").append("<option value='" + obj.BloodgroupName + "'>" + obj.BloodgroupName + "</option>");
                    });
                },
                error: function (msg) {
                    jAlert('Bloodgroup Master cannot be added. Try again.', 'Error Message', function (r) {
                    });
                }
            });
        }
    </script>

    <input type="hidden" id="hiddenCode" enableviewstate="true"/>
    <input type="hidden" value="HR" class="pageHead"  />
   <%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        HR >> Applicants Registration</span>
    --%>
    <div class="header"style="color:White;padding-left:0px;font-family: Book Antiqua;">
    <center><table id="table1" >
        <tr>
            <td colspan="4" >
                <input type="radio" value="1" id="rbtAddition" checked="checked" class="inputRadio"
                    name="Chknewupdate" />
                <span style=" font-family:Book Antiqua;">ADD</span>
                <input type="radio" value="2" id="rbtUpdation" class="inputRadio" name="Chknewupdate" />
                <span style=" font-family:Book Antiqua;">UPDATE</span>
            </td>
        </tr>
    </table></center>
    </div>


    <table style="width: 90%; font-family: Book Antiqua; " class="table table-bordered" id="tableAdd" align="center"
        border="0">
          <tr id="hiddendemo">
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                ID
            </td>
            <td>
                <input type="text" style="width: 200px;" class="form-control input-sm" id="txtid"
                    readonly="readonly" />
            </td>
        </tr>

        <tr>
        <td class="Label" colspan="4" style="font-weight:bold; text-align:center;color:Red">
        
       -:Personal Detail'S:-
        </td>
        </tr>

        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Application Date
                <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 125px;" id="txtdate"
                    placeholder="DD/MM/YYYY" />
            </td>

             <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; display:none">
                Applicant ID
            </td>
            <td>
                <input type="text" style="width: 200px; display:none;" class="form-control input-sm" id="TxtApplicantId" 
                    disabled="disabled" />
            </td>
            <td></td>
        </tr>

          <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Candidate Name
                <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            </td>
            <td colspan="1">
                <input type="text" class="form-control input-sm" style="width: 350px;" id="txtName" />
            </td>

             <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Marital Status
                <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            </td>

            <td>
                <select class="form-control input-sm" id="ddlMaritalStatus" style="width: 110px;">
                    <option value="0" selected>--SELECT--</option>
                    <option value="1">MARRIED</option>
                    <option value="2">UNMARRIED</option>
                </select>
            </td>
        </tr>

          <tr>
              <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Date-of-Birth
                <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 170px;" id="txtDateofBirth"
                    placeholder="DD/MM/YYYY" />
            </td>
             <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Age
            </td>
            <td>
                <input type="text" style="width: 225px; text-transform: uppercase;" class="form-control input-sm"
                    id="txtage" disabled="disabled"/>
            </td>
        
        </tr>

      
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Address
                <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            </td>
            <td colspan="1">
                <textarea class="form-control input-sm" style="width: 444px; margin: 0px 221.333px 0px 0px; height: 45px;" rows="4" id="txtAddress"></textarea>
            
            </td>

             <td class="style1" style="vertical-align: upper; text-align: right; padding-right: 10px;">
                Station 
               <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            </td>
            <td>
                <input type="text" style="width: 200px; vertical-align:middle;" class="form-control input-sm" id="txtstation" />
            </td>
           

        </tr>

        <tr>
      
         <td colspan="8" class="style1" style="vertical-align: middle; text-align: left;">
                Department
                <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            &nbsp;&nbsp;&nbsp;
                <select class="form-control input-sm" id="ddlDept" style="width: 149px; display:inline;">
                </select>
           &nbsp;&nbsp;&nbsp;

                Designation
                &nbsp;&nbsp;&nbsp;

                <label style="color: Red; font-size: small; vertical-align: middle;">
                    *</label>
          
                <select id="ddlPost" class="form-control input-sm" style="width: 180px; display:inline;">
                </select>

                 &nbsp;&nbsp;&nbsp;

                 Nature of Appointment
           &nbsp;&nbsp;&nbsp;
               <select class="form-control input-sm" id="ddlappointmentmode" style="width: 163px; display:inline;">
                    <option value="0" selected>--SELECT--</option>
                  
                    <option value="2">ADMIN</option>
                     <option value="4">FULL TIME FACULTY</option>
                    <option value="3">PART TIME FACULTY</option>
                    <option value="1">VISITING FACULTY</option>
                </select>

             Blood Group
           &nbsp;&nbsp;&nbsp;
               <select class="form-control input-sm" id="ddlBloodGroup" style="width: 190px; display:inline;">
                    <%--<option value="0" selected>--SELECT--</option>    --%>                                 
                </select>


            </td>

          </tr>



        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Contact Number
                <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            </td>
            <td>
               1. <input type="text" style="width: 125px; display:inline;" class="form-control input-sm" maxlength="10" id="txtContact" onblur="validatecontact(this)" />
               2. <input type="text" style="width: 125px; display:inline;" class="form-control input-sm" maxlength="10" id="txtContact1"/>
               3. <input type="text" style="width: 125px; display:inline;" class="form-control input-sm" maxlength="10" id="txtContact2"/>
            </td>
            <td class="style1" style="vertical-align: top; text-align: right; padding-right: 10px; padding-top:10px;">
                Gender
                <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            </td>
            <td style="padding-top:10px;">
                <select class="form-control input-sm" id="ddlGender" style="width: 90px; display:inline;">
                    <option value="0" selected>--SELECT--</option>
                    <option value="1">MALE</option>
                    <option value="2">FEMALE</option>
                </select>
            </td>



        </tr>
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Email-ID
                <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            </td>
            <td>
                <input type="text" style="width: 270px; text-transform: lowercase;" class="form-control input-sm"
                    id="txtEmail" />
                    
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Reference
            </td>
            <td>
                <input type="text" style="width: 200px;" class="form-control input-sm" id="txtReference" />
            </td>
        </tr>
        <tr>
          
     
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Experience (yrs)
                <%--<label style="color: Red; font-size: small; vertical-align: middle;">*</label>--%>
            </td>
            <td>
                <input type="number" style="width: 60px;" class="form-control input-sm" id="txtExperience" />
            </td>

              <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Staff Type
                <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            </td>
            <td>
                <select class="form-control input-sm" id="ddlTeach" style="width: 125px;">
                    <option value="0" selected>--SELECT--</option>
                    <option value="1">TEACHING</option>
                    <option value="2">NON-TEACHING</option>
                </select>
            </td>

        </tr>

        <tr>
            <td colspan="4" class="Label" style="color:Red; text-align: center; font-weight:bolder" >
               <b>-:Qualification:-</b> 
                <%--<label style="color: Red; font-size: small; vertical-align: middle;">*</label>--%>
            </td>
            </tr>
        
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                S.S.C
               <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            </td>
             <td>
                <select class="form-control input-sm" id="Select1" style="width: 200px;">
                    <option value="0">SELECT</option>
                    <option value="2">ENGLISH</option>
                    <option value="1">OTHER</option>
                    
                </select>
              <%--  <label style="color: blue; font-size: small; vertical-align: middle; margin-left: 300px;margin-bottom: -37px">Note: Select Medium</label>--%>
          
            </td>            
             <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Percentage %
              
            </td>
             <td>
                <input type="text" style="width: 200px;" class="form-control input-sm" id="Text1" value="00.00"/>
            </td>

        </tr>
           <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                H.S.C.
                
            </td>
                
           <td>
                <input type="text" style="width: 200px;" class="form-control input-sm" id="Text8" />
                <%--<label style="color: blue; font-size: small; vertical-align: middle; margin-left: 300px;margin-bottom: -37px">Note: Enter Board of 12 Standard</label>--%>

            </td>

             <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Percentage %
               
            </td>
             <td>
                <input type="text" style="width: 200px;" class="form-control input-sm" id="txtHSC" value="00.00" />
            </td>

        </tr>
          <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Graduation
            </td>
            
           <td>
                <input type="text" style="width: 200px;" class="form-control input-sm" id="Text5" />
               <%-- <label style="color: blue; font-size: small; vertical-align: middle; margin-left: 300px;margin-bottom: -37px">Note: Enter The Graduation Course Name</label>--%>
            </td>

             <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Percentage %
              
            </td>
             <td>
                <input type="text" style="width: 200px;" class="form-control input-sm" id="Text2" value="00.00" />
            </td>

        </tr>


  <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Post-Graduation
             
            </td>
            
            <td>
                <input type="text" style="width: 200px;" class="form-control input-sm" id="Text6" />
                <%--<label style="color: blue; font-size: small; vertical-align: middle; margin-left: 300px;margin-bottom: -37px">Note: Enter The Course Name</label>--%>
            </td>

             <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Percentage %
               
            </td>
             <td>
                <input type="text" style="width: 200px;" class="form-control input-sm" id="Text3" value="00.00" />
            </td>

        </tr>


  <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Specialization
              
            </td>
            
           <td>
                <input type="text" style="width: 200px;" class="form-control input-sm" id="Text7"  />
               <%-- <label style="color: blue; font-size: small; vertical-align: middle; margin-left: 300px;margin-bottom: -37px">Note: Enter The Specialization Course Name</label>--%>
            </td>

             <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Percentage %
              
            </td>
             <td>
                <input type="text" style="width: 200px;" class="form-control input-sm" id="Text4" value="00.00" />
            </td>

        </tr>

        <tr>
          

        </tr>

         <tr style="display:none;">
            <td colspan="4" class="style1" style="vertical-align: middle; text-align: right; padding-right: 550px;">
                Marks Scored in Interview/Selection Process Out of 10
                <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            
               <input type="text" class="form-control input-sm" style="width: 10px; display:inline;" id="txtoutof" maxlength="2" value="00" />
           </td>
        </tr>

       <tr>
            <td colspan="4" style="text-align: center;">
                <input type="button" class="btn btn-success btn-sm" id="btnSubmit" value="SUBMIT" />
                <input type="button" class="btn btn-success btn-sm" id="btnUpdate" value="UPDATE" />
                <input type="button" class="btn btn-warning btn-sm" id="btnClear" value="CLEAR" onclick="Clear()" />
                <input type="button" class="btn btn-danger btn-sm" id="btnExit" value="EXIT" onclick="window.location='../Home/HomeDashboard'" />
            </td>
        </tr>
    </table>
    <table id="tableUpdate" class="table table-bordered" align="center" style="width:110% ; text-align:center; font-family: Book Antiqua; ">
     <thead>
        <tr style="text-align:left;">
            <td style="width:1%; color:Blue;">
                Sr.No
            </td>
            <td style="width: 4%; color:Blue;">
               Date
            </td>
            <td style="width: 4%; color:Blue;">
               Applicant ID
            </td>
            <td style="width: 4%; color:Blue;">
               Candidate Name
            </td>
            <td style="width: 3%; color:Blue;">
                Contact No.
            </td>
            <td style="width:  2%; color:Blue;">
                Gender 
            </td>
           <td style="width:  2%; color:Blue;">
                Department 
            </td>
            <td style="width: 3%; color:Blue;">
                 Designation
            </td>
            <td colspan="1" style="width: 3%; color:Blue; display:none;">
                Education 
             
            </td>
            <td style="width: 2%; color:Blue;">
                Update
            </td>
            <td style="width: 2%;color:Blue;" >
                Delete
            </td>
        </tr>

        <tr style="display:none;">
        <td style="width:1%; color:Blue;">
                
            </td>
            <td style="width: 4%; color:Blue;">
               
            </td>
            <td style="width: 1%; color:Blue;">
                
            </td>
           <td style="width:  2%; color:Blue;">
                
            </td>
            <td style="width: 3%; color:Blue;">
                 
            </td>

             <td style="width: 3%; color:Blue;">
                 
            </td>

            <td style="width: 2%; color:Blue;">
                GRADUATION
            </td>
            

            <td style="width: 2%; color:Blue;">
                POST-GRADUATION
            </td>
            <td style="width: 2%;color:Blue;" >
                SPECIALIZATION
            </td>

            <td style="width:  2%; color:Blue;">
                
            </td>
            <td style="width: 3%; color:Blue;">
                 
            </td>
        </tr>
        </thead>
        <tbody>
        </tbody>
    </table>
</asp:Content>

