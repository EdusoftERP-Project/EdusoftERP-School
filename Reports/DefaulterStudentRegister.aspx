<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="DefaulterStudentRegister.aspx.cs" Inherits="Reports_FeePendingRegister"  %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript" src="../Javascript/jquery.dataTables.min.js"></script>
    <script type="text/javascript">
        $(document).ready(function()
        {
         
            array = new Array("A", "B", "C", "D");
            autocomplete($('#txtdivision'), array);
            $('#txtbatchno').bind('keyup', function(e) {
                if ($('#txtbatchno')[0].value.length > 1) {
                    if ($('#txtbatchno')[0].value != "") {
                        fngetBatchCodeOnKeyPress($('#txtbatchno')[0].value);
                    }
                }
            });
            $('#ddldivision').get(0).options.length=0
            $('#ddldivision').get(0).options[0] = new Option("Select", "0");
            $('#ddlclass').bind("change", function() {
                if ($(this).val() != "0") {
                    fngetDivison($('#txtbatchno')[0].value, $('#ddlclass option:selected')[0].text);
                }
            });
            $('#txtstudent').bind('keyup', function(e) {
                if($('#txtstudent')[0].value!=""){
                   if($('#txtstudent')[0].value.length  >=1 ){
                        fngetStudentCode($('#txtstudent'));
                    }    
                }
            });
            
            $("#txtbatchno").focus();
        });

        function fngetBatchCodeOnKeyPress(control) 
		{
            if (control != "") 
			{
                $.ajax
                ({
                    type: "POST",
                    url: "../MasterPage/Default.aspx/GetBatchCodeOnKeyEnter",
                    data: "{BatchCode:'" + control + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function(msg) {
                        $('#txtbatchno').autocomplete
                        ({
                            source: msg.d,
                            selectFirst: true,
                            select: function(event, ui) {
                                var loc_array = ui.item.value.split('|');
                                $('#txtbatchno')[0].value = LTrim(RTrim(loc_array[1]));
                                fngetStandard($('#txtbatchno')[0].value);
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
        function fngetStudentCode(control) 
        {
            $.ajax
			({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetStudentCode_Newwithstudencode",
                data: "{isCondition:4,surname:'"+$(control)[0].value+"'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    $(control).autocomplete
                    ({
                        source: msg.d,
                        select: function(event, ui) {
                            var loc_array = ui.item.value.split('|');

                            $(control)[0].value = LTrim(RTrim(loc_array[5]));
                            return false;
                        }
                    });
                },
                error: function(msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
                    });
                    return;
                }
            });
        }
        function ClearForm() 
		{
            $('#ddldivision').val("0");
            $('#txtstudent')[0].value = "YYY";
            $('#txtbatchno')[0].value = "YYY";
            deleteRow('autocompleteTable');
            $('#btndownload').attr('disabled', 'disabled');
            $('#btnview').attr('disabled', 'disabled');
            $('#txtbatchno').focus();
            $('#ddlclass').get(0).options.length=0
            $('#ddlclass').get(0).options[0] = new Option("Select", "0");            
        }
        function ShowmodaldialogueBox() 
        {
           $.ajax
		   ({
                type: "POST",
                url: "DefaulterStudentRegister.aspx/ViewFile",
                data:"{}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function() 
                {
                    window.open('../reports/ReportViewer.aspx?FileName=Termfeeregister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                },
                error: function() 
                {
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }
        function fngetdata() 
        {
            deleteRow('autocompleteTable');
            $.ajax
			({
                type: "POST",
                data: "{student:'" + $('#txtstudent')[0].value + "',batchcode:'" + $('#txtbatchno')[0].value + "',Class_Id:'"+$('#ddlclass option:selected').val()+"',division:'"+$('#ddldivision option:selected').text()+"'}",
                url: "DefaulterStudentRegister.aspx/GetFeeReceipt",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    
                    if (msg != "null" && msg != null) 
					{
                        if (msg.d != "null" && msg.d != null) 
						{
                            if (msg.d.length > 0) 
                            {                     
                                $('#txtTotalstudent')[0].value=msg.d.length;          
                                addTableRow('#autocompleteTable',msg);                               
                                $('#btndownload').attr('disabled', null);
                                $('#btnview').attr('disabled', null);
                                
                            } 
                            else 
                            {
                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                                jAlert('Record not found.', 'Information Message', function(r) 
                                {
                                    $('#txtbatchno').focus();
                                });
                            }
                        }

                    }
                },
                error: function(msg) 
                {
                    alert(msg.d);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }
        //add /del col in table
        function addTableRow(jQtable, msg) 
		{
			var table = document.getElementById(jQtable.replace('#', ''));
			jQtable = $(jQtable);
				
			for(var z=0;z< msg.d.length;z++)
			{   
				var count = table.rows.length;
				jQtable.each(function() 
				{
					var $table = $(this);
					// Number of td's in the last table row    
						 
					var n = $('tr:last td', this).length + 1;
					var tds;
					if (((count) % 2) === 0)
						tds = "<tr class='odd'>";
					else
						tds = "<tr class='even'>";
					 
						for (var i = 0; i < n; i++) 
						{
							   switch (i) 
								{
									case 0:
										tds += "<td style='width:5%;'align='center'>";
										tds += count;
										tds += "</td>";
										break;
									case 1:
										tds += "<td style='width:5%;'align='center' >";
										tds += msg.d[z].BatchCode1;
										tds += "</td>";
										break;                                
									case 2:
										tds += "<td style='width:5%;'align='left' >";
										tds += msg.d[z].RollNumber1;
										tds += "</td>";
										break;
									 case 3:
										tds += "<td style='width:5%;' >";
										tds += msg.d[z].GRNumber1;
										tds += "</td>";
										break;    
									case 4:
										tds += "<td style='width:5%;'align='center' >";
										tds += msg.d[z].StudentCode1;
										tds += "</td>";
										break;                                
									case 5:
										tds += "<td style='width:20%;'align='left' >";
										tds += msg.d[z].Name1;
										tds += "</td>";
										break;
									case 6:
										tds += "<td style='width:5%;'align='center' >";
										tds += msg.d[z].TermFee1;
										tds += "</td>";
										break;  
								}
						}
					tds += '</tr>';
				  
					if ($('tbody', this).length > 0) 
					{
						$('tbody', this).append(tds);
					}
					else {
						$(this).append(tds);
					}
				});
			}
		}
		function deleteRow(tableID) 
        {
            try 
            {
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
        function fndownload() 
        {
            DownloadFile();
        }
        function DownloadFile() 
        {
            $.ajax
            ({
                type: "POST",
                url: "DefaulterStudentRegister.aspx/ViewFile1",
                data: "{}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function(msg) 
                {
                    if (msg.d == "success")
                        getExcelFile(0);
                    else
                        jAlert('Error While Generation Report', 'Error Message', function(r) {
                        });
                },
                error: function() {
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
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
            var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=Termfeeregister.xls'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
            frameWindow.document.open();
            frameWindow.document.write(content);
            frameWindow.document.close();
        }

//        function fnclick(){
//        window.location='Downloadfile.aspx?Name=Pending&month='+$('#ddlmonth option:selected').val()+"&strmonth="+$('#ddlmonth option:selected').text()+"&Heading=Defualter Student List";
//        }
    </script>
    <input type="hidden" id="hiddenterm" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
         Reports >> TERM FEE PENDING REGISTER</span>
    <div class="header" style="padding-left:38%;background-color:#060613">
    </div>
    <div class="form">
        <table class="data-table" width="100%" id="table1">
            <tr>
                <td class="Label" align="right">
                    For Section&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtbatchno" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        value="YYY" style="width: 130px;"/>
                </td>
                <td align="left" colspan="2">
                    <%--<table>
                        <tr>
                            <td class="notes">--%>
                    ENTER &nbsp;&nbsp;YYY&nbsp;&nbsp; FOR&nbsp;&nbsp;ALL&nbsp;&nbsp;SECTION
                    <%-- </td>
                        </tr>
                    </table>--%>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                    <select id="ddlclass" style="width: 130px;">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
            <td class="Label" align="right">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                    <select id="ddldivision" style="width: 130px;">
                        <option>Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    For Student&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtstudent" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        value="YYY" style="width: 130px;"/>
                </td>
                <td align="left" colspan="2">
                    <%-- <table>
                        <tr>
                            <td class="notes">--%>
                    ENTER &nbsp;&nbsp;YYY&nbsp;&nbsp; FOR&nbsp;&nbsp;ALL&nbsp;&nbsp;STUDENT
                    <%-- </td>
                        </tr>
                    </table>--%>
                </td>
            </tr>
           
            <tr>
                <td colspan="4" style="height: 2px;">
                </td>
            </tr>
            <tr>
                
                <td colspan="4" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
                    <input class="button" id="btnview" value="Display File" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />
                    <input class="button" id="btndownload" value="DownLoad File" type="button" onclick="fndownload();"
                        disabled="disabled" />
                    <input class="button" id="btnclear" value="Clear" type="button" onclick="ClearForm();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
            <tr> 
                <td colspan="4" align="right" class="Label">
                Total Student&nbsp;&nbsp;
                 <input id="txtTotalstudent" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        style="width:50px;" disabled="disabled"/>
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="data-table" style="width: 100%;">
            <tr>
                <td style="width: 5%;">
                    Sr No
                </td>
                <td style="width: 10%;">
                    Section
                </td>
                <td style="width: 5%;">
                    RN
                </td>
                <td style="width: 5%;">
                    GR
                </td>
                <td style="width: 5%;">
                    Code
                </td>
                <td style="width: 20%;">
                    Name
                </td>
                <td style="width: 5%;">
                    Term II
                </td>
               
            </tr>
        </table>
    </div>
</asp:Content>
