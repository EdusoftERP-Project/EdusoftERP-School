<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="IssuedRegister.aspx.cs" Inherits="Reports_IssuedRegister" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">


<script type="text/javascript" language="javascript">


    $(document).ready(function () {

        $('#autocompleteTable').hide();
        $("#txtstartdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
        $('#txtstartdate').focus();
        $('#txtstartdate')[0].value = fngetDate();

        $("#txtstartdate    ").blur(function () {
            if ($("#txtstartdate")[0].value != "")
                return validateDate($("#txtstartdate")[0].value, $("#txtstartdate"));


            
        })

        $("#txtenddate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });

        $('#txtenddate')[0].value = fngetDate();

        $("#txtenddate").blur(function () {
            if ($("#txtenddate")[0].value != "")
                return validateDate($("#txtenddate")[0].value, $("#txtstartdate"));

        });


    });


    function validateDate(FromDate, FieldName) {
        if (FromDate != "") {
            var filter = new RegExp("(0[123456789]|10|11|12|13|14|15|16|17|18|19|20|21|22|23|24|25|26|27|28|29|30|31)([/])(0[123456789]|10|11|12)([/])([1-2][0-9][0-9][0-9])");
            if (filter.test(FromDate)) {
            }
            else {
                jAlert('Please Enter valid date', 'Enter Valid Date', function (r) {
                    $(FieldName)[0].value = "";
                    $(FieldName).focus();
                });
            }
        }
    }


    function cleardata() {

        $('#table1 input:text').each(function (index) {
            //$('#txtbatchfor')[0].innerHTML = "";
            var textbox = $(this)[0];
            if (textbox.alt == "")
                textbox.value = "";
            else
                textbox.value = "0.00";
        });



    }
    function fngetIssuedEntry() {
        debugger;

        $.ajax({
            type: "POST",
            url: "IssuedRegister.aspx/GetIssuedStockDetails",
            data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {

                if (msg.d.length > 0) {
                    deleteRow('autocompleteTable');
                    $('#autocompleteTable').show();
                    addTableRow('#autocompleteTable', msg);
                    $('#autocompleteTable').show();

                }
                else {
                    deleteRow('autocompleteTable');
                    $('#autocompleteTable').hide();
                    AssignvalueTextBoxes(msg.d[0]);
                }
            },


            //displayValues(msg.d);

            error: function (msg) {

                jAlert('Loading error', 'Error message', function () {
                    $('#txtstartdate').focus();
                    return;
                });
            }

        });
    }



    //        function AssignvalueTextBoxes(item) {
    //        debugger;
    //        // $('#hiddenBatchID')[0].value=item.BatchID;

    //        $('#hiddenBatchID')[0].value = item.ID;
    //        $('#ddlType').val(item.ClassGroup);
    //        $('#txtDate')[0].value = item.BatchCode;
    //        $('#txtQuantity')[0].value = item.NoofUniformSet;
    //        $('#ddlVendor').val(item.AdditionalFeeTypeStr);





    function Displaydatatable(ratio) {
        $("#autocompleteTable").show();
        fnGetExistingDetails("0");
    }



    //        function displayValues(data) {
    //            debugger;
    //            $.each(data, function (index, obj) {
    //                debugger;
    //                $("#autocompleteTable").find("tbody").append("<tr><td style='text-align: left; padding: 5px;'>" + (index + 1) + "</td><td style='text-align: left; padding: 5px;'>" + obj.BatchCode + "</td><td style='text-align: left; padding: 5px;'>" + obj.ClassGroup + "</td><td style='text-align: left; padding: 5px;'>" + obj.NoofUniformSet + "</td><td style='text-align: left; padding: 5px;'>" + obj.AdditionalFeeTypeStr + "</td></tr>");
    //            });
    //        }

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
                            tds += "<td style='width:20%;'align='left' >";
                            tds += msg.d[z].ClassGroup;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:20%;'align='left' >";
                            tds += msg.d[z].BatchCode;
                            tds += "</td>";
                            break;

                        case 3:
                            tds += "<td style='width:20%;'align='left' >";
                            tds += msg.d[z].AdditionalFeeTypeStr;
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='width:20%;'align='left' >";
                            tds += msg.d[z].NoofUniformSet;
                            tds += "</td>";
                            break;

                        case 5:
                            tds += "<td style='width:20%;'align='left' >";
                            tds += msg.d[z].Unifomrsize;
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

    function fndownloadissuedentry() {
        debugger;
        document.body.style.cursor = "wait";
        //$('#btndownload').attr('disabled', 'disabled');
        $.ajax
            ({
                type: "POST",
                url: "IssuedRegister.aspx/CreateStudentListinHtml",
                data: "{}",

                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                        if (msg.d == "Success")
                         {
                         getExcelFile(0);
                         }

                   // window.open('../reports/ReportViewer.aspx?FileName=AdmissionRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                    //window.location = 'Downloadfile.aspx?Heading=StudentsList.html';
                },
                error: function (msg) {
                    jAlert('Error while creating file.', 'Error Message', function (r) {
                        $('#btnsubmit').focus();
                    });
                    document.body.style.cursor = "default";
                    $('#btndownload').attr('disabled', 'disabled');
                }
            });
    }

    function getExcelFile(FileId) {
        var frmWindow = getIFrameWindow();
        var fileName = frmWindow.document.getElementById("fileId");

        fileName.value = 0;

        var frm = frmWindow.document.getElementById("frmFile");
        frm.submit();
    }
    function getExcelFile(FileId, DocName) {
        var frmWindow = getIFrameWindow();
        var fileName = frmWindow.document.getElementById("fileId");
        var docName = frmWindow.document.getElementById("docName");
        fileName.value = encodeURI(FileId);
        docName.value = encodeURI(DocName);

        var frm = frmWindow.document.getElementById("frmFile");
        frm.submit();
    }
    function getIFrameWindow() {
        var ifr = document.getElementById("fileFrame");
        if (!ifr) {
            createFrame();
        }
        var wnd = window.frames["fileFrame"];
        return wnd;
    }
    function createFrame() {
        var frame = document.createElement("iframe");
        frame.name = "fileFrame";
        frame.id = "fileFrame";

        document.body.appendChild(frame);
        generateIFrameContent();
        frame.style.width = "0px";
        frame.style.height = "0px";
        frame.style.border = "0px";
    }
    function generateIFrameContent() {
        var frameWindow = window.frames["fileFrame"];
        var content = "<form id='frmFile' method='post' enctype='application/data' action='../Document/DownloadFileHandler.ashx?FileName=StudentsList.html'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
        frameWindow.document.open();
        frameWindow.document.write(content);
        frameWindow.document.close();
    }


        


    </script>

<%-- <span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
      Stock >> Issued Register</span>--%>
        <div class="header" style="padding-left:0%;background-color:#060613">
        <table align="center" style="font-size: 16px;">
        
           </table>
           </div>

<div class="form">
 <table class="data-table" id="table1">
<tr>
<td class="Label" align="right" style="width: 40%;">
Start Date
</td>
<td align="left" style="width: 354px">
<input id="txtstartdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        style="width: 133px" />
</td>
</tr>
<tr>

<td class="Label" align="right" style="width: 32%;">
End Date
</td>
<td align="left">
<input id="txtenddate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        style="width: 133px" />
</td>
</tr>


<tr>
<td colspan="4" align="center">
<input type="button" id="btnsubmit" class="button" value="Submit" onclick="fngetIssuedEntry();"/>
<input type="button" id="btnclear" class="button" value="clear" onclick="cleardata();" />

<input type="button" id="btnexit" class="button" value="Exit" onclick="window.location='../Home/HomeDashboard'"/>
<input type="button" id="btndisplay0" class="button" value="Download" onclick="fndownloadissuedentry();"/></td>
</td>
</tr>
<table>
</div>

<table id="autocompleteTable" class="data-table" style="width: 100%;">
<tr>
<td>
Sr No.
</td>
<td>
Product Type
</td>
<td>
Date
</td>
<td>
Given to
</td>
<td>
Quantity
</td>
<td>
Purpose
</td>

</tr>
</table>






</asp:Content>


