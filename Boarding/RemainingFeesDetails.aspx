<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="RemainingFeesDetails.aspx.cs" Inherits="Boarding_RemainingFeesDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <style type="text/css">
                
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
        .style4
        {
            width: 95px;
            height: 42px;
        }
        .style5
        {
            width: 50px;
            height: 42px;
        }
    </style>
 
  <script type="text/javascript" language="javascript">
    
    $(document).ready(function () {
            debugger;
        
            $('#txtstudent').bind('keyup', function (e) {
                debugger;

                if ($('#txtstudent')[0].value != "") {

                    if ($('#txtstudent')[0].value.length >= 0 && $('#txtstudent')[0].value.toLowerCase() != "new") {

                        fngetStudentCodeCode($('#txtstudent'));
                    }

                }
            });
            displayroom();

     });



        function fngetStudentCodeCode(control) {
            debugger;
            $.ajax
            ({
                type: "POST",
                url: "PaidDetails.aspx/GetstudentCodeByClass",
                data: "{StudentCode:'" + $(control)[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $(control).autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            $(control)[0].value = LTrim(RTrim(loc_array[0]));
                            //   $('#txtsurname')[0].value = LTrim(RTrim(loc_array[1]));


                            $('#txtRoomNo').append("<option value='" + loc_array[4] + "'>" + (loc_array[4]) + "</option>");


                            //$('#txtRoomID')[0].value = LTrim(RTrim(loc_array[6]));

                            return false;
                        }
                    });
                },
                error: function (msg) {
                    jAlert('Error Discription:' + msg.d, 'Error Message', function (r) {
                    });
                    return;
                }
            });
        }




//        function displayroom() {
//            debugger;
//            $.ajax({
//                type: "POST",
//                data: "{}",
//                url: "PaidDetails.aspx/displayroom",
//                contentType: "application/json;charset=utf-8",
//                dataType: "json",
//                success: function (msg) {
//                    debugger;
//                    if ((msg.d.length > 0)) {

//                        $('#txtRoomNo').children('option').remove();
//                        $("#txtRoomNo").append("<option value='0'>--SELECT--</option>");
//                        for (var i = 0; i < msg.d.length; i++)
//                            $('#txtRoomNo').append("<option>" + (msg.d[i].RMNo) + "</option>");



//                    }
//                },
//                error: function (msg) {
//                    debugger;
//                    jAlert('RoomNo cannot be added.Try again.', 'Error Message', function (r) {
//                        $('#txtRoomNo').focus();
//                    });

//                    return;
//                }


//            });
//        }


        function displayroom() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "Registrationhostel.aspx/GetRoomNo1",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $("#txtRoomNo").empty();
                    $("#txtRoomNo").append("<option value='0'>--SELECT--</option>");
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        $("#txtRoomNo").append("<option value='" + obj.ID + "'>" + obj.RoomNo + "</option>");
                    });

                },
                error: function (msg) {
//                    jAlert('Error occur unable to Product Type', 'Information Message', function (r) {

//                    });
//                    return;
                }
            });
        }

       


//        function display() {
//            debugger;
//            $.ajax({
//                type: "POST",
//                data: "{StartDate: '" + $("#txtStartDate").val() + "',EndDate: '" + $("#txtEndDate").val() + "'}",
//                url: "RemainingFeesDetails.aspx/DisplayData",
//                contentType: "application/json;charset=utf-8",
//                dataType: "json",
//                success: function (msg) {
//                    debugger;
//                    if (msg != "null" && msg != null) {
//                        if (msg.d != "null" && msg.d != null) {
//                            if (msg.d.length > 0) {
//                                deleteRow('tableUpdation');
//                                addTableRow('#tableUpdation', msg);
//                                $('#tableUpdation').show();
//                            }
//                        }
//                    }
//                },
//                error: function (msg) {
//                    jAlert('Error unable to add product type', 'Information Message', function (r) {

