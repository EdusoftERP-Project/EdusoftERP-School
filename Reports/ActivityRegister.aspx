<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="ActivityRegister.aspx.cs" Inherits="Reports_ActivityRegister"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

<script type="text/javascript">
    $(document).ready(function () {
        $('#wait').hide();

//            var array;
//            array = new Array("A", "B", "C", "D");
//            autocomplete($('#txtdivision'), array);

            $('#ddldivision').get(0).options.length=0;
            $('#ddldivision').get(0).options[0] = new Option("Select", "0");
            fngetbatchcode("4");
            $('#ddlbatch').val("0");
            $('#ddlbatch').bind('change', function() 
		    {
			    deleteRow('autocompleteTable');
			    if ($(this).val() != "0") 
			    {
				    fngetStandard($('#ddlbatch option:selected').text());
			    }
		    });
            $('#ddlclass').bind("change", function() {
                if ($(this).val() != "0") {
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                }
            });

        });
        function fngetBatchCodeOnKeyPressed(control) {
            if ($(control)[0].value != "") {
                $.ajax
                ({
                    type: "POST",
                    url: "../MasterPage/Default.aspx/GetBatchCodeOnKeyEnter",
                    data: "{BatchCode:'" + $(control)[0].value + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function(msg) {
                        $(control).autocomplete
                        ({
                            source: msg.d,
                            selectFirst: true,
                            select: function(event, ui) {
                                var loc_array = ui.item.value.split('|');
                                $(control)[0].value = LTrim(RTrim(loc_array[0]));
                                $('#hiddenbatchid')[0].value = LTrim(RTrim(loc_array[5]));
                                
                                return false;
                            }
                        });
                    },
                    error: function(msg) {
                        jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
                            control.focus();
                        });
                        return;
                    }
                });
            }
        }
        function fngetBatchCode(control) {
            $.ajax
            ({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetBatchCode",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    $(control).autocomplete
                    ({
                        source: msg.d
                    });
                },
                error: function(msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
                        control.focus();
                    });
                    return;
                }
            });
        }
        function ShowmodaldialogueBox() {
            $('#wait').show();
           $.ajax
            ({
                type: "POST",
                url: "ActivityRegister.aspx/ViewFile",
                data: "{batchcode:'" + $('#ddlbatch option:selected').val() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function() {
                    window.open('../reports/ReportViewer.aspx?FileName=StudentSkillsReport.html', null, 'status:no;dialogWidth:1024px;dialogHeight:620px;dialogHide:true;help:no;scroll:yes');
                    $('#wait').hide();
                },
                error: function() {
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                    $('#wait').hide();
                }
            });
        }
      
        function fndownload() 
        {
            DownloadFile();
        }
        function fngetdata() {
            $('#wait').show();
            debugger;
          
            var activity;
            deleteRow('autocompleteTable');
            $.ajax
	        ({
	            type: "POST",
	            data: "{batchcode:'" + $('#ddlbatch option:selected').text() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "'}",
	            url: "ActivityRegister.aspx/GetActivity",
	            contentType: "application/json;charset=utf-8",
	            dataType: "json",
	            success: function (msg) {
	                debugger;
	                if (msg != "null" && msg != null) {
	                    if (msg.d.length > 0) {
	                        $('#autocompleteTable').show();
	                        addTableRow('#autocompleteTable', msg);
	                        $('#btndownload').attr('disabled', null);
	                        $('#btnview').attr('disabled', null);
	                        $('#wait').hide();
	                    }
	                    else {
	                        $('#btndownload').attr('disabled', 'disabled');
	                        $('#btnview').attr('disabled', 'disabled');
	                        $('#wait').hide();

	                        jAlert('Record is not there.', 'Information Message', function (r) {

	                        });
	                    }
	                }
	            },
	            error: function (msg) {
	                alert(msg.d);
	                $('#btndownload').attr('disabled', 'disabled');
	                $('#btnview').attr('disabled', 'disabled');
	            }
               
	        });
        }
        function addTableRow(jQtable, msg) {
            //var len=msg.d.length;
            //alert(len);
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function() {
                    var $table = $(this);
                    var n = $('tr:last td', this).length + 1;
                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";
                    for (var j = 0; j < n; j++) {
                        switch (j) {
                            case 0:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += count;
                                tds += "</td>";
                                break;
//                            case 1:
//                                tds += "<td style='width:5%;'align='left' >";
//                                tds += msg.d[z].StudentCode;
//                                tds += "</td>";
//                                break;
                            case 1:
                                tds += "<td style='width:25%;'align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
//                            case 2:
//                                tds += "<td style='width:5%;' >";
//                                tds += msg.d[z].StudentCode;
//                                tds += "</td>";
//                                break;

                            case 2:
                                tds += "<td style='width:10%;' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            
                            case 3:
                                tds += "<td style='width:5%;' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            
                            case 4:
                                tds += "<td style='width:30%;'>";
                                var msgs = msg.d[z].ActivityID;
                                var activities = "";
                                if (msgs != "") {
                                    var id = msgs.split(',');
                                    var length = id.length + 1;
                                    if (id.length > 0) 
                                    {
                                        for (i = 0; i < length; i++) 
                                        {
                                            var singleactivity = "";
                                            if (id[i] == 1)
                                                singleactivity = "Singing";
                                            else if (id[i] == 2)
                                                singleactivity = "Dance";
                                            else if (id[i] == 3)
                                                singleactivity = "Media";
                                            else if (id[i] == 4)
                                                singleactivity = "Debets";
                                            else if (id[i] == 5)
                                                singleactivity = "Sports";
                                            else if (id[i] == 6)
                                                singleactivity = "Drawing";
                                            else if (id[i] == 7)
                                                singleactivity = "Poetry";
                                            else if (id[i] == 8)
                                                singleactivity = "Others";
                                            if (activities != "")
                                                activities = activities + "," + singleactivity;
                                            else
                                                activities = singleactivity;
                                        }
                                    }
                                }
                                else 
                                {
                                    activities = "no";
                                }
                                tds += activities;
                                tds += "</td>";
                                break;

                            case 5:
                                tds += "<td style='width:5%;' >";
                                tds += msg.d[z].AC;
                                tds += "</td>";
                                break;
                            

//                            case 5:
//                                tds += "<td style='width:10%;' >";
//                                tds += msg.d[z].BatchFor;
//                                tds += "</td>";
//                                break;
//                            
//                            case 7:s
//                                tds += "<td style='width:5%;'align='left' >";
//                                tds += msg.d[z].Division;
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
        function DownloadFile() {
            $('#wait').hide();

            $.ajax
            ({
                type: "POST",
                url: "ActivityRegister.aspx/ViewFile1",
                data: "{batchcode:'" + $('#ddlbatch option:selected').val() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d == "success") {
                        getExcelFile(0);
                        $('#wait').hide();
                    }
                    else
                        $('#wait').hide();
//                        jAlert('Error While Generation Report', 'Error Message', function (r) {
//                           
//                        });
                },
                error: function () {
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                    $('#wait').hide();
                }
            });


        }
        function ClearForm() {
            $('#btndownload').attr('disabled', 'disabled');
            $('#btnview').attr('disabled', 'disabled');
            $('#btnsubmit').attr('disabled', null);
            $('#ddlbatch').val("0");
            fngetbatchcode("4");
            $('#ddlclass').get(0).options.length = 0;
            $('#ddlclass').get(0).options[0] = new Option("Select", "0");
            $('#ddldivision').val("0");
            deleteRow('autocompleteTable');
            $('#ddlbatch').focus();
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
            var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=StudentSkillsReport.xls'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
            frameWindow.document.open();
            frameWindow.document.write(content);
            frameWindow.document.close();
        }
                  
</script>

    <input type="hidden" id="hiddenbatchid" enableviewstate="true" />
 <%--   <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
         Reports >> Student Skills Report </span>--%>
  <%--  <div class="header" style="padding-left:38%;background-color:#060613">
    </div>--%>
    <div class="form">
        <table class="data-table" width="100%" id="table1">
            <tr>
                <td class="Label" align="right" style="width:50%;">
                    Section&nbsp;&nbsp;
                </td>
                <td colspan="1" style="width:50%;">
                    <select id="ddlbatch" style="width: 140px;">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" colspan="1">
                    <select id="ddlclass" style="width: 140px;">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                    <select id="ddldivision" style="width: 140px;">
                        <option>Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td colspan="2" style="height: 10px;">
                </td>
            </tr>
            <tr>
                <td colspan="2" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
                    <input class="button" id="btnview" value="Display" type="button" disabled="disabled"   onclick="ShowmodaldialogueBox();" />
                    <input class="button" id="btndownload" value="Excel" type="button" onclick="fndownload();"  disabled="disabled" />
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="ClearForm();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
            <tr>
                <td colspan="2">
                </td>
            </tr>
        </table>
        <div id="name" >
            <table id="autocompleteTable" align="center" style="width: 80%;" class="data-table">
                <tr>
                   
                <td style="width: 8%;color:#2A11CB ;" align="center">
                <b>Sr No</b>
                </td>
                    <td align="left" style="color:#2A11CB ;">
                        <b>Student Name</b>
                    </td>
                     <%--<td align="left" style="color:#2A11CB ;width: 10%;">
                        <b>Student Code</b>
                    </td>--%>
                    <td align="left" style="color:#2A11CB ;">
                    <b>Standard/Div</b>
                    </td>
                     <td align="left" style="color:#2A11CB ;width: 10%;">
                        <b>Roll No</b>
                    </td>
                    
                    <td align="left" style="color:#2A11CB ;">
                       <b> Activity</b>
                    </td>
                    <td align="left" style="color:#2A11CB ;">
                       <b> Contact No</b>
                    </td>
                </tr>
            </table>
        </div>
    </div>
      <div align="center" id="wait" style="display: none;"> 
           <div id="ChaleKy" style="width: 100vw;height: 100vh;position: fixed;top: 0px;left: 0px;z-index: 1000;display: flex;justify-content: center;align-items: center;background-color: rgba(0, 0, 0, 0.5);">
        <img src="../img/loader.gif" style="width: 80px; height: 80px;"></div>  
        </div>
</asp:Content>
