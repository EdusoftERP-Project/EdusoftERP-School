<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master"
    AutoEventWireup="true" CodeFile="Attendance.aspx.cs" Inherits="HR_Attendance" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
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
<%--    <link href="../Content/css/JAlertUI.css" rel="stylesheet" type="text/css" />--%>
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
            GetStaffList();
            $("#tableUpdate").hide();

            $('#ddlStaff').on('change', function () {
                $('#tableUpdate').show();
                if ($("#rbtAddition").is(":checked")) {
                    DisplayByStaffInfo();
                }
                else {
                    DisplayByStaffInfoUpdate();
                }
            });

            $('#ddlPost').on('change', function () {
                $('#tableUpdate').show();
                if ($("#rbtAddition").is(":checked")) {
                    DisplayByPostInfo();
                }
                else {
                    DisplayByPostInfoUpdate();
                }
            });
            $('#txtdate')[0].value = fngetDate();
            $('#txtdate').mask('99/99/9999', { placeholder: 'DD/MM/YYYY' });

            $('#txtdate')[0].value = fngetDate();
            onBlurDate($('#ddlmonth')[0].value);

            $("#rbtAddition").attr("selected", true);
            $("#rbtUpdation").attr("selected", false);
            $("#ddlPost").focus();

            if ($("#rbtAddition").is(":checked")) {
                $("#tableupdate").show();
            }
            else {
                $("#tableUpdate").show();
            }

            $("#rbtAddition").on("click", function () {

                if ($("#rbtAddition").is(":checked")) {
                    $("#tableUpdate").show();
                }
                else {
                    $("#tableUpdate").show();
                }
            });

            $("#rbtUpdation").on("click", function () {
                if ($("#rbtUpdation").is(":checked")) {
                    $("#tableUpdate").show();

                }
                else {
                    $("#tableUpdate").show();
                }
            });
        });

        function DisplayByStaffInfo() {
            debugger
            deleteRow('tableUpdate');
            $.ajax({
                type: "POST",
                url: "Attendance.aspx/DisplayByStaffInfo",
                data: "{Staff_Id:'" + $("#ddlStaff option:selected").text() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        $("#tableUpdate").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.Post + "</td> <td>" + obj.Name + " </td><td> <input type='text' class='form-control input-sm' style='width: 100px;text-transform: uppercase;' id='tdinternal_" + (index + 1) + "' maxlength='1' onkeydown= AddAttendance(this)  onkeyup=SaveAttendanceDetails('" + obj.Id + "') ></td></tr>");
                    });
                    $('#txtid').val(JSON.parse(msg.d)[0].Id);
                },
                error: function (result) {
                    alert("error");
                }
            });
        }

        function DisplayByStaffInfoUpdate() {
            debugger;
            deleteRow('tableUpdate');
            $.ajax({
                type: "POST",
                url: "Attendance.aspx/DisplayByStaffInfoUpdate",
                data: "{Staff_Id:'" + $("#ddlStaff option:selected").text() + "', AttendanceDate: '" + $("#txtdate").val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        $("#tableUpdate").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.Post + "</td> <td>" + obj.Name + " </td><td> <input type='text' class='form-control input-sm' style='width: 100px;text-transform: uppercase;' id='tdinternal_" + (index + 1) + "' maxlength='1' onkeydown=UpdateAttendance(this) onkeyup=SaveAttendanceDetails('" + obj.Id + "') value=" + obj.Present + "></td></tr>");
                    });
                    $('#txtid').val(JSON.parse(msg.d)[0].Id);
                },
                error: function (result) {
                    alert("error");
                }
            });
        }

        function DisplayByPostInfo() {
            debugger
            deleteRow('tableUpdate');
            $.ajax({
                type: "POST",
                url: "Attendance.aspx/DisplayByPostInfo",
                data: "{Post:'" + $("#ddlPost option:selected").text() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        $("#tableUpdate").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.Post + "</td> <td>" + obj.Name + " </td><td> <input type='text' class='form-control input-sm' style='width: 100px;text-transform: uppercase;' id='tdinternal_" + (index + 1) + "' maxlength='1' onkeydown= AddAttendance(this)  onkeyup=SaveAttendanceDetails('" + obj.Id + "') ></td></tr>");
                    });
                    $('#txtid').val(JSON.parse(msg.d)[0].Id);
                },
                error: function (result) {
                    alert("error");
                }
            });
        }

        function DisplayByPostInfoUpdate() {
            debugger;
            deleteRow('tableUpdate');
            $.ajax({
                type: "POST",
                url: "Attendance.aspx/DisplayByPostInfoUpdate",
                data: "{Post:'" + $("#ddlPost option:selected").text() + "', AttendanceDate: '" + $("#txtdate").val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        $("#tableUpdate").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.Post + "</td> <td>" + obj.Name + " </td><td> <input type='text' class='form-control input-sm' style='width: 100px;text-transform: uppercase;' id='tdinternal_" + (index + 1) + "' maxlength='1' onkeydown=UpdateAttendance(this) onkeyup=SaveAttendanceDetails('" + obj.Id + "') value=" + obj.Present + "></td></tr>");
                    });
                    $('#txtid').val(JSON.parse(msg.d)[0].Id);
                },
                error: function (result) {
                    alert("error");
                }
            });
        }

        function SaveAttendanceDetails(Id) {

            $('#txtid')[0].value = Id;
        }

        // Insertion 
        function AddAttendance(obj) {
            if (this.event.which == 13) {
                if (obj.value.toLowerCase() == "a" || obj.value.toLowerCase() == "p") {
                    $.ajax({
                        type: "POST",
                        url: "Attendance.aspx/InsertAttendanceDetails",
                        data: "{StaffAttendanceId:'" + $("#txtid").val() + "', AttendanceDate: '" + $("#txtdate").val() + "', Day_Type: '" + $("#ddldays").val() + "', Month: '" + $("#ddlmonth").val() + "', Present: '" + $("#" + obj.getAttribute('id')).val() + "', val: '" + ($("#rbtAddition").is(":checked") == true ? 1 : 0) + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            if (msg.d == "-1") {
                                jAlert('Attendance already exists.');
                            }
                            else {
                                var index = obj.getAttribute('id').split('_')[1];
                                var string = "tdinternal_" + (parseInt(index) + 1);
                                document.getElementById(string).focus();
                            }
                        },
                        error: function (result) {
                            console.log("Error: " + result);
                        }
                    });
                }
                else {
                    document.getElementById(obj.getAttribute('id')).focus();
                }
            }
            else {
                document.getElementById(obj.getAttribute('id')).focus();
            }
        }

        //Updation
        function UpdateAttendance(obj) {
            debugger;
            if (this.event.which == 13) {
                if (obj.value.toLowerCase() == "a" || obj.value.toLowerCase() == "p") {

                    $.ajax({
                        type: "POST",
                        url: "Attendance.aspx/UpdateAttendanceDetails",
                        data: "{StaffAttendanceId:'" + $("#txtid").val() + "', AttendanceDate: '" + $("#txtdate").val() + "', Day_Type: '" + $("#ddldays").val() + "', Month: '" + $("#ddlmonth").val() + "', Present: '" + $("#" + obj.getAttribute('id')).val() + "', val:'" + $('input[name=Chknewupdate]:checked').val() + "', Id: '" + $("#txtupdateid").val() + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            var index = obj.getAttribute('id').split('_')[1];
                            var string = "tdinternal_" + (parseInt(index) + 1);
                            document.getElementById(string).focus();
                        },
                        error: function (result) {
                            alert("error");
                        }
                    });
                }
                else {
                    document.getElementById(obj.getAttribute('id')).focus();
                }
            }
            else {
                document.getElementById(obj.getAttribute('id')).focus();
            }
        }



        function deleteRow(tableID) {
            try {
                var table = document.getElementById(tableID);
                var rowCount = table.rows.length;

                for (var i = 1; i < rowCount; i++) {
                    var row = table.rows[i];

                    table.deleteRow(i);
                    rowCount--;
                    i--;
                }
            }
            catch (e) {
                alert(e);
            }
        }

        var month;
        var year;

        function onBlurDate(fld) {
            if ($('#txtdate')[0].value != "" && $('#txtdate')[0].value != "dd/mm/yyyy") {
                var arr = $('#txtdate')[0].value.split('/');
                if (arr.length > 0) {
                    var day = fnGetWeekDay(arr[1] + "/" + arr[0] + "/" + arr[2])
                    var date = parseInt(arr[1]);
                    $('#ddlmonth')[0].value = date;
                }
            }
        }

        function changedate() {
            if ($('#txtdate')[0].value != "" && $('#txtdate')[0].value != "dd/mm/yyyy") {
                var arr = $('#txtdate')[0].value.split('/');
                if (arr.length > 0) {
                    var day = fnGetWeekDay(arr[1] + "/" + arr[0] + "/" + arr[2])
                    var date = parseInt(arr[1]);
                    $('#ddlmonth')[0].value = date;
                }
            }
        }

        function Clear() {
            $("#txtdate").val('');
            $("#txtid").val('');
            $("#ddlPost").val('');
            $("#ddldays").val('');
            $("#ddlmonth").val('');
        }

        function GetStaffList() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "Attendance.aspx/GetStaffList",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $("#ddlStaff").empty();
                    $("#ddlStaff").append("<option value='-1'>Select</option>");
