<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="LcReport.aspx.cs" Inherits="Document_LcReport" %>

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
    <span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
             Documents >> Leaving Certificate Report</span>
   <div class="header" style="padding-left: 38%;">
        <table style="font-size: 16px;">
            <tr>
                <td id="g43" <%--style="display: none;"--%>>
<%--                    <a href="LeavingRequestForm.aspx">
                        <input type="radio" value="9" id="rbtmonth" class="inputRadio" name="menu" onclick="window.open('LeavingRequestForm.aspx','_self');" />&nbsp;&nbsp;Leaving Request Form
                        &nbsp;&nbsp;</a>--%>
                </td>
                <td id="g44" <%--style="display: none;"--%>>
                    <a href="LeavingCertificate.aspx">
                        <input type="radio"  value="3" id="rbtcomputer" class="inputRadio"
                            name="menu" onclick="window.open('LeavingCertificate.aspx','_self');" />&nbsp;&nbsp;Leaving Certificate
                        &nbsp;&nbsp;</a>
                </td>
                <td id="g45">
                <a href="LcReport.aspx">
                <input type="radio" value="10" id="rbtlcreport" class="inputRadio" name="menu" checked="checked" onclick="window.open('LcReport.aspx','_self');" />&nbsp;&nbsp;LC Report
                </a>
                </td>
            </tr>
        </table>
    </div>
    <div class="header" style="background-color:#D6E5F5;padding-left: 34%;">
    <label id="rbtnew">
       <%-- <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
            onclick="OnRadioClick(this);" />&nbsp;&nbsp;LC Request List</label>&nbsp;&nbsp;<label id="rbtexisting">--%>
            <input type="radio" value="2" id="rbtexisting" checked="checked" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" />&nbsp;&nbsp;LC Issue List</label>&nbsp;&nbsp;
            <label id="Radio1">
          <%--  <input type="radio" value="3" id="Radio1" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" />&nbsp;&nbsp;LC List</label>--%>
    </div>
    <div class="form">
        <table class="data-table" width="90%" id="table1" align="center">
              <tr>
                <td class="Label" align="right" style="width: 40%;">
                    Acadmic Year&nbsp;&nbsp;
                </td>
                <td>
                    <select id="ddlyear" style="width: 140px;" class="form-control input-sm">
                    </select>
                </td>
            </tr>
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
                 <option>SELECT</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 43%;">
                    Division&nbsp;&nbsp;
                </td>
                <td>
                    <select id="ddldivision" style="width: 145px;" class="form-control input-sm">
                     <option>SELECT</option>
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
                    <input class="button" id="btnview" value="Display" disabled="disabled" type="button" onclick="download();"/>
                    <input class="button" id="btnclear" value="Clear" type="button" onclick="window.location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                    <%--<input class="button" id="Button2" value="Delete" type="button" onclick="window.location='../Home/HomeDashboard'" />--%>
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="data-table" align="center" style="width: 80%; display: none;">
            <tr>
                <td class="Label" style="width: 5px;color:#2A11CB ;">
                    Sr
                </td>
                <td class="Label" style="width: 10px;color:#2A11CB ;">
                    Student Code
                </td>
                  <td class="Label" style="width: 5px;color:#2A11CB ;">
                    Date & Time
                </td>
                <td class="Label" align="center" style="width: 20px;color:#2A11CB ;">
                   Student Name
                </td>
                <td class="Label" align="center" style="width: 10px;color:#2A11CB ;">
                    Standard
                </td>
                 <td class="Label" align="center" style="width: 10px;color:#2A11CB ;">
                    Division
                </td>
                <td class="Label" style="width: 10px;color:#2A11CB ;">
               Roll No
                </td>
                 <td class="Label" style="width: 10px;color:#2A11CB ;">
               Reason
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
            $('#wait').hide();
            BindAcadmicYear();
            fngetbatchcode("3");
            $('#rbtnew').hide();
           
            $('#ddlbatch').focus();
            
       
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
            $('input[name=radiobutton]:checked').val(),
             $('#ddlyear option:selected').val() 
        ];
        var jsonText=JSON.stringify({ilist:ListDetails});
        $.ajax({
            type: "POST",
            url: "LcReport.aspx/getlist",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            data: jsonText,
            success: function (msg) {
                debugger;
                if (msg.d.length != null && msg.d.length != 0) {
                    $('#autocompleteTable').show();
                    addTableRow('#autocompleteTable', msg);
                    $('#wait').hide();
                    $('#btnview').prop("disabled",null);
                    
                }
                else {
                    jAlert('Record Not Found', 'Information Message', function (r) {
                        $('#wait').hide();
                    });
                    return;
                }
            },
            error: function (msg) {
                jAlert('Error Description:' + msg.d, 'Error Information', function (r) {
                    $('#wait').hide();
                });
                return;
            }
        });
    }

    function BindAcadmicYear() {
        $.ajax({
            type: "POST",
            url: "../MasterPage/Default.aspx/GetAcadmicYear",
            data: "{}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                if (msg != "null" && msg != null) {
                    if (msg.d != "null" && msg.d != null) {
                        if (msg.d.length > 0) {
                            $('#ddlyear').get(0).options.length = 0;
                            $('#ddlyear').get(0).options[0] = new Option("Select", "0");
                            $.each(msg.d, function (index, item) {
                                $('#ddlyear').get(0).options[$('#ddlyear').get(0).options.length] = new Option(item.Acadmicyear, item.ID);
                            });
                            $('#ddlyear').bind("change", function () {
                                $('#txtstudent')[0].value = "";
                                $('#autocompleteTable').hide();
                                deleteRow('autocompleteTable');

                                $('#ddlbatch').focus();
                            })

                            for (var i = 0; i < msg.d.length; i++) {
                                if (msg.d[i].Isselected) {
                                    $('#ddlyear').val(msg.d[i].ID);
                                }
                            }
                        }
                    }
                }
            },
            error: function (msg) {
                alert(msg.d);
                document.body.style.cursor = "default";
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
                            tds += "<td style='width:60px;' align='left' >";
                            tds += msg.d[z].Code;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:5px;' align='left' >";
                            tds += msg.d[z].Date;
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:10px;'align='left' >";
                            tds += msg.d[z].Name;
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='width:9px;'align='left' >";
                            tds += msg.d[z].ClassFor;
                            tds += "</td>";
                            tds += "<td style='width:9px;'align='left' >";
                            tds += msg.d[z].Division;
                            tds += "</td>";
                            tds += "<td style='width:9px;'align='left' >";
                            tds += msg.d[z].RollNumber;
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='width:10px;'align='left' >";
                            tds += msg.d[z].result;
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
            url: "LcReport.aspx/viewstudentdetails",
            dataType: "json",
            contentType: "application/json;charset=utf-8",
            data: "{}",
            success: function (msg) {
                    window.open('../reports/ReportViewer.aspx?FileName=Lc Report.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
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

