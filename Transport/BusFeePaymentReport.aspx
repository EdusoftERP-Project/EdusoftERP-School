<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="BusFeePaymentReport.aspx.cs" Inherits="Reports_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
  <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../fancyapps/lib/jquery.mousewheel-3.0.6.pack.js" type="text/javascript"></script>
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5"
        media="screen" />
    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <style type="text/css">
        .fancybox-custom .fancybox-skin
        {
            -box-shadow: 0 0 50px #222;
        }
    </style>
    <script type="text/javascript" language="javascript">
      $(document).ready(function () {

          $('#wait').hide();
          //  GetAcadmicyear();
          $("#txtstartdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
          $('#txtstartdate')[0].value = fngetDate();
          debugger;
          fngetbus('<%=Session["Year"]%>');
          });
      
      function fngetbus(year) {
          debugger;
          $.ajax({
              type: "POST",
              url: "StudentregistrationforBus_Dayboarding.aspx/getbus",
              data: "{year:'" + year + "'}",
              contentType: "application/json; charset=utf-8",
              dataType: "json",
              success: function (msg) {
                  if (msg.d.length > 0 || msg.d[0] != "") {
                      $('#ddlserialno').children('option').remove();
                       $("#ddlserialno").append('<option value="0">yyy</option>');
                      for (var i = 0; i < msg.d.length; i++) {
                          $("#ddlserialno").append("<option>" + (msg.d[i].ClassFor).toUpperCase() + "</option>");
                      }

                  } else {
                      $('#ddlserialno').get(0).options.length = 1
                  }
              },
              error: function (msg) {
                  jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                  });
                  return;
              }
          });
      }

      function getbusdata() {
          $('#wait').show();
          deleteRow('AutoBusTable');
          $('#btnaddmobile').show();
          $('#chktxt').show();
            debugger;
            $.ajax({
                type: "POST",
                url: "BusFeePaymentReport.aspx/getbusfeedetails",
                data: "{busno:'" + $('#ddlserialno option:selected').val() + "',aai:'" + $('#ddlaai option:selected').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0 || msg.d[0] != "") {
                        $('#AutoBusTable').show();
                        addTableRowBus('#AutoBusTable', msg);
                        $('#wait').hide();
                    } else {
                        jAlert("😞 No Data Found 😞", "Information Message", function () {
                            // window.location.reload();
                            return false;
                        });
                    }
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                    });
                    return;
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
        
        function addTableRowBus(jQtable, msg) {
            debugger;
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            var allbusfee = 0; 
            var t = 0,totalfee=0,paidfee=0,balance=0;
            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    debugger;
                    var $table = $(this);
                    var n = 11;
                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";

                    for (var i = 0; i < 15; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:3%;'align='center'>";
                                tds += "<input type='checkbox'  class='checkbox1' name=checkbox" + count + " id='chk_" + count + "' value='' /> ";
                                tds += "<input type='hidden' id='hiddenphn_" + count + "' value='" + msg.d[z].ColContactNo + "' enableviewstate='true' />"
                                tds += "<input type='hidden' id='hiddeemail_" + count + "' value='" + msg.d[z].SelfMail + "' enableviewstate='true' />"
                                tds += "</td>";
                                tds += "<td style='width:1%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;

                            case 1:
                                tds += "<td style='width:5%;'align='left' >";
                                // tds += msg.d[z].Date
                                tds += msg.d[z].Applicant;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].BatchCode1;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 4:
                                debugger;
                                tds += "<td style='width:40%;'align='right' >";
                                tds += "<input name='chkmonth'  id='Checkbox1_" + msg.d[z].Applicant + "'  type='checkbox' value='1' style='cursor: not-allowed;' onclick='onClickHandler(this)' disabled='disabled'>";
                                tds += "<input name='chkmonth'  id='Checkbox2_" + msg.d[z].Applicant + "'  type='checkbox' value='2' style='cursor: not-allowed;  onclick='onClickHandler(this)' disabled='disabled'>";
                                tds += "<input name='chkmonth'  id='Checkbox3_" + msg.d[z].Applicant + "'  type='checkbox' value='3' style='cursor: not-allowed;'  onclick='onClickHandler(this)' disabled='disabled'>";
                                tds += "<input name='chkmonth'  id='Checkbox4_" + msg.d[z].Applicant + "'  type='checkbox' value='4' style='cursor: not-allowed;'  onclick='onClickHandler(this)' disabled='disabled'>";
                                tds += "<input name='chkmonth'  id='Checkbox5_" + msg.d[z].Applicant + "'  type='checkbox' value='5' style='cursor: not-allowed;'  onclick='onClickHandler(this)' disabled='disabled'>";
                                tds += "<input name='chkmonth'  id='Checkbox6_" + msg.d[z].Applicant + "'  type='checkbox' value='6' style='cursor: not-allowed;'  onclick='onClickHandler(this)' disabled='disabled'>";
                                tds += "<input name='chkmonth'  id='Checkbox7_" + msg.d[z].Applicant + "'' type='checkbox' value='7' style='cursor: not-allowed;'  onclick='onClickHandler(this)' disabled='disabled'>";
                                tds += "<input name='chkmonth'  id='Checkbox8_" + msg.d[z].Applicant + "'' type='checkbox' value='8' style='cursor: not-allowed;'  onclick='onClickHandler(this)' disabled='disabled'>";
                                tds += "<input name='chkmonth'  id='Checkbox9_" + msg.d[z].Applicant + "'  type='checkbox' value='9' style='cursor: not-allowed;'  onclick='onClickHandler(this)' disabled='disabled'>";
                                tds += "<input name='chkmonth'  id='Checkbox10_" + msg.d[z].Applicant + "' type='checkbox' value='10' style='cursor: not-allowed;'  onclick='onClickHandler(this)' disabled='disabled'>";
                                tds += "<input name='chkmonth'  id='Checkbox11_" + msg.d[z].Applicant + "' type='checkbox' value='11' style='cursor: not-allowed;'  onclick='onClickHandler(this)' disabled='disabled'>";
                                tds += "<input name='chkmonth'  id='Checkbox12_" + msg.d[z].Applicant + "' type='checkbox' value='12' style='cursor: not-allowed;'  onclick='onClickHandler(this)' disabled='disabled'>";
                                tds += "</td>";



                                break;
                            case 5:
                                debugger;
                                tds += "<td style='width:2%;'align='left' >";
                                if (msg.d[z].FatherMobile != " " || msg.d[z].FatherMobile != "0") { tds += msg.d[z].FatherMobile + "(F)<br>"; } else { msg.d[z].FatherMobile = ""; }
                                if (msg.d[z].MotherMobile != " " || msg.d[z].MotherMobile != "0") { tds += msg.d[z].MotherMobile + "(M)<br>"; } else { msg.d[z].MotherMobile = ""; }
                                if (msg.d[z].ContactNo != " " || msg.d[z].ContactNo != "0") { tds += msg.d[z].ContactNo + "(S)"; } else { msg.d[z].ContactNo = ""; }
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Answer;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].ServiceTax;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Month_String + " to " + msg.d[z].EndTime;
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].GrandTotalFee;
                                tds += "</td>";
                                break;
                            case 10:
                                tds += "<td style='width:20%;'align='right' >";
                                tds += msg.d[z].Busfee;

                                t += parseInt(msg.d[z].Busfee);
                                tds += "</td>";
                                break;
                            case 11:
                                tds += "<td style='width:5%;'align='right' >";
                                tds += msg.d[z].GrandBus;
                                totalfee += msg.d[z].GrandBus;
                                tds += "</td>";
                                break;
                            case 12:
                                tds += "<td style='width:5%;'align='right' >";
                                tds += msg.d[z].ReNEWAmount;
                                paidfee += msg.d[z].ReNEWAmount;
                                tds += "</td>";
                                break;
                            case 13:
                                tds += "<td style='width:5%;'align='right' >";
                                tds += parseFloat(msg.d[z].GrandBus - msg.d[z].ReNEWAmount);
                                balance += parseFloat(msg.d[z].GrandBus - msg.d[z].ReNEWAmount);
                                tds += "</td>";
                                break;

                            case 14:
                                tds += "<td style='width:5%;'align='right' >";
                                tds += msg.d[z].BPL_No;
                                tds += "</td>";
                                break;

                        }
                    }
                    if ($('tbody', this).length > 0) {
                        $('tbody', this).append(tds);
                        if (msg.d[z].ChequeNo != "0") {
                            debugger;
                            var paidmonth = msg.d[z].ChequeNo + (msg.d[z].NO - 1);
                            for (var i = msg.d[z].ChequeNo; i <= paidmonth; i++) {
                                // var a = $('#Checkbox' + i + '_' + msg.d[z].Applicant);

                                //                                if (count == z + 1) {
                                $('#Checkbox' + i + '_' + msg.d[z].Applicant).attr('checked', 'checked');
                                //                                }
                                if ($('#Checkbox' + i + '_' + msg.d[z].Applicant).prop("checked") == true) {
                                    $('#Checkbox' + i + '_' + msg.d[z].Applicant).removeAttr("disabled");
                                } else {
                                    $('#Checkbox' + i + '_' + msg.d[z].Applicant).attr("disabled", true);
                                }
                            }

                            debugger;

                            var d = new Date();
                            var m = d.getMonth();
                            m = m + 1;
                            
                            var getmonth = [6, 7, 8, 9, 10, 11, 12, 1, 2, 3, 4, 5];

                            for (var i = 0; i <= 11; i++) {
                                if (getmonth[i] == m) {
                                    m = i + 1;
                                    break;
                                }
                            }
                            if (msg.d[z].isbounced == 0) {
                                debugger;
                                for (var i = msg.d[z].ChequeNo; i <= m + 1; i++) {
                                    // if ($('#Checkbox' + i + '_' + msg.d[z].Applicant).is('checked', true) == true) {
                                    if ($('#Checkbox' + i + '_' + msg.d[z].Applicant).prop("checked") == false) {
                                        $('#Checkbox' + i + '_' + msg.d[z].Applicant).prop('checked', true);
                                        if ($('#Checkbox' + i + '_' + msg.d[z].Applicant).prop("checked") == true) {
                                            $('#Checkbox' + i + '_' + msg.d[z].Applicant).removeAttr("disabled");
                                        } else {
                                            $('#Checkbox' + i + '_' + msg.d[z].Applicant).attr("disabled", true);
                                        }
                                        //                                   
                                        //    if ($(this).is(':checked')) {
                                        //  $(this).parent('p').css('background-color', 'pink');
                                        //  }
                                        //     else {
                                        //  $(this).parent('p').css('color', 'red');
                                        //}
                                        //Cross Hatch\\
                                        debugger;
                                        $('#Checkbox' + i + '_' + msg.d[z].Applicant).css("accent-color", "#ff0000");

                                    }
                                    //else { $('#Checkbox' + i + '_' + msg.d[z].Applicant).css("background-color", "#ffeaff"); }

                                }
                            }
                            if (msg.d[z].isbounced == 0) {
                                debugger;
                                for (var i = msg.d[z].ChequeNo; i <= msg.d[z].Enqid; i++) {
                                    // if ($('#Checkbox' + i + '_' + msg.d[z].Applicant).is('checked', true) == true) {
                                    if ($('#Checkbox' + i + '_' + msg.d[z].Applicant).prop("checked") == false) {
                                        $('#Checkbox' + i + '_' + msg.d[z].Applicant).prop('checked', true);
                                        if ($('#Checkbox' + i + '_' + msg.d[z].Applicant).prop("checked") == true) {
                                            $('#Checkbox' + i + '_' + msg.d[z].Applicant).removeAttr("disabled");
                                        } else {
                                            $('#Checkbox' + i + '_' + msg.d[z].Applicant).attr("disabled", true);
                                        }
                                        //                                   
                                        //    if ($(this).is(':checked')) {
                                        //  $(this).parent('p').css('background-color', 'pink');
                                        //  }
                                        //     else {
                                        //  $(this).parent('p').css('color', 'red');
                                        //}
                                        //Cross Hatch\\
                                        debugger;
                                        $('#Checkbox' + i + '_' + msg.d[z].Applicant).css("accent-color", "#009900");

                                    }
                                    //else { $('#Checkbox' + i + '_' + msg.d[z].Applicant).css("background-color", "#ffeaff"); }

                                }
                            }

                        }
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
                        case 6:
                            tds += "<td colspan='11' align='center'><b>TOTAL</b>";
                            tds += "</td>";
                            break;
                        case 7:
                          
                            tds += "<td style='width:5%; font-weight:bold'align='right' >";
                            //  tds += "<b>" + (msg.d[msg.d.length - 1].GrandTotal) + ".00</b>";
                            tds += "<b>" + t + ".00</b>";
                            tds += "</td>";
                            break;
                        case 8:

                            tds += "<td style='width:5%; font-weight:bold'align='right' >";
                            tds += "<b>" + totalfee + ".00</b>";
                            tds += "</td>";
                            break;
                        case 9:

                            tds += "<td style='width:5%; font-weight:bold'align='right' >";
                            tds += "<b>" + paidfee + ".00</b>";
                            tds += "</td>";
                            break;
                        case 10:

                            tds += "<td style='width:5%; font-weight:bold'align='right' >";
                            tds += "<b>" + balance + ".00</b>";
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
        function addmobile(tableID, isCheck) {
            try {
                debugger;
                var table = document.getElementById(tableID);
                var rowCount = table.rows.length;
                var phn = "";
                for (var i = 1; i < rowCount; i++) {
                    var row = table.rows[i];
                    if (isCheck == 1) {
                        var chkbox = row.cells[0].childNodes[0];
                        if (null != chkbox && true == chkbox.checked) {
                            var array = chkbox.id.split("_");
                            var phnid = "#hiddenphn_" + array[1];
                            var phoneno = $(phnid)[0].value;
                            if (phn == "")
                                phn = phoneno;
                            else {
                                if (phoneno != "0")
                                    phn = phn + "," + phoneno;
                            }
                            //  phn=phn+"|"+
                            //  table.addmobile(i);
                            // rowCount--;
                            // i--;
                        }
                    }
                    //else {
                    //    table.addmobile(i);
                    //rowCount--;
                    //  i--;
                    // }
                }
                if (phn == "" || phn == "0") {
                    jAlert('PLEASE SELECT STUDENT', 'ERROR MESSAGE', function (r) {
                    });
                }
                else {
                    debugger;
                    $.ajax({
                        type: "POST",
                        url: "AdmissionRegister.aspx/addTOSessionMobile",
                        data: "{data:'" + phn + "'}", //"{batchid:'" + $('#hiddenBatchID')[0].value + "',semester:'" + $('#ddlsemester option:selected').val() + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            if (msg.d[0] == "100")
                                jAlert('PLEASE SELECT VALID Phone', 'ERROR MESSAGE', function (r) {
                                });
                            else
                                fnGetPage();

                            //window.open("../SMS/Send_SMS.aspx");
                        },
                        error: function () {
                            debugger;
                            jAlert('Loading Error', 'Error Message', function (r) {
                            });
                        }
                    });
                    //replace text
                    // CheckCellValue(tableID);
                }

            } catch (e) {
                alert(e);
            }
        }
        function fnGetPage() {
            myfunction($("#myfancy"));
        }
        function myfunction(me) {
            debugger;
            // $(me)[0].click();
            $(me).fancybox({
                'autoScale': false,
                'width': '1000',
                'transitionIn': 'elastic',
                'transitionOut': 'elastic',
                'speedIn': 500,
                'speedOut': 300,
                'autoDimensions': true,
                'centerOnScroll': true // remove the trailing comma!!
            }).click();
        }
        function onClickHandler(chk) {
            debugger;
            document.getElementById(chk.id).checked = true;
        }
    </script>
            <a data-fancybox-type="iframe" id="myfancy" class="fancybox" style="display: none;"
        href="../SMS/Single_SMS.aspx"></a>
