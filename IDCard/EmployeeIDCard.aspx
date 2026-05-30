<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="EmployeeIDCard.aspx.cs" Inherits="IDCard_EmployeeIDCard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript">
        $(document).ready(function () {
            $('#txtdate').mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $('#txtdate')[0].value = fngetDate();

            $('#txtemployee').bind('keyup', function (e) {
                if ($('#txtemployee')[0].value.length >= 1) {
                    fngetemployeename($('#txtemployee'));
                    fngetemployeename($('#employeeid'));
                }
            });
        });
        function fngetemployeename(value) {
            debugger;
            $.ajax({
                type: "POST",
                url: "EmployeeIDCard.aspx/getemployeename",
                data: "{name:'" + $('#txtemployee')[0].value + "'}",
                dataType: "json",
                contentType: "application/json; charset=utf-8",
                success: function (msg) {
                    debugger;
                    $('#txtemployee').autocomplete({
                        source: msg.d,
                        selectFirst: true,
                        select: function (event, ui) {
                            var loc_arrary = ui.item.value.split('|');
                            $('#txtemployee')[0].value = LTrim(RTrim(loc_arrary[1]));
                            $('#txtemployee').attr('disabled', 'disabled');
                            return false;
                            //$('#txtemployee').attr('disabled','disabled');
                        }
                    });

                },
                error: function (msg) { }
            });
        }

        function fninsert() {
            $.ajax({
                type: "POST",
                url: "EmployeeIDCard.aspx/getdetails",
                data: "{name:'" + $('#txtemployee')[0].value + "',id:'" + $('#employeeid')[0].value + "'}",
                dataType: "json",
                contentType: "application/json; charset=utf-8",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        $('#display').attr('disabled', false);
                        deleteRow('table2');
                        addTableRow('#table2', msg);


                    }
                    else {
                        jAlert('Record not fouund', 'Information Message', function (r) {

                        });
                        return;
                    }

                },
                error: function (msg) { }
            });
        }

        function deleteRow(tableID) {
            try {
                var table = document.getElementById(tableID);
                var rowcount = table.rows.length;

                for (var i = 1; i < rowcount; i++) {
                    var row = table.rows[i];

                    table.deleteRow(i);
                    rowcount--;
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
                                tds += "<td align='center'>";

                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td align='center' >";
                                tds += msg.d[z].ID;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td align='center' >";

                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td align='center' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td align='center' >";
                                tds += msg.d[z].Destination;
                                tds += "</td>";
                                break;

                            case 5:
                                tds += "<td style='width:5px height:5px;' align='center'>";
                                if (msg.d[z].StuAge == "1") {
                                    tds += "<img style='width:100px height:100px;' src='../images/IDCard3.png' />";
                                }
                                else {
                                    tds += "<img style='width:100px height:100px;' src='../images/IDCard4.png' />";
                                }

                                tds += "</td>";
                                break;
//                            case 6:
//                                tds += "<td align='center'>";
//                                tds += "<a href='#' onclick='fndownload(" + msg.d[z].ID + ");' title='Download ID Card'><span class='glyphicon glyphicon-download' style='font-size: 30px;'></span></a>";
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
            $('#IdCard input:checkbox').each(function (index) {
                var textbox = $(this)[0];
                fnkeydown(textbox);
            });
        }
        function fndownload() {
            debugger;

            $.ajax({
                type: "POST",
                url: "EmployeeIDCard.aspx/print",
                data: "{ID:'" + $('#employeeid')[0].value + "',istype:'" + $('input[name:menu]:checked').val() + "'}",
                dataType: "json",
                contentType: "application/json; charset=utf-8",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {
                        window.open('../reports/ReportViewer.aspx?FileName=EmployeeIDCard.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                    }
                    else {
                        jAlert('Record not found', 'Information Message', function (r) { });

                    }
                },
                error: function (msg) { }
            });
        }
        function OnRadioClick() {
            $('#txtemployee')[0].value = "";
            $('#employeeid')[0].value = "";
            deleteRow('table2'); 
        }
    </script>
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        HR >> Employee ID Card </span>
            <div class="header" style="padding-left: 40%; background-color: #060613; color:FloralWhite">
              <table style="font-size: 16px;">
              <tr>
              <td>
              <input type="radio" checked="checked" value="1" id="rbtnew" class="inputRadio" name="menu"  onclick="OnRadioClick();" />&nbsp;&nbsp;New ID Card
              </td>
              <td>
              <input  type="radio" value="2" id="rbtexisting" class="inputRadio" name="menu" onclick="OnRadioClick();"  />&nbsp;&nbsp;Duplicate ID Card
              </td>
              </tr>
              </table>
            </div>
    <table id="table1" class="table table-bordered table-condensed" style="width: 100%;">
        <tr>
            <td class="Label" align="right" style="width: 40%;">
                Date:
            </td>
            <td>
                <input id="txtdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText form-control input-sm"
                    style="width: 35%;" />
            </td>
        </tr>
        <tr>
            <td class="Label" align="right" style="width: 40%;">
                Employee Name:
            </td>
            <td>
                <input id="txtemployee" class="inputText form-control input-sm" 
                    style="width: 55%;" />
               
            </td>
            <td style="color:Red;">
               FOR ALL PLEASE ENTER "YYY"
            </td>
        </tr>
        <td class="Label" align="right" style="width: 40%;">
            Employee ID:
        </td>
        <td>
            <input id="employeeid" class="inputText form-control input-sm" style="width: 28%;"
                maxlength="7" />
        </td>
        </tr>
        <tr>
            <td align="center" colspan="2">
                <input class="button btn-primary" id="submit" value="SUBMIT" type="button" onclick="fninsert();" />
                <input class="button" id="display" value="PRINT ID CARD" type="button" style="background-color:orange"onclick="fndownload();"
                    disabled="disabled" />
                <input class="button btn-danger" id="clear" value="CLEAR" type="button" onclick="location.reload();" />
                <input class="button" id="exit" value="EXIT" type="button" style="background-color:lightgrey"onclick="window.location='../Home/HomeDashboard'" />
            </td>
        </tr>
    </table>
    <table id="table2" class="table table-bordered" style="width: 100%">
        <tr>
            <td style="text-align: center">
                Sr.No.
            </td>
            <td style="text-align: center">
                Employee ID
            </td>
            <td style="text-align: center">
                Employee Name
            </td>
            <td style="text-align: center">
                Joining Date
            </td>
            <td style="text-align: center">
                Designation
            </td>
            <td style="text-align: center">
                Photo
            </td>
          <%--  <td style="text-align: center">
                DownLoad ID Card
            </td>--%>
        </tr>
    </table>
</asp:Content>