//                   $("#ddlStaff").append("<option value='0'>YYY</option>");
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        $("#ddlStaff").append("<option value='" + obj.Staff_Id + "'>" + obj.Staff_Id + "</option>");
                    });
                },
                error: function (msg) {
                    jAlert('Post cannot be added. Try again.', 'Error Message', function (r) {
                    });
                }
            });
        }


        function GetPostList() {
            $.ajax({
                type: "POST",
                data: "{}",
                url: "OfferLetter.aspx/GetPostList",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $("#ddlPost").empty();
                    $("#ddlPost").append("<option value='-1'>Select</option>");
                    $("#ddlPost").append("<option value='0'>YYY</option>");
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
    <input type="hidden" id="hiddenCode" enableviewstate="true" />
    <input type="hidden" value="HR" class="pageHead" />
   <%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
         HR >>Staff Attendance </span>--%>
    <table style="width: 70%;" class="data-table" id="table1" align="center"
        border="0">
        <tr>
            <td colspan="4" align="center">
                <input type="radio" value="1" id="rbtAddition" checked="checked" class="inputRadio"
                    name="Chknewupdate" />Addition
                <input type="radio" value="2" id="rbtUpdation" class="inputRadio" name="Chknewupdate" />Updation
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
                <input type="text" style="width: 50px;" class="form-control input-sm" id="txtid"
                    readonly="readonly" />
            </td>

             <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Date
                <label style="color: Red; font-size: small; vertical-align: middle;">
                </label>
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 90px;" id="txtdate"
                    placeholder="DD/MM/YYYY" onfocus="DoFocus(this);" onblur="changedate(this)" />
            </td>
        </tr>
        <tr>
           
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Day
                <label style="color: Red; font-size: small; vertical-align: middle;">
                </label>
            </td>
            <td>
                <select class="form-control input-sm" id="ddldays" style="width: 200px;">
                    <option value="1">WORKING</option>
                    <option value="2">HOLIDAY</option>
                    <option value="3">UN-INSTRUCTIONAL DAY</option>
                </select>
            </td>
             <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Month
                <label style="color: Red; font-size: small; vertical-align: middle;">
                </label>
            </td>
            <td>
                <select class="form-control input-sm" id="ddlmonth" style="width: 200px" disabled="disabled">
                    <option value="1">January</option>
                    <option value="2">February</option>
                    <option value="3">March</option>
                    <option value="4">April</option>
                    <option value="5">May</option>
                    <option value="6">June</option>
                    <option value="7">July</option>
                    <option value="8">August</option>
                    <option value="9">September</option>
                    <option value="10">October</option>
                    <option value="11">November</option>
                    <option value="12">December</option>
                </select>
            </td>
        </tr>
        <tr>
           
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;
                width: 25%;">
                Post
                <label style="color: Red; font-size: small; vertical-align: middle;">
                </label>
            </td>
            <td style="width: 200px;">
                <select id="ddlPost" class="form-control input-sm" style="width: 200px;">
                    <option>YYY</option>
                </select>
            </td>
              <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
               Saff Id
            </td>
            <td style="width: 200px;">
                <select id="ddlStaff" class="form-control input-sm" style="width: 200px;">
                    <%--<option>YYY</option>--%>
                </select>
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;
                display: none;">
                Id
            </td>
            <td>
                <input type="text" style="width: 200px; display: none" class="form-control input-sm"
                    id="txtupdateid" readonly="readonly" />
            </td>
        </tr>
        <tr>
            <td colspan="4" style="text-align: center;">
                <input type="button" class="btn btn-primary" id="btnClear" value="CLEAR" onclick="Clear()" />
                  <input type="button" class="btn btn-primary" id="btnExit" value="EXIT" onclick="window.location='../Home/HomeDashboard'" />
            </td>
        </tr>
    </table>
    <table id="tableUpdate" class="data-table" style="width: 100%;">
        <thead>
            <tr>
                <td style="width: 1%;">
                    Sr.No
                </td>
                <td style="width: 2%;">
                    Post
                </td>
                <td style="width: 2%;">
                    Name
                </td>
                <td id="tdinternal" style="width: 2%;">
                    Present(P/A)
                </td>
            </tr>
        </thead>
        <tbody>
        </tbody>
    </table>
</asp:Content>