//                    });
//                    return;
//                }
//            });
//        }
//        function ShowmodaldialogueBox() {
//            debugger;
//            $.ajax({
//                type: "POST",
//                url: "RemainingFeesDetails.aspx/ViewFile",
//                data: "{StartDate: '" + $("#txtStartDate").val() + "',EndDate: '" + $("#txtEndDate").val() + "'}",
//                contentType: "application/json; charset=utf-8",
//                dataType: "json",
//                success: function () {
//                    window.open('../reports/ReportViewer.aspx?FileName=RemainingFeeList.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
//                },
//                error: function () {
//                    $('#btnview').attr('disabled', 'disabled');
//                }
//            });
        //        }


        function ShowmodaldialogueBox() {
            debugger;
            $.ajax({
                type: "POST",
                url: "RemainingFeesDetails.aspx/ViewFile",
               // data: "{RoomNo:'" + $("#txtRoomNo option:selected").text() + "',StudentCode:'" + $("#txtstudent").val() + "'}",
                data:"{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function () {
                    window.open('../reports/ReportViewer.aspx?FileName=RemainingFeeList.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                },
                error: function () {
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }





        function deleteRow(tableID) {
            debugger;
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
        function addTableRow(jQtable, msg) {
            debugger;
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    var $table = $(this);
                    var n = $('tr:last td', this).length + 1;
                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";
                    for (var i = 0; i < n; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;' align='left'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:10%;' align='left'>";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:10%;' align='left'>";
                                tds += msg.d[z].Classname;

                                break;
//                            case 3:
//                                tds += "<td style='width:20%;' align='left'>";
//                                if (z == 0) {
//                                    tds += msg.d[z].RollNumber;
//                                }
//                                else
//                                    if (msg.d[z].Name != msg.d[z - 1].Name) {
//                                        tds += msg.d[z].Name;
//                                    }
//                                    else {

//                                        tds += "-";
//                                    }
//                                tds += "</td>";
                            //                                break; 

                            case 3:
                                tds += "<td style='width:10%;' align='left'>";
                                tds += msg.d[z].RollNumber;

                                break;

                            case 4:
                                tds += "<td style='width:10%;' align='left'>";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                                break;
                            case 5:
                                tds += "<td style='width:10%;' align='left'>";
                                tds += msg.d[z].RollNumber1;
                                tds += "</td>";
                                break;
                                break;
                           
                           case 6:
                                tds += "<td style='width:10%;' align='left'>";
                                tds += msg.d[z].SelfMobile;
                                tds += "</td>";
                                break;

                           case 7:
                                tds += "<td style='width:10%;' align='left'>";
                                tds += msg.d[z].Total_Month_Fee+".00";
                                tds += "</td>";
                                break;


                        }


                    }


                    tds += '</tr>';
                    if ($('tbody', this).length > 0) {
                        $('tbody', this).append(tds);
                    }
                    else {
                        $(this).append(tds);
                    }
                });
            }
            jQtable.each(function ()  {
                debugger;
                var $table = $(this);
                var n = $('tr:last td', this).length + 1;
                var tds;
                if (((count) % 2) === 0)
                    tds = "<tr class='odd'>";
                else
                    tds = "<tr class='even'>";
                for (var i = 0; i < n; i++) {
                    switch (i) {
                        case 1:
                            tds += "<td colspan='7' align='center'><b>TOTAL</b>";
                            tds += "</td>";
                            break;
                    
                        case 2:
                            tds += "<td style='width:5%;' align='left' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandTotal).toFixed(2) + "</b>";
                            tds += "</td>";
                            break;

                    }
                }
                tds += '</tr>';
                if ($('tbody', this).length > 0) {
                    $('tbody', this).append(tds);
                }
                else {
                    $(this).append(tds);
                }
            });
        }

        function fngetdata() {
            $.ajax({
                type: "POST",
                data: "{RoomNo:'" + $('#txtRoomNo option:selected').text() + "',student:'" + $('#txtstudent')[0].value + "'}",
                url: "RemainingFeesDetails.aspx/GetDeatils",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                deleteRow('tableUpdation');
                                addTableRow('#tableUpdation', msg);
                                $('#tableUpdation').show();
                                $('#btnview').attr('disabled', false);
                            }
                        }
                    }

                },
                error: function (msg) {
                    jAlert('Record not found', 'Information Message', function (r) {

                    });
                    return;

                }
            });
        }
</script>
        <input type="hidden" id="HiddenCode" enableviewstate="true" />

        <span style="color:maroon; font-family:Book Antiqua; font-size:medium;" id="SpanTitle">
    Hostel >>Remaining Fees Details</span> 
    
    
    <table style="width: 100%;" class="table table-bordered" id="tableAddition" align="center"
        border="0">
        <tr>
         <td style="vertical-align: middle; text-align: right; " class="style4">
             Room  No:
            </td>
            <td style="vertical-align: middle; text-align: left; " class="style5">
             <select id="txtRoomNo" style="width: 140px;" name="D1">
                   <option value="0">Select</option>
                    </select>
              </td>
        </tr>
        <tr>
          <td style="vertical-align: middle; text-align: right; width: 95px ;">
             Student Code:
            </td>
            <td style="vertical-align: middle; text-align: right; width:50px;">
             <input id="txtstudent" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        value="YYY" style="width: 150px"/>
                
              </td>
        </tr>
       
        <tr>
            <td colspan="4" style="text-align: center;">
                <input type="button" class="btn btn-primary btn-sm" id="btnSubmit" value="SUBMIT" onclick="fngetdata();" />
                  <input class="btn btn-primary btn-sm" id="btnview" value="Display File" type="button" disabled="disabled"
                   onclick="ShowmodaldialogueBox();" />
                <input type="button"style="background-color:red" class="btn btn-primary btn-sm" id="btnClear" value="CLEAR" onclick="location.reload();" />
                <input type="button"style="background-color:lightgrey" class="btn btn-primary btn-sm" id="btnExit" value="EXIT" onclick="window.location='../Home/HomeDashboard'" />
            </td>
        </tr>
    </table>
    <table style="width: 100%; display:none;" class="table table-bordered" id="tableUpdation" align="center"
        border="0">
        <thead>
            <tr>
                <td>
                    Sr.No
                </td>
                <td>
                  StudentCode
                </td>
                <td>
                 Standard
                </td>
                <td>
                   RollNo
                </td>
                 <td>
                   Name
                </td>
                 <td>
                   RoomNo
                </td>
                <td>
                   ContactNo
                </td>
                <td>
                 Remaining Amount
                </td>
               
            </tr>
        </thead>
        <tbody>
        </tbody>
    </table>
       <%--<table border:1 px solid; float: left;" id="tabletotal" class="table table-bordered" >
            <tr>
                <td style="text-align:right; width:730px;">
              TOTAL AMOUNT :-
                </td>
                <td  id="tdamount">
                </td>
            </tr>
        </table>--%>
</asp:Content>

