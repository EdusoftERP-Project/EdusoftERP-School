<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="BookstockRegister.aspx.cs" Inherits="Library_BookstockRegister"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <%-- <script type="text/javascript" src="../Javascript/jquery.dataTables.min.js"></script>
    --%>
    <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
<%--    <link href="../Content/css/JAlertUI.css" rel="stylesheet" type="text/css" />--%>
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5"
        media="screen" />
    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>
    <script type="text/javascript">
        $(document).ready(function () {
//            var elementName = $('.pageHead').val();
//            $('#pageHead').text(elementName).attr("href", "../MENUS/LibraryMenu.aspx");
//            $('#subHead').text('Book Stock Register');

            $("#txtstartdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtenddate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });

            //fngetBatchCode($('#txtbatchcode'));

            $('#txtbookcode').bind('keyup', function (e) {
                if ($('#txtbookcode')[0].value != "") {
                    if ($('#txtbookcode')[0].value.length >= 1) {
                        fngetBookCode($('#txtbookcode'));
                    }
                }
            });
            //AutoBook
            $("#txtbookcode").bind("keyup", function (e) {
                debugger;
                fnBookAutoComplete();
            });

            //AutoPublication

            $("#txtpublication").bind("keyup", function (e) {
                debugger;
                fnPublicationAutoComplete();
            });
        

            //fngetStudentCode($('#txtstudent'));
            $('#txtauthor').bind('keyup', function (e) {
                if ($('#txtauthor')[0].value != "") {
                    if ($('#txtauthor')[0].value.length >= 1) {
                        fngetAuthor($('#txtauthor'));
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
                    jAlert('Please Enter valid date', 'Enter Valid Date', function (r) {
                        // $(FieldName)[0].value = "";
                        $(FieldName).focus();
                    });
                }
            }
        }
        function fngetAuthor(control) {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetAuthor",
                data: "{Author:'" + $(control)[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $(control).autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');

                            $(control)[0].value = LTrim(RTrim(loc_array[0]));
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

       
        //Autocomplete
        function fnBookAutoComplete() {
            $.ajax({
                type: "POST",
                url: "BookstockRegister.aspx/BookNameAutoComple",
                data: "{BookName:'" + $("#txtbookcode")[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $("#txtbookcode").autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            debugger;

                            $('#BookTitle')[0].value = LTrim(RTrim(loc_array[0]));
//                           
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
        //Publication
        function fnPublicationAutoComplete() {
            $.ajax({
                type: "POST",
                url: "BookstockRegister.aspx/PublicationAutoComple",
                data: "{PublicationName:'" + $("#txtpublication")[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $("#txtpublication").autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            debugger;
                            $('#txtpublication')[0].value = LTrim(RTrim(loc_array[0]));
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

        function fngetBookCode(control) {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetBooks",
                data: "{BookName:'" + $(control)[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $(control).autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');

                            $(control)[0].value = LTrim(RTrim(loc_array[0]));
                            return false;
                        }
                    });
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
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
            $('#txtpublication')[0].value = "Y";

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
                success: function () {
                    window.open('../reports/ReportViewer.aspx?FileName=bookstockRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                },
                error: function () {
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
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',author:'" + $('#txtauthor')[0].value + "',bookcode:'" + $('#txtbookcode')[0].value + "',publication:'" + $('#txtpublication')[0].value + "'}",
                url: "BookstockRegister.aspx/Getbookdetails",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                addTableRow('#autocompleteTable', msg);

                                //enable download button
                                $('#btndownload').prop('disabled', null);
                                $('#btnview').prop('disabled', null);

                            } else {

                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    $('#txtstartdate').focus();
                                });
                            }
                        }
                    }
                },
                error: function (msg) {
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

            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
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
                                tds += msg.d[z].BookName;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Title
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Author;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;' >";
                                tds += msg.d[z].PublishYear;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Quantity;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Remark3;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Remark2;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Publication;
                                tds += "</td>";
                                break;
                            case 10:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Remark1;
                                tds += "</td>";
                                break;
                            //                            case 10:   
                            //                                tds += "<td style='width:5%;'align='center' >";   
                            //                                tds += msg.d[z].Date;   
                            //                                tds += "</td>";   
                            //                                break;   
                            //                            case 11:   
                            //                                tds += "<td style='width:5%;'align='center' >";   
                            //                                tds += msg.d[z].Remarks;   
                            //                                tds += "</td>";   
                            //                                break;   
                            //                            case 12:   
                            //                                tds += "<td style='width:5%;'align='center' >";   
                            //                                tds += msg.d[z].Remark1;   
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
       <input type="hidden" value="Library" class="pageHead"/>
      <%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Library >> Book Stock Register </span>--%>
    <div>
        <table class="data-table" id="table1">
            <tr>
                <td align="center" class="pageheader" colspan="4" valign="middle" style="height: 10px;">
                </td>
            </tr>
            <tr>
                <td align="right">
                    Start Date&nbsp;&nbsp;
                </td>
                <td class="style1">
                    <input id="txtstartdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" />
                </td>
                <td align="right" style="width: 20%;">
                    End Date&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtenddate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        style="max-width: 200px;" />
                </td>
            </tr>
            <tr>
                <td align="right">
                    Book Name&nbsp;&nbsp;
                </td>
                <td class="style1">
                    <input id="txtbookcode" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        value="YYY" />
                </td>
                <td align="left" colspan="2">
                    <%--<table>
                        <tr>
                            <td class="notes">--%>
                    ENTER &nbsp;&nbsp;YYY&nbsp;&nbsp; FOR&nbsp;&nbsp;ALL&nbsp;&nbsp;BOOK
                    <%-- </td>
                        </tr>
                    </table>--%>
                </td>
            </tr>
            <tr>
                <td align="Right">
                    Author Name&nbsp;&nbsp;
                </td>
                <td class="style1">
                    <input id="txtauthor" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        value="YYY" />
                </td>
                <td align="left" colspan="2">
                    <%-- <table>
                        <tr>
                            <td class="notes">--%>
                    ENTER &nbsp;&nbsp;YYY&nbsp;&nbsp; FOR&nbsp;&nbsp;ALL&nbsp;&nbsp;AUTHOR
                    <%-- </td>
                        </tr>
                    </table>--%>
                </td>
            </tr>
            <tr>
                <td align="right">
                    Publication Name&nbsp;&nbsp;
                </td>
                <td colspan="3">
                    <input id="txtpublication" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        style="width: 200px;" value="Y" />
                </td>
            </tr>
            <tr>
                <td colspan="4" align="center">
                    <input class="btn btn-primary" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
                    <input class="btn btn-primary" id="btnview" value="Display File" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />
                    <input class="btn btn-primary" id="btndownload" value="DownLoad File" type="button"
                        onclick="window.location='Downloadfile.aspx?Heading=Addmission Receipt Register'"
                        disabled="disabled" />
                    <input class="btn btn-primary" id="btnclear" value="Clear" type="button" onclick="ClearForm();" />
                    <input class="btn btn-primary" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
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
                <td style="width: 5%;">
                    Book Code
                </td>
                <td style="width: 15%;">
                    Book Name
                </td>
                <td style="width: 15%;">
                    Author
                </td>
                <td style="width: 5%;">
                    Publish Year
                </td>
                <td style="width: 5%;">
                    Total Stock
                </td>
                <td style="width: 2%;">
                    Available
                </td>
                <td style="width: 3%;">
                    Borrowed
                </td>
                <td style="width: 5%;">
                    Arrival Date
                </td>
                <td style="width: 20%;">
                    Publication
                </td>
                <td style="width: 20%;">
                    Rack No
                </td>
            </tr>
        </table>
    </div>
</asp:Content>



