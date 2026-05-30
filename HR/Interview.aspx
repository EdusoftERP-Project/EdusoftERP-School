<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master"
    AutoEventWireup="true" CodeFile="Interview.aspx.cs" Inherits="HR_Interview" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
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
    </style>
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript">
        $(document).ready(function () {
            $("#hiddendemo").hide();
//            var elementName = $('.pageHead').val();
//            $('#pageHead').text(elementName).attr("href", "../MENUS/HRMenu.aspx");
//            $('#subHead').text('INTERVIEW');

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

            $("#ddlDept").append("<option value='0'>--SELECT--</option>");

            $("#rbtAddition").attr("selected", true);
            $("#rbtUpdation").attr("selected", false);
            $("#txtName").focus();

            if ($("#rbtAddition").is(":checked")) {
                $("#btnUpdate").hide();
                $("#btnSubmit").show();
                $("#txtbankname").focus();
                $("#tableUpdate").hide();
                $("#tableAdd").show();
            }
            else {
                $("#btnUpdate").show();
                $("#btnSubmit").hide();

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

                if ($("#txtdate").val() == "" || $("#txtdate").val().toLowerCase() == "dd/mm/yyyy") {
                    jAlert('Enter interview date', 'Error Message', function (r) {
                        $("#txtdate").focus();
                    });
                    return;
                }

                else if ($("#txtName").val() == "") {
                    jAlert('Enter candidate Name.', 'Error Message', function (r) {
                        $("#txtName").focus();
                    });
                    return;
                }
                else if ($("#txtAddress").val() == "") {
                    jAlert('Enter Address.', 'Error Message', function (r) {
                        $("#txtAddress").focus();
                    });
                    return;
                }

                else if ($("#txtContact").val() == "") {
                    jAlert('Enter Contact Number', 'Error Message', function (r) {
                        $("#txtContact").focus();
                    });
                    return;
                }


                else if ($("#ddlGender").val() == "0") {
                    jAlert('Please select Gender', 'Error Message', function (r) {
                        $("#ddlGender").focus();
                    });
                    return;
                }
                else if ($("#ddlTeach").val() == "0") {
                    jAlert('Please Specify Staff Type', 'Error Message', function (r) {
                        $("#ddlTeach").focus();
                    });
                    return;
                }
                else if ($("#ddlDept").val() == "0") {
                    jAlert('Please Specify Department', 'Error Message', function (r) {
                        $("#ddlDept").focus();
                    });
                    return;
                }
                

//                else if ($("#txtEmail").val() == "") {
//                    jAlert('Please enter email_id', 'Error Message', function (r) {
//                        $("#txtEmail").focus();
//                    });
//                    return;
//                }

                else if ($("#txtPost").val() == "") {
                    jAlert('Please select post', 'Error Message', function (r) {
                        $("#txtPost").focus();
                    });
                    return;
                }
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
                else if ($("#ddlMaritalStatus").val() == "0") {
                    jAlert('Please select Marital Status', 'Error Message', function (r) {
                        $("#ddlMaritalStatus").focus();
                    });
                    return;
                }
                else if ($("#ddlPost").val() == "0") {
                    jAlert('Please select Post', 'Error Message', function (r) {
                        $("#ddlPost").focus();
                    });
                    return;
                }
                else if ($("#ddlappointmentmode").val() == "0") {
                    jAlert('Please select Nature of Apointment', 'Error Message', function (r) {
                        $("#ddlappointmentmode").focus();
                    });
                    return;
                }
                else {
                    $.ajax({
                        type: "POST",
                        url: "Interview.aspx/NewInterviewDetails",
                        data: "{Interview_Date: '" + $("#txtdate").val() + "', Name: '" + $("#txtName").val() + "',Address: '" + $("#txtAddress").val() + "', ContactNo: '" + $("#txtContact").val() + "' , Email: '" + $("#txtEmail").val() + "' ,  Reference: '" + $("#txtReference").val() + "',Post: '" + $("#ddlPost option:selected").text() + "',Experience: '" + $("#txtExperience").val() + "',Education: '" + $("#txtEducation").val() + "',  Remark: '" + $("#txtRemark").val() + "',Gender: '" + $("#ddlGender").val() + "', MarritalStatus: '" + $("#ddlMaritalStatus").val() + "',val:'" + $('input[name=Chknewupdate]:checked').val() + "',apointmentmode:'" + $("#ddlappointmentmode option:selected").text() + "',StaffType: '" + $("#ddlTeach option:selected").text() + "',Dept: '" + $("#ddlDept option:selected").text() + "'}",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {

                            if (msg.d == "-1") {
                                jAlert('HR Interview Details already exists', 'Error Message', function (r) {

                                });
                                return;
                            }
                            else if (msg.d == "-100") {
                                jAlert('Error Occured Please Try Again', 'Error Message', function (r) {

                                });
                                return;
                            }
                            else {
                                jAlert('HR Interview Details Added', 'Information Message', function (r) {
                                    Clear();
                                });
                                return;
                            }
                        },
                        error: function () {
                            jAlert('Loading Error', 'Error Message', function (r) {
                                // $('#txtbatchcode').focus(); 
                            });
                        }
                    });
                }
            });

            $("#btnUpdate").click(function () {
                debugger;
                $.ajax({
                    type: "POST",
                    url: "Interview.aspx/UpdateHRInterview",
                    data: "{Interview_Date: '" + $("#txtdate").val() + "', Name: '" + $("#txtName").val() + "',Address: '" + $("#txtAddress").val() + "', ContactNo: '" + $("#txtContact").val() + "' , Email: '" + $("#txtEmail").val() + "' ,  Reference: '" + $("#txtReference").val() + "',Post: '" + $("#ddlPost option:selected").text() + "',Experience: '" + $("#txtExperience").val() + "',Education: '" + $("#txtEducation").val() + "',  Remark: '" + $("#txtRemark").val() + "',Gender: '" + $("#ddlGender").val() + "', MarritalStatus: '" + $("#ddlMaritalStatus").val() + "', val:'" + $('input[name=Chknewupdate]:checked').val() + "', Id: '" + $("#txtid").val() + "',apointmentmode:'" + $("#ddlappointmentmode option:selected").text() + "',StaffType: '" + $("#ddlTeach option:selected").text() + "',Dept: '" + $("#ddlDept option:selected").text() + "'}",

                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {

                        if (msg.d == "-1") {
                            jAlert('HR details already exists', 'Error Message', function (r) {
                                $('#txtName').focus();
                            });
                            return;
                        }
                        else {
                            jAlert('HR Details updated', 'Information Message', function (r) {
                                Clear();
                            });
                            return;
                        }
                    },
                    error: function (msg) {
                        jAlert('HR Details not updated', 'Error Message', function (r) {
                            $('#txtName').focus();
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

        function GetPostAutocomplete(control) {
            if ($(control)[0].value != "") {
                $.ajax({
                    type: "POST",
                    url: "Interview.aspx/GetPostAutocomplete",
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
                url: "Interview.aspx/EditHR2",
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
                url: "Interview.aspx/DisplayHRInformation",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {                    
                    $("#tableUpdate").find("tbody").empty();
                    var data = JSON.parse(msg.d);
                    $.each(data, function (index, obj) {

                        $("#tableUpdate").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.Name + "</td> <td>" + obj.ContactNo + " </td><td>" + obj.Post + "</td><td>" + obj.Appointmentmode + "</td> <td><a href='javascript:void(0);' style='text-decoration: none;' onclick=EditHR('" + obj.Id + "')>Edit</a></td> <td style='display:none;'> <a href='javascript:void(0);' style='text-decoration: none;'>Delete</a>&nbsp; </td></tr>");
                    });
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;

                }
            });
        }


//        function ValidateMobNumber(txtContact) {
//            var fld = document.getElementById(txtContact);


//            if (fld.value == "") {
//                alert("Please enter your mobile number.");
//                fld.value = "";
//                fld.focus();
//                return false;
//            }
//            else if (isNaN(fld.value)) {
//                alert("The phone number contains illegal characters.");
//                fld.value = "";
//                fld.focus();
//                return false;
//            }
//            else if (!(fld.value.length == 10)) {
//                alert("Please enter 10 digit mobile no.");
//                fld.value = "";
//                fld.focus();
//                return false;
//            }
//        }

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

        }

        function validatecontact(control) {
            debugger;
            var len = control.value.length;
            if (len != '10') {
                jAlert('Contact No is invalid', 'Error Message', function (r) {
                    $("#txtContact").focus();
                });
            }
        }

        function GetPostList() {
            $.ajax({
                type: "POST",
                data: "{}",
                url: "Interview.aspx/GetPostList",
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
                    jAlert('Post cannot be added. Try again.', 'Error Message', function (r) {
                    });
                }
            });
        }

        function GetDepartment() {
            $.ajax({
                type: "POST",
                data: "{}",
                url: "Interview.aspx/GetDepartment",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    $.each(JSON.parse(msg.d), function (index, obj) {
                        $("#ddlDept").append("<option value='" + obj.GroupName + "'>" + obj.GroupName + "</option>");
                    });
                },
                error: function (msg) {
                    jAlert('Post cannot be added. Try again.', 'Error Message', function (r) {
                    });
                }
            });
        }

        GetPostList();
        GetDepartment();
    
    </script>

    <input type="hidden" id="hiddenCode" enableviewstate="true"/>
    <input type="hidden" value="HR" class="pageHead"  />
   <%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        HR >> Interview </span>--%>
    <table style="width: 70%;" class="data-table" id="table1" align="center"
        border="0">
        <tr>
            <td colspan="4" align="center">
                <input type="radio" value="1" id="rbtAddition" checked="checked" class="inputRadio"
                    name="Chknewupdate" />
                ADDITION &nbsp;&nbsp;&nbsp;
                <input type="radio" value="2" id="rbtUpdation" class="inputRadio" name="Chknewupdate" />UPDATION
            </td>
        </tr>
    </table>
    <table style="width: 70%;" class="data-table" id="tableAdd" align="center"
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
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Interview Date
                <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 100px;" id="txtdate"
                    placeholder="DD/MM/YYYY" />
            </td>
        </tr>
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Candidate Name
                <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            </td>
            <td colspan="3">
                <input type="text" class="form-control input-sm" style="width: 350px;" id="txtName" />
            </td>
        </tr>
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Address
                <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            </td>
            <td colspan="3">
                <textarea class="form-control input-sm" style="width: 350px;" rows="4" id="txtAddress"></textarea>
            </td>
        </tr>

        <tr>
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
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Department
                <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            </td>
            <td>
                <select class="form-control input-sm" id="ddlDept" style="width: 130px;">
                </select>
            </td>
          </tr>

        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Contact Number
                <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            </td>
            <td>
                <input type="text" style="width: 125px;" class="form-control input-sm" maxlength="10" id="txtContact" onblur="validatecontact(this)" />
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Gender
                <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            </td>
            <td>
                <select class="form-control input-sm" id="ddlGender" style="width: 130px;">
                    <option value="0" selected>--SELECT--</option>
                    <option value="1">MALE</option>
                    <option value="2">FEMALE</option>
                </select>
            </td>
        </tr>
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Email ID
               <%-- <label style="color: Red; font-size: small; vertical-align: middle;">*</label>--%>
            </td>
            <td>
                <input type="text" style="width: 225px; text-transform: lowercase;" class="form-control input-sm"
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
           <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;
                width: 25%;">
                Desiganation
                <label style="color: Red; font-size: small; vertical-align: middle;">
                    *</label>
            </td>
            <td style="width: 200px;">
                <select id="ddlPost" class="form-control input-sm" style="width: 225px;">
                </select>
            </td>
      <%--      <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Post
                <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            </td>
            <td>
                <input type="text" style="width: 225px; text-transform: uppercase;" class="form-control input-sm"
                    id="txtPost" />
            </td>--%>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Experience (yrs)
                <%--<label style="color: Red; font-size: small; vertical-align: middle;">*</label>--%>
            </td>
            <td>
                <input type="number" style="width: 90px;" class="form-control input-sm" id="txtExperience" />
            </td>
        </tr>
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Education
                <%--<label style="color: Red; font-size: small; vertical-align: middle;">*</label>--%>
            </td>
            <td>
                <input type="text" style="width: 225px; text-transform: uppercase;" class="form-control input-sm"
                    id="txtEducation" />
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Marital Status
                <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            </td>
            <td>
                <select class="form-control input-sm" id="ddlMaritalStatus" style="width: 130px;">
                    <option value="0" selected>--SELECT--</option>
                    <option value="1">MARRIED</option>
                    <option value="2">UNMARRIED</option>
                </select>
            </td>
        </tr>
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Nature of Appointment
            </td>
            <td colspan="3">
               <select class="form-control input-sm" id="ddlappointmentmode" style="width: 225px;">
                    <option value="0" selected>--SELECT--</option>
                    <option value="1">VISITING FACULTY</option>
                    <option value="2">ADMIN</option>
                    <option value="3">PART TIME FACULTY</option>
                    <option value="4">FULL TIME FACULTY</option>
                </select>
            </td>
        </tr>
       <%-- <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Remark
            </td>
            <td colspan="3">
                <textarea class="form-control input-sm" style="width: 350px;" rows="4" id="txtRemark"></textarea>
            </td>
        </tr>
       --%> <tr>
            <td colspan="4" style="text-align: center;">
                <input type="button" class="btn btn-success btn-sm" id="btnSubmit" value="SUBMIT" />
                <input type="button" class="btn btn-success btn-sm" id="btnUpdate" value="UPDATE" />
                <input type="button" class="btn btn-warning btn-sm" id="btnClear" value="CLEAR" onclick="Clear()" />
                <input type="button" class="btn btn-danger btn-sm" id="btnExit" value="EXIT" onclick="window.location='../Home/HomeDashboard'" />
            </td>
        </tr>
    </table>
    <table id="tableUpdate" class="table table-condensed" style="width: 100%;">
     <thead>
        <tr>
            <td style="width:1%;">
                Sr.No
            </td>
            <td style="width: 4%;">
                Name
            </td>
            <td style="width: 1%;">
                Contact No.
            </td>
           <td style="width:  2%;">
                Post
            </td>
            <td style="width: 3%;">
                Nature of Appointment 
            </td>
            <td style="width: 2%;">
                Edit
            </td>
            <td style="width: 2%;display:none;" >
                Delete
            </td>
        </tr>
        </thead>
        <tbody>
        </tbody>
    </table>
</asp:Content>
