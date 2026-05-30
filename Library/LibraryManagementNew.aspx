<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="LibraryManagementNew.aspx.cs" Inherits="Library_LibraryManagementNew" %>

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
<%--===================================================Javascript========================================================--%>

<script type='text/javascript'>
    //Pageload 
    $(document).ready(function () {
        $("#StudentRow").show();
        $("#StaffRow").hide();
       
        
        $('#txtdate')[0].value = fngetDate();
        $("#txtdate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

        $('#txtissuedate')[0].value = fngetDate();
        $("#txtissuedate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });


        $('#txtduedate')[0].value = fngetDate();
        $("#txtduedate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

        //To Disable 
        $("#txtsurname").attr('disabled', true);
        $("#txtname").attr('disabled', true);
        $("#txtfathername").attr('disabled', true);
        $("#txtbatchcode").attr('disabled', true);
        $("#txtregister").attr('disabled', true);
        $("#txtauthorname").attr('disabled', true);
        $("#txtbookstatus").attr('disabled', true);
        $("#txtbooktitle").attr('disabled', true);
        $("#txtcategory").attr('disabled', true);
        $("#txtrackno").attr('disabled', true);
        $("#txtstaffid").attr('disabled', true);
        $("#txtentryno").attr('disabled', true);


//        $("#txtaccessno").bind("keydown", function (e) {
//            debugger;
//            var key = e.which;
//            if (key == 13) {
//                e.preventDefault();
//                fngetData();
//            }
//        });
        $("#txtaccessno").bind("keyup", function (e) {
            debugger;
           
            if (e.which == 13 || e.keyCode == 13) {
                e.preventDefault();
                AruEnterKeyAccNo();
            }
            else {
                fnAccessionAutoComplete();
            }
        });

        $("#txtstdcode").bind("keyup", function (e) {
            debugger;
             var key = e.which; 
            
            if (e.which == 13 || e.keyCode == 13) {
                e.preventDefault();
                AruEnterKeyStudent();
            }
            else {
                fnGetStudentAutoComplete();
            }
            
        });

        $("#txtstaffname").bind("keyup", function (e) {
            debugger;
            var key = e.which;
            fngetAutoStaff();
        });
    });

//Autocomplete
    function fnAccessionAutoComplete() {
        $.ajax({
            type: "POST",
            url: "LibraryManagementNew.aspx/AccessAutoComple",
            data: "{AccessionNo:'" + $("#txtaccessno")[0].value + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                $("#txtaccessno").autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            debugger;
                            $('#txtaccessno')[0].value = LTrim(RTrim(loc_array[0]));
                            $('#txtauthorname')[0].value = LTrim(RTrim(loc_array[2]));
                            $('#txtbookstatus')[0].value = LTrim(RTrim(loc_array[4]));
                            $('#txtbooktitle')[0].value = LTrim(RTrim(loc_array[3]));
                            $('#txtcategory')[0].value = LTrim(RTrim(loc_array[1]));
                            $('#txtrackno')[0].value = LTrim(RTrim(loc_array[5]));
                            getAvailableBooks();
                            getPreviousBooks();
                            return false;
                        }
                    });
            },
            error: function (msg) {
                jAlert('Error Occured', 'Error MEssage', function () {
                });
            }
        });
    }
    
    
    function fngetData() {
        $.ajax({
            type: "POST",
            url: "LibraryManagementNew.aspx/GetDetails",
            data: "{AccessionNo:'" + $("#txtaccessno")[0].value + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                if (msg.d == "[]") {
                    jAlert('Record Not Found', 'Information Message', function () {
                    });
                }
                else {
                    $("#txtauthorname").val(JSON.parse(msg.d)[0].Author);
                    $("#txtbookstatus").val(JSON.parse(msg.d)[0].status);
                    $("#txtbooktitle").val(JSON.parse(msg.d)[0].BookTitle);
                    $("#txtcategory").val(JSON.parse(msg.d)[0].Book_category);
                    $("#txtrackno").val(JSON.parse(msg.d)[0].RackNumber);
                    $("#booktaken").focus();
                }
            },
            error: function (msg) {
            }
        });
    }


    function getAvailableBooks() {
        $.ajax({
            type: "POST",
            url: "LibraryManagementNew.aspx/GetAvailableBooks",
            data: "{Author:'" + $("#txtauthorname")[0].value + "',Category:'" + $("#txtcategory")[0].value + "',Title:'" + $("#txtbooktitle")[0].value + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                var a = msg.d;
                $("#labelVil").html(a);
            },
            error: function (msg) {
                jAlert('Error Occured', 'Error MEssage', function () {
                });
            }
        });
    }


    function fnGetStudentAutoComplete() {
        $.ajax({
            type: "POST",
            url: "LibraryManagementNew.aspx/GetStudentNameAutoComple",
            data: "{StudentCode:'" + $("#txtstdcode")[0].value + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                $("#txtstdcode").autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            debugger;
                            $('#txtstdcode')[0].value = LTrim(RTrim(loc_array[0]));
                            $('#txtsurname')[0].value = LTrim(RTrim(loc_array[1]));
                            $('#txtname')[0].value = LTrim(RTrim(loc_array[2]));
                            $('#txtfathername')[0].value = LTrim(RTrim(loc_array[3]));
                            $('#txtbatchcode')[0].value = LTrim(RTrim(loc_array[4]));
                            $('#txtregister')[0].value = LTrim(RTrim(loc_array[6]));
                            $("#txtduedate")[0].value = LTrim(RTrim(loc_array[7]));
                            $("#txtaccessno").focus();

                            getPreviousBooks();
                            return false;
                        }
                    });
            },
            error: function (msg) {
                jAlert('Error Occured', 'Error MEssage', function () {
                });
            }
        });
    }    
    function AruEnterKeyStudent() {
        var currentValue = $("#txtstdcode").val();
        if (currentValue.trim() !== "") {
            $.ajax({
                type: "POST",
                url: "LibraryManagementNew.aspx/GetStudentNameAutoCompleAru",
                data: "{StudentCode:'" + currentValue + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d && msg.d.length > 0) {
                        var loc_array = msg.d[0].split('|');
                        $('#txtstdcode').val(LTrim(RTrim(loc_array[0])));
                        $('#txtsurname').val(LTrim(RTrim(loc_array[1])));
                        $('#txtname').val(LTrim(RTrim(loc_array[2])));
                        $('#txtfathername').val(LTrim(RTrim(loc_array[3])));
                        $('#txtbatchcode').val(LTrim(RTrim(loc_array[4])));
                        $('#txtregister').val(LTrim(RTrim(loc_array[6])));
                        $("#txtduedate").val(LTrim(RTrim(loc_array[7])));
                        $("#txtaccessno").focus();
                        getPreviousBooks();
                        $("#txtstdcode").prop("disabled", true);
                    }
                    else {
                        jAlert('Please enter the Valid Student Code', 'Alert!', function () {
                            $("#txtstdcode").focus();
                        });
                    }
                },
                error: function (msg) {
                    /*jAlert('Error Occurred', 'Error Message');*/
                    jAlert('Please enter the Valid Student Code', 'Alert!', function () {
                        $("#txtstdcode").focus();
                    });
                }
            });
        }
        else {
            jAlert('Please enter the Student Code', 'Alert!', function () {
                $("#txtstdcode").focus();
            });
        }
    }
    function AruEnterKeyAccNo() {
        var currentValue = $("#txtaccessno")[0].value;
        debugger;
        if (currentValue.trim() !== "") {
            $.ajax({
                type: "POST",
                url: "LibraryManagementNew.aspx/Aru_AccessAutoComple",
                data: "{AccessionNo:'" + currentValue + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d && msg.d.length > 0) {
                        var loc_array = msg.d[0].split('|');
                        $('#txtaccessno')[0].value = LTrim(RTrim(loc_array[0]));
                        $('#txtauthorname')[0].value = LTrim(RTrim(loc_array[2]));
                        $('#txtbookstatus')[0].value = LTrim(RTrim(loc_array[4]));
                        $('#txtbooktitle')[0].value = LTrim(RTrim(loc_array[3]));
                        $('#txtcategory')[0].value = LTrim(RTrim(loc_array[1]));
                        $('#txtrackno')[0].value = LTrim(RTrim(loc_array[5]));
                        getAvailableBooks();
                        getPreviousBooks();
                        $("#txtaccessno").prop("disabled", true);
                    }
                    else {
                        jAlert('Please enter the Valid Accession No.', 'Alert!', function () {
                            $("#txtaccessno").focus();
                        });
                    }
                },
                error: function (msg) {
                    /*jAlert('Error Occurred', 'Error Message');*/
                    jAlert('Please enter the Valid Accession No.', 'Alert!', function () {
                        $("#txtaccessno").focus();
                    });
                }
            });
        }
        else {
            jAlert('Please enter the Accession No.', 'Alert!', function () {
                $("#txtaccessno").focus();
            });
        }
    }
    function fnstudentcode() {
        $.ajax({
            type: "POST",
            url: "LibraryManagementNew.aspx/studentcode1",
            data: "{StudentCode:'" + $("#txtstdcode")[0].value + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                if (msg.d == "[]") {
                    jAlert('Record Not Found', 'Information Message', function () {
                    });
                }
                else {
                    $("#txtsurname").val(JSON.parse(msg.d)[0].SurName);
                    $("#txtname").val(JSON.parse(msg.d)[0].Name);
                    $("#txtfathername").val(JSON.parse(msg.d)[0].Father_Name);
                    $("#txtbatchcode").val(JSON.parse(msg.d)[0].batchCode);
                    $("#txtregister").val(JSON.parse(msg.d)[0].PRN_No);
                    $("#txtduedate").val(JSON.parse(msg.d)[0].DueDate);
                    $("#txtaccessno").focus();

                    getPreviousBooks();
                }
            },
            error: function (msg) {
            }
        });
    }

    function getPreviousBooks() {
        $.ajax({
            type: "POST",
            url: "LibraryManagementNew.aspx/TakenBooks",
            data: "{StudentCode:'" + $("#txtstdcode")[0].value + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                var a = msg.d;
                $("#takenbooks").html(a);
                $("#TakenBooksValue")[0].value = a;
            },
            error: function (msg) {
                jAlert('Error Occured', 'Error MEssgae', function () {
                });
            }
        });
    }

    //To change the page

    function fnRedirect() {
        if ($("#rbtAddition").is(':checked')) {
            window.location = '../Library/LibraryManagementNew.aspx';
        }
        else if ($("#rbtUpdation").is(':checked')) {
            window.location = '../Library/BookReturn.aspx'
        }
    }
    function fnStaffCheck() { 
    debugger;
    if ($("#rbtStudent").is(":checked"))
    {
        location.reload();
        //alert('Student');
        $("#StudentRow").show();
        $("#batchcodeRow").show();
        $("#StaffRow").hide();
        $("#BooksLabel").show();
        $("#takenbooks").show();
        
    }
    else  if($("#rbtStaff").is(":checked"))
    {
        $("#StudentRow").hide();
        $("#StaffRow").show();
        $("#batchcodeRow").hide();
        $("#BooksLabel").show();
        $("#sut").hide();
        $("#sut1").hide();
    }
}
//submit btn

