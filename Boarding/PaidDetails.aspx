<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="PaidDetails.aspx.cs" Inherits="Boarding_PaidDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <%-- <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>--%>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
  <%--  <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
    <link href="../Content/css/JAlertUI.css" rel="stylesheet" type="text/css" />
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />--%>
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

    <script type="text/javascript" language="javascript">
        $(document).ready(function () {

//            $('#subHead').text('PAID DETAILS');

            $('#txtstartdate')[0].value = fngetDate();
            $('#txtstartdate').mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

            $('#txtenddate')[0].value = fngetDate();
            $('#txtenddate').mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });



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

     function getPreviousFee(ID) {
         debugger;
         $.ajax({
             type: "POST",
             data: "{ID: '" + ID + "'}",
             url: "PaidDetails.aspx/getPreviousFee",
             contentType: "application/json;charset=utf-8",
             dataType: "json",
             success: function (msg) {
                 debugger;
                 if (msg.d.length > 0) {
                     debugger;

                     $('#txttotalpaid')[0].value = msg.d[0].GrandPaid;
                     $('#txtbalancefees')[0].value = msg.d[0].TotalFee;

                 }
                 else {
                     $('#txttotalpaid')[0].value = 0.00;
                     $('#txtbalancefees')[0].value = $('#txtFees')[0].value - $('#txttotalpaid')[0].value;
                 }
             },
             error: function (msg) {
                 console.log(msg);
             }
         });
     }








               function displayrecord() {
                   debugger;
                   if ($("#txtstartdate")[0].value == "DD/MM/YYYY" || $("#txtstartdate")[0].value == "") {
                       debugger;
                       jAlert('Enter Start Date', 'Error Message', function (r) {
                       });
                       return;
                   }
                  
                   else if ($("#txtstudent").val() == "") {
                       jAlert('Enter Student Code ', 'Error Message', function (r) {
                           $("#txtstudent").focus();
                       });
                       return;
                   }
                   else if ($("#txtRoomNo").val() == "") {
                       jAlert('Select Room Number', 'error message', function (r) {
                           $("#txtRoomNo").focus();
                       });
                       return;
                   }

                   else {
                                                                    
                       $.ajax({
                           type: "POST",
                           data: "{StartDate: '" + $("#txtstartdate")[0].value + "',EndDate: '" + $("#txtenddate")[0].value + "',RoomNo:'" + $("#txtRoomNo option:selected").text() + "',StudentCode:'" + $("#txtstudent")[0].value + "'}",
                           url: "PaidDetails.aspx/DisplayData",
                           contentType: "application/json;charset=utf-8",
                           dataType: "json",
                           success: function (msg) {
                               debugger;
                               if (msg != "null" && msg != null) {
                                   if (msg.d != "null" && msg.d != null) {
                                       if (msg.d.length > 0) {
                                           $("#txtRoomNo").focus();
                                           deleteRow('tableUpdation');
                                           addTableRow('#tableUpdation', msg);
                                           $('#tableUpdation').show();
                                       }
                                   }
                               }
                           },
                           error: function (msg) {
                               debugger;
                               jAlert('Error Description:', 'Information Message', function (r) 
                               {

                               });
                               return;
                           }
                       });
                   }
               }

        function displayroom() {
        debugger;
        $.ajax({
            type: "POST",
            data: "{}",
            url: "PaidDetails.aspx/displayroom",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                if ((msg.d.length > 0)) {

                    $('#txtRoomNo').children('option').remove();
                    $("#txtRoomNo").append("<option value='0'>--SELECT--</option>");
                    for (var i = 0; i < msg.d.length; i++)
                        $('#txtRoomNo').append("<option>" + (msg.d[i].RMNo) + "</option>");



                }
            },
            error: function (msg) {
                debugger;
                jAlert('RoomNo cannot be added.Try again.', 'Error Message', function (r) {
                    $('#txtRoomNo').focus();
                });

                return;
            }


        });
        }


        function ShowmodaldialogueBox() {
            debugger;
            $.ajax({
                type: "POST",
                url: "PaidDetails.aspx/ViewFile",
                data: "{StartDate: '" + $("#txtstartdate").val() + "',EndDate: '" + $("#txtenddate").val() + "'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    window.open('../Reports/ReportViewer.aspx?FileName=FeePaidList.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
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
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:10%;' align='left'>";
                                if (z == 0) {
                                    tds += msg.d[z].StudentCode;
                                }
                                else
                                    if (msg.d[z].StudentCode != msg.d[z - 1].StudentCode) {
                                        tds += msg.d[z].StudentCode;
                                    }
                                    else {

                                        tds += "-";
                                    }


                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:20%;' align='left'>";
                                if (z == 0) {
                                    tds += msg.d[z].Name;
                                }
                                else
                                    if (msg.d[z].Name != msg.d[z - 1].Name) {
                                        tds += msg.d[z].Name;
                                    }
                                    else {

                                        tds += "-";
                                    }
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:10%;' align='left'>";
                                if (z == 0) {
                                    tds += msg.d[z].RollNumber;
                                }

                                else
                                    if (msg.d[z].RollNumber != msg.d[z - 1].RollNumber) {
                                        tds += msg.d[z].RollNumber;
                                    }
                                    else {
                                        tds += "-";

                                    }
                                tds += "</td>";
                                break;
                                break;

                            case 5:
                                tds += "<td style='width:10%;' align='left'>";
                                if (z == 0) {
                                    tds += msg.d[z].ContactNo;
                                }
                                else
                                    if (msg.d[z].ContactNo != msg.d[z - 1].ContactNo) {
                                        tds += msg.d[z].ContactNo;
                                    }
                                    else {
                                        tds += "-";
                                    }
                                tds += "</td>";
                                break;
                                break;


                            case 6:
                                tds += "<td style='width:10%;' align='left'>";
                                if (z == 0) {
                                    tds += msg.d[z].Total1;
                                }
                                else
                                    if (msg.d[z].StudentCode != msg.d[z - 1].StudentCode) {
                                        tds += msg.d[z].Total1;
                                    }
                                    else {

                                        tds += "-";
                                    }
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:10%;' align='left'>";
                                tds += msg.d[z].PaidFee;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:10%;' align='left'>";
                                tds += msg.d[z].FeeType1;
                                tds += "</td>";
                                break;
//                            case 9:
//                                tds += "<td style='width:10%;' align='left'>";
//                                tds += msg.d[z].TotalFeeNEW;
//                                tds += "</td>";
//                                break;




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

            jQtable.each(function () {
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
                            tds += "<td style='width:5%;' align='left'  colspan='2'>";
                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandPaid).toFixed(2) + "</b>";
                            tds += "</td>";
                            break;
//                        case 3:
//                            tds += "<td></td><td style='width:5%;' align='left' >";
//                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandTotalBalanceFee).toFixed(2) + "</b>";
//                            tds += "</td>";
//                            break;
//                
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



    </script>
        <input type="hidden" id="HiddenCode" enableviewstate="true" />
        <span style="color:maroon; font-family:Book Antiqua; font-size:medium;" id="SpanTitle">
        Hostel >>Paid Details</span> 
    
    <table style="width: 100%;" class="table table-bordered" id="tableAddition" align="center"
        border="0">
           <tr>
                <td class="Label" align="right">
                    Start Date&nbsp;&nbsp;
                </td>
                <td style="width: 10%;">
                    <input id="txtstartdate" onfocus="DoFocus(this);" style="width: 150px;" onblur="DoBlur(this);" class="form-control input-sm" />
                </td>
                <td class="Label" align="right" style="width: 20%;">
                    End Date&nbsp;&nbsp;
                </td>
                <td align="left">
                    <input id="txtenddate" onfocus="DoFocus(this);" style="width: 150px;" onblur="DoBlur(this);" class="form-control input-sm" onclick="return txtenddate_onclick()" />
                </td>
            </tr>
           
            <tr>

               <td style="vertical-align: middle; text-align: right; width: 25%;">
               Room  No:
            </td>
            <td>
               <select id="txtRoomNo" style="width: 140px;" name="D1">
                   <option value="0">Select</option>
                    </select>
            </td>

                <td class="Label" align="right" >
                    Student Code:
                </td>
                <td >
                    <input id="txtstudent" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        value="YYY" style="width: 150px"/>
                
                </td>
                <td class="Label" id="txtname" colspan="4">
                </td>
            </tr>
        <tr>
            <td colspan="4" style="text-align: center;">
                <%--<input type="button" class="btn btn-primary btn-sm" id="btnSubmit" value="SUBMIT" />--%>
                <input type="button" class="btn btn-primary btn-sm" id="btnSubmit" value="SUBMIT" onclick="displayrecord();"/>
                  <input class="btn btn-primary btn-sm" id="btnview" value="Display File" type="button"style="background-color:orange"
                   onclick="ShowmodaldialogueBox();" />
                <input type="button" style="background-color:red"class="btn btn-primary btn-sm" id="btnClear" value="CLEAR" onclick="location.reload();" />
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
                   Date
                </td>
                <td>
                   Student Code
                </td>
                <td>
                   Name
                </td>
                 <td>
                   Room No
                </td>
                 <td>
                   Contact No.
                </td>
                 <td>
                  Total
                </td>
                <td>
                 Amount Paid
                </td>
                <td>
                Fee Type
                </td>
                  <%--<td>
             Remaining Amt
                </td>--%>
            </tr>
        </thead>
        <tbody>
        </tbody>
    </table>
      <%-- <table border:1 px solid; float: left;" id="tabletotal" class="table table-bordered" >
            <tr>
                <td style="text-align:right; width:730px;">
              TOTAL AMOUNT :-
                </td>
                <td  id="tdamount">
                </td>
            </tr>
        </table>--%>
</asp:Content>

