<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="StaffRegistrasration.aspx.cs" Inherits="HR_StaffRegistrasration" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

  <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
   <%--<link href="../Content/css/JAlertUI.css" rel="stylesheet" type="text/css" />--%>
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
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
         .even{background-color:#E5E4E2}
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
            $("#txtid").focus(); Fntblbloodgroup();
            GetPostList1();
            $('#txtdate')[0].value = fngetDate();
            $("#tableUpdate").hide();
            $("#txtdate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });
            $("#txtDateofBirth").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });
            $("#txtJoiningDate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

            //            $("#txtAddress").attr("disabled", true);
            //            $("#txtEmail").attr("disabled", true);
            //            $("#txtEducation").attr("disabled", true);
            //            $("#txtexp").attr("disabled", true);
            //            $("#txtContact").attr("disabled", true);
            //            $("#ddlGender").attr("disabled", true);
            //            $("#ddlMaritalStatus").attr("disabled", true);

            $("#txtintime").mask("99:99", { placeholder: 'HH:MM' });
            $("#txtouttime").mask("99:99", { placeholder: 'HH:MM' });

            $("#txtEventTime").mask("99:99", { placeholder: 'HH:MM' });

            $("#txtOutTime").mask("99:99", { placeholder: 'HH:MM' });

            //            $("#Text1").mask("99.99", { placeholder: '__.__' });

            //            $("#Text2").mask("99.99", { placeholder: '__.__' });

            //            $("#Text4").mask("99.99", { placeholder: '__.__' });

            //            $("#Text3").mask("99.99", { placeholder: '__.__' });

            $("#txtappointdate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

            $("#txtresigndate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

            $("#txtdate").click(function () {
                return validateDate($("#txtdate")[0].value, "#txtdate");
            });

            $("#txtDateofBirth").blur(function () {
                //return validateDate($("#txtdate")[0].value, "#txtdate");
                getAge(this);
            });


            //            ToggleReason();

            //            $("#isActive").on("click", function () {
            //                ToggleReason();
            //            });

            $("#rbtAddition").on("click", function () {

                if ($("#rbtAddition").is(":checked")) {
                    $("#btnUpdate").hide();
                    $("#btnSubmit").show();
                    $("#txtbankname").focus();
                    $("#hiddendemo").hide();
                    $("#tableUpdate").hide();
                    $("#tableAdd").show();
                }

                else {
                    $("#btnUpdate").show();
                    //     $("#btnSubmit").hide();
                    $("#txtbankname").focus();
                    $("#tableUpdate").show();
                    $("#tableAdd").hide();
                }
            });

            $("#rbtUpdation").on("click", function () {
                if ($("#rbtUpdation").is(":checked")) {
                    $("#btnUpdate").show();
                    //    $("#btnSubmit").hide();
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


            //Add new Aru
            $("#tableAdd").hide();
            $('#rbtUpdation').prop('checked', 'checked');
            $('#rbtAddition').prop('checked', null);            
            $("#tableUpdate").show();
            DisplayHRInformation();
            //end
            $("#txtdate").blur(function () {

                if ($("#txtdate")[0].value != "")
                    return validateDate($("#txtdate")[0].value, "#txtdate");
                else
                    $("#txtdate").focus();
            });
            $('#txtid').bind('keyup', function (e) {
                fnPostdetails($('#txtid'));
            });


            $("#btnSubmit").click(function () {
                debugger;
                var Active = 0;
                if ($("#isActive").is(":checked")) {
                    Active = 1;
                }

                if ($("#ddlPost").val() == "0") {
                    jAlert('Please select Post', 'Message', function (r) {
                        $("#ddlPost").focus();
                    });
                    return;
                }
                if ($("#ddlDept").val() == "0") {
                    jAlert('Please select Department', 'Message', function (r) {
                        $("#ddlDept").focus();
                    });
                    return;
                }

                else if ($("#txtName").val() == "") {
                    jAlert('Enter candidate Name.', 'Message', function (r) {
                        $("#txtName").focus();
                    });
                    return;
                }

                else if ($("#txtName").val() == "") {
                    jAlert('Enter candidate Name.', 'Message', function (r) {
                        $("#txtName").focus();
                    });
                    return;
                }


                else if ($("#txtDateofBirth")[0].value == "") {
                    jAlert('Enter candidate Date of birth.', 'Message', function (r) {
                        $("#txtDateofBirth").focus();
                    });
                    return;
                }
                //                else if ($("#isActive").is(":checked")==false) {
                //                    if ($("#txtReason")[0].value == "") {
                //                        jAlert('Please Enter Reason to set Staff as InActive', 'Message', function (r) {
                //                            $("#txtReason").focus();
                //                        });
                //                        return;
                //                    }
                //                }



                else {
                    var ListDetails = [
                    $("#txtid").val(),  //0
                    $("#txtDateofBirth").val(),  //1
                    //                    $("#txtApproved").val(),
                    //                    $("#txtDocuments").val(),
                    $('input[name=Chknewupdate]:checked').val(),  //2
                    //                    $("#txtlandline").val(),        //5
                    //                    $("#ddlblood option:selected").text(),
                    $("#txtage").val(),     //3

                    $("#txtAddress")[0].value,  //4
                    $("#txtEmail")[0].value,  //5
                    //$("#txtEducation")[0].value,    //10
                    $("#txtexp")[0].value,  //6
                    $("#ddlGender option:selected").val(),  //7
                    $("#ddlMaritalStatus option:selected").val(),  //8
                    //                    Active,
                    $("#txtContact")[0].value,  //9
                    $("#txtContact1")[0].value,  //10
                    $("#txtContact2")[0].value,  //11
                    $("#txtdate").val(),  //12
                    $("#txtName")[0].value, //13
                    $("#txtstation")[0].value, //14
                    $("#ddlDept option:selected").text(), //15
                    $("#ddlPost option:selected").text(),  //16
                    $("#ddlappointmentmode option:selected").text(),  //17
                    $("#txtReference")[0].value,  //18
                    $("#ddlTeach option:selected").val(),  //19
                    $("#Select1 option:selected").val(),  //20
                    $("#Text1")[0].value,  //21
                    $("#Text5")[0].value,  //22
                    $("#Text2")[0].value,  //23
                    $("#Text6")[0].value,  //24
                    $("#Text3")[0].value,  //25
                    $("#Text7")[0].value,  //26
                    $("#Text4")[0].value,  //27
                    $("#txtoutof")[0].value,  //28
                    $("#txtappointdate")[0].value,  //29
                    $("#txtresigndate")[0].value,  //30
                    $("#ddlTimeFormat option:selected").val(),  //31
                    $("#Select2 option:selected").val(),  //32
                    $("#txtEventTime")[0].value,  //33
                    $("#txtOutTime")[0].value, //34
                    $("#ddlBloodGroup option:selected").text()  //35
                    ];
                    var jsonText = JSON.stringify({ ilist: ListDetails });

                    $.ajax({
                        type: "POST",
                        //data: "{Staff_ID: '" + $("#txtid").val() + "', DOB: '" + $("#txtDateofBirth").val() + "',Approved_By: '" + $("#txtApproved").val() + "', Documents: '" + $("#txtDocuments").val() + "', val:'" + $('input[name=Chknewupdate]:checked').val() + "',landline:'" + $("#txtlandline").val() + "',Blood:'" + $("#ddlblood option:selected").text() + "',Age:'" + $("#txtage").val() + "'}",
                        data: jsonText,
                        url: "StaffRegistrasration.aspx/NewStaffEntry",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            debugger;
                            if (msg.d == "-1") {
                                jAlert('Staff already exists', 'Message', function (r) {
                                    window.location.reload();
                                    $('#ddlBank').focus();
                                });
                                return;
                            }
                            else if (msg.d == "-10") {
                                jAlert('Error Ocuured Please Try Again', 'Message', function (r) {
                                    window.location.reload();
                                    //Clear();
                                });
                                return;
                            }
                            else if (msg.d == "201") {
                                jAlert('Staff Updated Succesfully', 'Message', function (r) {
                                    window.location.reload();
                                    //Clear();
                                });
                                return;
                            }
                            else {
                                var abc = msg.d.split(' ');
                                jAlert('Staff Added <br/> UserName is "' + abc[0] + '"<br/> Password is "' + abc[1] + '" ', 'Information Message', function (r) {
                                    // Clear();
                                    window.location.reload();
                                });
                                return;
                            }
                        },
                        error: function (msg) {
                            console.log(msg);
                        }

                    });
                }
            });

        });


        function ToggleReason() {
            if ($("#isActive").is(":checked")) {
                $("#txtReason").attr('disabled', true);
            }
            else {
                $("#txtReason").attr('disabled', false);
            }
        }


        function OnblurPostCode(ld) {
            $('#txtid').blur(function () {
                if ($('#txtid')[0].value == "") {
                    jAlert('please enter value', 'warning message', function (r) {
                        $('#txtid').focus();
                    });
                    return;
                }
                else {
                    if ($('input[name=name="Chknewupdate"]:checked').val() == 1) {
                        fnPostdetails();
                    }
                }
            });
        }



        function getAge(control) {
            debugger;
            var dte = control.value.split('/');
            var dtnow = new Date();
            var currentyear = dtnow.getFullYear();
            var age = parseFloat(currentyear) - parseFloat(dte[2]);
            $("#txtage")[0].value = age;
        }


        function DeleteHR2(Id) {
            // string str=msg.d[0].Post;
            debugger;
            $.ajax({
                type: "POST",
                data: "{Id: '" + Id + "'}",
                url: "StaffRegistrasration.aspx/DeleteHR2",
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
                url: "StaffRegistrasration.aspx/DisplayHRInformation",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "[]") {
                        if (msg != "null" && msg != null) {
                            if (msg.d.length > 0) {
                                $("#tableUpdate").find("tbody").empty();
                                var data = JSON.parse(msg.d);
                                $.each(data, function (index, obj) {

                                    // $("#tableUpdate").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.Name + "</td> <td>" + obj.ContactNo + " </td><td>" + obj.Post + "</td><td>" + obj.Appointmentmode + "</td> <td><a href='javascript:void(0);' style='text-decoration: none;' onclick=EditHR('" + obj.Id + "')>Edit</a></td> <td> <a href='javascript:void(0);' style='text-decoration: none;'>Delete</a>&nbsp; </td></tr>");

                                    //                            $("#tableUpdate").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.Name + "</td> <td>" + obj.ContactNo + " </td><td>" + obj.Post + "</td><td>" + obj.Appointmentmode + "</td> <td><a href='javascript:void(0);' style='text-decoration: none;' onclick=EditHR('" + obj.Id + "')>Edit</a></td><td><a href='javascript:void(0);' style='text-decoration: none;' onclick=DeleteHR('" + obj.Id + "')>Delete</a></td></tr>");

                                    $("#tableUpdate").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td style='text-align: center;'>" + obj.Interview_Date + "</td><td style='text-align: center;'>" + obj.Id + "</td><td style='text-align: left;'>" + obj.Name + "</td> <td>" + obj.ContactNo + " </td><td>" + obj.Post + "</td><td style='display:none;'>" + obj.Appointmentmode + "</td> <td><a href='javascript:void(0);' style='text-decoration: none;' onclick=EditHR('" + obj.Id + "')>Update</a></td></tr>");
                                });
                                $('#wait').hide();
                            }
                        }
                    }
                    else {

                        jAlert('No data found !', 'Information Message', function (r) {
                            $('#wait').hide();
                        });
                    }
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                        $('#wait').hide();
                    });
                    return;

                }
            });
        }


        function EditHR(Id) {
            debugger;
            jConfirm('Edit?', 'Confirm Action', function (r) {
                if (r) {
                    EditHR2(Id);
                }
            });
        }

        function DeleteHR(Id) {
            debugger;
            jConfirm('Delete?', 'Confirm Action', function (r) {
                if (r) {
                    DeleteHR2(Id);
                }
            });
        }

        function EditHR2(Id) {
            debugger;
            $("#rbtUpdation").attr("checked", true);
            $("#btnSubmit")[0].value = 'UPDATE';
            $("#tableAdd").show();
            $("#tableUpdate").hide();
            $("#txtdate").attr("disabled", true);
            $("#btnsubmit").val('Update');
            EditHR3(Id);
            // EditHR4(Id);

        }


        function EditHR3(Id) {
            // string str=msg.d[0].Post;
            debugger;
            $.ajax({
                type: "POST",
                data: "{Id: '" + Id + "'}",
                url: "StaffRegistrasration.aspx/EditHR2",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $("#txtdate").val(JSON.parse(msg.d)[0].Application_Date);

                    $("#txtName").val(JSON.parse(msg.d)[0].Name);
                    $("#txtAddress").val(JSON.parse(msg.d)[0].Address);
                    $("#txtContact").val(JSON.parse(msg.d)[0].ContactNo);
                    $("#ddlGender").val(JSON.parse(msg.d)[0].Gender);
                    $("#txtEmail").val(JSON.parse(msg.d)[0].Email);
                    $("#txtReference").val(JSON.parse(msg.d)[0].Reference);
                    //                        $("#txtPost").val(JSON.parse(msg.d)[0].Post);
                    $("#txtexp").val(JSON.parse(msg.d)[0].Experience);
                    $("#txtEducation").val(JSON.parse(msg.d)[0].Education);
                    $("#txtRemark").val(JSON.parse(msg.d)[0].Remark);
                    $("#ddlMaritalStatus").val(JSON.parse(msg.d)[0].MarritalStatus);
                    $("#txtid").val(JSON.parse(msg.d)[0].staff_Id);
                    $('#hiddenCode').val(JSON.parse(msg.d)[0].Id);
                    //                        $("#ddlDept").val(JSON.parse(msg.d)[0].Department);

//                    $("#ddlDept").empty();
//                    $("#ddlDept").append("<option value=" + JSON.parse(msg.d)[0].Department + ">" + JSON.parse(msg.d)[0].Department + "</option>");
//                    $("#ddlDept").attr("disabled", true);


//                    $("#ddlPost").empty();
//                    $("#ddlPost").append("<option value=" + JSON.parse(msg.d)[0].Designation + ">" + JSON.parse(msg.d)[0].Designation + "</option>");
//                    $("#ddlPost").attr("disabled", true);
                    
                    
                    
                    //                        $("#ddlappointmentmode").val(JSON.parse(msg.d)[0].Appointmentmode);

                    

                    $("#txtDateofBirth").val(JSON.parse(msg.d)[0].DOB);
                    //                        $("#txtid").val(JSON.parse(msg.d)[0].Staff_ID);
                    $("#txtage").val(JSON.parse(msg.d)[0].Age);

                    $("#txtstation").val(JSON.parse(msg.d)[0].station);
                  //  $("#ddlDept").val(JSON.parse(msg.d)[0].Department);
                  //  $("#ddlPost").val(JSON.parse(msg.d)[0].Designation);
                    $("#ddlappointmentmode").val(JSON.parse(msg.d)[0].AppointmentMode);
                    $("#txtContact1").val(JSON.parse(msg.d)[0].ContactNo1);
                    $("#txtContact2").val(JSON.parse(msg.d)[0].ContactNo2);

                    $("#ddlTeach").val(JSON.parse(msg.d)[0].stafftype);
                    $("#Select1").val(JSON.parse(msg.d)[0].SSC);
                    $("#Text1").val(JSON.parse(msg.d)[0].SSCPER);
                    $("#Text5").val(JSON.parse(msg.d)[0].GRADUATION);
                    $("#Text2").val(JSON.parse(msg.d)[0].GRADPER);
                    $("#Text6").val(JSON.parse(msg.d)[0].POSRGRADUATION);
                    $("#Text3").val(JSON.parse(msg.d)[0].GRADPOSTGRAD);

                    $("#Text7").val(JSON.parse(msg.d)[0].SPECIALIZATION);
                    $("#Text4").val(JSON.parse(msg.d)[0].GRADSPEC);
                    $("#txtoutof").val(JSON.parse(msg.d)[0].outof);
                    $("#txtappointdate").val(JSON.parse(msg.d)[0].AppointmentIn);
                    $("#txtresigndate").val(JSON.parse(msg.d)[0].AppointmentOut);
                    $("#txtEventTime").val(JSON.parse(msg.d)[0].InTime);
                    //                        $("#ddlTimeFormat").val(JSON.parse(msg.d)[0].InTime);
                    $("#txtOutTime").val(JSON.parse(msg.d)[0].OutTime);

                    $("#ddlTimeFormat").val(JSON.parse(msg.d)[0].AM);
                    $("#Select2").val(JSON.parse(msg.d)[0].PM);



                    //                        $("#Select2").val(JSON.parse(msg.d)[0].OutTime);

                    $('#ddlPost').children('option').remove();
                    $('#ddlDept').children('option').remove();
                    $('#ddlappointmentmode').children('option').remove();
                    //  $("#ddlPost").empty();
                    $("#ddlPost").append("<option value='NA'>" + (JSON.parse(msg.d)[0].Designation) + "</option>").attr("selected", "selected");

                    $("#ddlDept").append("<option value='NA'>" + (JSON.parse(msg.d)[0].Department) + "</option>").attr("selected", "selected");
                    $("#ddlBloodGroup").empty();
                    $("#ddlBloodGroup").append("<option value='" + (JSON.parse(msg.d)[0].BloodGroup) + "'>" + (JSON.parse(msg.d)[0].BloodGroup) + "</option>").attr("selected", "selected");
                    Fntblbloodgroup();
                    $("#ddlappointmentmode").append("<option value='NA'>" + (JSON.parse(msg.d)[0].AppointmentMode) + "</option>").attr("selected", "selected");
                    GetPostList();
                    //                    GetDeptList();
                   

                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        }


        function EditHR4(Id) {
            debugger;
            $.ajax({
                type: "POST",
                data: "{Id: '" + Id + "'}",
                url: "StaffRegistrasration.aspx/EditHR4",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;

                    if (JSON.parse(msg.d)[0].IsActive == "1") {
                        $("#isActive").attr('checked', true);
                    }
                    else {
                        $("#isActive").attr('checked', false);
                    }

                    $("#txtName").val(JSON.parse(msg.d)[0].Name);
                    $("#txtAddress").val(JSON.parse(msg.d)[0].Address);
                    $("#txtContact").val(JSON.parse(msg.d)[0].ContactNo);
                    $("#ddlGender").val(JSON.parse(msg.d)[0].Gender);
                    $("#txtEmail").val(JSON.parse(msg.d)[0].Email);
                    $("#txtReference").val(JSON.parse(msg.d)[0].Reference);
                    //                        $("#txtPost").val(JSON.parse(msg.d)[0].Post);
                    $("#txtexp").val(JSON.parse(msg.d)[0].Experience);
                    $("#txtEducation").val(JSON.parse(msg.d)[0].Education);
                    $("#txtRemark").val(JSON.parse(msg.d)[0].Remark);
                    $("#ddlMaritalStatus").val(JSON.parse(msg.d)[0].MarritalStatus);
                    $("#txtid").val(JSON.parse(msg.d)[0].Staff_ID);
                    $('#hiddenCode').val(JSON.parse(msg.d)[0].Id);
                    //                        $("#ddlDept").val(JSON.parse(msg.d)[0].Department);
                    //                        $("#ddlappointmentmode").val(JSON.parse(msg.d)[0].Appointmentmode);
                    $("#txtDateofBirth").val(JSON.parse(msg.d)[0].DOB);
                    //                        $("#txtid").val(JSON.parse(msg.d)[0].Staff_ID);
                    $("#txtage").val(JSON.parse(msg.d)[0].Age);

                    $("#txtstation").val(JSON.parse(msg.d)[0].station);
                    $("#ddlDept").val(JSON.parse(msg.d)[0].Department);
                    $("#ddlPost").val(JSON.parse(msg.d)[0].Designation);
                    $("#ddlappointmentmode").val(JSON.parse(msg.d)[0].AppointmentMode);
                    $("#txtContact1").val(JSON.parse(msg.d)[0].ContactNo1);
                    $("#txtContact2").val(JSON.parse(msg.d)[0].ContactNo2);

                    $("#ddlTeach").val(JSON.parse(msg.d)[0].stafftype);
                    $("#Select1").val(JSON.parse(msg.d)[0].SSC);
                    $("#Text1").val(JSON.parse(msg.d)[0].SSCPER);
                    $("#Text5").val(JSON.parse(msg.d)[0].GRADUATION);
                    $("#Text2").val(JSON.parse(msg.d)[0].GRADPER);
                    $("#Text6").val(JSON.parse(msg.d)[0].POSRGRADUATION);
                    $("#Text3").val(JSON.parse(msg.d)[0].GRADPOSTGRAD);

                    $("#Text7").val(JSON.parse(msg.d)[0].SPECIALIZATION);
                    $("#Text4").val(JSON.parse(msg.d)[0].GRADSPEC);
                    $("#txtoutof").val(JSON.parse(msg.d)[0].outof);
                    $("#txtappointdate").val(JSON.parse(msg.d)[0].AppointmentIn);
                    $("#txtresigndate").val(JSON.parse(msg.d)[0].AppointmentOut);
                    $("#txtEventTime").val(JSON.parse(msg.d)[0].InTime);
                    //                        $("#ddlTimeFormat").val(JSON.parse(msg.d)[0].InTime);
                    $("#txtOutTime").val(JSON.parse(msg.d)[0].OutTime);
                    $("#ddlblood").empty();
                    $("#ddlblood").append("<option value='NA'>" + (JSON.parse(msg.d)[0].BloodGroup) + "</option>").attr("disabled", "disabled");
                    $('#ddlPost').children('option').remove();
                    $('#ddlDept').children('option').remove();
                    $('#ddlappointmentmode').children('option').remove();
                    //  $("#ddlPost").empty();
                    $("#ddlPost").append("<option value='NA'>" + (JSON.parse(msg.d)[0].Designation) + "</option>").attr("selected", "selected");

                    $("#ddlDept").append("<option value='NA'>" + (JSON.parse(msg.d)[0].Department) + "</option>").attr("selected", "selected");

                    $("#ddlappointmentmode").append("<option value='NA'>" + (JSON.parse(msg.d)[0].AppointmentMode) + "</option>").attr("selected", "selected");
                    GetPostList();
//                    GetDeptList();

                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        }



        function fnPostdetails(control) {
            debugger;
            $.ajax({
                type: "POST",
                url: "StaffRegistrasration.aspx/EditStaff",
                data: "{Name:'" + $(control)[0].value + "',State: '" + ($("#rbtAddition").is(":checked") == "1" ? "1" : $("#rbtUpdation").is(":checked") == "1" ? "2" : "0") + "'}",

                //                data: "{Name:'" + $(control)[0].value + "',State: '" + ($("#rbtAddition").is(":checked") == "1" ? "1" : $("#rbtUpdation").is(":checked") == "1" ? "2" : "0") + "',Department:'" + $("#ddlDept option:selected").text() + "'}",

                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $(control).autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {

                            var loc_array = ui.item.value.split('|');
                            debugger;

                            $('#txtid')[0].value = LTrim(RTrim(loc_array[7]));
                            $('#txtName')[0].value = LTrim(RTrim(loc_array[0]));
                            $('#txtAddress')[0].value = LTrim(RTrim(loc_array[1]));
                            $('#txtContact')[0].value = LTrim(RTrim(loc_array[2]));
                            $('#txtEmail')[0].value = LTrim(RTrim(loc_array[3]));
                            $('#ddlGender')[0].value = LTrim(RTrim(loc_array[4]));
                            $('#ddlMaritalStatus')[0].value = LTrim(RTrim(loc_array[5]));
                            $('#txtEducation')[0].value = LTrim(RTrim(loc_array[6]));
                            $('#txtexp')[0].value = LTrim(RTrim(loc_array[8]));
                            $('#txtDateofBirth')[0].value = LTrim(RTrim(loc_array[9]));
                            $('#txtage')[0].value = LTrim(RTrim(loc_array[10]));
                            $('#txtstation')[0].value = LTrim(RTrim(loc_array[11]));

                            $("#ddlDept").empty();
                            $('#ddlDept').append("<option>" + LTrim(RTrim(loc_array[12])) + "</option>");

                            //                            $('#ddlDept')[0].value = LTrim(RTrim(loc_array[12]));

                            $("#ddlappointmentmode").empty();
                            $('#ddlappointmentmode').append("<option>" + LTrim(RTrim(loc_array[13])) + "</option>");
                            
                            
                            $('#txtReference')[0].value = LTrim(RTrim(loc_array[14]));

                            $('#Text1')[0].value = LTrim(RTrim(loc_array[15]));
                            $('#Text5')[0].value = LTrim(RTrim(loc_array[16]));
                            $('#Text2')[0].value = LTrim(RTrim(loc_array[17]));
                            $('#Text6')[0].value = LTrim(RTrim(loc_array[18]));
                            $('#Text3')[0].value = LTrim(RTrim(loc_array[19]));
                            $('#Text7')[0].value = LTrim(RTrim(loc_array[20]));
                            $('#Text4')[0].value = LTrim(RTrim(loc_array[21]));
                            $('#txtoutof')[0].value = LTrim(RTrim(loc_array[22]));


                         //   $('#ddlTeach').append("<option>" + LTrim(RTrim(loc_array[23])) + "</option>");

                            $("#ddlTeach").empty();
                            $('#ddlTeach').append("<option>" + LTrim(RTrim(loc_array[23])) + "</option>");


                            $("#ddlBloodGroup").empty();
                            $('#ddlBloodGroup').append("<option value='" + LTrim(RTrim(loc_array[28])) + "'>" + LTrim(RTrim(loc_array[28])) + "</option>");
                            //$('#ddlTeach')[0].value = LTrim(RTrim(loc_array[23]));
                            //                            $('#ddlTeach')[0].value = LTrim(RTrim(loc_array[23]));

                            $("#ddlPost").empty();
                            $('#ddlPost').append("<option>" + LTrim(RTrim(loc_array[24])) + "</option>");

                            //$('#ddlPost').append("<option>" + LTrim(RTrim(loc_array[24])) + "</option");
                            $('#txtContact1')[0].value = LTrim(RTrim(loc_array[25]));
                            $('#txtContact2')[0].value = LTrim(RTrim(loc_array[26]));
                            $('#Select1')[0].value = LTrim(RTrim(loc_array[27]));

                            //                            $('#ddlPost').children('option').remove();
                            //                            $('#ddlDept').children('option').remove();
                            //                            $('#ddlappointmentmode').children('option').remove();
                            //                            //  $("#ddlPost").empty();


                            //$("#ddlPost").append("<option value='NA'>" + (JSON.parse(msg.d)[0].Post) + "</option>").attr("selected", "selected");
                            //$("#ddlDept").append("<option value='NA'>" + (JSON.parse(msg.d)[0].Department) + "</option>").attr("selected", "selected");
                            //$("#ddlappointmentmode").append("<option value='NA'>" + (JSON.parse(msg.d)[0].Appointmentmode) + "</option>").attr("selected", "selected");


                            //                            GetPostList();
                            //                            GetDeptList();

                            // $('#txtJoiningDate')[0].value = LTrim(RTrim(loc_array[7]));

                            return false;
                        }
                    });
                },
                //error: function (msg) {
                //    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                //    });
                //    return;
                //}
            });
        }


        function Clear() {
            $("#ddlPost").val('');
            $("#txtName").val('');
            $("#txtJoiningDate").val('');
            $("#txtAddress").val('');
            $("#txtDateofBirth").val('');
            $("#txtEmail").val('');
            $("#txtContact").val('');
            $("#ddlGender").val('');
            $("#ddlMaritalStatus").val('');
            $("#txtEducation").val('');
            $("#txtApproved").val('');
            $("#txtDocuments").val('');
            $("#txtreport").val('');
            $("#txtcoa").val('');
            $("#txtaadharno").val('');
            $("#txtpanno").val('');
            $("#txtintime").val('');
            $("#txtouttime").val('');
            $("#ddlDept").val('');

            $("#Select1").val('');
            $("#Text1").val('');
            $("#Text5").val('');
            $("#Text2").val('');
            $("#Text6").val('');
            $("#Text3").val('');
            $("#Text7").val('');
            $("#Text4").val('');

            $("#txtappointdate").val('');
            $("#txtresigndate").val('');
            $("#txtEventTime").val('');
            $("#ddlTimeFormat").val('');
            $("#txtOutTime").val('');
            $("#Select2").val('');

            $("#txtage").val('');
            $("#txtstation").val('');
            $("#txtReference").val('');

            $("#txtexp").val('');
            $("#ddlTeach").val('');
            $("#ddlappointmentmode").val('');
            $("#txtid").val('');
            $("#txtoutof").val('');

        }



        function GetPostList1() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "StaffRegistrasration.aspx/GetPostList11",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    //   $("#ddlPost").empty();
                    $("#ddlPost").append("<option value='0'>--SELECT--</option>");
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        $("#ddlPost").append("<option value='" + obj.DesignationCode + "'>" + obj.Designation + "</option>");
                    });
                },
                error: function (msg) {
                    jAlert('Post cannot be added. Try again.', 'Error Message', function (r) {
                    });
                }
            });
        }
     

        function GetDeptList() {

            $.ajax({
                type: "POST",
                data: "{}",
                url: "StaffRegistrasration.aspx/GetPostList",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    //   $("#ddlPost").empty();
                    $("#ddlDept").append("<option value='0'>--SELECT--</option>");
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        $("#ddlDept").append("<option value='" + obj.DepartmentCode + "'>" + obj.Department + "</option>");
                    });
                },
                error: function (msg) {
                    jAlert('Post cannot be added. Try again.', 'Error Message', function (r) {
                    });
                }
            });
        } function Fntblbloodgroup() {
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
                    $("#ddlBloodGroup").append("<option value='0'>SELECT</option>");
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
      GetDeptList();

    </script>
  
    <input type="hidden" value="HR" class="pageHead"  />
   <%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        HR >> Staff Registration </span>--%>
       
       <div  class="header"style="color:White;padding-left:0px;font-family: Book Antiqua;">
       <center><table id="table1">
        <tr>
            <td colspan="4"  >
                <input type="radio" value="1" id="rbtAddition" checked="checked" class="inputRadio"
                    name="Chknewupdate" /><span style=" font-family:Book Antiqua;">ADD</span>
                <input type="radio" value="2" style="display:none;" id="rbtUpdation" class="inputRadio" name="Chknewupdate" />
                <span style=" font-family:Book Antiqua;"><%--UPDATE--%></span>
            </td>
        </tr>
    </table></center>
       
       </div>

     <table style="width: 90%; font-family: Book Antiqua; " class="table table-bordered" id="tableAdd" align="center"
        border="0">

        <tr>
        <td class="Label" colspan="4" style="font-weight:bold; text-align:center;color:Red">
        
       -:Personal Detail'S:-
        </td>
        </tr>
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Application Date
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 170px;" id="txtdate"
                    placeholder="DD/MM/YYYY" disabled />
                    <span style="color:Red; display:inline;"> (Date on which Mail is received) </span>
            </td>
            <td  class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Applicant's ID
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;
                display: none;">
                ID
            </td>
            <td>
                <input type="text" style="width: 200px;" class="form-control input-sm" id="txtid"/>
            </td>
        </tr>
        <tr>
           
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Candidate Name
                <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 225px;" id="txtName"  disabled />
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Marital Status
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td>
                <select class="form-control input-sm" id="ddlMaritalStatus" style="width: 200px;" disabled>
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
                    placeholder="DD/MM/YYYY" disabled/>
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
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;" >
                Address
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            
             <td colspan="1">
                <textarea class="form-control input-sm" style="width: 350px;" rows="4" id="txtAddress" disabled></textarea>
            
            </td>

             <td class="style1" style="vertical-align: upper; text-align: right; padding-right: 10px;">
                Station
            </td>
            <td>
                <input type="text" style="width: 200px; vertical-align:middle;" class="form-control input-sm" id="txtstation"  disabled/>
            </td>

        </tr>

        <tr>
      
          <td colspan="8" class="style1" style="vertical-align: middle; text-align: left;">
                Department
                <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            &nbsp;&nbsp;&nbsp;
                <select class="form-control input-sm" id="ddlDept" style="width: 149px; display:inline;" disabled="disabled">
                </select>
           &nbsp;&nbsp;&nbsp;

                Designation
                &nbsp;&nbsp;&nbsp;

                <label style="color: Red; font-size: small; vertical-align: middle;">
                    *</label>
          
                <select id="ddlPost" class="form-control input-sm" style="width: 180px; display:inline;"disabled="disabled">
                </select>

                 &nbsp;&nbsp;&nbsp;

                 Nature of Appointment
           &nbsp;&nbsp;&nbsp;
               <select class="form-control input-sm" id="ddlappointmentmode" style="width: 163px; display:inline;"disabled="disabled">
                    <option value="0" selected>--SELECT--</option>
                  
                    <option value="2">ADMIN</option>
                     <option value="4">FULL TIME FACULTY</option>
                    <option value="3">PART TIME FACULTY</option>
                    <option value="1">VISITING FACULTY</option>
                </select>

             Blood Group
           &nbsp;&nbsp;&nbsp;
               <select class="form-control input-sm" id="ddlBloodGroup" style="width: 190px; display:inline;"disabled="disabled">
                    <%--<option value="0" selected>--SELECT--</option>    --%>                                 
                </select>


            </td>

          </tr>

         <tr>

            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; display:none;">
                Qualification
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td style="display:none;">
                <input type="text" style="width: 225px; text-transform: uppercase;" class="form-control input-sm"
                    id="txtEducation"  disabled/>
            </td>
        </tr>

         <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Contact Number
                <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            </td>
            <td>
               1. <input type="text" style="width: 125px; display:inline;" class="form-control input-sm" maxlength="10" id="txtContact" onblur="validatecontact(this)" disabled />
               &nbsp;&nbsp;
               2. <input type="text" style="width: 125px; display:inline;" class="form-control input-sm" maxlength="10" id="txtContact1" disabled/>
               &nbsp;&nbsp;
               3. <input type="text" style="width: 125px; display:inline;" class="form-control input-sm" maxlength="10" id="txtContact2" disabled  />
            </td>
            <td class="style1" style="vertical-align: top; text-align: right; padding-right: 10px; padding-top:30px;">
                Gender
                <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            </td>
            <td style="padding-top:30px;">
                <select class="form-control input-sm" id="ddlGender" style="width: 90px; display:inline;" disabled>
                    <option value="0" selected>--SELECT--</option>
                    <option value="1">MALE</option>
                    <option value="2">FEMALE</option>
                </select>
            </td>

        </tr>

         <tr>
             <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Email ID
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td>
                <input type="text" style="width: 225px; text-transform: lowercase;" class="form-control input-sm" disabled
                    id="txtEmail" />
            </td>

            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Reference
            </td>
            <td>
                <input type="text" style="width: 200px;" class="form-control input-sm" id="txtReference" disabled/>
            </td>
             
        </tr>

         <tr>
          
     
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Experience (yrs)
                <%--<label style="color: Red; font-size: small; vertical-align: middle;">*</label>--%>
            </td>
            <td>
                <input type="number" style="width: 80px;" class="form-control input-sm" id="txtexp" disabled/>
            </td>

              <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Staff Type
                <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            </td>
            <td>
                <select class="form-control input-sm" id="ddlTeach" style="width: 125px;" disabled>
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
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;" disabled>
                S.S.C
                <%--<label style="color: Red; font-size: small; vertical-align: middle;">*</label>--%>
            </td>
            
                <%--<input type="text" style="width: 225px; text-transform: uppercase;" class="form-control input-sm"
                    id="txtEducation" />--%>

            <td>
                <select class="form-control input-sm" id="Select1" style="width: 120px;" disabled>
                    <option value="0" selected>--MEDIUM--</option>
                    <option value="1">OTHER</option>
                    <option value="2">ENGLISH</option>
                </select>
            </td>

             <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;" disabled>
                Percentage/Grade
                <%--<label style="color: Red; font-size: small; vertical-align: middle;">*</label>--%>
            </td>
             <td>
                <input type="text" style="width: 200px;" class="form-control input-sm" id="Text1" value="00.00" disabled/>
            </td>

        </tr>

          <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; disabled">
                Graduation
                <%--<label style="color: Red; font-size: small; vertical-align: middle;">*</label>--%>
            </td>
            
                <%--<input type="text" style="width: 225px; text-transform: uppercase;" class="form-control input-sm"
                    id="txtEducation" />--%>

           <td>
                <input type="text" style="width: 200px;" class="form-control input-sm" id="Text5" disabled />
            </td>

             <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Percentage/Grade
                <%--<label style="color: Red; font-size: small; vertical-align: middle;">*</label>--%>
            </td>
             <td>
                <input type="text" style="width: 200px;" class="form-control input-sm" id="Text2" value="00.00" disabled />
            </td>

        </tr>


  <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Post-Graduation
                <%--<label style="color: Red; font-size: small; vertical-align: middle;">*</label>--%>
            </td>
            
                <%--<input type="text" style="width: 225px; text-transform: uppercase;" class="form-control input-sm"
                    id="txtEducation" />--%>

            <td>
                <input type="text" style="width: 200px;" class="form-control input-sm" id="Text6" disabled  />
            </td>

             <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Percentage/Grade
                <%--<label style="color: Red; font-size: small; vertical-align: middle;">*</label>--%>
            </td>
             <td>
                <input type="text" style="width: 200px;" class="form-control input-sm" id="Text3" value="00.00"  disabled/>
            </td>

        </tr>


  <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Specialization
                <%--<label style="color: Red; font-size: small; vertical-align: middle;">*</label>--%>
            </td>
            
                <%--<input type="text" style="width: 225px; text-transform: uppercase;" class="form-control input-sm"
                    id="txtEducation" />--%>

           <td>
                <input type="text" style="width: 200px;" class="form-control input-sm" id="Text7"   disabled />
            </td>

             <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Percentage/Grade
                <%--<label style="color: Red; font-size: small; vertical-align: middle;">*</label>--%>
            </td>
             <td>
                <input type="text" style="width: 200px;" class="form-control input-sm" id="Text4" value="00.00" disabled/>
            </td>

        </tr>

         <tr>
            <td colspan="4" class="style1" style="vertical-align: middle; text-align: center;
                padding-right: 50px;">
                Marks Scored in Interview/Selection Process Out of 10
                <label style="color: Red; font-size: small; vertical-align: middle;">
                    *</label>
                <input type="text" class="form-control input-sm" style="width: 60px; display: inline;"
                    id="txtoutof" maxlength="2" value="00" />
            </td>
        </tr>
        <tr>
            <td colspan="7" class="style1" style="vertical-align: middle; text-align: center; padding-left: 58px;">
                Appointmet Periods: &nbsp;&nbsp;&nbsp;&nbsp;
                <input type="text" class="form-control input-sm" style="width: 150px; display: inline;"
                    id="txtappointdate" placeholder="DD/MM/YYYY" />
                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; To &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <input type="text" class="form-control input-sm" style="width: 125px; display: inline;"
                    id="txtresigndate" placeholder="DD/MM/YYYY" />
    
            </td>

          </tr>

          <tr>
           <td colspan="7" class="style1" style="vertical-align: middle; text-align: center; padding-left: 58px;">
                <span style="color:Blue; font-weight:bold;">Timing:</span>  
            &nbsp;&nbsp;&nbsp;&nbsp;

            In Time: 
            &nbsp;&nbsp;&nbsp;&nbsp;

                            <input type="text" size="10" id="txtEventTime" style="width: 120px; display: inline;" class="form-control input-sm" />
                        
                            <select id="ddlTimeFormat" style="width: 65px; display: inline;" class="form-control input-sm">
                                <option id="1">AM</option>
                                <option id="2">PM</option>
                            </select>

                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;

                            Out Time: 
            &nbsp;&nbsp;&nbsp;&nbsp;

                            <input type="text" size="10" id="txtOutTime" style="width: 120px; display: inline;" class="form-control input-sm" />
                        
                            <select id="Select2" style="width: 65px; display: inline;" class="form-control input-sm">
                                <option id="Option1">AM</option>
                                <option id="Option2">PM</option>
                            </select>

                            </td>
                            </tr>

        <tr>


            <td colspan="4" style="text-align: center;">
                <input type="button" class="btn btn-primary btn-sm" id="btnSubmit" value="SUBMIT" />
                <input type="button" class="btn btn-warning btn-sm" id="btnClear" value="CLEAR"  onclick="window.location.reload();" />
                <input type="button" class="btn btn-danger btn-sm" id="btnExit" value="EXIT"  onclick="window.location='../Home/HomeDashboard'" />
            </td>
        </tr>
        </table>
    <table id="tableUpdate" class="table table-bordered" align="center" style="width: 90%; font-family: Book Antiqua;  text-align:center;">
     <thead>
                <tr style="text-align:center;">
            <td style="width:1%; color:Blue;">
                Sr.No
            </td>
                      <td style="width: 1%; color:Blue;">
                Date
            </td>
               <td style="width: 1%; color:Blue;">
                Applicant ID
            </td>
            <td style="width: 4%; color:Blue;">
                Name
            </td>
            <td style="width: 1%; color:Blue;">
                Contact No.
            </td>
           <td style="width:  2%; color:Blue;">
                Designation
            </td>
            <td style="width: 3%; color:Blue; text-transform: none;display:none;">
                Nature of Appointment 
            </td>
            <td style="width: 2%; color:Blue;">
                Update
            </td>
            <%--<td style="width: 2%;">
                Delete
            </td>--%>
        </tr>
        </thead>
        <tbody>
        </tbody>
    </table>

</asp:Content>

