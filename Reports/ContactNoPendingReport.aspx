<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="ContactNoPendingReport.aspx.cs" Inherits="Reports_ContactNoPendingReport"
     %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script src="../Javascript/json2.js" type="text/javascript"></script>

    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>

    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>

    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>

    <%--<script type="text/javascript" src="../Javascript/dateInputmask.js"></script>--%>
<script src="../fancyapps/lib/jquery.mousewheel-3.0.6.pack.js" type="text/javascript"></script>
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5"
        media="screen" />

    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>

    <style type="text/css">
      .fancybox-custom .fancybox-skin
      {
         -box-shadow: 0 0 50px #222;
      }
      a
      {
      	  color :#E8FAFA;
      }
      a:hover 
      {
      	color:#ABD5DA;
      	text-decoration:none;
      }
    </style>
    <script type="text/javascript" language="javascript">
    $(document).ready(function() 
	{
		$('#wait').hide();
		$('#btnaddmobile').hide();
		$('#btnaddemail').hide();
		$('#ddlbatch').val("0");
		fngetbatchcode("4");
		$('#ddlbatch').bind('change', function() 
		{
			deleteRow('ContactDetailsTable');
			if ($(this).val() != "0") 
			{
				fngetStandard($('#ddlbatch option:selected').text());
			}
});

$('#ddlclass').bind('change', function () {

    if ($(this).val() != "0") {
        fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
    }
});
		$('#chkselectall').bind('change', function(e) 
		{
			var a;
			var cnt = $('input[class="checkbox1"]:checked').length;
			if ($("#chkselectall").is(':checked')) 
				$('input[class="checkbox1"]').attr("checked", "checked");
			else 
				$('input[class="checkbox1"]').attr("checked", false);
		});
		$('#txtstudentcode').bind('keyup', function(e) {
			if ($('#txtstudentcode')[0].value != "") {
				if ($('#txtstudentcode')[0].value.length >= 1) {
					fngetStudentCode($('#txtstudentcode'));
				}
			}
		});
		$('#ddlbatch').focus();
	});
	function fngetStudentCode(control) {
		$.ajax({
			type: "POST",
			url: "ContactNoPendingReport.aspx/GetStudentCodeAutocomplete",
			data: "{name:'" + $(control)[0].value + "'}",
			contentType: "application/json; charset=utf-8",
			dataType: "json",
			success: function(msg) 
			{
				$(control).autocomplete
				({
					source: msg.d,
					select: function(event, ui) {
						var loc_array = ui.item.value.split('|');
						$(control)[0].value = LTrim(RTrim(loc_array[4]));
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
	function GetStudentDetail() {
	    debugger;
		$('#wait').show();
		var studentm = 0;
		var fatherm = 0;
		var motherm = 0;
		var studentemail = 0;
		var totalCheckboxes = $('input[name=contact]:checked').length;
		if (parseInt(totalCheckboxes) == 0) {
			$('#wait').hide();
			jAlert('Please Select Contacts ', 'Information Message', function(r) {
				$("#chkstudent").focus();
			});
			return;
		}
		if ($("#chkstudent").prop("checked"))
			studentm = 1;
		if ($("#chkfather").prop("checked"))
			fatherm = 1;
		if ($("#chkmother").prop("checked"))
			motherm = 1;
		if ($("#chkemail").prop("checked"))
			studentemail = 1;
		var batchid=0;
		if($('#ddlbatch option:selected').val().toLowerCase()=="yyy")
			batchid=0;
		else
			batchid=$('#ddlbatch option:selected').val();
		$.ajax({
			type: "POST",
			url: "ContactNoPendingReport.aspx/GetStudents",
			data: "{batchcode:'" + $('#ddlbatch option:selected').text() + "',studentcode:'" + $("#txtstudentcode")[0].value + "',batchid:'"
			+ batchid + "',studentm:'" + studentm + "',fatherm:'" + fatherm + "',motherm:'" + motherm + "',studentemail:'" + studentemail + "',standard: '" + $('#ddlclass option:selected')[0].text + "' , division:'" + $('#ddldivision option:selected').text() + "'}",
			contentType: "application/json; charset=utf-8",
			dataType: "json",
			success: function(msg) 
			{
				if (msg.d.length > 0 && msg.d[0] != "") {
					addTableRowwithvalue($("#ContactDetailsTable"), msg);
					$('#wait').hide();
					$('#btnsubmit').prop('disabled', true);
					$('#btnview').prop('disabled', null);
					$('#btndownload').prop('disabled', null);
				}
				else {
					jAlert('Record Not Found', 'Information Message', function (r) {
                        $('#wait').hide();
                    });
                   
                }
			},
			error: function(msg) 
			{
				$('#wait').hide();
				jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
				});
				return;
			}
		});
	}
	function addTableRowwithvalue(jQtable, msg) 
	{
		$('#wait').hide();
		$('#btnaddmobile').css('display', 'inline');
		$('#btnaddemail').css('display', 'inline');
		var studentm = 0;
		var fatherm = 0;
		var motherm = 0;
		var studentemail = 0;
		deleteRow('ContactDetailsTable');
		if ($("#chkstudent").prop("checked"))
			studentm = 1;
		else
			$('#studentmobile').hide();
		if ($("#chkfather").prop("checked"))
			fatherm = 1;
		else
			$('#fathermobile').hide();
		if ($("#chkmother").prop("checked"))
			motherm = 1;
		else
			$('#mothermobile').hide();
		if ($("#chkemail").prop("checked"))
			studentemail = 1;
		else
			$('#studentemail').hide();
		jQtable.each(function () 
		{
			var $table = $(this);
			var n = $('tr:last td', this).length + 1;
			for (var z = 0; z < msg.d.length; z++) 
			{
				var data = msg.d[z].split("|");
				var tds;
				if (((z + 1) % 2) === 0)
					tds = "<tr class='odd'>";
				else
					tds = "<tr class='even'>";
				for (var i = 0; i < n; i++) 
				{
					switch (i) {
						case 0:
							tds += "<td style='width:5%;'align='center'>";
							tds += "<input type='checkbox'  class='checkbox1' name=checkbox" + z + " id='chk_" + z + "' value='' /> ";
							tds += "<input type='hidden' id='hiddenphn_" + z + "' value='" + data[7] + "' enableviewstate='true' />"
							tds += "<input type='hidden' id='hiddeemail_" + z + "' value='" + data[9] + "' enableviewstate='true' />"
							tds += "</td>";
							tds += "<td style='width:5%;'align='center' >";
							tds += (z + 1);
							tds += "</td>";
							break;
//					
						case 1:
						    tds += "<td style='width:20%;'align='left' >";
							tds += data[1];
							tds += "</td>";
							break;
						case 2:
						    tds += "<td style='width:5%;'align='left' >";
							tds += data[3];
							tds += "</td>";
							break;
						case 3:
							var a = z + 1;
							tds += "<td style='width:5%;'align='center' >";
							tds += data[4];
							tds += "</td>";
							break;
//					
						case 4:
							if (fatherm == 1) {
							    tds += "<td style='width:8%;'align='center';'>";
								var fatherno = LTrim(RTrim(data[5])) == "" || LTrim(RTrim(data[6])) == "0" ? "" : LTrim(RTrim(data[6]));
								tds += fatherno;
								tds += "</td>";
							}
							break;
						case 5:
							if (motherm == 1) {
							    tds += "<td style='width:8%;'align='center';'>";
								var motherno = LTrim(RTrim(data[7])) == "" || LTrim(RTrim(data[7])) == "0" ? "" : LTrim(RTrim(data[7]));
								tds += motherno;
								tds += "</td>";
							}
				break;
case 6:
    if (motherm == 1) {
        tds += "<td style='width:8%;'align='center';'>";
        var motherno = LTrim(RTrim(data[7])) == "" || LTrim(RTrim(data[7])) == "0" ? "" : LTrim(RTrim(data[7]));
        tds += motherno;
        tds += "</td>";
    }
    break;
						case 7:
							if (studentemail == 1) {
							    tds += "<td style='width:14%;'align='center';'>";
								tds += data[8];
								tds += "</td>";
							}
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
			}
		});
		$('#ContactDetailsTable input:text').each(function (index) {
			var textbox = $(this)[0];
		});
	}
	function deleteRow(tableID) 
	{
		try {
			var table = document.getElementById(tableID);
			var rowCount = table.rows.length;

			for (var i = 1; i < rowCount; i++) {
				var row = table.rows[i];
				table.deleteRow(i);
				rowCount--;
				i--;
			}
		} catch (e) {
			alert(e);
		}
	}
	function fnclearform() 
	{
		$('#wait').hide();
		$('#btnsubmit').prop('disabled',false);
		$('#ddlbatch').val("0");
		fngetbatchcode("4");
		$('#chkselectall').bind('change', function(e) 
		{
			var a;
			var cnt = $('input[class="checkbox1"]:checked').length;
			if ($("#chkselectall").is(':checked')) 
				$('input[class="checkbox1"]').attr("checked", "checked");
			else 
				$('input[class="checkbox1"]').attr("checked", false);
		});
		$('#chkselectall1').bind('change', function(e) 
		{
			var a;
			var cnt = $('input[class="checkbox1"]:checked').length;
			if ($("#chkselectall").is(':checked')) 
				$('input[class="checkbox1"]').attr("checked", "checked");
			else 
				$('input[class="checkbox1"]').attr("checked", false);
		});
		$('#chkselectall2').bind('change', function(e) 
		{
			var a;
			var cnt = $('input[class="checkbox1"]:checked').length;
			if ($("#chkselectall").is(':checked')) 
				$('input[class="checkbox1"]').attr("checked", "checked");
			else 
				$('input[class="checkbox1"]').attr("checked", false);
		});
		$('#chkselectall3').bind('change', function(e) 
		{
			var a;
			var cnt = $('input[class="checkbox1"]:checked').length;
			if ($("#chkselectall").is(':checked')) 
				$('input[class="checkbox1"]').attr("checked", "checked");
			else 
				$('input[class="checkbox1"]').attr("checked", false);
		});
		$('#txtstudentcode')[0].value = "YYY";
		$('#chkstudent').prop('checked', false);
		$('#chkfather').prop('checked', false);
		$('#chkmother').prop('checked', false);
		$('#chkemail').prop('checked', false);
		$('#btnaddmobile').hide();
		$('#btnaddemail').hide();
		$('#studentmobile').show();
		$('#fathermobile').show();
		$('#mothermobile').show();
		$('#studentemail').show();
		deleteRow('ContactDetailsTable');
}
	function addmobile(tableID, isCheck) 
	{
		try 
		{
			var table = document.getElementById(tableID);
			var rowCount = table.rows.length;
			var phn = "";
			for (var i = 1; i < rowCount; i++) 
			{
				var row = table.rows[i];
				if (isCheck == 1) {
					var chkbox = row.cells[0].childNodes[0];
					if (null != chkbox && true == chkbox.checked) 
					{
						var array = chkbox.id.split("_");
						var phnid = "#hiddenphn_" + array[1];
						var phoneno = $(phnid)[0].value;
						if (phn == "")
							phn = phoneno;
						else {
							if (phoneno != "0")
								phn = phn + "," + phoneno;
						}
					}
				}
			}
			if (phn == "" || phn == "0") {
				jAlert('PLEASE SELECT STUDENT', 'ERROR MESSAGE', function(r) {
				});
			}
			else {
				$.ajax({
					type: "POST",
					url: "ContactNoDetailsReport.aspx/addTOSessionMobile",
					data: "{data:'" + phn + "'}", //"{batchid:'" + $('#hiddenBatchID')[0].value + "',semester:'" + $('#ddlsemester option:selected').val() + "'}",
					contentType: "application/json; charset=utf-8",
					dataType: "json",
					success: function(msg) 
					{
						if (msg.d[0] == "100")
							jAlert('Please select valid Phone no.', 'Information message', function(r) {
							});
						else
							fnGetPage();
					},
					error: function() {
						jAlert('Loading Error', 'Error Message', function(r) {
						});
					}
				});
			}

		} catch (e) {
			alert(e);
		}
	}
	function fnGetPage() 
	{
		myfunction($("#myfancy"));
	}
	function myfunction(me) 
	{
		$(me).fancybox({
			'autoScale': false,
			'width': '1000',
			'transitionIn': 'elastic',
			'transitionOut': 'elastic',
			'speedIn': 500,
			'speedOut': 300,
			'autoDimensions': true,
			'centerOnScroll': true // remove the trailing comma!!
		}).click();
	}
	function addemail(tableID, isCheck) 
	{
		try 
		{
			var table = document.getElementById(tableID);
			var rowCount = table.rows.length;
			var email = "";
			for (var i = 1; i < rowCount; i++) {
				var row = table.rows[i];
				if (isCheck == 1) {
					var chkbox = row.cells[0].childNodes[0];
					if (null != chkbox && true == chkbox.checked) {
						var array = chkbox.id.split("_");
						var eid = "#hiddeemail_" + array[1];
						var eno = $(eid)[0].value;
						if (eno.length > 5) {
							if (email == "")
								email = eno;
							else {
								email = email + "," + eno;
							}
						}
					}
				}
			}
			email = LTrim(RTrim(email));
			if (email == "" || email == "0") {
				jAlert('PLEASE SELECT STUDENT', 'ERROR MESSAGE', function(r) {
				});
			}
			else {
				$.ajax({
					type: "POST",
					url: "ContactNoDetailsReport.aspx/addTOSession",
					data: "{data:'" + email + "'}", //"{batchid:'" + $('#hiddenBatchID')[0].value + "',semester:'" + $('#ddlsemester option:selected').val() + "'}",
					contentType: "application/json; charset=utf-8",
					dataType: "json",
					success: function(msg) 
					{
						if (msg.d[0] == "100") {
							jAlert('PLEASE SELECT VALID EMAIL', 'ERROR MESSAGE', function(r) {
							});
						}
						else
							fnGetMailPage();
					},
					error: function() {
						jAlert('Loading Error', 'Error Message', function(r) {
						});
					}
				});

			}
		} catch (e) {
			alert(e);
		}
		function fnGetMailPage() 
		{
			myfunction($("#myfancymail"));
		}
}



function ShowmodaldialogueBox() {
    $('#wait').show();
    $.ajax({
        type: "POST",
        url: "ContactNoPendingReport.aspx/ViewFile",
        contentType: "application/json;charset=utf-8",
        dataType: "json",
        success: function () {
            window.open('../reports/ReportViewer.aspx?FileName=ContactNoPendingReportnew.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
            $('#wait').hide();
        },
        error: function () {
            // alert(msg.d);
            $('#btndownload').attr('disabled', 'disabled');
            $('#btnview').attr('disabled', 'disabled');
            $('#wait').hide();
        }
    });
}


function fngetexcel() {
    debugger;

    window.location = 'ContactNoPendingReport.aspx?Heading=Contact No Pending Report&Name=Contact No Pending Report';

}   



    </script>
        <a data-fancybox-type="iframe" id="myfancy" class="fancybox" style="display: none;"
        href="../SMS/Single_SMS.aspx"></a>
        <a id="myfancymail" style="display: none;" href="../SMS/Single_MAIL.aspx">
        </a>
    <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
    <input type="hidden" id="hiddenSubjectCode" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
         Reports >> Contact Number Details Pending </span>
       
    <div class="header"  style="padding-left:0%;height: 30px;">
    <center>
        <a href="ContactNoDetailsReport.aspx">
            <input type="radio" value="1" id="rbtdetails" class="inputRadio" name="menu" onclick="window.open('ContactNoDetailsReport.aspx','_self');" />&nbsp;&nbsp;DETAILS</a>
        <a href="ContactNoPendingReport.aspx">
            <input type="radio" value="2" id="rbtpending" checked="checked"  class="inputRadio" name="menu" onclick="window.open('ContactNoPendingReport.aspx','_self');" />&nbsp;&nbsp;PENDING</a>
  </center>
  </div>
     <div class="form">
        <table class="data-table" id="table1">
           <%-- <tr>
                <td class="Label" align="right" style="width: 45%;">
                    Date&nbsp;&nbsp;
                </td>
                <td align="left" colspan="2">
                    <input id="txtdate" onfocus="DoFocus(this);" class="inputText" readonly />
                </td>
            </tr>--%>
            <tr>
                <td class="Label" align="right" style="width: 35%;">
                    Section&nbsp;&nbsp;
                </td>
                <td class="Label" style="width: 15%;" colspan="1">
                    <select id="ddlbatch" style="width: 150px;">
                        <option value="0">YYY</option>
                    </select>
                </td>
                <%--<td class="Label" id="txtbatchfor">
                </td>--%>
                <td align="left" style="color: red; display:none;">
                    SELECT &nbsp;&nbsp;YYY&nbsp;&nbsp; FOR&nbsp;&nbsp;ALL&nbsp;&nbsp;SECTION
                </td>
           <%-- </tr>
            <tr>--%>
                <td class="Label" align="right" style="width: 15%;">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" colspan="1" style="width: 35%;">
                    <select id="ddlclass" style="width: 150px;">
                        <option value="0">YYY</option>
                    </select>
                </td>
            </tr>


             <tr>
                <td class="Label" align="right" style="width: 35%;">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" colspan="1">
                    <select id="ddldivision" style="width: 150px;">
                        <option value="0">YYY</option>
                    </select>
                </td>
           <%-- </tr>
            <tr>--%>
                <td class="Label" align="right">
                    Student Code&nbsp;&nbsp;
                </td>
                <td class="Label" style="width: 10%;">
                    <input id="txtstudentcode" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        value="YYY" />
                </td>
                <%--<td>
                    &nbsp;
                </td>--%>
                <td align="left" style="color: red; display:none;">
                    SELECT &nbsp;&nbsp;YYY&nbsp;&nbsp; FOR&nbsp;&nbsp;ALL&nbsp;&nbsp;STUDENT
                </td>
            </tr>

            
            <tr>
                <td class="Label" align="center" colspan="4">
                    <%--<input id="chkstudent" name="contact" value="1" type="checkbox" />&nbsp;Student
                    Mobile&nbsp;&nbsp;&nbsp;--%>
                    <input id="chkfather" name="contact" value="2" type="checkbox" checked="checked" />&nbsp;&nbsp;Student
                    Mobile&nbsp;&nbsp;
                    <input id="chkmother" name="contact" value="3" type="checkbox"  checked="checked" />&nbsp;
                    Mother
                    Mobile&nbsp;&nbsp;&nbsp;
                    <input id="chkemail" name="contact" value="4" type="checkbox"  checked="checked" />&nbsp;Student Address&nbsp;&nbsp;&nbsp;
                </td>
            </tr>
            <tr>
                <td colspan="4" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="GetStudentDetail();" />
                    <asp:Button ID="Button1" class="button" runat="server" style="display:none;" Text="Download" OnClick="Button1_Click" BackColor="#FF9900" />

                      <input class="button" id="btnview" value="Display" type="button" disabled="disabled" style=" display:none;"  onclick="ShowmodaldialogueBox();" />
                    <input class="button" id="btndownload" value="Excel" type="button" onclick="fngetexcel();"  disabled="disabled" />

                    <input class="button" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
        <table class="data-table" id="ContactDetailsTable" style="width:100%">
            <tr>
             <td style="width: 1%;">
                        <input id="chkselectall" type="checkbox" />
                    </td>
                <td class="Label" id="tdSr" align="center" style="width: 5%; color:#2A11CB ;     font-weight: bold;">
                    Sr No
                </td>
                <%--<td class="Label" id="tdbatch">
                    Batch Code
                </td>--%>
                <%--<td class="Label" style="width: 5%;">
                    Student Code
                </td>--%>
                <td class="Label" align="left" style="width: 20%;color:#2A11CB ;     font-weight: bold;">
                    Student Name
                </td>
                <td class="Label" align="left" style="width: 5%;color:#2A11CB ;     font-weight: bold;">
                    Standard/Div
                </td>
                <td class="Label" align="center" style="width: 5%;color:#2A11CB ;     font-weight: bold;">
                    Roll No
                </td>
               <%-- <td class="Label" id="studentmobile"  style="width: 8%;">
                    Student Mob. No.
                </td>--%>
                <td class="Label" id="fathermobile" align="center" style="width: 10%;color:#2A11CB ;     font-weight: bold;">
                    Student Mobile
                </td>
                <td class="Label" id="mothermobile" align="center" style="width: 10%;color:#2A11CB ;     font-weight: bold;">
                    Mother Mobile
                </td>
                 <td class="Label" id="Td1" align="center" style="width: 10%;color:#2A11CB ;     font-weight: bold;">
                    Father Mobile
                    </td>
                <td class="Label" id="studentemail" align="center" style="width: 14%;color:#2A11CB ;     font-weight: bold;">
                    Student Address
                </td>
            </tr>
        </table>
    </div>
    <div style="float: left; margin-top: -5px; margin-left: 30px; width: 100%; z-index: 9; display:none;">
        <table style="width: 100%;">
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                    <input class="button" style="display: none;" id="btnaddmobile" value="SEND SMS" type="button"
                        onclick="addmobile('ContactDetailsTable',1);" />
                </td>&nbsp;
                <td>&nbsp;
                    <input class="button" style="display: none;" id="btnaddemail" value="SEND E-MAIL"
                        type="button" onclick="addemail('autocompleteTable',1);" />
                </td>
            </tr>
        </table>
    </div>
    <div align="center" id="wait" style="display: none;"> 
           <div id="ChaleKy" style="width: 100vw;height: 100vh;position: fixed;top: 0px;left: 0px;z-index: 1000;display: flex;justify-content: center;align-items: center;background-color: rgba(0, 0, 0, 0.5);">
        <img src="../img/loader.gif" style="width: 80px; height: 80px;"></div>  
        </div>
    <%--<a href="#" class="back-to-top">Back to Top</a>--%>
</asp:Content>
