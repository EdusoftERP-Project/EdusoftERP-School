<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="RenewAdmissionRegister.aspx.cs" Inherits="Reports_RenewAdmissionRegister"
     %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <%-- <script type="text/javascript" src="../Javascript/jquery.dataTables.min.js"></script>
--%>

    <script type="text/javascript">
        $(document).ready(function() {
//            onclickMenu(32);
             var array;

            array = new Array("A", "B", "C", "D");
            autocomplete($('#txtdivision'), array);
            
            $("#txtstartdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtenddate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            
            $('#txtbatchcode').bind('keyup', function(e) {
                if($('#txtbatchcode')[0].value!=""){
                   if($('#txtbatchcode')[0].value.length  >=1 ){
                        fngetBatchCodeOnKeyPress($('#txtbatchcode'));
                    }    
                }
            });
            
            $('#txtstudent').bind('keyup', function(e) {
                if($('#txtstudent')[0].value!=""){
                   if($('#txtstudent')[0].value.length  >=1 ){
                        fngetStudentCode($('#txtstudent'));
                    }    
                }
            });
            $("#txtstartdate")[0].value = fngetDate();
            $("#txtenddate")[0].value = fngetDate();
            
            $('#txtbatchcode').bind('keydown', function(e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtbatchcode')[0].value == "") {
                        jAlert('Please enter value', 'Information Message', function(r) {
                            $('#txtbatchcode').focus();
                        });
                        return;
                    }
                    else{
                        if($('#txtbatchcode')[0].value.length < 5){
                            fngetdataOnBatchCodeEnter();
                            $('#btnsubmit').focus();
                        }
                        fnGetClass(0);
                    }
                }
            });

            $('#txtstudent').bind('keydown', function(e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtstudent')[0].value != "" && $('#txtstudent')[0].value != "YYY") {
                        if($('#txtstudent')[0].value.length < 4){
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
        function validateDate(FromDate, FieldName) {
            if (FromDate != "") {
                var filter = new RegExp("(0[123456789]|10|11|12|13|14|15|16|17|18|19|20|21|22|23|24|25|26|27|28|29|30|31)([/])(0[123456789]|10|11|12)([/])([1-2][0-9][0-9][0-9])");
                if (filter.test(FromDate)) {
                }
                else {
                    jAlert('Please Enter valid date', 'Enter Valid Date', function(r) {
                       // $(FieldName)[0].value = "";
                        $(FieldName).focus();
                    });
                }
            }
        }
        function fngetStudentCode(control) {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetStudentCode_Newwithstudencode",
                data: "{isCondition:16,surname:'"+$(control)[0].value+"'}",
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
            $('#txtbatchcode')[0].value = "YYY";
            $('#txtnewonly')[0].value = "N";
            deleteRow('autocompleteTable');
            $('#txtdivision')[0].value="";
            $('#ddlclass').get(0).options.length=0
            $('#ddlclass').get(0).options[0] = new Option("Select", "0");
            $('#btndownload').attr('disabled', 'disabled');
            $('#btnview').attr('disabled', 'disabled');
            $('#txtstartdate').focus();
        }
        function ShowmodaldialogueBox() {
             $.ajax({
                type: "POST",
                url: "RenewAdmissionRegister.aspx/ViewFile",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function() {
                    window.open('../reports/ReportViewer.aspx?FileName=RenewAdmissionReceiptRegister.xls', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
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
            //$('#tabletotal').hide();
            $.ajax({
                type: "POST",
                //data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',student:'" + $('#txtstudent')[0].value + "',batchcode:'" + $('#txtbatchcode')[0].value + "',onlynew:'" + $('#txtnewonly')[0].value + "'}",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',student:'" + $('#txtstudent')[0].value + "',batchcode:'" + $('#txtbatchcode')[0].value + "',onlynew:'" + $('#txtnewonly')[0].value + "',ClassID:'"+$('#ddlclass option:selected').val()+"',Division:'"+$('#txtdivision')[0].value+"'}",
                url: "RenewAdmissionRegister.aspx/GetAdmissionReceipt",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg != "null" && msg != null) {
                    if (msg.d != "null" && msg.d != null) {
                        if (msg.d.length > 0) {
                            addTableRow('#autocompleteTable',msg);
                            
                            //enable download button
                            $('#btndownload').attr('disabled', null);
                            $('#btnview').attr('disabled', null);

                        } else {

                            $('#btndownload').attr('disabled', 'disabled');
                            $('#btnview').attr('disabled', 'disabled');
                            jAlert('Record not found.', 'Information Message', function(r) {
                                $('#txtstartdate').focus();
                            });
                        }
                        }
                    }
                },
                error: function(msg) {
                    alert(msg.d);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }
        
        //on batchcode enter
        function fngetdataOnBatchCodeEnter() {
            deleteRow('autocompleteTable');
            $.ajax({
                type: "POST",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',student:'" + $('#txtstudent')[0].value + "',batchcode:'" + $('#txtbatchcode')[0].value + "',onlynew:'" + $('#txtnewonly')[0].value + "'}",
                url: "RenewAdmissionRegister.aspx/GetAdmissionReceiptOnBatchEnter",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg != "null" && msg != null) {
                    if (msg.d != "null" && msg.d != null) {
                        if (msg.d.length > 0) {
                            addTableRow('#autocompleteTable',msg);
                            
                            //enable download button
                            $('#btndownload').attr('disabled', null);
                            $('#btnview').attr('disabled', null);

                        } else {

                            $('#btndownload').attr('disabled', 'disabled');
                            $('#btnview').attr('disabled', 'disabled');
                            jAlert('Record not found.', 'Information Message', function(r) {
                                $('#txtstartdate').focus();
                            });
                        }
                        }
                    }
                },
                error: function(msg) {
                    alert(msg.d);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }
        //on batchcode enter
        function fngetdataOnStudentCodeEnter() {
            deleteRow('autocompleteTable');
            $.ajax({
                type: "POST",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',student:'" + $('#txtstudent')[0].value + "',batchcode:'" + $('#txtbatchcode')[0].value + "',onlynew:'" + $('#txtnewonly')[0].value + "'}",
                url: "RenewAdmissionRegister.aspx/GetAdmissionReceiptOnStudentEnter",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg != "null" && msg != null) {
                    if (msg.d != "null" && msg.d != null) {
                        
                        if (msg.d.length > 0) {

                            addTableRow('#autocompleteTable',msg);
                             
                            //enable download button
                            $('#btndownload').attr('disabled', null);
                            $('#btnview').attr('disabled', null);

                        } else {

                            $('#btndownload').attr('disabled', 'disabled');
                            $('#btnview').attr('disabled', 'disabled');
                            jAlert('Record not found.', 'Information Message', function(r) {
                                $('#txtstartdate').focus();
                            });
                        }
                        }
                    }
                },
                error: function(msg) {
                    alert(msg.d);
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
                                tds += msg.d[z].strClass+"/"+ msg.d[z].Division;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:25%;'align='left' >";
                                tds += msg.d[z].Name
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                             case 4:
                                tds += "<td style='width:5%;' >";
                                tds += msg.d[z].GRNumber;
                                tds += "</td>";
                                break;    
                            case 5:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].PaidFee;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].ReceiptNo;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break; 
                            case 8:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].TutionFee;
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].TermFee;
                                tds += "</td>";
                                break;
                            case 10:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].ExaminationFee;
                                tds += "</td>";
                                break;
                            case 11:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].ComputerFee;
                                tds += "</td>";
                                break;
                            case 12:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].GymkhanaFee;
                                tds += "</td>";
                                break;                                                                                                                                                                 
                        }
                    }
                tds += '</tr>';
               //total
                if ($('tbody', this).length > 0) {
                    $('tbody', this).append(tds);
                }
                else {
                    $(this).append(tds);
                }
            });
          }
          
          // TOTAL DETAIL ROW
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
                             case 4:
                                tds += "<td colspan='5' align='center'>TOTAL";
                                tds += "</td>";
                                break;    
                            case 5:
                                tds += "<td style='width:5%;' align='center' >";
                                tds +=msg.d[msg.d.length-1].GrandTotalPaidFee
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += "</td>";
                                break;  
                            case 8:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[msg.d.length-1].GrandTuition;
                                tds += "</td>";
                                break;
                             case 9:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[msg.d.length-1].GrandTermI;
                                tds += "</td>";
                                break;
                             case 10:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[msg.d.length-1].GrandTermII;
                                tds += "</td>";
                                break;
                              case 11:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[msg.d.length-1].GrandComputer;
                                tds += "</td>";
                                break;
                               case 12:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[msg.d.length-1].GrandOther;
                                tds += "</td>";
                                break;                
                              
                        }
                    }
                tds += '</tr>';
               //total
                if ($('tbody', this).length > 0) {
                    $('tbody', this).append(tds);
                }
                else {
                    $(this).append(tds);
                }
            });

          //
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
        function fnGetClass(selectedval) {
           $('#ddlclass').get(0).options.length=0
           $('#ddlclass').get(0).options[0] = new Option("Select", "0");
            if(LTrim(RTrim($('#txtbatchcode')[0].value))!=""){
                var loc_array =$('#txtbatchcode')[0].value.split('|');
                $('#txtbatchcode')[0].value = loc_array[0];
                
                $.ajax({
                    type: "POST",
                    url: "../MasterPage/Default.aspx/GetClasswithBatchCode",
                    data: "{BatchCode:'" +$('#txtbatchcode')[0].value + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function(msg) {
                        if (msg.d.length > 0) {
                            
                            //$('#hiddenBatchID')[0].value=msg.d[0].BatchID;
                            $.each(msg.d, function(index, item) {
                                $('#ddlclass').get(0).options[$('#ddlclass').get(0).options.length] = new Option(item.strClass, item.Class);
                            });
                            $('#ddlclass').bind("change",function(){
                                $('#txtdivision').focus();
                            });
                            $('#ddlclass').val(selectedval);
                            $('#ddlclass').focus();
                        }
                        else {
                            jAlert('Please create class master', 'Information Message', function(r) {
                                $('#ddlclass').focus();
                            });
                        }
                    },
                    error: function(msg) {
                        jAlert('Loading Error' + msg.d, 'Error Message', function(r) {
                            $('#ddlclass').focus();
                        });
                        return;
                    }
                });
            }
        }         
    </script>

    <input type="hidden" id="hiddenbatchid" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: small;" id="SpanTitle">
         Reports >> ReNew Admission Register</span>
    <div class="header">
    </div>
    <div class="form">
        <table class="data-table" width="100%" id="table1">
            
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
                    <input id="txtbatchcode" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        value="YYY" />
                </td>
                <td align="left" colspan="2">
                    <%--<table>
                        <tr>
                            <td class="notes">--%>
                    ENTER &nbsp;&nbsp;YYY&nbsp;&nbsp; FOR&nbsp;&nbsp;ALL&nbsp;&nbsp;SECTION 
                    <%-- </td>
                        </tr>
                    </table>--%>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                    <select id="ddlclass" style="width: 130px;">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="Label" align="right">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                    <input id="txtdivision" onfocus="DoFocus(this);" class="inputText" maxlength="1"
                        onkeydown="fnAlphavalidation(this);" />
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
                    <%-- <table>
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
                    Only New&nbsp;&nbsp;
                </td>
                <td colspan="3">
                    <input id="txtnewonly" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        style="width: 10px;" value="N" maxlength="1" />
                </td>
            </tr>
            <tr>
                <td>
                </td>
                <td colspan="3" align="left">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
                    <input class="button" id="btnview" value="Display File" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />
                    <input class="button" id="btndownload" value="DownLoad File" type="button" onclick="window.location='Downloadfile.aspx?Heading=Addmission Receipt Register'"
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
            <tr>
                <td style="width: 5%;">
                    Sr No
                </td>
                <td style="width: 10%;">
                    STD
                </td>
                <td style="width: 25%;">
                    Name
                </td>
                <td style="width: 5%;">
                    RN
                </td>
                <td style="width: 5%;">
                    GR
                </td>
                <%-- <td style="width: 10%;">
                    Total Amount
                </td>--%>
                <td style="width: 5%;">
                    Amount
                </td>
                <td style="width: 5%;">
                    Receipt
                </td>
                <td style="width: 5%;">
                    Date
                </td>
                <%--                <td style="width: 5%;">
                    Admission
                </td>--%>
                <td style="width: 5%;">
                    Tuition
                </td>
                <td style="width: 5%;">
                    TermI
                </td>
                <td style="width: 5%;">
                    TermII
                </td>
                <td style="width: 5%;">
                    Computer
                </td>
                <td style="width: 5%;">
                    Other
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
