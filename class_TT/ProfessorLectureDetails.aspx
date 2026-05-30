<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" 
CodeFile="ProfessorLectureDetails.aspx.cs" Inherits="Reports_ProfessorLectureDetails"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

 <style>
        .ui-datepicker
        {
            font-size: 10pt !important;
            border-radius: 0px;
        }
       .ui-corner-all
        {
        	border-radius: 0px;
        	padding:0px;
        	margin:0px;
        }
        a
        {
            color: #E8FAFA;
        }
        a:hover
        {
            color: #ABD5DA;
            text-decoration: none;
        }
        #Radio1
        {
            display:none;
        }
    </style>

    <script language="javascript" type="text/javascript">


        function fnPrint() {
            debugger;
            $.ajax({
                type: "POST",
                url: "ProfessorLectureDetails.aspx/GetPrintData",
                //                data: "{batchid:" + $('#hiddenBatchID')[0].value + ",semester:'" + $('#ddlsemester')[0].value + "'}",
                data: "{professorname:'" + $('#ddlBank option:selected').val() + "',startd:'" + $('#monday').text() + "',endd:'" + $('#satday').text() + "',tus:'" + $('#tueday').text() + "',wed:'" + $('#wedday').text() + "',thr:'" + $('#thuday').text() + "',fry:'" + $('#friday').text() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    window.open('../reports/ReportViewer.aspx?FileName=' + msg.d + '.html&Form=HTML', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                },
                error: function (msg) {
                    jAlert("Error Occured While Printing.Please try again", "Error Message", function (r) {
                    });
                }
            });
        }



        $(function() 
		{
            var startDate;
            var endDate;

            var tuesday;
            var wedsday;
            var thusday;
            var frisday;


            var selectCurrentWeek = function () {
                window.setTimeout(function () {
                    $('#weekpicker').datepicker('widget').find('.ui-datepicker-current-day a').addClass('ui-state-active')
                }, 1);
            }

            $('#weekpicker').datepicker({
                showOtherMonths: true,
                selectOtherMonths: true,
                onSelect: function (dateText, inst) {
                    date = $(this).datepicker('getDate');
                    startDate = new Date(date.getFullYear(), date.getMonth(), date.getDate() - date.getDay());
                    monsday = new Date(date.getFullYear(), date.getMonth(), date.getDate() - date.getDay() + 1);
                    tuesday = new Date(date.getFullYear(), date.getMonth(), date.getDate() - date.getDay() + 2);
                    wedsday = new Date(date.getFullYear(), date.getMonth(), date.getDate() - date.getDay() + 3);
                    thusday = new Date(date.getFullYear(), date.getMonth(), date.getDate() - date.getDay() + 4);
                    frisday = new Date(date.getFullYear(), date.getMonth(), date.getDate() - date.getDay() + 5);
                    endDate = new Date(date.getFullYear(), date.getMonth(), date.getDate() - date.getDay() + 6);
                    var dateFormat = inst.settings.dateFormat || $.datepicker._defaults.dateFormat;
                    $('#weekpicker').val($.datepicker.formatDate(dateFormat, startDate, inst.settings)
                 + ' - ' + $.datepicker.formatDate(dateFormat, endDate, inst.settings));
                    $('#hiddenstartdate')[0].value = $.datepicker.formatDate("yy-mm-dd", startDate, inst.settings);
                    $('#hiddenenddate')[0].value = $.datepicker.formatDate("yy-mm-dd", endDate, inst.settings);
                    dateFormat = "dd/mm/yy"
                    $('#startDate').text($.datepicker.formatDate(dateFormat, startDate, inst.settings));
                    $('#endDate').text($.datepicker.formatDate(dateFormat, endDate, inst.settings));
                    $('#monday').text($.datepicker.formatDate(dateFormat, monsday, inst.settings));
                    $('#tueday').text($.datepicker.formatDate(dateFormat, tuesday, inst.settings));
                    $('#wedday').text($.datepicker.formatDate(dateFormat, wedsday, inst.settings));
                    $('#thuday').text($.datepicker.formatDate(dateFormat, thusday, inst.settings));
                    $('#friday').text($.datepicker.formatDate(dateFormat, frisday, inst.settings));
                    $('#satday').text($.datepicker.formatDate(dateFormat, endDate, inst.settings));
                    selectCurrentWeek();
                },
                beforeShow: function () {
                    selectCurrentWeek();
                },
                beforeShowDay: function (date) {
                    var cssClass = '';
                    if (date >= startDate && date <= endDate)
                        cssClass = 'ui-datepicker-current-day';
                    return [true, cssClass];
                },
                onChangeMonthYear: function (year, month, inst) {
                    selectCurrentWeek();
                }
            }).datepicker('widget').addClass('ui-weekpicker');

            $('.ui-weekpicker .ui-datepicker-calendar tr').live('mousemove', function () { $(this).find('td a').addClass('ui-state-hover'); });
            $('.ui-weekpicker .ui-datepicker-calendar tr').live('mouseleave', function () { $(this).find('td a').removeClass('ui-state-hover'); });
        });

        $(document).ready(function() 
		{
//            $('#txtprofessorname').focus();
//            $('#txtprofessorname').bind('keydown', function(e) {
//                if ($('#txtprofessorname')[0].value != "") {
//                    fnGetExistingDetailsprofessor();
//                }
//            });

        });

