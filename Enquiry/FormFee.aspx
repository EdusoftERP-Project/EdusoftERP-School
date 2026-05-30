<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="FormFee.aspx.cs" Inherits="Enquiry_FormFee" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            $('#autocompleteTable').hide();
            fngetbatchcode("3");
            $('#ddlbatch').bind('change', function () {
                fngetStandard($('#ddlbatch option:selected').text());
            });
        });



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

        function getdetails() {
            debugger;
            if ($('#ddlbatch option:selected').val() == 0) {
                jAlert('please Select Batch', 'Information Message', function () {
                    $('#ddlbatch').focus();
                });
                return;
            }
            if ($('input[name=name="radioname"]:checked').val()==1) {
                if ($('#ddlclass option:selected').val() == 0) {
                    jAlert('please Select Class', 'Information Message', function () {
                        $('#ddlbatch').focus();
                    });
                    return;
                }
            }
            if ($('input[name=name="radioname"]:checked').val() == 1) {
                if ($('#txtformfee')[0].value == "") {
                    jAlert('Enter Form Fee', 'Information Message', function () {
                        $('#txtformfee').focus();
                    });
                    return;
                }
            }

            $.ajax({
                type: "post",
                url: "FormFee.aspx/insert",
                data: "{batch:'" + $('#ddlbatch option:selected').text() + "', classid:'" + $('#ddlclass option:selected').text() + "',formfee:'" + $('#txtformfee')[0].value + "', updation:'" + $('input[name=radioname]:checked').val() + "',hidden:'" + $('#hiddenid')[0].value + "'}",
                dataType: "json",
                contentType: "application/json; charset=utf-8",
                success: function (msg) {
                    debugger;

                    if (msg.d.length > 0) {
                        debugger;
                        if ($('input[name=radioname]:checked').val() == "2") {
                            addTableRow('#autocompleteTable', msg);
                        }
                        else {
                            jAlert('Opertion Completed Successfully', 'Information Message', function () {
                            });
                        }
                    }

                    else {
                                                jAlert('Records Saved Successfully.', 'Information Message', function (r) {

                                                });

                    }

                },
                Error: function () {
                }
            });

        }
        function assignvalue(item) {
            debugger;
            $('#ddlbatch')[0].value = item.BatchFor;
            $('#ddlclass')[0].value = item.Classname;
            $('#txtformfee')[0].value = item.ClassFor;
            $('#hiddenid')[0].value = item.ID;
        }

        function fnGetExistingDetails(code) {
            debugger;
            $.ajax({
                type: "post",
                url: "FormFee.aspx/update",
                data: "{code:'" + code + "'}",
                dataType: "json",
                contentType: "application/json; charset=utf-8",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {
                        $('#trstandard').show();
                        $('#trform').show();
                        $('#ddlbatch').show();
                        $('#autocompleteTable').hide();
                        deleteRow('autocompleteTable');
                        assignvalue(msg.d[0]);

                    }
                },
                error: function () {
                }
            });
        }

        function addTableRow(jQtable, msg) {
            debugger;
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
                                tds += msg.d[z].Classname;
                                tds += "</td>";
                                break;

                            case 2:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].ClassFor;
                                tds += "</td>";
                                break;

                            case 3:
                                tds += "<td style='width:5%;' align='center'>";
                                var Access = '<%= Session["Access"] %>';
                                if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                                    tds += "<a href='#'  onclick='fnGetExistingDetails(" + msg.d[z].ID + ")' class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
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
        }


        function rdoclick(control) {
            debugger;
            if (control.value == "2") {
                $('#trstandard').hide();
                $('#trform').hide();
                $('#autocompleteTable').show();
                $('#ddlbatch')[0].value = "";


            }
            else {
                $('#trstandard').show();
                $('#trform').show();
                $('#ddlbatch').show();
                $('#autocompleteTable').hide();
                $('#trform')[0].value = "";
            }
        }
        function clear() {
            debugger;
            $('#ddlbatch')[0].value = "";
            $('#txtformfee')[0].value = "";
            $('#ddlclass')[0].value = "";
        }


    </script>
    <input type="hidden" id="hiddenid" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Master>>Form Fee Master </span>
    <div class="header" style="background-color: #D6E5F5; color: #050D14;">
        <input id="Radio1" type="radio" checked="checked" value="1" name="radioname" onclick="rdoclick(this);" />&nbsp;&nbsp;Addition&nbsp;&nbsp;&nbsp;
        <input id="Radio2" type="radio" name="radioname" value="2" onclick="rdoclick(this);" />&nbsp;&nbsp;Updation&nbsp;&nbsp;&nbsp;
    </div>
    <div class="form">
        <table class="data-table" style="width: 100%;" id="table2">
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                    Batch &nbsp;&nbsp;
                </td>
                <td style="width: 184px">
                    <select id="ddlbatch" style="width: 150px;">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="Label" id="txtbatchfor" align="left" colspan="2">
                </td>
            </tr>
            <tr id="trstandard">
                <td class="Label" align="right" style="width: 40%;">
                    Standard &nbsp;&nbsp;
                </td>
                <td style="width: 184px">
                    <select id="ddlclass" style="width: 150px;">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="Label" id="Td1" align="left" colspan="2">
                </td>
            </tr>
            <tr>
                <td class="Label" id="Td2" align="left" colspan="2">
                </td>
            </tr>
            <tr id="trform">
                <td class="Label" align="right" style="width: 40%;">
                    Form Fee &nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtformfee" placeholder="0.00" style="width: 148px;" onkeydown="return Numericvalidation();"
                        class="form-control input-sm" />
                </td>
            </tr>
            <tr>
                <td colspan="3" align="center">
                    <input id="Button1" type="button" value="Submit" onclick="getdetails();" />
                    <%--<input id="Button2" type="button" value="Clear" onclick="rdoclick();'" />--%>
                    <input id="Button2" type="button" value="Clear" onclick="window.location='../Enquiry/FormFee.aspx'" />
                    <input id="Button3" type="button" value="Exit" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
        <table align="center" class="table table-condensed table-bordered data-table" style="width: 80%;"
            id="autocompleteTable">
            <tr>
                <td style="width: 5%;" align="center">
                    Sr No.
                </td>
                <td style="width: 5%;" align="center">
                    Standard
                </td>
                <td style="width: 5%;" align="center">
                    Form Fees
                </td>
                <td style="width: 5%;" align="center">
                    Edit
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
