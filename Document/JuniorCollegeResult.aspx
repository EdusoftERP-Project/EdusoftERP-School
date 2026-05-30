<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="JuniorCollegeResult.aspx.cs" Inherits="Document_JuniorCollegeResult" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<style>
          a
          {
      	    color:#E8FAFA;
          }
          a:hover 
          {
      	    color:#ABD5DA;
      	    text-decoration:none;
          }
    .style1
    {
        font-size: small;
        color: #000000;
        font-weight: 500;
        font-family: Verdana;
        font-style: normal;
        line-height: normal;
        font-variant: normal;
        text-transform: none;
        height: 20px;
    }
</style>

<%--====================================================================JavaScript================================================================================--%>

<script type="text/javascript">
    $(document).ready(function () {
        $('#wait').hide();

        $('#txtdate')[0].value = fngetDate();
        $('#txtdate').mask("99/99/9999", { placeholder: "DD/MM/YYYY" });

        fngetbatchcodes("4"); //To Add batches 

        $('#ddlclass').bind('change', function () {
            fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
        });

    });


    function fnGreesheet() {
        debugger;
        $('#wait').show();
        if ($('#ddlclass option:selected').text() == "0" || $('#ddlclass option:selected').text() == "Select") {
            jAlert('Please select Batch', 'Information Message', function (r) {
                $('#ddlclass').focus();
        
            });
            return;
        }
        if ($('#ddldivision option:selected').val() == "0") {
            jAlert('Please select Division', 'Information Message', function (r) {
                $('#ddldivision').focus();
          
            });
            return;
        }
      
        //delete row from table
        deleteRow('autocompleteTable');

        $.ajax({
            type: "POST",
            data: "{ClassID:'" + $('#ddlclass option:selected').text() + "',Division:'" + $('#ddldivision option:selected').text() + "',studentCode:'" + $('#txtstudent')[0].value + "',Date:'" + $('#txtdate')[0].value + "'}",
            url: "JuniorCollegeResult.aspx/GetResultDetailsJunior",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                if (msg != null) {
                    if (msg.d != null) {
                        if (msg.d.length > 0) {
                            debugger;
                            addTableRow('#autocompleteTable', msg);
                            //                            $('#stream')[0].value = msg.d[0].streaml;
                            //                            if (msg.d[0].streaml == "C") {
                            //                                Grace(msg);
                            //                            }
                            //                            else {
                            //                                GraceScience(msg);

                            //                            }
                            GetResult();
                            $('#wait').hide();
                            //enable download button
                            $('#btndownload').prop('disabled', false);
                            $('#wait').hide();
                        }
                        else {
                            $('#wait').hide();
                            jAlert('Record not found.', 'Information Message', function (r) {
                                //disabled download button
                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                                $('#wait').hide();
                            }); return;
                        }
                    }
                    else {
                        $('#wait').hide();
                        jAlert('Junior result not ready.', 'Information Message', function (r) {
                            //disabled download button
                            $('#btndownload').attr('disabled', 'disabled');
                            $('#btnview').attr('disabled', 'disabled');
                            $('#wait').hide();
                        }); return;
                    }
                }
                else {
                    $('#wait').hide();
                    jAlert('Record not found.', 'Information Message', function (r) {
                        //disabled download button
                        $('#btndownload').attr('disabled', 'disabled');
                        $('#btnview').attr('disabled', 'disabled');
                        $('#wait').hide();
                    }); return;
                }
            },
            error: function (msg) {
                $('#wait').hide();
                jAlert('Error while result.', 'Error generation', 'Error Message', function (r) {
                    //disabled download button
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                    $('#wait').hide();
                });
                return;
            }
        });
    }

    function GetResult() {
        debugger;
        $.ajax({
            type: "POST",
            data: "{ClassID:'" + $('#ddlclass option:selected').text() + "',Division:'" + $('#ddldivision option:selected').text() + "',studentCode:'" + $('#txtstudent')[0].value + "',Date:'" + $('#txtdate')[0].value + "',BAtchcode:'" + $('#ddlbatch option:selected').text() + "'}",
            url: "JuniorCollegeResult.aspx/GetResult",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
            },
            error: function (msg) {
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
                            tds += msg.d[z].StudentCode;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:20%;'align='left' >";
                            if (z == 0) {
                                tds += msg.d[z].Name;
                                tds += "</td>";
                            }
                            else {
                                if (msg.d[z].Name != msg.d[z - 1].Name) {
                                    tds += msg.d[z].Name; ;
                                    tds += "</td>";

                                }
                                else {
                                    tds += "-";
                                    tds += "</td>";

                                }

                            }

                            break;
                        case 3:
                            tds += "<td style='width:5%;'align='center' >";
                            tds += msg.d[z].SubjectCode;
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='width:20%;' >";
                            tds += msg.d[z].Title;
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='width:5%;'align='center' >";
                            tds += msg.d[z].FirstUnitMarks;
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='width:5%;'align='center' >";
                            tds += msg.d[z].FirstSemMarks;
                            tds += "</td>";
                            break;
                        case 7:
                            tds += "<td style='width:5%;'align='center' >";
                            tds += msg.d[z].SecondUnitMarks;
                            tds += "</td>";
                            break;
                        case 8:
                            tds += "<td style='width:5%;'align='left' >";
                            tds += msg.d[z].SecondSemMarks;
                            tds += "</td>";
                            break;
                        case 9:
                            tds += "<td style='width:5%;'align='left' >";
                            tds += msg.d[z].PracticalMarks;
                            tds += "</td>";
                            break;
//                        case 10:
//                            tds += "<td style='width:5%;'align='left' >";
//                            tds += msg.d[z].PE;
//                            tds += "</td>";
//                            break;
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



    function fndownload() {

        $('#wait').show();
        $.ajax({

            type: "POST",
            url: "JuniorCollegeResult.aspx/Juniour_Result",
            //data: "",
            data: "{ClassID:'" + $('#ddlclass option:selected').text() + "',Division:'" + $('#ddldivision option:selected').text() + "',studentCode:'" + $('#txtstudent')[0].value + "',Date:'" + $('#txtdate')[0].value + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                jAlert('File Created Sucessfully:' + msg.d, 'Information Message', function (r) {
                    $('#wait').hide();
                     getExcelFile(0);
                    // window.open("../reportfiles/JR_Result.html", "_blank");
                    $('#wait').hide();
                });
                return;
            },
            error: function (msg) {
                jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    $('#wait').hide();

                });
                return;
            }
        });

    }
    function getExcelFile(FileId) {
        var frmWindow = getIFrameWindow();
        var fileName = frmWindow.document.getElementById("fileId");

        fileName.value = 0; //encodeURI(FileId);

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
        var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=JR_Result.html'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
        frameWindow.document.open();
        frameWindow.document.write(content);
        frameWindow.document.close();
    }