//	function fnGetExistingDetailsprofessor() 
//	{
//		if ($('#txtprofessorname')[0].value == "") {
//			jAlert('Please enter value', 'Information Message', function(r) {
//				$('#txtprofessorname').focus();
//			});
//			return;
//		}
//		$.ajax
//		({
//			type: "POST",
//			url: "ProfessorLectureDetails.aspx/GetExistingProfessorDetails",
//			data: "{Professor_Name:'" + $('#txtprofessorname')[0].value + "'}",
//			contentType: "application/json; charset=utf-8",
//			dataType: "json",
//			success: function(msg) 
//			{
//				if (msg.d.length > 0) {
//					$('#txtprofessorname').autocomplete
//					({
//						source: msg.d,
//						select: function(event, ui) 
//						{
//							var loc_array = ui.item.value.split('|');
//							$('#txtprofessorname')[0].value = LTrim(RTrim(loc_array[1]));
//							$('#hiddenProfessorId')[0].value = LTrim(RTrim(loc_array[0]));
//							return false;
//						}
//					});
//				}
//			},
//			error: function() {
//				jAlert('Loading Error', 'Error Message', function(r) { $('#txtprofessorname').focus(); });
//			}
//		});
//	}
	function fnGetExistingDetails() 
    {
        $('#btnsubmit1').attr('disabled', false);
//		if ($('#txtprofessorname')[0].value == "") {
//			jAlert('Enter Professor Name', 'Information Message', function(r) {
//				$('#txtprofessorname').focus();
//			});
//}

          if ($('#ddlBank option:selected').val() == "0") {
             jAlert('Please enter teacher name', 'Information Message', function (r) {
                $('#ddlBank').focus();
                });
               return;
                }

		else if ($('#weekpicker')[0].value == "") {
			jAlert('Select Week', 'Information Message', function(r) {
				$('#weekpicker').focus();
			});
		}
		else {
			$.ajax({
				type: "POST",
				url: "ProfessorLectureDetails.aspx/GetExistingTimeTableDetails",
				data: "{professorname:'" + $('#ddlBank option:selected').val() + "',startd:'" + $('#monday').text() + "',endd:'" + $('#satday').text() + "',tus:'" + $('#tueday').text() + "',wed:'" + $('#wedday').text() + "',thr:'" + $('#thuday').text() + "',fry:'" + $('#friday').text() + "'}",
				contentType: "application/json; charset=utf-8",
				dataType: "json",
				success: function(msg) 
				{
					if (msg.d.length > 0) {
						del('TimeTable');
						addTableRowwithvalue('#TimeTable', msg);
					} else {
						del('TimeTable');
						jAlert('Record not found', 'Information Message', function(r) { $('#txtgroupname').focus(); });


					}
				},
				error: function() {
					jAlert('Loading Error', 'Error Message', function(r) { del('TimeTable'); $('#txtgroupname').focus(); });
				}
			});

		}
}


