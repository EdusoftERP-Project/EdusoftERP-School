<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="secruityRegister.aspx.cs" Inherits="Reports_secruityRegister" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript" language="javascript">

        $(document).ready(function () {
            $('#ddlbatch').focus();
            $("#txtstartdate").mask("99/99/9999", { placeholder: 'MM/DD/YYYY' });
            $("#txtenddate").mask("99/99/9999", { placeholder: 'MM/DD/YYYY' });
            $("#txtstartdate")[0].value = fngetDate();
            $("#txtenddate")[0].value = fngetDate();
            fngetbatchcode("3");
            $("#ddlbatch").change(function () {
                if ($(this).val() != "0") {
                    fngetStandard($('#ddlbatch option:selected').text());
                }

            });
            $("#ddlclass").change(function () {
                if ($(this).val() != "0") {
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);

                }
            });

        });



        function getreport() {
            debugger;
            $.ajax({
                type: "post",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "', enddate:'" + $('#txtenddate')[0].value + "', batchcode:'" + $('#ddlbatch option:selected').text() + "',classID:'" + $('#ddlclass option:selected').text() + "',Division:'" + $('#ddldivision option:selected').text() + "',studentcode:'" + $('#txtstudent')[0].value + "',IsUpdated: '" + $('input[name=menu]:checked').val() + "'}",
                url: "secruityRegister.aspx/showdata",


                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
            
                    addTableRow('#autocompleteTable', msg);
                },
                error: function () {
                }
            });


        }
        function ShowmodaldialogueBox() {
            debugger;
            $.ajax({
                type: "POST",
                url: "secruityRegister.aspx/ViewFile",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    window.open('../reports/ReportViewer.aspx?FileName=secruityRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                },
                error: function () {
                    // alert(msg.d);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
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
                    debugger;
                    var $table = $(this);
                    var n = $('tr:last td', this).length + 1;
                    var tds;
                    if (((count) % 2) == 0)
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
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:10%;' align='left'>";
                                tds += msg.d[z].Station;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:10%;' align='left'>";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:10%;' align='left'>";
                                tds += msg.d[z].Amount;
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
                            tds += "<td colspan='5' align='center'><b>TOTAL</b>";
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:5%;' align='left' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandTotal).toFixed(2) + "</b>";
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





    </script>
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Reports>>Security Deposit Register</span>
    <div class="header" style="">
        <input id="Radio1" type="radio" checked="checked" value="1" name="menu" class="inputRadio" />&nbsp;&nbsp;Security
        Register&nbsp;&nbsp;
        <input id="Radio2" type="radio" value="2" name="menu" class="inputRadio" />&nbsp;&nbsp;Return
        Entry&nbsp;&nbsp;
        <input id="Radio3" type="radio" value="3" name="menu" class="inputRadio" />&nbsp;&nbsp;Balance&nbsp;&nbsp;
    </div>
    <div class="form">
        <table class="data-table" style="width: 100%;" id="table2">
            <tr>
                <td align="right" class="Label" style="width: 23%">
                    Start Date
                </td>
                <td style="width: 155px">
                    <input id="txtstartdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        style="width: 149px" />
                </td>
                <td align="right" class="Label" style="width: 64px">
                    End Date
                </td>
                <td style="width: 240px">
                    <input id="txtenddate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        style="width: 147px" />
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 23%;">
                    Section&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                </td>
                <td style="width: 151px">
                    <select id="ddlbatch" style="width: 150px;">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="Label" align="right" style="width: 64px;">
                    Standard&nbsp;&nbsp;
                </td>
                <td style="width: 184px">
                    <select id="ddlclass" style="width: 150px;">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 23%;">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="width: 151px">
                    <select id="ddldivision" style="width: 150px;">
                        <option>Select</option>
                    </select>
                </td>
                <td class="Label" align="right" style="width: 64px;">
                    Student Code&nbsp;&nbsp;
                </td>
                <td style="width: 240px">
                    <input id="txtstudent" onfocus="DoFocus(this);" onblur="DoBlur(this);" value="YYY"
                        class="form-control input-sm" style="width: 151px" />
                </td>
            </tr>
            <tr>
                <td colspan="6" align="center">
                    <input id="Button1" type="button" class="btn-primary" value="Submit" onclick="getreport();" />
                    <input id="Button3" type="button" style="background-color: orange" value="Display" onclick="ShowmodaldialogueBox();"/>
                         <input id="Button2" type="button" style="background-color: red" value="Clear" onclick="location.reload();" />
                    <input id="Button4" type="button" style="background-color: lightgrey" value="Exit"
                        onclick="window.location='../home/hg.aspx'" />
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" align="center" style="width: 80%;" class="table table-bordered table-condensed">
            <tr>
                <td>
                    Sr No
                </td>
                <td>
                    Date
                </td>
                <td>
                    Name
                </td>
                <td>
                    Statndard
                </td>
                <td>
                    Roll NO
                </td>
                <td>
                    Amount
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
