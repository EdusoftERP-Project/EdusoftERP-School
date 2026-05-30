<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="Feereceiptregister.aspx.cs" Inherits="Reports_Feereceiptregister"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <%--    <script type="text/javascript" src="../Javascript/jquery.dataTables.min.js"></script>
--%>
    <script type="text/javascript">
        $(document).ready(function() {
            
            $("#txtstartdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtenddate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            //fngetBatchCode($('#txtbatchno'));
//            onclickMenu(32);
            $('#txtbatchno').bind('keyup', function(e) {
                if($('#txtbatchno')[0].value!=""){
                   if($('#txtbatchno')[0].value.length  >=1 ){
                        fngetBatchCodeOnKeyPress($('#txtbatchno'));
                    }    
                }
            });
            
            //fngetStudentCode($('#txtstudent'));

            $('#txtstudent').bind('keyup', function(e) {
                if($('#txtstudent')[0].value!=""){
                   if($('#txtstudent')[0].value.length  >=1 ){
                        fngetStudentCode($('#txtstudent'));
                    }    
                }
            });
            
            $("#txtstartdate")[0].value = fngetDate();
            $("#txtenddate")[0].value = fngetDate();

            
            
            $('#txtstudent').bind('keydown', function(e) {
                //var key = (e.keyCode ? e.keyCode : e.charCode);
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtstudent')[0].value != "" && $('#txtstudent')[0].value != "YYY") {
                        if($('#txtstudent')[0].value.length < 5){
                            fngetdataOnStudentCodeEnter();
                            $('#btnsubmit').focus();
                        }
                    }
                }
            });
            
            $("#txtstartdate").blur(function() {
                return validateDate($("#txtstartdate")[0].value, $("#txtstartdate"));
            });
            $("#txtenddate").blur(function() {
                if ($("#txtenddate")[0].value != "") {
                    if ($("#txtstartdate")[0].value == "") {
                        jAlert('Please Enter start date', 'Enter Start Date', function(r) {
                            $("#txtstartdate").focus();
                        });
                    }
                    else {
                        return validateDate($("#txtenddate")[0].value, $("#txtenddate"));
                    }
                }
            });
            $("#txtstartdate").focus();
        });

        function fngetBatchCodeOnKeyPress(control) {
            if (control != "") {
                $.ajax
                ({
                    type: "POST",
                    url: "../MasterPage/Default.aspx/GetBatchCodeOnKeyEnter",
                    data: "{BatchCode:'" + control + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function(msg) {
                        $('#txtbatchno').autocomplete
                        ({
                            source: msg.d,
                            selectFirst: true,
                            select: function(event, ui) {
                                var loc_array = ui.item.value.split('|');
                                $('#txtbatchno')[0].value = LTrim(RTrim(loc_array[1]));
                                fngetStandard($('#txtbatchno')[0].value);
                                return false;
                            }
                        });
                    },
                    error: function(msg) {
                        jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
                            control.focus();
                        });
                        return;
                    }
                });
            }
        }
        
        function validateDate(FromDate, FieldName) {
            if (FromDate != "") {
                var filter = new RegExp("(0[123456789]|10|11|12|13|14|15|16|17|18|19|20|21|22|23|24|25|26|27|28|29|30|31)([/])(0[123456789]|10|11|12)([/])([1-2][0-9][0-9][0-9])");
                if (filter.test(FromDate)) {
                }
                else {
                    jAlert('Please Enter valid date', 'Enter Valid Date', function(r) {
                        //$(FieldName)[0].value = "";
                        $(FieldName).focus();
                    });
                }
            }
        }
        function fngetStudentCode(control) {
            $.ajax({
                type: "POST",
//                url: "../MasterPage/Default.aspx/GetStudentCode",
//                data: "{isCondition:1}",
                url: "../MasterPage/Default.aspx/GetStudentCode_Newwithstudencode",
                data: "{isCondition:4,surname:'"+$(control)[0].value+"'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    $(control).autocomplete
                    ({
                        source: msg.d,
                        select: function(event, ui) {
                            var loc_array = ui.item.value.split('|');

                            $(control)[0].value = LTrim(RTrim(loc_array[5]));
                            return false;
                        }
                    });
                },
                error: function(msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
                    });
                    return;
                }
            });
        }
        function fngetBatchCode(control) {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetBatchCode",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    $(control).autocomplete({ source: msg.d });
                },
                error: function(msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
                        control.focus();
                    });
                    return;
                }
            });
        }
        function ClearForm() {
            $('#txtstartdate')[0].value = fngetDate();
            $('#txtenddate')[0].value = fngetDate();
            $('#txtstudent')[0].value = "YYY";
            $('#txtbatchno')[0].value = "YYY";
            $('#txtfeetype')[0].value = "R";
            //$('#autocompleteTable').dataTable().fnClearTable();
            deleteRow('autocompleteTable');
            $('#tabletotal').hide();
            $('#btndownload').attr('disabled', 'disabled');
            $('#btnview').attr('disabled', 'disabled');
            $('#txtstartdate').focus();
        }
        function ShowmodaldialogueBox() {
            //window.open('../reports/ReportViewer.aspx?FileName=FeeReceiptRegister.xls', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
            $.ajax({
                type: "POST",
                url: "Feereceiptregister.aspx/ViewFile",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function() {
                    window.open('../reports/ReportViewer.aspx?FileName=FeeReceiptRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                },
                error: function() {
                   // alert(msg.d);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }
        function fngetdata() {
            deleteRow('autocompleteTable');
            $('#tabletotal').hide();
            $.ajax({
                type: "POST",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',student:'" + $('#txtstudent')[0].value + "',batchcode:'" + $('#txtbatchno')[0].value + "',Feetype:'" + $('#txtfeetype')[0].value + "'}",
                url: "Feereceiptregister.aspx/GetFeeReceipt",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function(msg) {
                   // $('#autocompleteTable').dataTable().fnClearTable();
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                addTableRow('#autocompleteTable',msg);
                                $('#tabletotal').show();
                                $('#tdamount')[0].innerHTML=msg.d[msg.d.length-1].GrandTotalPaidFee;
                                
                                //enable download button
                                $('#btndownload').attr('disabled', null);
                                $('#btnview').attr('disabled', null);

                            } else {
                                  $('#tabletotal').hide();
                                $('#tdamount')[0].innerHTML="";
                                
                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                                jAlert('Record not found.', 'Information Message', function(r) {
                                    $('#txtstartdate').focus();
                                });
                            }
                          } else {
                                  $('#tabletotal').hide();
                                $('#tdamount')[0].innerHTML="";
                                
                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                                jAlert('Record not found.', 'Information Message', function(r) {
                                    $('#txtstartdate').focus();
                                });
                         }  
                    }
                },
                error: function(msg) {
                    alert(msg.d);
                    $('#tabletotal').hide();
                    $('#tdamount')[0].innerHTML="";
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }
        //get data on batchcode enter
        function fngetdataOnBatchCodeEnter() {
            deleteRow('autocompleteTable');
            $('#tabletotal').hide();
            $.ajax({
                type: "POST",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',student:'" + $('#txtstudent')[0].value + "',batchcode:'" + $('#txtbatchno')[0].value + "',Feetype:'" + $('#txtfeetype')[0].value + "'}",
                url: "Feereceiptregister.aspx/GetFeeReceiptOnBatchEnter",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function(msg) {
                   // $('#autocompleteTable').dataTable().fnClearTable();
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                addTableRow('#autocompleteTable',msg);
                                
                                $('#tabletotal').show();
                                $('#tdamount')[0].innerHTML=msg.d[msg.d.length-1].GrandTotalPaidFee;
                                
                                //enable download button
                                $('#btndownload').attr('disabled', null);
                                $('#btnview').attr('disabled', null);

                            } else {
                                  $('#tabletotal').hide();
                                $('#tdamount')[0].innerHTML="";
                                
                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                                jAlert('Record not found.', 'Information Message', function(r) {
                                    $('#txtstartdate').focus();
                                });
                            }
                          } else {
                                  $('#tabletotal').hide();
                                $('#tdamount')[0].innerHTML="";
                                
                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                                jAlert('Record not found.', 'Information Message', function(r) {
                                    $('#txtstartdate').focus();
                                });
                            }  
                    }
                },
                error: function(msg) {
                    alert(msg.d);
                      $('#tabletotal').hide();
                            $('#tdamount')[0].innerHTML="";
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }

        //get data on batchcode enter
        function fngetdataOnStudentCodeEnter() {
            deleteRow('autocompleteTable');
            $('#tabletotal').hide();
            $.ajax({
                type: "POST",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',student:'" + $('#txtstudent')[0].value + "',batchcode:'" + $('#txtbatchno')[0].value + "',Feetype:'" + $('#txtfeetype')[0].value + "'}",
                url: "Feereceiptregister.aspx/GetFeeReceiptOnStudentEnter",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                           if (msg.d.length > 0) {
                                addTableRow('#autocompleteTable',msg);
                                
                                $('#tabletotal').show();
                                $('#tdamount')[0].innerHTML=msg.d[msg.d.length-1].GrandTotalPaidFee;
                                
                                //enable download button
                                $('#btndownload').attr('disabled', null);
                                $('#btnview').attr('disabled', null);

                            } else {
                                $('#tabletotal').hide();
                                $('#tdamount')[0].innerHTML="";
                                
                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                                jAlert('Record not found.', 'Information Message', function(r) {
                                    $('#txtstartdate').focus();
                                });
                            }
                        } else {
                            $('#tabletotal').hide();
                            $('#tdamount')[0].innerHTML="";
                            
                            $('#btndownload').attr('disabled', 'disabled');
                            $('#btnview').attr('disabled', 'disabled');
                            jAlert('Record not found.', 'Information Message', function(r) {
                                $('#txtstartdate').focus();
                            });
                        }
                    }
                },
                error: function(msg) {
                    alert(msg.d);
                      $('#tabletotal').hide();
                            $('#tdamount')[0].innerHTML="";
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }                        
        //add /del col in table
        function addTableRow(jQtable, msg) {
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

         for(var z=0;z< msg.d.length;z++){   
            var count = table.rows.length;
            jQtable.each(function() {
                var $table = $(this);
                // Number of td's in the last table row         
                var n = $('tr:last td', this).length + 1;
                var tds;
                if (((count) % 2) === 0)
                    tds = "<tr class='odd'>";
                else
                    tds = "<tr class='even'>";
                 
                    for (var i = 0; i < n; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].BatchCode;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:20%;'align='left' >";
                                if(z==0)
                                    tds += msg.d[z].Name;
                                else
                                    if(msg.d[z].Name!=msg.d[z-1].Name)
                                        tds += msg.d[z].Name;
                                    else
                                        tds+="-";    
                                tds += "</td>";
                                break;
                           
                             case 3:
                                tds += "<td style='width:5%;' >";
                                tds += msg.d[z].GRNumber;
                                tds += "</td>";
                                break; 
                             case 4:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;  
                             case 5:
                                tds += "<td style='width:5%;'align='center' >";
                                //if(msg.d[z].Exam==1)
                                   tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            
                             case 6:
                                tds += "<td style='width:5%;'align='center' >";
                                //if(msg.d[z].Exam==2)
                                   tds += msg.d[z].ReceiptNo;
                                tds += "</td>";
                                break;
                             case 7:
                                tds += "<td style='width:5%;'align='center' >";
                                //if(msg.d[z].Exam==2)
                                   tds += msg.d[z].PaidFee;
                                tds += "</td>";
                                break;
                             case 8:
                                tds += "<td style='width:5%;'align='center' >";
                                //if(msg.d[z].Exam==2)
                                   tds += msg.d[z].Date;
                                tds += "</td>";
                                break;    
//                            case 9:
//                                tds += "<td style='width:5%;'align='center' >";
//                                //if(msg.d[z].Exam==3)
//                                   tds += msg.d[z].BalanceFee;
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
    </script>

   
    <input type="hidden" id="hiddenbatchid" enableviewstate="true" />
    <div id="breadcrumb">
        <ul class="crumbs">
            <li class="first"><a href="#" style="z-index: 9;"><span></span>REPORT</a></li>
            <li><a href="#" style="z-index: 8;">INSTALLMENT RECEIPT REGISTER</a></li>
            <li><a href="#" style="z-index: 7;">*</a></li>
        </ul>
    </div>
    <div class="LeftColumn">
    </div>
    <div class="RightColumn">
        <table class="data-table" width="90%" id="table1">
            <tr>
                <td align="center" class="pageheader" colspan="4" valign="middle" style="height: 10px;">
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Start Date&nbsp;&nbsp;
                </td>
                <td style="width: 10%;">
                    <input id="txtstartdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" />
                </td>
                <td class="Label" align="right" style="width: 20%;">
                    End Date&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtenddate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" />
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    For Section&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtbatchno" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        value="YYY" />
                </td>
                <td align="left" colspan="2">
                    <%-- <table>
                        <tr>
                            <td class="notes">--%>
                    ENTER &nbsp;&nbsp;YYY&nbsp;&nbsp; FOR&nbsp;&nbsp;ALL&nbsp;&nbsp;SECTION
                    <%--   </td>
                        </tr>
                    </table>--%>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    For Student&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtstudent" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        value="YYY" />
                </td>
                <td align="left" colspan="2">
                    <%--<table>
                        <tr>
                            <td class="notes">--%>
                    ENTER &nbsp;&nbsp;YYY&nbsp;&nbsp; FOR&nbsp;&nbsp;ALL&nbsp;&nbsp;STUDENT
                    <%-- </td>
                        </tr>
                    </table>--%>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    FEE TYPE&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtfeetype" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        style="width: 10px;" value="R" maxlength="1" />
                </td>
                <td colspan="2" align="left">
                    <%--<table>
                        <tr>
                            <td class="notes">--%>
                    <font color="navy">[R] </font>EGULAR FEE / <font color="navy">[E] </font>XAM FEE
                    <%--</td>
                        </tr>
                    </table>--%>
                </td>
            </tr>
            <tr>
                <td colspan="4" style="height: 3px;">
                </td>
            </tr>
            <tr>
                <td>
                </td>
                <td colspan="3" align="left">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
                    <input class="button" id="btnview" value="Display File" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />
                    <input class="button" id="btndownload" value="DownLoad File" type="button" onclick="window.location='Downloadfile.aspx?Heading=Installment Receipt Register'"
                        disabled="disabled" />
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="ClearForm();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
            <tr>
                <td colspan="4">
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="data-table" style="width: 100%;">
            <tr >
                <td style="width: 5%;">
                    Sr No
                </td>
                <td style="width: 10%;">
                    Section
                </td>
                <td style="width: 35%;">
                    Name
                </td>
                <td style="width: 5%;">
                    GR
                </td>
                <td style="width: 5%;">
                    RN
                </td>
                <td style="width: 5%;">
                    Code
                </td>
                <td style="width: 10%;">
                    Receipt No
                </td>
                <td style="width: 10%;">
                    Amount
                </td>
                <td style="width: 10%;">
                    Date
                </td>
            </tr>
        </table>
        <table style="display: none; float: right;" id="tabletotal">
            <tr>
                <td class="Label">
                    Total Amount
                </td>
                <td class="Label" id="tdamount">
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