function GetBankList() {
    $.ajax({
        type: "POST",
        data: "{}",
        url: "ProfessorLectureDetails.aspx/GetBankList",
        contentType: "application/json;charset=utf-8",
        dataType: "json",
        success: function (msg) {
            debugger;
            $("#ddlBank").empty();
            $("#ddlBank").append("<option value='0'>--SELECT--</option>");
            $.each(JSON.parse(msg.d), function (index, obj) {
                $("#ddlBank").append("<option value='" + obj.Staff_ID + "'>" + obj.Name + "</option>");

            });

        },
        error: function (msg) {
            jAlert('Bank cannot be added. Try again.', 'Error Message', function (r) {
            });
        }
    });
} 


	function del(tableID) 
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
		catch (e) 
		{
			alert(e);
		}
	}
	function addTableRowwithvalue(jQtable, msg) 
	{
		$("btnview").attr("disable", "");
		del('TimeTable');
		var table = document.getElementById(jQtable.replace('#', ''));
		jQtable = $(jQtable);
		for (var z = 0; z < msg.d.length; z++) 
		{
			var count = table.rows.length + 1;
			jQtable.each(function() 
			{
				var $table = $(this);
				// Number of td's in the last table row         
				var n = $('tr:last td', this).length + 1;
				var tds;
				if (((count) % 2) === 0)
					tds = "<tr class='odd1'>";
				else
					tds = "<tr class='even1'>";
				for (var i = 1; i < n; i++) {
					switch (i) {
						case 1:
							tds += "<td style=' width:9%;'align='center'>";
							tds += "<input type='text' Style='width:70px' id='txtstarttime_" + count + "' value='" + msg.d[z].StartTime + "' readonly>";
							tds += "<br/>";
							tds += "<input type='text' Style='width:70px' id='txtendtime_" + count + "' value='" + msg.d[z].EndTime + "' readonly>";
							tds += "</td>";
							break;
						case 2:
							tds += "<td style='width:10%;' align='left' >";
							var professor = "";
							var loc_array = msg.d[z].Monday.split('|');
							if (loc_array == "") {
								loc_array[0] = "";
								loc_array[2] = " ";
							}
							if (loc_array[2] != " " || loc_array[2] != " ") {
								professor = "(" + loc_array[2] + ")";
							}
							tds += "<div style='background-color:Transparent;text-decoration:none;  height:70px;color:#000000;text-align:center;Font-size:12px;font-family: Verdana;'>" + loc_array[0] + "\n " + professor + "</div>";
							tds += "</td>";
							break;
						case 3:
							tds += "<td style='width:10%;'align='left' >";
							var professor = "";
							var loc_array = msg.d[z].Tuesday.split('|');
							if (loc_array == "") {
								loc_array[0] = "";
								loc_array[2] = " ";
							}
							if (loc_array[2] != " " || loc_array[2] != " ") {
								professor = "(" + loc_array[2] + ")";
							}
							tds += "<div style='background-color:Transparent; height:70px;color:#000000;text-align:center;text-decoration:none;font-family: Verdana;Font-size:12px'>" + loc_array[0] + "\n " + professor + "</div>";
							tds += "</td>";
							break;
						case 4:
							tds += "<td style='width:10%;'align='left' >";
							var professor = "";
							if (loc_array == "") {
								loc_array[0] = "";
								loc_array[2] = " ";
							}
							var loc_array = msg.d[z].Wednesday.split('|');
							if (loc_array == "") {
								loc_array[0] = "";
								loc_array[2] = " ";
							}
							if (loc_array[2] != " " || loc_array[2] != " ") {
								professor = "(" + loc_array[2] + ")";
							}
							tds += "<div style='background-color:Transparent; height:70px;color:#000000;text-align:center;text-decoration:none;font-family: Verdana;Font-size:12px'>" + loc_array[0] + "\n" + professor + "</div>";
							tds += "</td>";
							break;
						case 5:
							tds += "<td style='width:10%;'align='left' >";
							var professor = "";
							var loc_array = msg.d[z].Thursday.split('|');
							if (loc_array == "") {
								loc_array[0] = "";
								loc_array[2] = " ";
							}
							if (loc_array[2] != " " || loc_array[2] != " ") {
								professor = "(" + loc_array[2] + ")";
							}
							tds += "<div style='background-color:Transparent; height:70px;color:#000000;text-align:center;text-decoration:none;font-family: Verdana;Font-size:12px'>" + loc_array[0] + "\n" + professor + "</div>";
							tds += "</td>";
							break;
						case 6:
							tds += "<td style='width:10%;'align='left' >";
							var professor = "";
							var loc_array = msg.d[z].Friday.split('|');
							if (loc_array == "") {
								loc_array[0] = "";
								loc_array[2] = " ";
							}
							if (loc_array[2] != " " || loc_array[2] != " ") {
								professor = "(" + loc_array[2] + ")";
							}
							tds += "<div style='background-color:Transparent; height:70px;color:#000000;text-align:center;text-decoration:none;font-family: Verdana;Font-size:12px'>" + loc_array[0] + "\n" + professor + "</div>";
							tds += "</td>";
							break;
						case 7:
							tds += "<td style='width:10%;'align='left' >";
							var professor = "";
							var loc_array = msg.d[z].Saturday.split('|');
							if (loc_array == "") {
								loc_array[0] = "";
								loc_array[2] = " ";
							}
							if (loc_array[2] != " " || loc_array[2] != " ") {
								professor = "(" + loc_array[2] + ")";
							}
							tds += "<div style='background-color:Transparent; height:70px;color:#000000;text-align:center;text-decoration:none;font-family: Verdana;Font-size:12px'>" + loc_array[0] + "\n " + professor + "</div>";
							tds += "</td>";
							break;
					}
				}
				tds += '</try>';
				if ($('tbody', this).length > 0) {
					$('tbody', this).append(tds);
				}
				else {
					$(this).append(tds);
				}
			});
		}
	}
	function opentab() 
	{
		window.open('ProfessorLecCrystalReport.aspx');
		$('#btnview').attr('disabled',true);
	}
	function btnclear_onclick() 
	{
		alert("clear");
		$('hiddenProfessorId')[0].value = "";
		$('txtprofessorname')[0].value = "";
		$('#ddlBank option:selected').val() = "0";

		del('TimeTable');
	}
	function ClearForm() 
	{
		$('#hiddenstartdate')[0].value = "";
		$('#hiddenenddate')[0].value = "";
		$('#hiddenProfessorId')[0].value = "";
		$('#btnview').attr('disabled',false);
		$('#weekpicker')[0].value = "";
		$('#txtprofessorname')[0].value = "";
		$('#ddlBank option:selected').val() = "0";
		$('#startDate').text("");
		$('#btnsubmit1').attr('disabled',false);
		$('#endDate').text("");
		$('#monday').text("");
		$('#tueday').text("");
		$('#wedday').text("");
		$('#thuday').text("");
		$('#friday').text("");
		$('#satday').text("");
		del('TimeTable');
}