function fninsert() {
    debugger;
    // Validation

    if ($('input[name=CheckStudentStaff]:checked').val() == "1") {
        if ($("#TakenBooksValue")[0].value > 4) {
            jAlert('Can not Taken more than four books', 'Information Message', function () {
            });
            return false;
        }

        //Print MSG Without Fill Textbox
        if ($("#txtstdcode")[0].value == "") {
            jAlert('Plaese Enter StudentCode', 'Information Message', function () {
            });
            return false;
        }
        if ($("#txtbatchcode")[0].value == "") {
            jAlert('Please Enter Correct Student Code', 'Information Message', function () {
            });
            return false;
        }
    }
    if ($('input[name=CheckStudentStaff]:checked').val() == "2") {
        if ($("#txtstaffid")[0].value == "") {
            jAlert('Plaese Enter Staff ID', 'Information Message', function () {
            });
            return false;
        }
    }
  
    if ($("#txtaccessno")[0].value == "") {
        jAlert('Plaese Enter Accession NO', 'Information Message', function () {
        });
        return false;
    }
    if ($("#txtcategory")[0].value == "") {
        jAlert('Plaese Enter Correct Category NO', 'Information Message', function () {
        });
        return false;
    }
    if ($("#booktaken")[0].value == "") {
        jAlert('Plaese Enter No of Books', 'Information Message', function () {
        });
        return false;
    }
    var a = parseInt($("#booktaken")[0].value) + parseInt($("#TakenBooksValue")[0].value)
    if (a > 4) {
        jAlert('Only Four books are allowed at a Time', 'Information Message', function () {
        });
        return false;
    }

    // Click On Submit Btn
    $.ajax({
        type: "POST",
        url: "LibraryManagementNew.aspx/InsetMethod",
        data: "{StudentCode:'" + $("#txtstdcode")[0].value + "',AccessionNo:'" + $("#txtaccessno")[0].value + "',BooksTaken:'" + $("#booktaken")[0].value + "',IssueDate:'" + $("#txtissuedate")[0].value + "',DueDate:'" + $("#txtduedate")[0].value + "',RadioVal:'" + $('input[name=CheckStudentStaff]:checked').val() + "',StaffID:'" + $("#txtstaffid")[0].value + "'}",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (msg) {
            debugger;
            $("#btnsubmit").attr('disabled', true);
            if (msg.d == "-10") {
                jAlert('Book Not Available', 'Information Message', function () {
                });
            }
            else if (msg.d == "-100") {
                jAlert('something went wrong please try again', 'Information Message', function () {
                });
            }
            else {
                var a = msg.d;
                //$("#txtentryno")[0].value = a;
                //$("#txtentryno").attr('disabled', true);
                $("#txtentryno").html(a);
                $("#txtentryno").attr('disabled', true);                
                jAlert('Book Issued Successfully', 'Message', function () {
                    window.location.reload();
                });
            }
        },
        error: function (msg) {
            jAlert('something went wrong please try again', 'Alert', function () {

            });
        }
    });
    }
    function fngetAutoStaff() {
        $.ajax({
            type: "POST",
            url: "LibraryManagementNew.aspx/GetStaffName",
            data: "{StaffName:'" + $("#txtstaffname")[0].value + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                $("#txtstaffname").autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            debugger;
                            $('#txtstaffid')[0].value = LTrim(RTrim(loc_array[1]));
                            $('#txtstaffname')[0].value = LTrim(RTrim(loc_array[0]));
                            $('#txtduedate')[0].value = LTrim(RTrim(loc_array[2]));
                            $("#txtaccessno").focus();

                            return false;
                        }
                    });
            },
            error: function (msg) {
                jAlert('Error Occured', 'Error MEssage', function () {
                });
            }
        });  
    }



    
