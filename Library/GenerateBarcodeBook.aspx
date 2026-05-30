<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="GenerateBarcodeBook.aspx.cs" Inherits="Library_GenerateBarcodeBook" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-1.7.1.min.js" type="text/javascript"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script src="../Javascript/jquery.ajax_upload.0.6.min.js" type="text/javascript"></script>
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
    <script src="../Javascript/jquery.inputmask.js" type="text/javascript"></script>

<%--=========================================================================JavaScript========================================================--%>

    <script type="text/javascript" language="javascript">

        $(document).ready(function () {

            $("#Start").bind("keyup", function () {
                fnAccessionAutoComplete($("#Start")[0].value);
            });

            $("#End").bind("keyup", function () {
                fnAccessionAutoCompleteEnd($("#End")[0].value);
            });

        });

        function fnGenerate() {
            debugger;

            if ($("#Start")[0].value == "") {
                jAlert("Please Enter Start Accession No", "Message", function (r) {
                });
            }
            if ($("#End")[0].value == "") {
                jAlert("Please Enter End Accession No", "Message", function (r) {
                });
            }

        $.ajax({
            type: "POST",
            url: "GenerateBarcodeBook.aspx/GetBooks",
            data: "{Start:'" + $("#Start")[0].value + "',End:'" + $("#End")[0].value + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                $("#btnDisplay").attr("disabled", false); $("#btnview").attr("disabled", false);
                
                jAlert('BARCODE GENRATED', 'Information Message', function (r) {
                    ShowmodaldialogueBox();
                });
                
            },
            error: function (msg) {
            }
        });
        }

        function fnAccessionAutoComplete(control) {
            debugger;
            $.ajax({
                type: "POST",
                url: "GenerateBarcodeBook.aspx/AccessAutoComple",
                data: "{AccessionNo:'" + control + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $("#Start").autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            debugger;
                            $('#Start')[0].value = LTrim(RTrim(loc_array[0]));
                            return false;
                        }
                    });
                },
                error: function (msg) {
                }
            }); 
        }


        function fnAccessionAutoCompleteEnd(control) {
            debugger;
            $.ajax({
                type: "POST",
                url: "GenerateBarcodeBook.aspx/AccessAutoComple",
                data: "{AccessionNo:'" + control + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $("#End").autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            debugger;
                            $('#End')[0].value = LTrim(RTrim(loc_array[0]));
                            return false;
                        }
                    });
                },
                error: function (msg) {
                }
            });
        }

        function ShowmodaldialogueBox() {
            //window.open('../reports/ReportViewer.aspx?FileName=BookStatus.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
            window.open('../reports/ReportViewer.aspx?FileName=BooksBarcode.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
        }
        

        function ShowmodaldialogueBoxNormal() {
            $.ajax({
                type: "POST",
                url: "GenerateBarcodeBook.aspx/CreateHtml1",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    var filename = response.d;
                    if (filename.startsWith("ERROR")) {
                        alert(filename);
                    } else {                       
                        getExcelFile(filename);
                    }
                },
                error: function (xhr) {
                    alert("Error: " + xhr.responseText);
                }
            });
        }

        function getExcelFile(filename) {
            var frmWindow = getIFrameWindow();
            var fileName = frmWindow.document.getElementById("fileId");
            fileName.value = filename;

            var docName = frmWindow.document.getElementById("docName");
            docName.value = filename;

            var frm = frmWindow.document.getElementById("frmFile");
            frm.action = "DownloadFileHandler.ashx?FileName=" + encodeURIComponent(filename);  // ✅ QueryString fix
            frm.submit();
        }

        function getIFrameWindow() {
            var ifr = document.getElementById("fileFrame");
            if (!ifr) createFrame();
            return window.frames["fileFrame"];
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
            var content = "<form id='frmFile' method='post' action='DownloadFileHandler.ashx'>" +
                "<input type='hidden' id='fileId' name='fileId' />" +
                "<input type='hidden' id='docName' name='docName' /></form>";
            frameWindow.document.open();
            frameWindow.document.write(content);
            frameWindow.document.close();
        }



    </script>

<%--=========================================================================HTML========================================================--%>

<%--<span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Library >> Generate BarCode For Books </span>--%>
    
    
    <table class="data-table" id="table" style=" font-family:Book Antiqua;width:50%;">
    <tr>
    <td>Start Accession No </td>
    <td><input type="text" id='Start' class="form-control input-sm" style='width:200px;' /> </td>
    <td>End Accession No </td>
    <td><input type="text" id='End' class="form-control input-sm" style='width:200px;' /> </td>
    </tr>
    <tr>
      <td colspan="4" align="center">
        <input type="button" id="btnsubmit" class="btn btn-primary" value="Submit" onclick="fnGenerate();"/>
        <input type="button" id="btnDisplay" class="btn btn-success" value="Barcode Printer" onclick="ShowmodaldialogueBox();" disabled="disabled"/>
          <input type="button" id="btnview" class="btn btn-default" value="Normal Printer" onclick="ShowmodaldialogueBoxNormal();" disabled="disabled"/>
        <input type="button" id="btnclear" class="btn btn-info" value="Clear" onclick="window.location.reload();"/>
        <input type="button" id="btnexit" class="btn btn-danger" value="Exit" onclick="window.location='../Home/HomeDashboard'" />
      </td>
    </tr>
    </table>


</asp:Content>

