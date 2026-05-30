<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="PendingReturnBookRegister.aspx.cs" Inherits="Reports_PendingReturnBookRegister"
     %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <%-- <script type="text/javascript" src="../Javascript/jquery.dataTables.min.js"></script>
--%>
<style>
          a
          {
      	    color:#E8FAFA;
          }
          a:hover 
          {
      	    color:#ABD5DA;
      	    text-decoration:none;
          }
    </style>
    <script type="text/javascript">
        $(document).ready(function() {
//            onclickMenu(32);
            $("#txtstartdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtenddate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });

            $('#txtbatchno').bind('keyup', function(e) {
                if ($('#txtbatchno')[0].value.length > 1) {
                    if ($('#txtbatchno')[0].value != "") {
                        fngetBatchCodeOnKeyPress($('#txtbatchno')[0].value);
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
            
            $('#txtstudent').bind('keydown', function(e) 
            {
                //var key = (e.keyCode ? e.keyCode : e.charCode);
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
                data: "{isCondition:10,surname:'"+$(control)[0].value+"'}",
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
            $('#txtnewonly')[0].value = "Y";
            
            deleteRow('autocompleteTable');
            $('#btndownload').attr('disabled', 'disabled');
            $('#btnview').attr('disabled', 'disabled');
            $('#txtstartdate').focus();
        }
        function ShowmodaldialogueBox() {
             $.ajax({
                type: "POST",
                url: "PendingReturnBookRegister.aspx/ViewFile",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function() {
                    window.open('../reports/ReportViewer.aspx?FileName=LibraryManagementRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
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
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',student:'" + $('#txtstudent')[0].value + "',batchcode:'" + $('#txtbatchno')[0].value + "',onlynew:'" + $('#txtnewonly')[0].value + "'}",
                url: "PendingReturnBookRegister.aspx/Getbookdetails",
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
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',student:'" + $('#txtstudent')[0].value + "',batchcode:'" + $('#txtbatchno')[0].value + "',onlynew:'" + $('#txtnewonly')[0].value + "'}",
                url: "PendingReturnBookRegister.aspx/GetbookdetailsOnBatchEnter",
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
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',student:'" + $('#txtstudent')[0].value + "',batchcode:'" + $('#txtbatchno')[0].value + "',onlynew:'" + $('#txtnewonly')[0].value + "'}",
                url: "PendingReturnBookRegister.aspx/GetbookdetailsOnStudentEnter",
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
//                                $('#tabletotal').hide();
                                $('#txtstartdate').focus();
                            });
                        }
                        }
                    }
                },
                error: function(msg) {
                    alert(msg.d);
//                    $('#tabletotal').hide();
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }        
//        function fngetdataOnDetailsCodeEnter() 
//        {
//            $.ajax({
//                type: "POST",
//                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',student:'" + $('#txtstudent')[0].value + "',batchcode:'" + $('#txtbatchno')[0].value + "',onlynew:'" + $('#txtnewonly')[0].value + "'}",
//                url: "TotalBookRegister.aspx/GetbookdetailsOnEnter",
//                contentType: "application/json;charset=utf-8",
//                dataType: "json",
//                success: function(msg) {
//                    if (msg != "null" && msg != null) 
//                    {
//                        if (msg.d != "null" && msg.d != null) 
//                        {
//                            if (msg.d.length > 0) 
//                            {
//                                $('#txttotal')[0].innerHTML=msg.d[0].RollNumber1;
//                                $('#txtborrow')[0].innerHTML=msg.d[0].RollNumber;
//                            } 
//                        }
//                    }
//                },
//                error: function(msg) {
//                    alert(msg.d);
////                    $('#tabletotal').hide();
//                    $('#btndownload').attr('disabled', 'disabled');
//                    $('#btnview').attr('disabled', 'disabled');
//                }
//            });
//        }
        //add /del col in table
        function addTableRow(jQtable, msg) 
        {
            $('#btnaddmobile').css('display', 'inline');
            $('#btnaddemail').css('display', 'inline');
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
//                            case 1:
//                                tds += "<td style='width:5%;'align='left' >";
//                                tds += msg.d[z].BatchCode;
//                                tds += "</td>";
//                                break;
                            case 1:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Name
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                             case 3:
                                tds += "<td style='width:5%;' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;    
                            case 4:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Title;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Author;
                                tds += "</td>";
                                break;
//                            case 7:
//                                tds += "<td style='width:5%;'align='center' >";
//                                tds += msg.d[z].ReceiptNo;
//                                tds += "</td>";
//                                break;    
                            case 6:
                                tds += "<td style='width:7%;'align='left' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:7%;'align='left' >";
                                tds += msg.d[z].DueDate;
                                tds += "</td>";
                                break;    
                            case 8:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].Remarks;
                                tds += "</td>";
                                break;
//                            case 10:
//                                tds += "<td style='width:5%;'align='center' >";
//                                tds += msg.d[z].Remarks;
//                                tds += "</td>";
//                                break;      
                              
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
    </script>

    <input type="hidden" id="hiddenbatchid" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
        Reports >> LIBRARY MANAGEMENT REGISTER </span>
    <div class="header" style="background-color:#060613;color:FloralWhite;">
    
    <a href="PendingReturnBookRegister.aspx" > <input type="radio" value="9" id="rbtmonth"  class="inputRadio" checked="checked"  
            name="menu" onclick="window.open('PendingReturnBookRegister.aspx','_self');" />&nbsp;&nbsp;MANAGEMENT</a>&nbsp;&nbsp;
    <a href="BookstockRegister.aspx"><input type="radio" value="3" id="rbtcomputer" class="inputRadio" 
           name="menu" onclick="window.open('BookstockRegister.aspx','_self');" />&nbsp;&nbsp;STOCK</a>
    </div>
    <div class="form">
        <table class="data-table" width="90%" id="table1">
            <tr>
                <td class="Label" align="right">
                    Start Date&nbsp;&nbsp;
                </td>
                <td style="width: 10%;">
                    <input id="txtstartdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" style="width: 133px"/>
                </td>
                <td class="Label" align="right" style="width: 13%;">
                    End Date&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtenddate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" />
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    &nbsp;Section&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtbatchno" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        value="YYY" style="width: 133px"/>
                </td>
                <td align="left" colspan="2">
                    <%--<table>
                        <tr>
                            <td class="notes">--%>&nbsp;
                    <%-- </td>
                        </tr>
                    </table>--%>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    &nbsp;Student&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtstudent" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        value="YYY" style="width: 133px"/>
                </td>
                <td align="left" colspan="2">
                    <%-- <table>
                        <tr>
                            <td class="notes">--%>
                    </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Only Pending&nbsp;&nbsp;
                </td>
                <td colspan="3">
                    <input id="txtnewonly" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        style="width: 20px;" value="Y" maxlength="1" />
                </td>
            </tr>
            <%--<tr >
            <td  class="Label" align="right">
            Total
            </td>
            <td class="Label" id="txttotal" align="right"></td>
            <td class="Label" align="right" style="width: 13%">
            Borrowed
            </td>
            <td class="Label" id="txtborrow" align="right"></td>
            </tr>--%>
            <tr>
                <td>
                </td>
                <td colspan="3" align="left">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
                    <input class="button" id="btnview" value="Display File" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />
                    <input class="button" id="btndownload" value="DownLoad File" type="button" disabled="disabled"
                        onclick="window.location='Downloadfile.aspx?Heading=Library Management Register'" />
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
                <%--<td style="width: 5%;">
                    Batch
                </td>--%>
                <td style="width: 20%;">
                    Name
                </td>
                <td style="width: 8%;">
                    STD
                </td>
                <td style="width: 7%;">
                    Roll No
                </td>
                <%--<td style="width: 5%;">
                    Student Code
                </td>--%>
                <%--<td style="width: 5%;">
                    Book Code
                </td>--%>
                <td style="width: 10%;">
                    Book Name
                </td>
                <td style="width: 15%;">
                    Author
                </td>
                <%--<td style="width: 2%;">
                    Entry No
                </td>--%>
                <td style="width: 7%;">
                    Issue Date
                </td>
                <td style="width: 7%;">
                    Due Date
                </td>
                <td style="width: 10%;">
                    Remarks
                </td>
            </tr>
        </table>
    </div>
     <div style="float: left; margin-top: -5px; margin-left: 30px; width: 100%; z-index: 9;">
        <table style="width: 100%;">
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                    <input class="button" style="display: none;" id="btnaddmobile" value="SEND SMS" type="button"
                        onclick="addmobile('autocompleteTable',1);" />
                </td>
                <td>&nbsp;&nbsp;
                    <input class="button" style="display: none;" id="btnaddemail" value="SEND E-MAIL"
                        type="button" onclick="addemail('autocompleteTable',1);" />
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