</script>

<%--===================================================HTML========================================================--%>
 <input type='hidden' id='TakenBooksValue'>
<%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Library >> Books Issued</span>--%>
       
       <div class="header" style="color:White;padding-left:0px;display:none;">
       <center><table>
       <tr>
            <td colspan="5" >
            <center>
                <input type="radio" value="1" id="rbtAddition" checked="checked" class="inputRadio" name="Chknewupdate" onclick='fnRedirect();' />BOOK ISSUE&nbsp;&nbsp;&nbsp;
                <input type="radio" value="2" id="rbtUpdation" class="inputRadio" name="Chknewupdate" onclick='fnRedirect();'/>BOOK RETURN</center>
            </td>
        </tr>
       </table></center>
       </div>
       

       <div class="header" style="background-color:#D6E5F5;color:#050D14;padding-left:0px;">
        <center><table>
        <tr>
            <td colspan="5">
                <input type="radio" value="1" id="rbtStudent" checked="checked" class="inputRadio"
                    name="CheckStudentStaff" onclick="fnStaffCheck();" />Student &nbsp;&nbsp;&nbsp;
                <input type="radio" value="2" id="rbtStaff" class="inputRadio" name="CheckStudentStaff" onclick="fnStaffCheck();" />Staff
            </td>
        </tr>   
       </table></center>
       </div>


       <%--<table style="width: 100%; font-family:Book Antiqua;" class="data-table" id="table1" align="center" border="0" >
       </table>--%>



       <table style="width: 90%; font-family:Book Antiqua" class="table table-bordered" id="table2" align="center" border="0" >
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Date
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 170px;" id="txtdate"
                    placeholder="DD/MM/YYYY" />
            </td>
             <td class="style1" id="sut" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                StudentCode
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
    <td id="sut1">
                <input type="text" class="form-control input-sm" style="width: 170px;" id="txtstdcode"  />
            </td>
            
                     <td id='BooksLabel'><span style='color:black;'>Books Taken: <label id='takenbooks' style='text-align:center;color:Red;'>0</label></span> </td>
        </tr>
        
        <tr id='StudentRow'>
           
             <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Surname
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
             <td>
                <input type="text" class="form-control input-sm" style="width: 170px;" id="txtsurname" />
            </td>
             <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Name
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
             <td>
                <input type="text" class="form-control input-sm" style="width: 170px;" id="txtname" />
            </td>
            <td style="display:none;">
                <input type="text" class="form-control input-sm" style="width: 170px;" id="txtfathername" />
            </td>
        </tr>
         <tr id='StaffRow'>
              <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Staff Name
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
             <td >
                <input type="text" class="form-control input-sm" style="width: 270px;" id="txtstaffname" />
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Staff ID
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
             <td colspan='2'>
                <input type="text" class="form-control input-sm" style="width: 170px;" id="txtstaffid" />
            </td>
           
         </tr>
            <tr id='batchcodeRow'>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Batch code
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 170px;" id="txtbatchcode"/>
            </td>
            
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
          Registration No
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 170px;" id="txtregister" />
            </td>
            <td></td>
        </tr>
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Accession No:
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 170px;" id="txtaccessno"/>
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
          Category
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>

            <td>
                <input type="text" class="form-control input-sm" style="width: 170px;" id="txtcategory" />
            </td>
            <td></td>
        </tr>
         <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
             Author Name
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 170px;" id="txtauthorname"/>
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
         Book Title
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 170px;" id="txtbooktitle" />
            </td>
            <td>Available Books: <span style='color:Red;'><label id='labelVil'>0</label></span></td>
        </tr>
           <tr>
             <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
         Book Status
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>

            <td>
                <input type="text" class="form-control input-sm" style="width: 170px;" id="txtbookstatus" />
            </td>
              <td class="style1" style="vertical-align: middle; text-align: Right; padding-right: 10px;">
              From Rack Number
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
               <td>
                <input type="text" class="form-control input-sm" style="width: 170px;" id="txtrackno" />
            </td>
           
           
            <td></td>
            </tr>
            <tr>
             <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Issue Date
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 170px;" id="txtissuedate" 
                placeholder="DD/MM/YYYY"   />
                
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
        Due Date
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 170px;" id="txtduedate" 
                placeholder="DD/MM/YYYY"   />
                </td>
            
            </td>
        <%-- <td class="style1" style="vertical-align: middle; text-align: center; padding-right: 10px;">
                Entry No
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>--%>
           <%-- <td> Entry No
                <input type="text" class="form-control input-sm" style="width: 170px;" id="txtentryno" />
            </td>--%>

                <td>Issued No : <span style='color:Red;'><label id='txtentryno'></label></span></td>
            </tr>
            <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;display:none;" >
             No.of Book Taken
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td style='display:none;'>
           <input type="text" class="form-control input-sm" style="width: 170px;" id="booktaken" value='1' />
            </td>
            <td colspan='4'></td>
           </tr>
              
            <tr>
             
                <td colspan="5" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fninsert();" />
                    <input class="button" id="btnview" value="Display & Print" type="button" onclick="ShowmodaldialogueBox();"
                        disabled="disabled" style="width: 130px; display: none;" />
                    <input class="button" id="btnclear" value="Clear" type="button" onclick="window.location.reload()='../Library/LiabraryManagement.aspx'" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
       </table>

</asp:Content>

