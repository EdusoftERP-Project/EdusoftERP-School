<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="BonafiedReport.aspx.cs" Inherits="Document_BonafiedReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<style>
        a
        {
            color: #E8FAFA;
        }
        a:hover
        {
            color: #ABD5DA;
            text-decoration: none;
        }
    </style>
<input type="hidden" id="hiddenBatchID" enableviewstate="true" />
   <%-- <span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
      Documents >> Bonafied Certificate Report</span>--%>
   <div class="header" style="padding-left: 38%;">
        <table style="font-size: 16px;">
            <tr>
                <td id="g43" style="display: none;">
                    <a href="BonafiedRequestForm.aspx">
                        <input type="radio" value="9" id="rbtmonth" class="inputRadio" name="menu" onclick="window.open('BonafiedRequestForm.aspx','_self');" />&nbsp;&nbsp;Bonafide Request Form
                        &nbsp;&nbsp;</a>
                </td>
                <td id="g44" <%--style="display: none;"--%>>
                    <a href="BonafiedCertificate.aspx">
                        <input type="radio" value="3" id="rbtcomputer" class="inputRadio"
                            name="menu" onclick="window.open('BonafiedCertificate.aspx','_self');" />&nbsp;&nbsp;Bonafide Certificate
                        &nbsp;&nbsp;</a>
                </td>
                <td id="g45" <%--style="display: none;"--%>>
                    <a href="BonafiedReport.aspx">
                        <input type="radio" value="13" id="Radio3" class="inputRadio" checked="checked"
                            name="menu" onclick="window.open('BonafiedReport.aspx','_self');" />&nbsp;&nbsp;Bonafide Report
                        &nbsp;&nbsp;</a>
                </td>
            </tr>
        </table>
    </div>
    <div class="header" style="background-color:#D6E5F5;padding-left: 34%; display:none;">
   <label id="rbtnew">
      <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
            onclick="OnRadioClick(this);" />&nbsp;&nbsp;Bonafied Request List</label>&nbsp;&nbsp;<label id="rbtexisting">
            <input type="radio" value="2" id="rbtexisting" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" />&nbsp;&nbsp;Bonafied Issue List</label>&nbsp;&nbsp;
            <label id="Radio1">
            <input type="radio" value="3" id="Radio1" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" />&nbsp;&nbsp;Bonafied List</label>
    </div>
    <div class="form">
        <table class="data-table" width="90%" id="table1" align="center">
