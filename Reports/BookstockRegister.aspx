<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="BookstockRegister.aspx.cs" Inherits="Reports_BookstockRegister"  %>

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
        $(document).ready(function () {
            //            onclickMenu(32);
            $("#txtstartdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtenddate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $('#hidetr').hide();
            //fngetBatchCode($('#txtbatchcode'));

            $('#txtbookcode').bind('keyup', function (e) {
                if ($('#txtbookcode')[0].value != "") {
                    if ($('#txtbookcode')[0].value.length >= 1) {
                        fngetBookCode($('#txtbookcode'));
                    }
                }
            });

            //fngetStudentCode($('#txtstudent'));
            $('#txtauthor').bind('keyup', function (e) {
                if ($('#txtauthor')[0].value != "") {
                    if ($('#txtauthor')[0].value.length >= 1) {
                        fngetAuthor($('#txtauthor'));
                    }
                }
            });

            $('#txtpublication').bind('keyup', function (e) {
                if ($('#txtpublication')[0].value != "") {
                    if ($('#txtpublication')[0].value.length >= 1) {
                        fngetPublication($('#txtpublication'));
                    }
                }
            });

            $("#txtstartdate")[0].value = fngetDate();
            $("#txtenddate")[0].value = fngetDate();


            $("#txtstartdate").blur(function () {
                return validateDate($("#txtstartdate")[0].value, $("#txtstartdate"));
            });
            $("#txtenddate").blur(function () {
                if ($("#txtenddate")[0].value != "") {
                    if ($("#txtstartdate")[0].value == "") {
                        jAlert('Please Enter start date', 'Enter Start Date', function (r) {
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
        function fngetAuthor(control) 
        {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetAuthor",
                data: "{Author:'"+$(control)[0].value+"'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    $(control).autocomplete
                    ({
                        source: msg.d,
                        select: function(event, ui) {
                            var loc_array = ui.item.value.split('|');

                            $(control)[0].value = LTrim(RTrim(loc_array[0]));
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
        
        function fngetPublication(control) 
        {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetPublication",
                data: "{Publication:'"+$(control)[0].value+"'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    $(control).autocomplete
                    ({
                        source: msg.d,
                        select: function(event, ui) {
                            var loc_array = ui.item.value.split('|');

                            $('#txtpublication')[0].value = LTrim(RTrim(loc_array[0]));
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
        
        function fngetBookCode(control) 
        {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetBooks",
                data: "{BookName:'"+$(control)[0].value+"'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    $(control).autocomplete
                    ({
                        source: msg.d,
                        select: function(event, ui) {
                            var loc_array = ui.item.value.split('|');

                            $(control)[0].value = LTrim(RTrim(loc_array[0]));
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

        function ClearForm() {
            $('#txtstartdate')[0].value = fngetDate();
            $('#txtenddate')[0].value = fngetDate();
            $('#txtauthor')[0].value = "YYY";
            $('#txtbookcode')[0].value = "YYY";
            $('#txtpublication')[0].value = "YYY";
            $('#btnsubmit').attr('disabled', false);
            deleteRow('autocompleteTable');
            $('#btndownload').attr('disabled', 'disabled');
            $('#btnview').attr('disabled', 'disabled');
            $('#txtstartdate').focus();
        }
        function ShowmodaldialogueBox() {
             $.ajax({
                type: "POST",
                url: "BookstockRegister.aspx/ViewFile",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function() {
                    window.open('../reports/ReportViewer.aspx?FileName=bookstockRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                },
                error: function() {
                   // alert(msg.d);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }
        
        function fngetdata() 
        {
            deleteRow('autocompleteTable');
            
            $.ajax({
                type: "POST",
                data: "{author:'" + $('#txtauthor')[0].value + "',bookcode:'" + $('#txtbookcode')[0].value + "',publication:'" + $('#txtpublication')[0].value + "'}",
                url: "BookstockRegister.aspx/Getbookdetails",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg != "null" && msg != null) {
                    if (msg.d != "null" && msg.d != null) {
                        if (msg.d.length > 0) {
                            addTableRow('#autocompleteTable',msg);
                            $('#btnsubmit').attr('disabled', true);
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
//                            case 1:
//                                tds += "<td style='width:5%;'align='left' >";
//                                tds += msg.d[z].BookName;
//                                tds += "</td>";
//                                break;
                            case 1:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].Title
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:15%;'align='left' >";
                                tds += msg.d[z].Name1;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:15%;'align='left' >";
                                tds += msg.d[z].Author;
                                tds += "</td>";
                                break;
//                             case 3:
//                                tds += "<td style='width:8%;' >";
//                                tds += msg.d[z].PublishYear;
//                                tds += "</td>";
//                                break;    
                            case 4:
                                tds += "<td style='width:8%;'align='left' >";
                                tds += msg.d[z].Quantity;
                                tds += "</td>";
                                break;
//                            case 5:
//                                tds += "<td style='width:10%;'align='left' >";
//                                tds += msg.d[z].Remark2;
//                                tds += "</td>";
//                                break;
//                            case 6:
//                                tds += "<td style='width:5%;'align='left' >";
//                                tds += msg.d[z].Date;
//                                tds += "</td>";
//                                break;    
//                            case 7:
//                                tds += "<td style='width:5%;'align='left' >";
//                                tds += msg.d[z].Publication;
//                                tds += "</td>";
//                                break;
                            case 5:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Remark1;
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
      Reports >> Library Book Stock Register</span>
    <%--<div class="header" style="padding-left:38%;background-color:#060613">
    
    <a href="PendingReturnBookRegister.aspx" > <input type="radio" value="9" id="rbtmonth"  class="inputRadio" 
            name="menu" onclick="window.open('PendingReturnBookRegister.aspx','_self');" />&nbsp;&nbsp;MANAGEMENT</a>&nbsp;&nbsp;
    <a href="BookstockRegister.aspx"><input type="radio" value="3" id="rbtcomputer" class="inputRadio" checked="checked" 
           name="menu" onclick="window.open('BookstockRegister.aspx','_self');" />&nbsp;&nbsp;STOCK</a>
    </div>--%>
    <div class="form">
        <table class="data-table" width="90%" id="table1">
           <%-- <tr>
                <td align="center" class="pageheader" colspan="4" valign="middle" style="height: 10px;">
                </td>
            </tr>--%>
            <tr id="hidetr">
                <td class="Label" align="right">
                    Start Date&nbsp;&nbsp;
                </td>
                <td style="width: 10%;">
                    <input id="txtstartdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" style="width: 150px;" class="inputText" />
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
                    Book Name&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtbookcode" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        value="YYY" style="width: 150px;"/>
                </td>
                <td align="left" colspan="2">
                    <%--<table>
                        <tr>
                            <td class="notes">--%>&nbsp;
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Author Name&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtauthor" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        value="YYY" style="width: 150px;"/>
                </td>
                <td align="left" colspan="2">
                    <%-- <table>
                        <tr>
                            <td class="notes">--%>
                    </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Publication Name&nbsp;&nbsp;
                </td>
                <td colspan="3">
                    <input id="txtpublication" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        style="width: 150px;" value="YYY"  />
                </td>
            </tr>
             
            <tr>
                <td>
                </td>
                <td colspan="3" align="left">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
                    <input class="button" id="btnview" value="Display File" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />
                    <%--<input class="button" id="btndownload" value="DownLoad File" type="button" onclick="window.location='Downloadfile.aspx?Heading=Book Stock Register'"
                        disabled="disabled" />--%>
                    <input class="button" id="btnclear" value="Clear" type="button" onclick="ClearForm();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="data-table" style="width: 100%;">
            <tr align="left">
                <td style="width: 5%;">
                    Sr No
                </td>
               <%-- <td style="width: 5%;">
                    Book Code
                </td>--%>
                <td style="width: 10%;">
                    Book Name
                </td>
                <td style="width: 15%;">
                    Category
                </td>
                <td style="width: 8%;">
                   Author
                </td>
                <td style="width: 8%;">
                    Total Available Stock
                </td>

                <td style="width: 10%;">
                    Rack No
                </td>
       </tr>
        </table>
    </div>
</asp:Content>