<%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
         TRANSPORT >> FEE COLLECTION REPORTS </span>--%>

     <div class="form">
        <table class="data-table" style="width: 100%" id="table1">
        <tr>
        <td class="Label" align="right"  style="width: 17%;" >
                  Date&nbsp;&nbsp;
                </td>
                <td style="width: 10%;">
                    <input id="txtstartdate" onfocus="DoFocus(this);" style="width: 150px;" onblur="DoBlur(this);" class="form-control input-sm" />
                </td>
                <td class="Label" align="right" style="width: 13%;">
                  Bus Serial No.&nbsp;&nbsp;
                </td>
                <td align="left">
                <select id="ddlserialno" style="width: 140px;" name="D1" class="form-control input-sm">
                        <option value="0">YYY</option>
                    </select>
                </td>
                  <td class="Label" align="right" style="width: 13%;">
                  Active/Inactive&nbsp;&nbsp;
                </td>
                <td align="left">
                <select id="ddlaai" style="width: 140px;" name="D1" class="form-control input-sm">
                        <option value="9">All</option>
                         <option value="0">Active</option>
                          <option value="1">Inactive</option>
                    </select>
                </td>
                </tr>
                <tr>
                <td colspan="9" align="center">
               
                    <input type="button" value="Submit" class="button" id="btnsubmit" onclick="getbusdata()" />
                  <%--  <input class="button" id="btnview" value="Display" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />--%>
                    <%--<input class="button" id="btndownload" value="DownLoad File" type="button" onclick="getdeatils();"
                        disabled="disabled" />--%>
                       
                  <%--  <input class="button" style="display: none;" id="btnaddmobile" value="SEND SMS" type="button"
                        onclick="addmobile('autocompleteTable',1);" />--%>
        
                    <input type="button" value="Clear" class="button" id="btnclear" onclick="location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
                </table><div style="text-align:center;display:none;" id="chktxt" >
                <input type="checkbox" id="chkna"   style="font-size:15px;cursor: not-allowed;" align="center" disabled="disabled" />NA 
                     <input type="checkbox" id="chkpaid"  checked="true" style="font-size:15px;cursor: not-allowed;accent-color:red;" onclick="onClickHandler(this)" />DUE-UNPAID 
                          <input type="checkbox" id="chknonpaid"  checked="true" style="font-size:15px;cursor: not-allowed;"  onclick="onClickHandler(this)"/>PAID 
                           <input type="checkbox" id="chkbal"  checked="true" style="font-size:15px;cursor: not-allowed;accent-color:#009900;"  onclick="onClickHandler(this)"/> NON DUE-UNPAID</div>
        </div>
        <div>
              <table id="AutoBusTable" class="data-table" align="center" style="width: 100%; display: none;">
            <tr>
              <td style="width: 1px;color:#2A11CB ;" align="center">
                    <input type="checkbox" />
                </td>
                <td style="width: 1px;color:#2A11CB ;" align="center">
                    <b>Sr No.</b>
                </td>
                <td style="width: 5px;color:#2A11CB ;" align="center">
                    <b>Student Code</b>
                </td>
                  <td style="width: 5px;color:#2A11CB ;" align="center">
                    <b>Std/Div/RN</b>
                </td>
                 <td style="width: 40px;color:#2A11CB ;" align="center">
                    <b>Student's Name</b>
                </td>
                   <td style="width: 5px;color:#2A11CB ;" >
                    <b>Bus Fees Paid Month</b><br />
                    
                    <p  style="font-size:10px;"> JUN/JULY/AUG/SEP/OCT/NOV</p><p style="font-size:10px;">DEC/JAN/FEB/MAR/APR/MAY/</p>

                </td>
                <td style="width: 2px;color:#2A11CB ;" align="center">
                    <b>Contact No.</b>
                </td>
                  <td style="width: 25px;color:#2A11CB ;" align="center">
                    <b>Date Of Admission</b>
                </td>
                  <td style="width: 5px;color:#2A11CB ;" align="center">
                    <b>Bus Service Start Date</b>
                </td>
             <td style="width: 5px;color:#2A11CB ;" align="center">
                    <b>Bus Service Period</b>
                </td>
              
               
              
                <td style="width: 5px;color:#2A11CB ;" align="center">
                    <b>Total Months</b>
                </td>
                <td style="width: 5px;color:#2A11CB ;" align="center">
                    <b>Monthly Bus Fees</b>
                </td>
                 <td style="width: 5px;color:#2A11CB ;" align="center">
                    <b>Total Bus Fees</b>
                </td>
              
                <td style="width: 5px;color:#2A11CB ;" align="center">
                    <b>Total Bus Paid Fees</b>
                </td>
                <td style="width: 5px;color:#2A11CB ;" align="center">
                    <b>Balance</b>
                </td>
             
                 <td style="width: 5px;color:#2A11CB ;" align="center">
                    <b>Bus Serial No.</b>
                </td>
                <%-- <td style="width: 5px;">
                    Username
                </td>--%>
            </tr>
        </table>
        </div>
        <div align="center" id="wait" style="display:none;">
        <div style="text-align:center;width:2px; vertical-align:middle; height:5px; font-family:Verdana;color:#000000; position:absolute; top:54%; left:40%; right:40%; margin-left:88px; font-size:small; background-color:#3C8DBC;" id="dvProgress" runat="server" >
        <img src="../img/loading_wait.gif" width="400" height="200" alt="Processing" />
        </div>
        </div>
            <div style="float: left; margin-top: -5px; margin-left: 30px; width: 100%; z-index: 9;">
        <table style="width: 100%;">
            <tr>
               <td class="Label" align="right" style="width: 50%;">
                    <input class="button" style="display: none;" id="btnaddmobile" value="SEND SMS" type="button"
                        onclick="addmobile('AutoBusTable',1);" />
                </td>
                <td>
                    &nbsp;&nbsp;
                    <input class="button" style="display: none;" id="btnaddemail" value="SEND E-MAIL"
                        type="button" onclick="addemail('AutoBusTable',1);" />
                </td>
            </tr>
        </table>
    </div>
      
</asp:Content>

