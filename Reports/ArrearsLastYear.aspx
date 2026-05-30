<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="ArrearsLastYear.aspx.cs" Inherits="Reports_ArrearsLastYear" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

 <script language="javascript" type="text/javascript">
     $(document).ready(function () {
         $('#wait').hide();
         debugger;
         fngetbatchcode("4");
         Acadmic(0); 
//         var sessionyear=<%= Session["YEAR1"] %>;
//         if(sessionyear=="")
//         {
//           sessionyear="2017-2018";
//         }else{
//         $('#hiddenyear')[0].value=sessionyear;
//         }
//         //         BindAcadmicYear();
//        $('#txtlastyear')[0].value=$('#hiddenyear')[0].value;
        $('#ddlbatch').focus();
                  
          //  $('#txtdate')[0].innerHTML = fngetTodaysDate();
            $('#ddlbatch').val("0");
            $('#ddlbatch').bind('change', function() 
		    {
			    deleteRow('autocompleteTable'); 
			    if ($(this).val() != "0") 
			    { 
				    fngetStandard($('#ddlbatch option:selected').text());
			    }
		    });
             $('#ddlclass').bind("change", function() {
                if ($(this).val() != "0") {
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                }
            });
         $('#txtstudent').bind('keyup', function (e) {
             if ($('#txtstudent')[0].value != "" && $('#txtstudent')[0].value.toLowerCase() != "yyy") {
                 if ($('#ddlbatch option:selected').val() != "0") {
                     if ($('#txtstudent')[0].value.length >= 1) {
                         fngetStudentCode($('#txtstudent'));
                     }
                 }
             }
         });
         $('#txtstudent').bind('keydown', function (e) {
             var key = e.which;
             if (key == 13) {
                 e.preventDefault();
                 if ($('#txtstudent')[0].value != "" && $('#txtstudent')[0].value.toLowerCase() != "yyy") {
                     fngetStudentCodeOnEnter($('#txtstudent'));
                 }
             }
         }); 
        

         $('#chkselectall').bind('change', function (e) {
             var a;
             var cnt = $('input[class="checkbox1"]:checked').length;
             if ($("#chkselectall").is(':checked')) {
                 $('input[class="checkbox1"]').attr("checked", "checked");

             }
             else {
                 $('input[class="checkbox1"]').attr("checked", false);
             }
         });

     });

     

       function Acadmic(radiot) {
         debugger;
         $.ajax({
             type: "POST",
             url: "ArrearsLastYear.aspx/dhjsdhfdsfdsfdgdfghsdfsgdfhgfhgfjgffdgdrtdrfgf",
             data: "{}",
             contentType: "application/json; charset=utf-8",
             dataType: "json",
             success: function (msg) {
                 if (msg.d.length > 0 || msg.d[0] != "") {

                    $('#txtlastyear')[0].value = msg.d[0].Acadmicyear;
                     
                 }
             },
             error: function (msg) {
                 jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                 });
                 return;
             }
         });
     }
     function fngetStudentCodeOnEnter(control) {
         $.ajax({
             type: "POST",
             url: "../MasterPage/Default.aspx/GetstudentCodeByClassOnEnter",
             data: "{surname:'" + $(control)[0].value + "',Class:''}",
             contentType: "application/json; charset=utf-8",
             dataType: "json",
             success: function (msg) {
                 if (msg != null)
                     if (msg.d != "" && msg.d != null) {
                         if (msg.d.length > 0) {
                             $(control)[0].value = msg.d[0].StudentCode;
                             $('#txtname')[0].innerHTML = msg.d[0].Name + ' ' + msg.d[0].FatherName + ' ' + msg.d[0].SurName;
                             $('#ddlbatch')[0].value = msg.d[0].BatchCode;
                             $('#hiddenBatchID')[0].value = msg.d[0].BatchID;
                             $('#txtbatchfor')[0].innerHTML = msg.d[0].BatchFor;
                             //                                fnGetClass(msg.d[0].Class);
                             //                                $('#txtdivision')[0].value=msg.d[0].Division;

                         }
                     }
             },
             error: function (msg) {
                 jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                 });
                 return;
             }
         });
     }
     function fngetStudentCode(control) {
         $.ajax({
             type: "POST",
             url: "../MasterPage/Default.aspx/GetstudentCodeByBatch",
             data: "{surname:'" + $(control)[0].value + "',Batch:'" + $('#hiddenBatchID')[0].value + "'}",
             contentType: "application/json; charset=utf-8",
             dataType: "json",
             success: function (msg) {
                 $(control).autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            $(control)[0].value = LTrim(RTrim(loc_array[0]));
                            $('#txtname')[0].innerHTML = LTrim(RTrim(loc_array[2])) + ' ' + LTrim(RTrim(loc_array[3])) + ' ' + LTrim(RTrim(loc_array[1]));
                            $('#ddlbatch')[0].value = LTrim(RTrim(loc_array[4]));
                            $('#hiddenBatchID')[0].value = LTrim(RTrim(loc_array[5]));
                            $('#txtbatchfor')[0].innerHTML = LTrim(RTrim(loc_array[6]));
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
     
        function fngetdata() {
            debugger;
            $('#wait').show();
//            if ($('#IsType option:selected').val() == "2") {
//                if ($('#ddlbatch option:selected').val() == "0") {
//                    jAlert('Please enter batch code', 'Information Message', function (r) {

//                        $('#ddlbatch').focus();
//                        $('#btnsubmit').prop('disabled', null);
//                    });
//                    return;
//                }

//                if ($('#ddlclass option:selected').val() == "0") {
//                    jAlert('Please select class', 'Information Message', function (r) {

//                        $('#ddlclass').focus();
//                        $('#btnsubmit').prop('disabled', null);
//                    });
//                    return;
//                }
//            }
//            else if ($('#IsType option:selected').val() == "1") {
//               // fndownload("0")
//                return false;
//            }
            $('#autocompleteTable').show();
            deleteRow('autocompleteTable');
            $.ajax({
                type: "POST",
                url: "ArrearsLastYear.aspx/GetPendingfees",
                data: "{BatchCode:'" + $('#ddlbatch option:selected').text() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "',student:'" + $('#txtstudent')[0].value +"'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg != null) {
                        if (msg.d != null) {
                            if (msg.d.length > 0) {
                                addTableRow('#autocompleteTable', msg);
                                //enable download button
                                $('#btndownload').prop('disabled', null);
                                $('#btnbtndownload').prop('disabled', null);
                                $('#wait').hide();

                            }
                            else {
                                $('#wait').hide();
                                jAlert('Record is not there.', 'Information Message', function (r) {
                                    //disabled download button
                                    $('#btndownload').attr('disabled', 'disabled');
                                    $('#btnbtndownload').attr('disabled', 'disabled');

                                }); return;
                            }
                        }
                        else {
                            $('#wait').hide();
                            jAlert('Record is not there.', 'Information Message', function (r) {
                                //disabled download button
                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnbtndownload').attr('disabled', 'disabled');
                               

                            }); return;
                        }
                    }
                    else {
                        $('#wait').hide();
                        jAlert('Record is not there.', 'Information Message', function (r) {
                            //disabled download button
                            $('#btndownload').attr('disabled', 'disabled');
                            $('#btnbtndownload').attr('disabled', 'disabled');

                        }); return;
                    }
                },
                error: function (msg) {
                    $('#wait').hide();
                   
                }
            });   
        }      
//     function fngetdata() {
//         debugger;
//         var data = "", urldata;

//         $('#wait').show();

//         deleteRow('autocompleteTable');

//         //data = "{batchcode:'" + $('#ddlbatch option:selected').text() + "', ClassID:'" + $('#ddlclass option:selected').val() + "', Division:'" + $('#ddldivision option:selected').text() + "'}";
//         data: "{BatchCode:'" + $('#ddlbatch option:selected').text() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "',student:'" + $('#txtstudent')[0].value + "'}",
//          contentType: "application/json; charset=utf-8",
//                dataType: "json",
//                success: function (msg) {
//                    debugger;
//                    if (msg != null) {
//                        if (msg.d != null) {
//                            if (msg.d.length > 0) {
//                                addTableRow('#autocompleteTable', msg);
//                                //enable download button
//                                $('#btndownload').prop('disabled', null);

//                            }
//                            else {
//                                jAlert('Record is not there.', 'Information Message', function (r) {
//                                    //disabled download button
//                                    $('#btndownload').attr('disabled', 'disabled');

//                                }); return;
//                            }
//                        }
//                        else {
//                            jAlert('Record is not there.', 'Information Message', function (r) {
//                                //disabled download button
//                                $('#btndownload').attr('disabled', 'disabled');

//                            }); return;
//                        }
//                    }
//                    else {
//                        jAlert('Record is not there.', 'Information Message', function (r) {
//                            //disabled download button
//                            $('#btndownload').attr('disabled', 'disabled');

//                        }); return;
//                    }
//                },
//                error: function (msg) {
//                    jAlert('Error while generating result.', 'Error generation', 'Error Message', function (r) {
//                        //disabled download button
//                        $('#btndownload').attr('disabled', 'disabled');

//                    });
//                    return;
//                }
//            });   
//        }
        //add /del col in table

        function ShowmodaldialogueBox() {
            debugger;
            $('#wait').show();
            $.ajax({
                type: "POST",
                url: "ArrearsLastYear.aspx/ViewFile",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
               
                    window.open('../reports/ReportViewer.aspx?FileName=ArrearsReports.html', null, 'status:no;dialogWidth:1024px;dialogHeight:620px;dialogHide:true;help:no;scroll:yes');
                    $('#wait').hide();
                },
                error: function () {

                    //$('#btndownload').attr('disabled', 'disabled');
                    //$('#btnview').attr('disabled', 'disabled');
                    $('#wait').hide();
                }
            });
        }

        function addTableRow(jQtable, msg) {
        debugger;
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

         for(var z=0;z< msg.d.length;z++){   
            var count = table.rows.length;
            jQtable.each(function () {
                debugger;
                var $table = $(this);
                // Number of td's in the last table row     

                var n = $('tr:last td', this).length + 1;
                var tds;
                if (((count) % 2) === 0)
                    tds = "<tr class='odd'>";
                else
                    tds = "<tr class='even'>";

                for (var i = 0; i < n + 1; i++) {
                    switch (i) {
                        case 0:
                            tds += "<td style='width:2%;'align='center'>";
                            tds += count;
                            tds += "</td>";
                            break;

//                        case 1:
//                            tds += "<td style='width:20%;'align='center' >";
//                            tds += msg.d[z].BatchCode;
//                            tds += "</td>";
//                            break;
//                           

//                        case 2:

//                            
//                            tds += "<td style='width:3%;'align='center' >";
//                            tds += msg.d[z].SubjectCode;
//                            tds += "</td>";
//                            break;

                                              
                        case 1:

                            tds += "<td style='width:5%;'align='left' >";
                            tds += msg.d[z].StudentCode;
                            tds += "</td>";
                            break;
                        
                        case 2:

                            tds += "<td style='width:3%;'align='left' >";
                            tds += msg.d[z].Name;
                            tds += "</td>";
                            break;


                        case 3:

                            tds += "<td style='width:5%;'align='left' >";
                            tds += msg.d[z].AdditionalFeeTypeStr;
                            tds += "</td>";
                            break;
                        case 4:

                            tds += "<td style='width:5%;'align='left' >";
                            tds += msg.d[z].strClass;
                            tds += "</td>";
                            break;

                        case 5:

                            tds += "<td style='width:5%;'align='center' >";
                            tds += msg.d[z].RollNumber;
                            tds += "</td>";
                            break;

                        case 6:
                            if (msg.d[z].BalanceFee != 0) {
                                tds += "<td style='width:5%;'align='right' >";
                                tds += msg.d[z].BalanceFee + ".00";
                                tds += "</td>";
                                break;
                            }
//                        case 6:
//                            if (msg.d[z].BalanceFee != 0) {
//                                tds += "<td style='width:10%;'align='center' >";
//                                tds += msg.d[z].AdditionalFeeTypeStr;
//                                tds += "</td>";
//                                break;
//                            }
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

        jQtable.each(function () {
            debugger;
            var User = '<%=Session["UserName"]%>';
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

                        tds += "<td colspan=6 align='right'><b>TOTAL</b>";
                        tds += "</td>";

                        break;

                    
                    case 2:
                        tds += "<td style='width:7%;' align='right' >";
                        tds += "<b>" + msg.d[msg.d.length - 1].GrandTotal + ".00</b>";
                        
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


        function fngetexcel() {
            debugger;

            window.location = 'ArrearsLastYear.aspx?Heading=SummaryReport&Name=Arrears Report';

        }   
  
 </script>
           
    <input type="hidden" id="hiddenyear" enableviewstate="true" />
<%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
         Reports >> Arrears Reports</span>--%>
    <%--<div class="header" style="background-color: #060613; color: FloralWhite;">
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
            name="Chknewupdate" style="display: none;" />&nbsp;&nbsp;
        <input type="radio" value="2" id="rbtexisting" class="inputRadio" onclick="OnRadioClick(this);"
            name="Chknewupdate" style="display: none;" />&nbsp;&nbsp;
            
             </div>
             --%>
   
    <div class="form">
        <table class="data-table" style="width: 100%;" id="table2">
            <tr style="display:none;">
             <td class="Label" align="right"  style="width: 35%;">
                    Academic Year&nbsp;&nbsp;
                </td>
                <td colspan="2" >
                   <input id="txtlastyear" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" style="width:140px;color: red;"/>
                   <%-- <asp:TextBox ID="txtlastyear" runat="server" Text="00" ReadOnly="true" style=" color:Red; font-weight:bold;"></asp:TextBox>--%>
                </td>
                </tr>
                <tr>
                <td class="Label" align="right" style="width: 35%;">
                    Section&nbsp;&nbsp;
                </td>
                <td style="width: 15%">
                    <select id="ddlbatch" style="width: 150px;">
                        <option value="0">YYY</option>
                       
                    </select>
                </td>
                <td class="Label" align="right" style="width: 15%">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="width: 35%">
                    <select id="ddlclass" style="width: 150px;">
                     <option value="0">YYY</option>
                    </select>
                </td>
                <td class="Label" id="txtbatchfor" align="left" colspan="2"  style="display:none;">
                </td>
            </tr>
            
            <tr>
                <td class="Label" align="right" style="width: 35%">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="width: 15%">
                    <select id="ddldivision" style="width: 150px;">
                   <option>YYY</option>
                    </select>
                </td>
            
                <td class="Label" align="right" style="width: 15%">
                    Student Code&nbsp;&nbsp;
                </td>
                <td class="Label" style="width: 35%;">
                    <input id="txtstudent" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        value="YYY" style="width:150px"/>
                </td>
                <td class="Label" id="txtname" colspan="2"  style="display:none;">
                </td>
            </tr>
            <tr>
                <td align="center" colspan="4">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
                    <input class="button" id="btndownload" value="Display" type="button" disabled="disabled"  onclick="ShowmodaldialogueBox();" />
                        <input class="button" id="btnbtndownload" value="Excel" type="button" disabled="disabled" onclick="fngetexcel();" />                                        
                    <input class="button btn-danger" id="btnclear" value="Refresh" type="button" onclick="window.location='../Reports/ArrearsLastYear.aspx'" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
            </table>

              <div>
<%--            <table id="autocompleteTable" class="data-table" style="width: 100%; display: none;">
                <tr>
                    <td style="width: 5%;" align="center">
                        <input id="chkselectall" type="checkbox" />
                    </td>
                    <td style="width: 5%;">
                        <b>Sr No</b>
                    </td>
                    <td style="width: 19%;">
                        <b>Student Name</b>
                    </td>
                    <td style="width: 5%;">
                        <b>Section</b>
                    </td>
                    <td style="width: 5%;">
                        <b>Standard</b>
                    </td>
                    <td style="width: 5%;">
                        <b>Roll No</b>
                    </td>
                    <td style="width: 5%;">
                        <b>Student Code</b>
                    </td>
                  <%--  <td style="width: 10%;">
                        <b>Tuition</b>
                    </td>
                    <td style="width: 10%;">
                        <b>Computer</b>
                    </td>
                    <td style="width: 5%; display: none" id="termfee1">
                        <b>Term I</b>
                    </td>
                    <td style="width: 5%; display: none" id="termfee2">
                        <b>Term II</b>
                    </td>
                    <td style="width: 5%;">
                        <b>Installment</b>
                    </td>
                    <td style="width: 10%;">
                        <b>Exam</b>
                    </td>
                    <td style="width: 10%;">
                        <b>Bus</b>
                    </td>
                    <td style="width: 10%;">
                        <b>Dance</b>
                    </td>-
                    <td style="width: 10%;">
                        <b>Total Pending</b>
                    </td>
                </tr>
            </table>--%>
            <table id="autocompleteTable" class="data-table" style="width: 100%;">
                <tr>
                    
                    <td style="width: 5%; color:#2A11CB; font-weight:bold;" align="center">
                        <b>Sr No</b>
                    </td>

                      <td style="width: 5%; color:#2A11CB; font-weight:bold;" align="left">
                        <b>Student Code</b>
                    </td>
                    <td style="width: 15%; color:#2A11CB; font-weight:bold;" align="left">
                        <b>Student Name</b>
                    </td>
                   <td style="width: 5%; color:#2A11CB; font-weight:bold;" align="left">
                        <b>Contact No.</b>
                    </td>
                    <%--<td style="width: 5%; color:#2A11CB; font-weight:bold;" align="center">
                        <b>Section</b>
                    </td>--%>
                    <td style="width: 5%; color:#2A11CB; font-weight:bold;" align="left">
                        <b>Standard/Division</b>
                    </td>
                   <td style="width: 5%;color:#2A11CB; font-weight:bold;" align="center">
                        <b>Roll No</b>
                    </td>
                     
                    <td style="width: 5%;color:#2A11CB; font-weight:bold;" align="right">
                        <b>Total Pending</b>
                    </td>
                     <%--<td style="width: 10%;color:#2A11CB; font-weight:bold;" align="center">
                        <b>Contact No</b>
                    </td>--%>               
                    </tr>
            </table>
           

        </div>
            </div>
                <div id="spcbutton" style="float: left; margin-top: -5px; margin-left: 30px; width: 100%;
        z-index: 9;">
        <table style="width: 100%;">
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                    <input class="button" style="display: none;" id="btnaddmobile" value="SEND SMS" type="button"
                        onclick="addmobile('autocompleteTable',1);" />
                </td>
                <td>
                    <input class="button" style="display: none;" id="btnaddemail" value="SEND E-MAIL"
                        type="button" onclick="addemail('autocompleteTable',1);" />
                </td>
            </tr>
        </table>
    </div>
       <div align="center" id="wait" style="display: none;">
      <%--  <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Verdana; color: #000000;
            position: absolute; top: 420px; left: 40%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="400" height="200" alt="Processing" />

        </div>--%>
            <div id="ChaleKy" style="width: 100vw;height: 100vh;position: fixed;top: 0px;left: 0px;z-index: 1000;display: flex;justify-content: center;align-items: center;background-color: rgba(0, 0, 0, 0.5);">
        <img src="../img/loader.gif" style="width: 80px; height: 80px;"></div>
    </div>
   
</asp:Content>