</script>

<%--====================================================================HTML====================================================================================--%>

   <span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
          Examination >> Junior College Result</span>
     <div class="header" style="padding-left:0%;">
        <table style="font-size: 16px;" align="center">
        <tr>
                       <%--<td id="Td14" style="">
            <a href="kindergardenresultnew.aspx" > <input type="radio" value="10" id="Radio1"  class="inputRadio"
                    name="menu" onclick="window.open('kindergardenresultnew.aspx','_self');" />&nbsp;&nbsp;KINDER-GARDEN</a>&nbsp;&nbsp;
            </td>--%>
           <%-- <td id="g81" >
            <a href="PrePrimaryResultNew.aspx" > <input type="radio" value="9" id="rbtmonth"  class="inputRadio"
                    name="menu" onclick="window.open('PrePrimaryResultNew.aspx','_self');" />&nbsp;&nbsp;PRE-PRIMARY</a>&nbsp;&nbsp;
            </td>--%>
            <td id="g81" style="">
            <a href="PrePrimaryResultNew.aspx" > <input type="radio" value="9" id="rbtmonth"  class="inputRadio"
                    name="menu" onclick="window.open('PrePrimaryResultNew.aspx','_self');" />&nbsp;&nbsp;PRE-PRIMARY</a>&nbsp;&nbsp;
            </td>
            <td id="g82" style="">
            <a href="ResultPrimary28.aspx"><input type="radio" value="3" id="rbtcomputer"  class="inputRadio" 
                   name="menu" onclick="window.open('ResultNewPrimary.aspx','_self');" />&nbsp;&nbsp;PRIMARY</a>&nbsp;&nbsp;
                   
            </td>
            <td id="g83" style="">
            <a href="ResultSecondary28.aspx"> <input type="radio" value="4" id="rbtterm" class="inputRadio"  
                    name="menu" onclick="window.open('ResultSecondary28.aspx','_self');" />&nbsp;&nbsp;SECONDARY</a>
            </td>
             <td id="g84" >
            <a href="JuniorCollegeResult.aspx"> <input type="radio" value="5"  id="Radio1"  checked="checked" class="inputRadio"  
                    name="menu" onclick="window.open('JuniorCollegeResult.aspx','_self');" />&nbsp;&nbsp;JR.COLLEGE</a>
            </td>
        </tr>
    </table>
    </div>
 <table class="data-table" width="100%" id="table1">

  <tr style="display:none;">
                <td class="col-sm-2" align="right" style="width: 25%;">
                    Section&nbsp;
                </td>
                <td style="width: 8%;">
                    <select style="width: 150px;" id="ddlbatch" class="form-control input-sm">
                        <option value="0">JR.COLLEGE</option>
                    </select>
                </td>
                <td class="Label" id="tdbatchfor" align="left" style="width: 20%;" colspan='2'>
                </td>
            </tr>





            <tr>
                <td class="col-sm-2" align="right" style="width: 25%;">
                    Date
                </td>
                <td colspan="1">
                <input type='text' style="width: 150px;" id='txtdate' class="form-control input-sm"/>
                </td>
                   <td class="col-sm-2" align="right" style="width: 25%;">
                    Batch&nbsp;
                </td>
                <td class="Label" align="left" colspan="1">
                    <select id="ddlclass" style="width: 150px;" class="form-control input-sm">
                       <option value="0">Select</option>
                    </select>
                </td>
            </tr>
           
           

            <tr>
            <td class="col-sm-2" align="right" style="width: 13%;">
                    Division&nbsp;
                </td>
                <td colspan="1">
                    <select id="ddldivision" style="width: 150px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>


                   <td class="col-sm-2" align="right" style="width: 30%;">
                    Student Code&nbsp;
                </td>
                <td class="Label" style="width: 15%;">
                    <input id="txtstudent" onfocus="DoFocus(this);" style="width: 150px" onblur="DoBlur(this);"
                        class="form-control input-sm" value="YYY" />
                </td>
                <td class="Label" style="display:none;" id="txtname" colspan="2">
                </td>


            </tr>

           
            <tr>
                <td colspan="4" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fnGreesheet();" />
                    <input class="button" id="btndownload" value="DownLoad File" type="button" disabled="disabled"
                        onclick="fndownload();" />
                    <input class="button" id="btnclear" value="Clear" type="button" onclick="ClearForm();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
            
        </table>



    <table id="autocompleteTable" class="data-table" style="width: 100%;">
            <tr>
                <td align="center" style=" color:Blue; font-weight:bold; width: 5%;">
                    Sr No
                </td>
                <td style=" color:Blue; font-weight:bold;width: 11%;;">
                   Student Code
                </td>
                <td style=" color:Blue; font-weight:blue;width: 40%;">
                    Student Name
                </td>
                <td style=" color:Blue; font-weight:blue;width: 10%;">
                    Subject Code
                </td>
                <td style=" color:Blue; font-weight:bold;width: 20%;">
                    Title
                </td>
                <td align="center" style=" color:Blue; font-weight:bold;width: 5%;">
                    F.U
                </td>
                <td align="center" style=" color:Blue; font-weight:bold;width: 5%;">
                    F.S.
                </td>
                <td align="center" style=" color:Blue; font-weight:bold;width: 5%;">
                    S.U.
                </td>
                <td align="center" style=" color:Blue; font-weight:bold;width: 5%;">
                    S.S.
                </td>
                <td style=" color:Blue; font-weight:bold;width: 5%;">
                    PA
                </td>
            </tr>
        </table>
        <div align="center" id="wait" style="display: none;">
            <div style="text-align: center; vertical-align: middle; font-family: Verdana; color: Blue;
                position: absolute; top: 50%; left: 56%; margin-left: -88px; font-size: small;
                background-color: Gray" id="dvProgress" runat="server">
                Please Wait ...<img src="../images/load.gif" style="vertical-align: middle" alt="Processing" />
            </div>
        </div>
     
        <div align="center" id="Div1" style="display: none;">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Verdana; color: #000000;
            position: absolute; top: 45%; left: 40%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="Div2" runat="server">
            <img src="../img/loading_wait.gif"  width="270" height="200" alt="Processing" />

        </div>
    </div>

</asp:Content>

