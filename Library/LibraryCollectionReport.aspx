<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="LibraryCollectionReport.aspx.cs" Inherits="Library_LibraryCollectionReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
  <%--  <link href="../Content/css/JAlertUI.css" rel="stylesheet" type="text/css" />--%>
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5"
        media="screen" />
    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>
    <style type="text/css">
        .fancybox-custom .fancybox-skin
        {
            box-shadow: 0 0 50px #222;
        }
        .style1
        {
            width: 15%;
        }
    </style>

    <%--===========================================================JAvascript===================================================================--%>
    <script type="text/javascript">

    $(document).ready(function () {
        debugger;
        $('#wait').hide();
        $('#txtfrom')[0].value = fngetDate();
        $("#txtfrom").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

        $('#txtto')[0].value = fngetDate();
        $("#txtto").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

        $("#txtaccess").bind("keyup", function (e) {
            debugger;
            fnAccessionAutoComplete();
        });

    });

   
   

        function fninsert()
        {
            $('#wait').show();
            $.ajax({
                type: "POST",
                url: "LibraryCollectionReport.aspx/InsetMethod",
                data: "{FromDate:'" + $("#txtfrom")[0].value + "',ToDate:'" + $("#txtto")[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;                   
                    if (msg.d.length > 0) {
                        deleteRow('autocompleteTable1');
                        $("#autocompleteTable1").html(msg.d);
                        $('#wait').hide();
                        $("#btnview").attr('disabled', false);
                        $("#btndownload").attr('disabled', false);                        
                    }
                    else {
                        jAlert('Record not found.', 'Message', function (r) {
                            deleteRow('autocompleteTable1');
                            $("#btnview").attr('disabled', true);
                            $("#btndownload").attr('disabled', true);
                            $('#wait').hide();
                        });
                    }
                },
                error: function (msg) {
                    jAlert('Error Occured', 'Message', function (r) {
                        $('#wait').hide();
                    });
                }
            });
        }

        //Autocomplete
        function fnAccessionAutoComplete() {
            $.ajax({
                type: "POST",
                url: "LibraryCollectionReport.aspx/AccessAutoComple",
                data: "{AccessionNo:'" + $("#txtaccess")[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $("#txtaccess").autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            debugger;
                            $('#txtaccess')[0].value = LTrim(RTrim(loc_array[0]));
                          
                           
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

        function fnBatchDisplay() {
            $.ajax({
                type: "POST",
                url: "LibraryCollectionReport.aspx/createhtml",
                data: JSON.stringify({ dtsb: $('#autocompleteTable1').html(), FileName: 'LibraryCollectionReport', HearderName: 'Library Collection Report' }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function () {
                    window.open('../reports/ReportViewer.aspx?FileName=LibraryCollectionReport.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                },
                error: function (xhr, status, error) {
                    console.error("Error:", error);
                    console.log("Response:", xhr.responseText);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                    $('#btnsubmit').attr('disabled', 'disabled');
                }
            });
        }
        function fnBatchExcel() {
            $.ajax({
                type: "POST",
                url: "LibraryCollectionReport.aspx/createExcel",
                data: JSON.stringify({ dtsb: $('#autocompleteTable1').html(), FileName: 'LibraryCollectionReport', HearderName: 'Library Collection Report' }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function () { window.open('../reportfiles/LibraryCollectionReport.xls', '_blank'); },
                error: function (xhr, status, error) {
                    console.error("Error:", error);
                    console.log("Response:", xhr.responseText);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                    $('#btnsubmit').attr('disabled', 'disabled');
                }
            });
        }

    </script>
    <%--=========================================================HTML============================================================================--%>

    <%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Library >> LibraryCollectionReport </span>--%>
    <div>
       <table style="width: 90%; font-family:Book Antiqua;" class="table table-bordered" id="table1" align="center" border="0" >
              <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;width:35%">
              From
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td style="width:13%;">
                <input type="text" class="form-control input-sm" style="width: 170px;" id="txtfrom"
                    placeholder="DD/MM/YYYY" />
            </td>
   
            <td class="style1" style="vertical-align: middle; text-align: center; padding-right: 10px;width:4%;">
               To
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 170px;" id="txtto"
                    placeholder="DD/MM/YYYY" />
            </td>

            </tr>
              <tr style="display:none;">
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Accession No.
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
             <td>
                <input type="text" class="form-control input-sm" style="width: 170px;" id="txtaccess" value="YYY" />
            </td>
             <td align="left" colspan="2" style="color:Red;">
             
                    ENTER &nbsp;&nbsp;YYY&nbsp;&nbsp; FOR&nbsp;&nbsp;ALL
                   
                </td>
                       
            </tr>
             <tr style="display:none;">
                <td colspan="5" align="center" >
                <input type="radio" value="1" id="rbtAddition" class="inputRadio" name="Chknewupdate"   />All Purchesh &nbsp;&nbsp;&nbsp;
                <input type="radio" value="2" id="rbtUpdation" class="inputRadio" name="Chknewupdate" />Book Issued &nbsp;&nbsp;&nbsp;
                <input type="radio" value="3" id="rbtreturm" class="inputRadio" name="Chknewupdate"  />Book Returned
                <input type="radio" value="4" id="rbtlost" class="inputRadio" name="Chknewupdate" checked="checked" />Book Lost Or Damage
            </td>
            </tr>
     
            <tr>
            <td colspan="5" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fninsert();" />
                <input class="btn btn-primary" id="btnview" value="Display" type="button" disabled="disabled" onclick="fnBatchDisplay();"/>                  
                  <input class="btn btn-primary" id="btndownload" value="Excel" type="button" onclick="fnBatchExcel();" disabled="disabled"/>    
                    <input class="button" id="btnclear" value="Clear" type="button" onclick="window.location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
            </table>
                    
            </div>

             <table id="autocompleteTable1" class="data-table" style="width: 90%; font-family:Book Antiqua;">                           
        </table>
           <div align="center" id="wait" style="display: none;">     
           <div id="ChaleKy" style="width: 100vw;height: 100vh;position: fixed;top: 0px;left: 0px;z-index: 1000;display: flex;justify-content: center;align-items: center;background-color: rgba(0, 0, 0, 0.5);">
        <img src="../img/loader.gif" style="width: 80px; height: 80px;"></div>
    </div>
</asp:Content>