GetBankList();
    </script>


    <input type="hidden" id="hiddencurrentdate" enableviewstate="true" />
    <input type="hidden" id="hiddenstartdate" enableviewstate="true" />
    <input type="hidden" id="hiddenenddate" enableviewstate="true" />
    <input type="hidden" id="hiddenProfessorId" enableviewstate="true" />
    
   <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
         Reports >>REPORT FOR CLASS TIME TABLE TEACHER </span>
    <div class="header" style="padding-left: 44%">
        <table style="font-size: 16px;">
            <tr>
                <td id="g43" <%--style="display: none;"--%>>
                    <a href="TimeTableReport.aspx">
                        <input type="radio" value="9"  id="rbtmonth" class="inputRadio" name="menu" onclick="window.open('TimeTableReport.aspx','_self');" />&nbsp;&nbsp;CLASS 
                       </a>&nbsp;&nbsp;
                </td>
                <td id="g44" <%--style="display: none;"--%>>
                    <a href="ProfessorLectureDetails.aspx">
                        <input type="radio"  value="3" checked="checked" id="rbtcomputer" class="inputRadio"
                            name="menu" onclick="window.open('ProfessorLectureDetails.aspx','_self');" />&nbsp;&nbsp;TEACHER&nbsp;&nbsp;
                        </a>
                </td>
                <td id="Td1" <%--style="display: none;"--%>>
                    <a href="../Document/Examtimetable.aspx">
                        <input type="radio"  value="3" id="Radio1" class="inputRadio"
                            name="menu" onclick="window.open('../Document/Examtimetable.aspx','_self');" />&nbsp;&nbsp;<%--EXAM--%>
                        </a>
                </td>
            </tr>
        </table>
    </div>
    <div style="margin-left: 35px;">
        <table class="data-table" width="74%" id="table1">
            
            <tr>
                <td class="Label" align="right">
                    Select Week: &nbsp&nbsp
                </td>
                <td class="Label" align="left">
                    <input type="text" id="weekpicker" name="newsdate" style="width: 184px; height:28px"  style="color: White;"  placeholder="plz click and select week"  enableviewstate="true"
                        readonly />
                        <br />
                    <label>
                       <%-- Week :--%></label>
                    <span id="startDate" style="display:none"></span> <span id="endDate" style="display:none"></span>
                </td>
                <td></td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 392px">
                                        Professor Name&nbsp;
                </td>
                <td class="Label" style="width: 25%;">
                    <input id="txtprofessorname" onfocus="DoFocus(this);" style="width:184px; display:none;" onblur="DoBlur(this);" class="inputText"  />
                      <select id="ddlBank" class="form-control input-sm" style="width: 184px;">
                </select>
                </td>
                <td class="Label" id="txtname" colspan="2">
                </td>
            </tr>
            <tr>
                <td colspan="4" style="height: 10px; ">
                </td>
            </tr>
            <tr>
                <td colspan="4" align="center" style="padding-right:96px;">
                    <input class="button" id="btnsubmit1" value="Submit" type="button" onclick="fnGetExistingDetails();" />
                      <input class="button" id="Button3"  type="button" style="background-color:orange" onclick="fnPrint();" value=" Print"  />
                    <input id="btnclear" class="button btn-danger" onclick="location.reload();" type="button" value="Clear" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomPg.aspx'" />
                </td>
            </tr>
            <tr>
                <td colspan="4">
                </td>
            </tr>
        </table>
    </div>
    <div align="center" style="margin-left: 30px;">
        <table id="TimeTable" class="TimeTable" style="clear: both;">
            <tr class="TimeTableTableHeading">
                <td style="width: 17%;" align="center">
                    TIME
                </td>
                <td style="width: 17%;" align="center">
                    MONDAY
                    <br />
                    <span id="monday"></span>
                </td>
                <td style="width: 17%;" align="center">
                    TUESDAY<br />
                    <span id="tueday"></span>
                </td>
                <td style="width: 17%;" align="center">
                    WEDNESDAY
                    <br />
                    <span id="wedday"></span>
                </td>
                <td style="width: 17%;" align="center">
                    THURSDAY
                    <br />
                    <span id="thuday"></span>
                </td>
                <td style="width: 17%;" align="center">
                    FRIDAY
                    <br />
                    <span id="friday"></span>
                </td>
                <td style="width: 17%;" align="center">
                    SATURDAY<br />
                    <span id="satday"></span>
                </td>
            </tr>
        </table>
    </div>

</asp:Content>

