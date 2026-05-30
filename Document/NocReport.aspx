<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="NocReport.aspx.cs" Inherits="Document_NocReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
                Documents >> N.O.C Letter  </span>
  
    <div class="header" style="color:FloralWhite;padding-left: 0px;"><center>
    <a href="NocLetter.aspx">
                        <input type="radio" value="10" id="rbtmonth" class="inputRadio" align="middel"  name="menu" onclick="window.open('NocLetter.aspx','_self');" />&nbsp;&nbsp;NOC
                        &nbsp;&nbsp;</a>
                        <a href="NocReport.aspx">
                        <input type="radio" value="11" id="Radio1" class="inputRadio" align="middel" checked="checked" name="menu" onclick="window.open('NocReport.aspx','_self');" />&nbsp;&nbsp;NOC
        REPORT
                        &nbsp;&nbsp;</a></center>
       
    </div>
  
    <div  style="padding-left:0px;background-color:#D6E5F5;">
    <center>
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
            onclick="OnRadioClick(this);" />&nbsp;&nbsp;NEW NOC&nbsp;&nbsp;<input type="radio"
                value="2" id="rbtexisting" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" />&nbsp;&nbsp;DUPLICATE NOC</center>
    </div>
  
    <div class="form">
        <table class="data-table" width="90%" id="table1" align="center">
           
            <tr>
                <td class="col-sm-2" align="right" style="width: 43%;">
                    Section &nbsp;
                </td>
                <td>
                    <select id="ddlbatch" style="width: 145px;" class="form-control input-sm">
                    </select>
                </td>
                
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 43%;">
                    Standard&nbsp;
                </td>
                <td>
                    <select id="ddlclass" style="width: 145px;" class="form-control input-sm">
                    <option>select </option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 43%;">
                    Division&nbsp;&nbsp;
                </td>
                <td>
                    <select id="ddldivision" style="width: 145px;" class="form-control input-sm">
                     <option>select </option>
                    </select>
                </td>
            </tr>
            
            <%--<tr>
                <td class="Label" align="right" style="width: 40%;">
                    Joining Date&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtjoiningDate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" />
                </td>
            </tr>   --%>
        </table>
        <table style="width: 100%" id="tblbutton">
            <tr>
                <td align="center" colspan="4">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fninsert();" />
                    <input class="button" id="Button2" value="Display" type="button" onclick="download();" style="background-color:Green"/>
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="OnRadioClick(rbtnew);"/>
                    <input class="button" id="Button1" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                    <%--<input class="button" id="Button2" value="Delete" type="button" onclick="window.location='../Home/HomeDashboard'" />--%>
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="data-table" align="center" style="width: 80%; display: none;">
            <tr style="">
                <td class="Label" style="width: 5px;color:blue">
                    Sr. No
                </td>
                 <td class="Label" style="width: 5px;color:blue">
                    Date
                </td>
                 <td class="Label" style="width: 10px;color:blue">
                    NOC No
                </td>
                <td class="Label" align="center" style="width: 10px;color:blue">
                    Standard
                </td>
                 <td class="Label" style="color:blue">
               Roll No
                </td>
                <td class="Label" style="width: 10px;color:blue">
                  Student Code
                </td>
                 
                <td class="Label" align="center" style="width: 20px;color:blue">
                    Student Name
                </td>                
            </tr>
        </table>
    </div>
       <div align="center" id="wait" style="display: none;">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Verdana; color: #000000;
            position: absolute; top: 45%; left: 40%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="270" height="200" alt="Processing" />

        </div>
    </div>
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            $('#wait').hide();
            $('#ddlbatch').focus();
            fngetbatchcode("3");
            $('#ddlbatch').bind('change', function () {
                debugger;
                if ($(this).val() != "0") {
                    fngetStandard($('#ddlbatch option:selected').text());

                }
            });
            $('#ddlclass').bind("change", function () {
                if ($(this).val() != "0") {
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                }
            });

        });
        function fninsert() {
            $('#wait').show();
            deleteRow('autocompleteTable');
            $('#autocompleteTable').hide();
            var ListDetails = [
        $('#ddlbatch option:selected').val(),
            $('#ddlclass option:selected').val(),
            $('#ddldivision option:selected').text(),
            $('input[name=radiobutton]:checked').val()
        ];
            var jsonText = JSON.stringify({ ilist: ListDetails });
            $.ajax({
                type: "POST",
                url: "NocReport.aspx/getlist",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                data: jsonText,
                success: function (msg) {
                    debugger;
                    if (msg.d.length != null && msg.d.length != 0) {
                        $('#autocompleteTable').show();
                        addTableRow('#autocompleteTable', msg);
                        $('#wait').hide();
                    }
                    else {
                        $('#wait').hide();
                        jAlert('Record Not Found', 'Information Message', function (r) {
                         
                        });
                        return;
                    }
                },
                error: function (msg) {
                    $('#wait').hide();
                    jAlert('Error Description:' + msg.d, 'Error Information', function (r) {
                       

                    });
                    return;
                }
            });
        }
        function addTableRow(jQtable, msg) {
            //            $('#btnaddmobile').css('display', 'inline');
            //            $('#btnaddemail').css('display', 'inline');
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
                                tds += "<td style='width:5px;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;

                            case 1:
                                tds += "<td style='width:5px;' align='left' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5px;' align='left' >";
                                tds += msg.d[z].InstallmentFee;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:9px;'align='left' >";
                                tds += msg.d[z].ClassFor;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:9px;'align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:10px;'align='left' >";
                                tds += msg.d[z].Code;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:10px;'align='left' >";
                                tds += msg.d[z].Name;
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
        function OnRadioClick(radio) {
            debugger;
            if (radio.value == 1) {
                deleteRow('autocompleteTable');
                $('#autocompleteTable').hide();
                $('#ddlbatch').val("0");
                $('#ddlclass').val("0");
                $('#ddldivision').val("0");
            }
            else {
                deleteRow('autocompleteTable');
                $('#autocompleteTable').hide();
                $('#ddlbatch').val("0");
                $('#ddlclass').val("0");
                $('#ddldivision').val("0");
            }
        }
        function download() {
            $('#wait').hide();
            debugger;
            $.ajax({
                type: "POST",
                url: "NocReport.aspx/viewstudentdetails",
                dataType: "json",
                contentType: "application/json;charset=utf-8",
                data: "{}",
                success: function (msg) {
                    window.open('../reports/ReportViewer.aspx?FileName=NOC REPORT.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                    $('#wait').hide();
                },
                error: function (msg) {
                    $('#wait').hide();
                    jAlert('Error Description:' + msg.d, 'Error Information', function (r) {

                    });
                    return;
                }
            });
        }
    </script>


</asp:Content>

