<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="HighestRankInStandard.aspx.cs" Inherits="Document_HighestRankInStandard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">


<script type="text/javascript" language="javascript">
    $(document).ready(function () {
        debugger;
        $('#wait').hide();
        fngetbatchcode("3");


        $('#ddlclass').bind('change', function () {
            debugger;
            if ($('#ddlclass option:selected').val() == "TENTH" || $('#ddlclass option:selected').val() == "X") {
                debugger;

                $("option[value='2']").remove();
                $("option[value='6']").remove();
                $("#ddlsemester").append('<option value="4">First Preliminary</option>');
                $("#ddlsemester").append('<option value="2">Second Preliminary</option>');


            }
            else {
                $("option[value='4']").remove();
                $("option[value='2']").remove();
                //  $("#ddlsemester").append('<option value="2">Second Unit Test</option>');
                // $("#ddlsemester").append('<option value="2">Second Term</option>');
                $("#ddlsemester").append('<option value="6">Final Report</option>');

            }
        });




        $('#ddlbatch').bind('change', function () {
            debugger;
            if ($(this).val() != "0") {
                fngetStandard($('#ddlbatch option:selected').text());
            }
        });


        $('#ddlclass').bind("change", function () {
            debugger;
            if ($(this).val() != "0") {
                fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
            }
        });






        function fngetDivison(batch, standard) {
            debugger;
            $.ajax
            ({
                type: "POST",
                url: "HighestRankInStandard.aspx/GetDivision",
                data: "{batchcode:'" + batch + "',classname:'" + standard + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    if (msg.d.length > 0) {
                        $('#ddldivision').get(0).options.length = 0
                        $('#ddldivision').get(0).options[0] = new Option("Select", "0");
                        $.each(msg.d, function (index, item) {
                            $('#ddldivision').get(0).options[$('#ddldivision').get(0).options.length] = new Option(item.Division, item.strClass);
                        });
                        $('#ddldivision').focus();
                    }
                },
                error: function (msg) {
                    jAlert('Loading Error', 'Error Message', function (r) {
                        $('#ddldivision').focus();
                    });
                    return;
                }
            });
        }


        function fngetStandard(BatchCode) {
            debugger;
            $.ajax({
                type: "POST",
                url: "HighestRankInStandard.aspx/GetStandard",
                data: "{BatchCode:'" + BatchCode + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0 || msg.d[0] != "") {
                        $('#ddlclass').children('option').remove();
                        $("#ddlclass").append('<option value="0">Select</option>');
                        for (var i = 0; i < msg.d.length; i++) {
                            $("#ddlclass").append("<option>" + (msg.d[i].ClassFor).toUpperCase() + "</option>");
                        }
                    }
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                    });
                    return;
                }
            });
        }



        function fngetbatchcode(radio) {
            debugger;
            $.ajax({
                type: "POST",
                url: "HighestRankInStandard.aspx/GetBatchcodemaster",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (parseInt(radio) == "1") {
                        if (msg.d.length > 0 || msg.d[0] != "") {
                            $('#ddlbatch').children('option').remove();
                            $("#ddlbatch").append('<option value="0">Select</option>');
                            for (var i = 0; i < msg.d.length; i++) {
                                $("#ddlbatch").append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
                            }
                        }
                    }
                    else if (parseInt(radio) == "2") {
                        if (msg.d.length > 0 || msg.d[0] != "") {
                            $('#ddlbatchcode').children('option').remove();
                            //   $("#ddlbatchcode").append('<option value="0">Select</option>');
                            for (var i = 0; i < msg.d.length; i++) {
                                $("#ddlbatchcode").append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
                            }
                        }
                    }
                    else if (parseInt(radio) == "3") {
                        if (msg.d.length > 0 || msg.d[0] != "") {
                            $('#ddlbatch').children('option').remove();
                            $("#ddlbatch").append('<option value="0">Select</option>');
                            //                            $("#ddlbatch").append('<option value="1">YYY</option>');
                            for (var i = 0; i < msg.d.length; i++) {
                                $("#ddlbatch").append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
                            }
                        }
                    }
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                    });
                    return;
                }
            });
        }

    });


    function fnGreesheet() {
        debugger;
        $('#wait').show();
        deleteRow('displaydetail');

        if ($('#ddlbatch option:selected').val() == "0") {
            jAlert('Please select Section', 'Information Message', function (r) {
                $('#wait').hide();
                $('#ddlsemester').focus();
                $('#btnsubmit').prop('disabled', null);
            });
            return;
        }

        if ($('#ddlclass option:selected').val() == "0") {
            jAlert('Please select class', 'Information Message', function (r) {
                $('#wait').hide();
                $('#ddlclass').focus();
                $('#btnsubmit').prop('disabled', null);
            });
            return;
        }

        debugger;
        $.ajax({
            type: "POST",
            url: "HighestRankInStandard.aspx/GetResultDetailsPrimary",
            data: "{BatchId:'" + $('#ddlbatch option:selected').val() + "',standard:'" + $('#ddlclass option:selected').val() + "',division:'" + $('#ddldivision option:selected').text() + "',semester:'" + $('#ddlsemester option:selected').val() + "',batchcode:'" + $('#ddlbatch option:selected').val() + "',radio:'" + $('input[name=menu]:checked').val() + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                if (msg != "null" && msg != null) {
                    debugger;
                    $('#displaydetail').show();
                    addData('#displaydetail', msg);
                    $('#btndownload').attr('disabled', null);
                    //  fndownload();
                    $('#wait').hide();
                }
            },
            error: function (msg) {
                //  deleteRow('preprimary');
                $('#wait').hide();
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

        }
    }


    function addData(jQtable, msg) {
        debugger;
        var table = document.getElementById(jQtable.replace('#', ''));
        jQtable = $(jQtable);
        debugger;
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
                            tds += "<td align='center'  style='width:5%;'>";
                            tds += count;
                            tds += "</td>";
                            break;
                            break;
                        case 1:
                            tds += "<td align='center'  style='width:10%;'>";
                            tds += msg.d[z].StudentCode;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td align='center'  style='width:10%;' >";
                            tds += msg.d[z].ClassFor;
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td align='center'   style='width:10%;'>";
                            tds += msg.d[z].Division;
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td align='center'  style='width:10%;' >";
                            tds += msg.d[z].RollNumber;
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td  align='center' style='width:15%;' >";
                            tds += msg.d[z].Name;
                            tds += "</td>";
                            break;

                        case 6:
                            tds += "<td align='center' style='width:10%;' >";
                            tds += msg.d[z].Title;
                            tds += "</td>";
                            break;

                        case 7:
                            tds += "<td align='center' style='width:10%;' >";
                            tds += msg.d[z].FatherName;
                            tds += "</td>";
                            break;
                        case 8:
                            tds += "<td align='center' style='width:10%;' >";
                            tds += msg.d[z].MotherName;
                            tds += "</td>";
                            break;
                        case 9:
                            tds += "<td align='center' style='width:10%;' >";
                            tds += msg.d[z].ContactNo1;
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




    function fndownload() {
        debugger;

        getExcelFile(0);
    }

    function getExcelFile(FileId) {
        debugger;
        var frmWindow = getIFrameWindow();
        var fileName = frmWindow.document.getElementById("fileId");

        fileName.value = 0; //encodeURI(FileId);

        var frm = frmWindow.document.getElementById("frmFile");
        frm.submit();
    }

    function getExcelFile(FileId, DocName) {
        debugger;
        var frmWindow = getIFrameWindow();
        var fileName = frmWindow.document.getElementById("fileId");
        var docName = frmWindow.document.getElementById("docName");
        debugger;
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

        var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=SecondaryResult.html'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
        frameWindow.document.open();
        frameWindow.document.write(content);
        frameWindow.document.close();
    }


    function getdetails() {
        $('#wait').show();

        window.location = 'HighestRankInStandard.aspx?Heading=HighestRankInStandard&Name=Highest Rank In Standard';
            $('#wait').hide();
        
    }


</script>

<%--   <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Examination >> Highest Rank In Standard Report </span>--%>


   <div class="form">

    
        <table class="data-table" width="90%" id="table1">
        
        <tr>
                <td class="Label" align="right" style="width: 35%;">
                    Section &nbsp;&nbsp;
                </td>
                <td style="width: 15%;">
                     <select id="ddlbatch" style="width: 170px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="Label" id="txtbatchfor" align="left" style="width: 15%; display:none;">
                </td>

                <td class="Label" align="right" style="width: 15%;">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="width: 35px;">
                    <select id="ddlclass" style="width: 170px;"  class="form-control input-sm">
                        <option>Select</option>
                    </select>
                </td>
            </tr>

           <tr>
                <td class="Label" align="right">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                    <select id="ddldivision" style="width: 170px;" class="form-control input-sm">
                            <option>Select</option>
                        </select>
                </td>

                <td class="Label" align="right" style=" display:none; width: 15px;">
                    Semester&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style=" display:none;width: 35px;">
                   <select class="form-control input-sm" id="ddlsemester" style="width: 170px;">
                     
                    </select>
                </td>
                 <td colspan="2"></td>
            </tr>
            
            <tr style=" display:none;">
               
                
                <td id="roltd"  align="right" colspan="2">
            <a href="#"><input type="radio" value="1"  id="rbtroll"  class="inputRadio" 
                   name="menu" onclick="" />&nbsp;&nbsp;Roll No. Wise</a>&nbsp;&nbsp;
            </td>
            <td id="ranktd" >
            <a href="#"> <input type="radio" value="2" checked="checked"  id="rbtrank" class="inputRadio"  
                    name="menu" onclick="" />&nbsp;&nbsp;Rank Wise</a> 
            </td>
                
                 
              <td>  <span style=" color:Red;"> Note: Excel File Will Download Afer Click on Excel Button. </span> </td>
            </tr>
            
            <tr>
                <td align="center" colspan="6">

                <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fnGreesheet();" />

                <input class="button" id="btndownload" value="Excel" type="button" onclick="getdetails();"
                        disabled="disabled" />



                    <input class="button" id="btnview" value="Display File" style=" display:none;" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />
                 
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
   
                  
                </td>
            </tr>
        
        </table>

            <table class="nav-justified" id="displaydetail" border="1">
             <tr style=" color:blue; font-weight:bold; ">
                  <td align="center" >
                               Sr No</td>
                               <td align="center" >
                              Student Code</td>
                              <td align="center" >
                               Standard</td>
                           <td align="center">
                               Division</td>
                            <td align="center"  >
                              Roll No</td>
                            <td align="center"  >
                            Student Name</td>
                            <td align="center"  >
                              Rank</td>
                               <td align="center"  >
                              Obtain Marks</td>
                               <td align="center"  >
                              Total Marks</td>
                               <td align="center"  >
                               Contact</td>
               </tr>
         </table>

   </div>





   <div align="center" id="wait">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Verdana; color: #000000;
            position: absolute; top: 45%; left: 40%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="400" height="200" alt="Processing" />

        </div>
    </div>

</asp:Content>

