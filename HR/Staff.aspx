<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" 
CodeFile="Staff.aspx.cs" Inherits="HR_Staff" %>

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
   <%-- <link href="../Content/css/JAlertUI.css" rel="stylesheet" type="text/css" />--%>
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
    </style>
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript">
        $(document).ready(function () {
            debugger;
            //            var elementName = $('.pageHead').val();
            //            $('#pageHead').text(elementName).attr("href", "../MENUS/HRMenu.aspx");
            //            $('#subHead').text('STAFF');
            $('#txtdate')[0].value = fngetDate();
            //    $('#table1').hide();
            $("#tableUpdate").hide();
            $("#txtdate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });
            $("#txtDateofBirth").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });
            $("#txtJoiningDate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });


            $("#txtintime").mask("99:99", { placeholder: 'HH:MM' });
            $("#txtouttime").mask("99:99", { placeholder: 'HH:MM' });


            $("#txtdate").click(function () {
                return validateDate($("#txtdate")[0].value, "#txtdate");
            });

            $("#txtDateofBirth").blur(function () {
                //return validateDate($("#txtdate")[0].value, "#txtdate");
                getAge(this);
            });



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



            $("#txtdate").blur(function () {

                if ($("#txtdate")[0].value != "")
                    return validateDate($("#txtdate")[0].value, "#txtdate");
                else
                    $("#txtdate").focus();
            });
            $('#txtName').bind('keyup', function (e) {
                fnPostdetails($('#txtName'));
            });


            $("#btnSubmit").click(function () {
                debugger;
                if ($("#ddlPost").val() == "0") {
                    jAlert('Please select Post', 'Error Message', function (r) {
                        $("#ddlPost").focus();
                    });
                    return;
                }
                else if ($("#txtName").val() == "") {
                    jAlert('Enter candidate Name.', 'Error Message', function (r) {
                        $("#txtName").focus();
                    });
                    return;
                }
                //                else if ($("#txtDateofBirth").val() == "") {
                //                    jAlert('Enter candidate Date of birth.', 'Error Message', function (r) {
                //                        $("#txtDateofBirth").focus();
                //                    });
                //                    return;
                //                }
                //                else if ($("#txtApproved").val() == "") {
                //                    jAlert('Enter Approved.', 'Error Message', function (r) {
                //                        $("#txtApproved").focus();
                //                    });
                //                    return;
                //                }
                //                else if ($("#txtDocuments").val() == "") {
                //                    jAlert('Enter Documents.', 'Error Message', function (r) {
                //                        $("#txtDocuments").focus();
                //                    });
                //                    return;
                //                }
                else {

                    $.ajax({
                        type: "POST",
                        data: "{Staff_ID: '" + $("#txtid").val() + "', DOB: '" + $("#txtDateofBirth").val() + "',Approved_By: '" + $("#txtApproved").val() + "', Documents: '" + $("#txtDocuments").val() + "', val:'" + $('input[name=Chknewupdate]:checked').val() + "',landline:'" + $("#txtContact").val() + "',Blood:'" + $("#ddlblood option:selected").text() + "',Age:'" + $("#txtage").val() + "', Name: '" + $("#txtName").val() + "', Qualification: '" + $("#txtEducation").val() + "', Address: '" + $("#txtAddress").val() + "', Email: '" + $("#txtEmail").val() + "'}",
                        url: "Staff.aspx/NewStaffEntry",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            debugger;
                            if (msg.d == "-1") {
                                jAlert('Staff already exists', 'Error Message', function (r) {
                                    $('#ddlBank').focus();
                                });
                                return;
                            }
                            else if (msg.d == "-10") {
                                jAlert('Error Ocuured Please Try Again', 'Error Message', function (r) {
                                    Clear();
                                });
                                return;
                            }
                            else if (msg.d == "201") {
                                jAlert('Staff Updated Succesfully', 'Information Message', function (r) {
                                    Clear();
                                });
                                return;
                            }
                            else {
                                var abc = msg.d.split(' ');
                                jAlert('Staff Added <br/> UserName is "'+abc[0]+'"<br/> Password is "' + abc[1] + '" ', 'Information Message', function (r) {
                                    Clear();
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




            function OnblurPostCode(ld) {
                $('#txtName').blur(function () {
                    if ($('#txtName')[0].value == "") {
                        jAlert('please enter value', 'warning message', function (r) {
                            $('#txtName').focus();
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



            function DisplayHRInformation() {
                debugger;
                $.ajax({
                    type: "POST",
                    data: "{}",
                    url: "Staff.aspx/DisplayHRInformation",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        $("#tableUpdate").find("tbody").empty();
                        var data = JSON.parse(msg.d);
                        $.each(data, function (index, obj) {

                         // $("#tableUpdate").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.Name + "</td> <td>" + obj.ContactNo + " </td><td>" + obj.Post + "</td><td>" + obj.Appointmentmode + "</td> <td><a href='javascript:void(0);' style='text-decoration: none;' onclick=EditHR('" + obj.Id + "')>Edit</a></td> <td> <a href='javascript:void(0);' style='text-decoration: none;'>Delete</a>&nbsp; </td></tr>");
                            $("#tableUpdate").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.Name + "</td> <td>" + obj.ContactNo + " </td><td>" + obj.Post + "</td><td>" + obj.Appointmentmode + "</td> <td><a href='javascript:void(0);' style='text-decoration: none;' onclick=EditHR('" + obj.Id + "')>Edit</a></td></tr>");
                        });
                    },
                    error: function (msg) {
                        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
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

            function EditHR2(Id) {
                debugger;
                $("#rbtUpdation").attr("checked", true);
                $("#tableAdd").show();
                $("#tableUpdate").hide();
                $("#txtdate").attr("disabled", true);
                $("#btnsubmit").val('Update');
                EditHR3(Id);
                EditHR4(Id);
               
            }


            function EditHR3(Id) {
                // string str=msg.d[0].Post;
                debugger;
                $.ajax({
                    type: "POST",
                    data: "{Id: '" + Id + "'}",
                    url: "Staff.aspx/EditHR2",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                     //   $("#txtdate").val(JSON.parse(msg.d)[0].Interview_Date);
                        $("#txtName").val(JSON.parse(msg.d)[0].Name);
                        $("#txtAddress").val(JSON.parse(msg.d)[0].Address);
                        $("#txtContact").val(JSON.parse(msg.d)[0].ContactNo);
                        $("#ddlGender").val(JSON.parse(msg.d)[0].Gender);
                        $("#txtEmail").val(JSON.parse(msg.d)[0].Email);
                        $("#txtReference").val(JSON.parse(msg.d)[0].Reference);
                        $("#txtPost").val(JSON.parse(msg.d)[0].Post);
                        $("#txtexp").val(JSON.parse(msg.d)[0].Experience);
                        $("#txtEducation").val(JSON.parse(msg.d)[0].Education);
                        $("#txtRemark").val(JSON.parse(msg.d)[0].Remark);
                        $("#ddlMaritalStatus").val(JSON.parse(msg.d)[0].MarritalStatus);
                        $("#txtid").val(JSON.parse(msg.d)[0].Id);
                        $('#hiddenCode').val(JSON.parse(msg.d)[0].Id);
                        // $('#ddlPost').children('option').remove();
                        $("#ddlPost").empty();
                        $("#ddlPost").append("<option value='NA'>" + (JSON.parse(msg.d)[0].Post) + "</option>").attr("selected", "selected");
                        GetPostList();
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
                    url: "Staff.aspx/EditHR4",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        $("#txtDateofBirth").val(JSON.parse(msg.d)[0].DOB);
//                        $("#txtreport").val(JSON.parse(msg.d)[0].Report_Order);
//                        $("#txtcoa").val(JSON.parse(msg.d)[0].COANo);
//                        $("#txtaadharno").val(JSON.parse(msg.d)[0].Aadhar_No);
//                        $("#txtpanno").val(JSON.parse(msg.d)[0].Pan_No);
//                        $("#txtintime").val(JSON.parse(msg.d)[0].IN_Time);
//                        $("#txtouttime").val(JSON.parse(msg.d)[0].OUT_Time);
//                        $("#txtJoiningDate").val(JSON.parse(msg.d)[0].Joining_Date);

                        $("#txtlandline").val(JSON.parse(msg.d)[0].LandlineNo);
                        $("#txtApproved").val(JSON.parse(msg.d)[0].Approved_By);
                        $("#txtApproved").val(JSON.parse(msg.d)[0].Approved_By);
                        $("#txtDocuments").val(JSON.parse(msg.d)[0].Documents);
                        $("#txtage").val(JSON.parse(msg.d)[0].Age);
                        $("#ddlblood").empty();
                        $("#ddlblood").append("<option value='NA'>" + (JSON.parse(msg.d)[0].BloodGroup) + "</option>").attr("disabled", "disabled");
                        GetPostList();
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
                url: "Staff.aspx/EditStaff",
                data: "{Name:'" + $(control)[0].value + "',Post:'" + $("#ddlPost option:selected").text() + "', State: '" + ($("#rbtAddition").is(":checked") == "1" ? "1" : $("#rbtUpdation").is(":checked") == "1" ? "2" : "0") + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {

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
                          // $('#txtJoiningDate')[0].value = LTrim(RTrim(loc_array[7]));


                            return false;
                        }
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
        }

       

        function GetPostList() {

            $.ajax({
                type: "POST",
                data: "{}",
                url: "OfferLetter.aspx/GetPostList",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                 //   $("#ddlPost").empty();
                 //   $("#ddlPost").append("<option value='0'>--SELECT--</option>");
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        $("#ddlPost").append("<option value='" + obj.Id + "'>" + obj.Post + "</option>");
                    });
                },
                error: function (msg) {
                    jAlert('Post cannot be added. Try again.', 'Error Message', function (r) {
                    });
                }
            });
        }
        GetPostList();

    </script>
  
    <input type="hidden" value="HR" class="pageHead"  />
   <%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        HR >> Staff Master</span>--%>
       <table style="width: 70%;" class="table table-bordered" id="table1" align="center"
        border="0" >
        <tr>
            <td colspan="4" align="center" >
                <input type="radio" value="1" id="rbtAddition" checked="checked" class="inputRadio"
                    name="Chknewupdate" />ADDITION &nbsp;&nbsp;&nbsp;
                <input type="radio" value="2" id="rbtUpdation" class="inputRadio" name="Chknewupdate" />UPDATION
            </td>
        </tr>
        <%-- <tr>
            <td colspan="4" align="center">
                <input type="radio" value="1" id="Radio1" checked="checked" class="inputRadio"
                    name="Chknewupdate" />
                ADDITION &nbsp;&nbsp;&nbsp;
                <input type="radio" value="2" id="Radio2" class="inputRadio" name="Chknewupdate" />UPDATION
            </td>
        </tr>--%>
    </table>

  <%--  <table style="width: 70%;" class="table table-bordered" id="tableAdd" align="center"
        border="0">
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Date
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 170px;" id="txtdate"
                    placeholder="DD/MM/YYYY" />
            </td>
            <td  class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Employee ID
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;
                display: none;">
                ID
            </td>
            <td>
                <input type="text" style="width: 200px;" class="form-control input-sm" id="txtid"
                    readonly="readonly"/>
            </td>
        </tr>
        <tr>
           <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;
                width: 25%;">
                Post
                <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            </td>
            <td style="width: 200px;">
                <select id="ddlPost" class="form-control input-sm" style="width: 200px;">
                </select>
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Name
                <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 225px;" id="txtName" />
            </td>
        </tr>
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Address
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td >
                <textarea class="form-control input-sm" style="width: 200px;" rows="2" id="txtAddress"></textarea>
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Date-of-Birth
                <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 170px;" id="txtDateofBirth"
                    placeholder="DD/MM/YYYY" />
            </td>
        </tr>
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Contact Number
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td>
                <input type="text" style="width: 200px;" class="form-control input-sm" id="txtContact" onblur="return ValidateMobNumber('txtContact')" />
            </td>
             <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Email ID
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td>
                <input type="text" style="width: 225px; text-transform: lowercase;" class="form-control input-sm"
                    id="txtEmail" />
            </td>
        </tr>
       
        <tr>
             <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Gender
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td>
                <select class="form-control input-sm" id="ddlGender" style="width: 200px;">
                    <option value="0" selected>--SELECT--</option>
                    <option value="1">MALE</option>
                    <option value="2">FEMALE</option>
                </select>
            </td>
             <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Marital Status
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td>
                <select class="form-control input-sm" id="ddlMaritalStatus" style="width: 200px;">
                    <option value="0" selected>--SELECT--</option>
                    <option value="1">MARRIED</option>
                    <option value="2">UNMARRIED</option>
                </select>
            </td>
        </tr>
        <tr>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Qualification
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td>
                <input type="text" style="width: 225px; text-transform: uppercase;" class="form-control input-sm"
                    id="txtEducation" />
            </td>
           <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Joining Date
                 <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 50px;" id="txtJoiningDate"
                    placeholder="DD/MM/YYYY" />
            </td>
        </tr>
        <tr>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Report Order
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td>
                <input type="text" style="width: 225px; text-transform: uppercase;" class="form-control input-sm"
                    id="txtreport" />
            </td>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                COA Reg. No.
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td>
                <input type="text" style="width: 225px; text-transform: uppercase;" class="form-control input-sm"
                    id="txtcoa" />
            </td>
         </tr>
         <tr>
        <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Blood Group
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td>
                <select class="form-control input-sm" id="ddlblood" style="width: 225px;">
                    <option value="0" selected>--SELECT--</option>
                    <option value="1">A +</option>
                    <option value="2">A -</option>
                    <option value="3">B +</option>
                    <option value="4">B -</option>
                    <option value="5">O +</option>
                    <option value="6">O -</option>
                    <option value="7">AB +</option>
                    <option value="8">AB -</option>
                </select>
            </td>
         <%--<td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Bio ID
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td>
                <input type="text" style="width: 225px; text-transform: uppercase;" class="form-control input-sm"
                    id="Text2" />
            </td>
         --%>
       <%--  </tr>
         <tr>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Aadhar No.
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td>
                <input type="text" style="width: 225px; text-transform: uppercase;" class="form-control input-sm"
                    id="txtaadharno" />
            </td>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Pan No.
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td>
                <input type="text" style="width: 225px; text-transform: uppercase;" class="form-control input-sm"
                    id="txtpanno" />
            </td>
         </tr>
         <tr>
        <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                IN TIME
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td>
                 <input type="text" size="10" id="txtintime" style="width: 50px;" class="form-control input-sm" />
                 <select id="ddlintime" style="width: 65px;display:inline;" class="form-control input-sm">
                                <option id="1">AM</option>
                                <option id="2">PM</option>
                            </select>
            </td>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                OUT TIME
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td>
                <input type="text" size="10" id="txtouttime" style="width: 50px;" class="form-control input-sm" />
                 <select id="ddlouttime" style="width: 65px;display:inline;" class="form-control input-sm">
                                <option id="Option1">AM</option>
                                <option id="Option2">PM</option>
                            </select>
            </td>
         </tr>
        <tr>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Approved By
                 <%--<label style="color: Red; font-size: small; vertical-align: middle;">*</label>--%>
         <%--   </td>
            <td>
             <input type="text" style="width: 225px; text-transform: uppercase;" class="form-control input-sm"
                    id="txtApproved" />
            </td>
        <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
               Documents
           
            </td>
            <td>
             <input type="text" style="width: 225px; text-transform: uppercase;" class="form-control input-sm"
                    id="txtDocuments" />
            </td>
            <td colspan="2">
            </td>
        </tr>
        <tr>
            
        </tr>
        <tr>
            <td colspan="4" style="text-align: center;">
                <input type="button" class="btn btn-primary btn-sm" id="btnSubmit" value="SUBMIT" />
                <input type="button" class="btn btn-primary btn-sm" id="btnClear" value="CLEAR" onclick="Clear()" />
                <input type="button" class="btn btn-primary btn-sm" id="btnExit" value="EXIT"  onclick="window.location='../Home/HomeDashboard'" />
            </td>
        </tr>
    </table>--%>


     <table style="width: 70%;" class="table table-bordered" id="tableAdd" align="center"
        border="0">
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Date
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 170px;" id="txtdate"
                    placeholder="DD/MM/YYYY" />
            </td>
            <td  class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Employee ID
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;
                display: none;">
                ID
            </td>
            <td>
                <input type="text" style="width: 200px;" class="form-control input-sm" id="txtid"
                    readonly="readonly"/>
            </td>
        </tr>
        <tr>
           <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;
                width: 25%;">
                Post
                <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            </td>
            <td style="width: 200px;">
                <select id="ddlPost" class="form-control input-sm" style="width: 200px;">
                </select>
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Name
                <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 225px;" id="txtName" />
            </td>
        </tr>
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;" rowspan='3'>
                Address
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td rowspan='3'>
                <textarea class="form-control input-sm" style="width: 200px;" rows="4" id="txtAddress"></textarea>
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Email ID
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td>
                <input type="text" style="width: 225px; text-transform: lowercase;" class="form-control input-sm"
                    id="txtEmail" />
            </td>
        </tr>
         <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Qualification
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td>
                <input type="text" style="width: 225px; text-transform: uppercase;" class="form-control input-sm"
                    id="txtEducation" />
            </td>
        </tr>
         <tr>
          <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Experience
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td>
                <input type="text" style="width: 225px; text-transform: uppercase;" class="form-control input-sm"
                    id="txtexp" />
            </td>
        </tr>
         <tr>
             <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Gender
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td>
                <select class="form-control input-sm" id="ddlGender" style="width: 200px;">
                    <option value="0" selected>--SELECT--</option>
                    <option value="1">MALE</option>
                    <option value="2">FEMALE</option>
                </select>
            </td>
             <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Marital Status
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td>
                <select class="form-control input-sm" id="ddlMaritalStatus" style="width: 200px;">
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
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;" rowspan='2'>
                Mobile Number
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td rowspan='2'>
                <input type="text" style="width: 200px;" class="form-control input-sm" id="txtContact" maxlength="10" onblur="return ValidateMobNumber('txtContact')" />
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Landline Number
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td>
                <input type="text" style="width: 200px;" class="form-control input-sm" id="txtlandline" maxlength="10" onblur="return ValidateMobNumber('txtContact')" />
            </td>
        </tr>
        <tr>
        <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Blood Group
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td>
                <select class="form-control input-sm" id="ddlblood" style="width: 225px;">
                    <option value="0" selected>--SELECT--</option>
                    <option value="1">A +</option>
                    <option value="2">A -</option>
                    <option value="3">B +</option>
                    <option value="4">B -</option>
                    <option value="5">O +</option>
                    <option value="6">O -</option>
                    <option value="7">AB +</option>
                    <option value="8">AB -</option>
                </select>
            </td>
        </tr>
         <tr>
          <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
               Documents
           
            </td>
            <td>
             <input type="text" style="width: 225px; text-transform: uppercase;" class="form-control input-sm"
                    id="txtDocuments" />
            </td>
            
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Approved By
           </td>
            <td>
             <input type="text" style="width: 225px; text-transform: uppercase;" class="form-control input-sm"
                    id="txtApproved" />
            </td>
        </tr>
     <tr>
            <td colspan="4" style="text-align: center;">
                <input type="button" class="btn btn-primary btn-sm" id="btnSubmit" value="SUBMIT" />
                <input type="button" class="btn btn-primary btn-sm" id="btnClear" value="CLEAR"  onclick="Clear()" />
                <input type="button" class="btn btn-primary btn-sm" id="btnExit" value="EXIT"  onclick="window.location='../Home/HomeDashboard'" />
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
           <%-- <td style="width: 2%;">
                Delete
            </td>--%>
        </tr>
        </thead>
        <tbody>
        </tbody>
    </table></asp:Content>