<%--         <tr>
                <td class="Label" align="right" style="width: 466px">
                    Date&nbsp;&nbsp;
                </td>
                <td class="Label" id="txtdate" colspan="3">
                </td>
            </tr>
           <tr>
                <td class="col-sm-2" align="right" style="width: 43%;">
                    Section &nbsp;
                </td>
                <td>
                    <select id="Select1" style="width: 145px;" class="form-control input-sm">
                    <option>Select</option>
                    </select>
                </td>
                 <td>
                    <select id="Select2" style="width: 145px;" class="form-control input-sm">
                    <option>Select</option>
                    </select>
                </td>
                
            </tr>--%>
            <tr>
        <td  align="right" style="display:none;" >
                    Start Date&nbsp;&nbsp;
                </td>
                <td colspan="3" style="display:none;">
                    <input id="txtstartdate" onfocus="DoFocus(this);" style="width: 150px;" onblur="DoBlur(this);" class="form-control input-sm" />
                </td>
                
                </tr>
                <tr style="display:none;">
                <td class="Label" align="right" style="width: 25%;">
                    End Date&nbsp;&nbsp;
                </td>
                <td colspan="3">
                    <input id="txtenddate" onfocus="DoFocus(this);" style="width: 150px;" onblur="DoBlur(this);" class="form-control input-sm" />
                </td>
                </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 43%;">
                    Section &nbsp;
                </td>
                <td colspan="3">
                    <select id="ddlbatch" style="width: 145px;" class="form-control input-sm">
                    <option>Select</option>
                    </select>
                </td>
                
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 43%;">
                    Standard&nbsp;
                </td>
                <td colspan="3">
                    <select id="ddlclass" style="width: 145px;" class="form-control input-sm">
                    <option>YYY</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 43%;">
                    Division&nbsp;&nbsp;
                </td>
                <td colspan="3">
                    <select id="ddldivision" style="width: 145px;" class="form-control input-sm">
                   <option>YYY</option>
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
                    <%--<input class="button" id="btnview" disabled="disabled"  value="Display" type="button" onclick="download();" />--%>
                    	<input class="btn btn-primary" id="btnview" value="Display" type="button" disabled="disabled" onclick="fnBatchDisplay();"/>                                           
                    <input class="button" id="btnclear" value="Clear" type="button" onclick="OnRadioClick(rbtnew);" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                    <%--<input class="button" id="Button2" value="Delete" type="button" onclick="window.location='../Home/HomeDashboard'" />--%>
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="data-table" align="center" style="width: 80%; display: none;">
            <tr>
                <td class="Label" style="width: 5px; font-weight: bold;    color: blue;">
                    Sr No
                </td>
                  <td class="Label" style="width: 5px; font-weight: bold;    color: blue;">
                    Date
                </td>
                 <td class="Label" style="width: 10px; font-weight: bold;    color: blue;">
                   Bonafide No.
                </td>
                <td class="Label" style="width: 10px; font-weight: bold;    color: blue;">
                   Student Code
                </td>
                
                <td class="Label" align="center" style="width: 20px; font-weight: bold;    color: blue;">
                    Name
                </td>
                <td class="Label" align="center" style="width: 10px; font-weight: bold;    color: blue;">
                    Standard/Div
                </td>
                 
                <td class="Label" style="width: 10px; font-weight: bold;    color: blue;">
               Roll No
                </td>
                   <td class="Label" style="width: 10px; font-weight: bold;    color: blue;">
              Type
                </td>
                  <td class="Label" style="width: 10px; font-weight: bold;    color: blue;">
              Reason
                </td>
                 <td class="Label" style="width: 10px; font-weight: bold;    color: blue;">
              Acadmic-year
                </td>
            </tr>
        </table>
    </div>
      <div align="center" id="wait" style="display: none;"> 
           <div id="ChaleKy" style="width: 100vw;height: 100vh;position: fixed;top: 0px;left: 0px;z-index: 1000;display: flex;justify-content: center;align-items: center;background-color: rgba(0, 0, 0, 0.5);">
        <img src="../img/loader.gif" style="width: 80px; height: 80px;"></div>  
        </div>

    <script type="text/javascript" language="javascript">
        $(document).ready(function () {

            $("#txtstartdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtenddate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            //$("#txtstartdate")[0].value = fngetDate();
            //$("#txtenddate")[0].value = fngetDate();
            $('#wait').hide();
            $('#ddlbatch').focus();
            fngetbatchcode("4");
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
        $('#ddlbatch option:selected').val(), ///0
            $('#ddlclass option:selected').val(),///1
            $('#ddldivision option:selected').text(),
            $('input[name=radiobutton]:checked').val(),
            $('#txtstartdate')[0].value,
            $('#txtenddate')[0].value
        ];
            var jsonText = JSON.stringify({ ilist: ListDetails });
            $.ajax({
                type: "POST",
                url: "BonafiedReport.aspx/getlist",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                data: jsonText,
                success: function (msg) {
                    debugger;
                    if (msg.d.length != null && msg.d.length != 0) {
                        $('#autocompleteTable').show();
                        addTableRow('#autocompleteTable', msg);
                        $('#wait').hide();
                        $('#btnview').prop('disabled', null);                      
                    }
                    else {
                        $('#wait').hide();
                        jAlert('Record is not there.', 'Information Message', function (r) {
                      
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
                                tds += "<td style='width:60px;' align='left' >";
                                tds += msg.d[z].GRNumber;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:60px;' align='left' >";
                                tds += msg.d[z].Code;
                                tds += "</td>";
                                break;
                            
                            case 4:
                                tds += "<td style='width:10px;'align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:9px;'align='left' >";
                                tds += msg.d[z].ClassFor;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:9px;'align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:9px;'align='left' >";
                                tds += msg.d[z].Division;
                                tds += "</td>";
                                break; 
                            case 8:
                                tds += "<td style='width:9px;'align='left' >";
                                tds += msg.d[z].School;
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td style='width:9px;'align='left' >";
                                tds += msg.d[z].subject1;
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
            $('#wait').show();
            debugger;
            $.ajax({
                type: "POST",
                url: "BonafiedReport.aspx/viewstudentdetails",
                dataType: "json",
                contentType: "application/json;charset=utf-8",
                data: "{}",
                success: function (msg) {
                    window.open('../reports/ReportViewer.aspx?FileName=BONAFIED REPORT.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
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
        function fnBatchDisplay() {
            $.ajax({
                type: "POST",
                url: "BonafiedReport.aspx/createhtml",
                data: JSON.stringify({ dtsb: $('#autocompleteTable').html(), FileName: 'BONAFIEDREQUESTLIST', HearderName: 'BONAFIED REQUEST LIST' }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function () {
                    window.open('../reports/ReportViewer.aspx?FileName=BONAFIEDREQUESTLIST.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                },
                error: function (xhr, status, error) {
                    console.error("Error:", error);
                    console.log("Response:", xhr.responseText);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }
    </script>


</asp:Content>

