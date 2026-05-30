<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="FormFeeCollection.aspx.cs" Inherits="Enquiry_FormFeeCollection" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <input type="hidden" id="hiddenstaffID" enableviewstate="true" />
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            $("#txtstartdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtenddate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtstartdate")[0].value = fngetDate();
            $("#txtenddate")[0].value = fngetDate();
            $('#txtUsername').bind('keyup', function (e) {
                debugger;
                if ($('#txtUsername')[0].value != "") {
                    if ($('#txtUsername')[0].value.length >= 1) {
                        getuserdetails($('#txtUsername'));
                    }
                }
            });
        });

        function fnInsertExpencesDetails() {
            deleteRow('autocompleteTable');
            debugger;
            $.ajax({
                type: "post",
                url: "FormFeeCollection.aspx/getformfee",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',EndDate :'" + $('#txtenddate')[0].value + "',Id:'" + $('#hiddenstaffID')[0].value + "',username:'" + $('#txtUsername')[0].value + "'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {
                        deleteRow('autocompleteTable');
                        addTableRow('#autocompleteTable', msg);
                        $('#btnDisplay').prop('disabled', false);
                    }
                    else {
                        jAlert('Record Not Found', 'Information Message', function (r) {
                            $('#txtUsername').focus;
                        });
                        return;
                    }
                },
                error: function () {

                }

            });
        }
        function getUsers() {
            debugger;
            $.ajax({
                type: "POST",
                url: "FormFeeCollection.aspx/GetUsers",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $("#ddluser option").remove();
                    $("#ddluser").append("<option value='0'>YYY</option>");
                    for (var i = 0; i < msg.d.length; i++) {
                        var data = msg.d[i].split("|");
                        $("#ddluser").append("<option value=" + data[0] + ">" + data[1] + "</option>");
                    }
                },
                error: function (err) {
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
        function addTableRow(jQtable, msg) {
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
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += msg.d[z].FormNumber;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Name.toUpperCase();
                                tds += "</td>";
                                break;

                            case 4:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Station.toUpperCase();
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Total1 + '.00';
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
            jQtable.each(function () {
                var value = 0;
                var $table = $(this);
                var n = $('tr:last td', this).length + 1;
                var tds;
                if (((count) % 2) === 0)
                    tds = "<tr class='odd'>";
                else
                    tds = "<tr class='even'>";
                for (var z = 0; z < msg.d.length; z++) {
                    value += msg.d[z].Total1;
                    if (z == msg.d.length - 1) {
                        for (var i = 0; i < n; i++) {
                            switch (i) {
                                case 0:
                                    tds += "<td colspan='5' align='center'><b>TOTAL</b>";
                                    tds += "</td>";
                                    break;
                                case 1:
                                    tds += "<td style='width:5%;'align='left' >";
                                    tds += "<b>" + value + ".00</b>";
                                    tds += "</td>";
                                    break;
                            }
                        }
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

        function getuserdetails(control) {
            debugger;
            $.ajax({
                type: "POST",
                url: "FormFeeCollection.aspx/GetUsersName",
                data: "{UserId:'" + $('#txtUsername')[0].value + "'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $('#txtUsername').autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            debugger;
                            var loc_array = ui.item.value.split('|');
                            $('#hiddenstaffID')[0].value = LTrim(RTrim(loc_array[0]));
                            $('#txtUsername')[0].value = LTrim(RTrim(loc_array[1]));
                            return false;
                        }
                    });
                },
                error: function (msg) {
                    jAlert('Error Describtion' + msg.d, 'Information Message')
                }
            });
        }
        function fngetGenerated() {
            $.ajax({
                type: "POST",
                url: "FormFeeCollection.aspx/DisplayFormfeecollection",
                data: "{}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    jAlert('File Created.', 'Information Message', function (r) {
                        window.open('../reports/ReportViewer.aspx?FileName=FormFeeCollection.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                    });
                },
                error: function (msg) {
                    jAlert('Error Describtion' + msg.d, 'Information Message')
                }
            });
        }
    </script>
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Form Fee Collection</span>
    <div class="form">
        <table width="50%" id="tbladdition" class="table table-striped table-condensed" border='0'>
            <tr>
                <td class="Label" align="right" style="width: 30%;">
                    From Date&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtstartdate" onfocus="DoFocus(this);" style="width: 110px;" onblur="DoBlur(this);"
                        class="form-control input-sm" />
                </td>
                <td class="Label" align="right">
                    To Date&nbsp;&nbsp;
                </td>
                <td align="left">
                    <input id="txtenddate" onfocus="DoFocus(this);" style="width: 110px;" onblur="DoBlur(this);"
                        class="form-control input-sm" />
                </td>
                <td class="Label" align="right">
                    User&nbsp;&nbsp;
                </td>
                <td align="left">
                    <input id="txtUsername" value="YYY" style="width: 50%;" onfocus="DoFocus(this);"
                        onblur="DoBlur(this);" class="form-control input-sm " />
                </td>
            </tr>
            <tr>
                <td colspan="6" align="center">
                    <input class="button" id="btnSubmit" type="button" value="Submit" onclick="fnInsertExpencesDetails()" />&nbsp;
                    <input class="button" id="btnDisplay" type="button" value="Display" onclick="fngetGenerated()"
                        disabled="disabled" />&nbsp;
                    <input class="button" id="btnClear" type="button" value="Clear" onclick="location.href='../Enquiry/formfeecollection.aspx'" />&nbsp;
                    <input class="button" id="btnUpdate" type="button" value="Exit" onclick="location.href='../Home/HomPg.aspx'" />
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="data-table" style="width: 100%;">
            <tr>
                <td>
                    Sr No
                </td>
                <td>
                    Form Number
                </td>
                <td>
                    Date
                </td>
                <td>
                    Name
                </td>
                <td>
                    Standard
                </td>
                <td>
                    Amount
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
