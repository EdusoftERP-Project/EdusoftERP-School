<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" 
CodeFile="TimeTableReport.aspx.cs" Inherits="Reports_TimeTableReport"  %>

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
                url: "TimeTableReport.aspx/GetPrintData",
                //                data: "{batchid:" + $('#hiddenBatchID')[0].value + ",semester:'" + $('#ddlsemester')[0].value + "'}",
                data: "{batchcode:'" + $('#ddlclass option:selected').text() + "',division:'" + $('#ddldivision option:selected').text() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    window.open('../reports/ReportViewer.aspx?FileName=TimeTable.html&Form=HTML', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                    $('#btnsubmit').attr('disabled', true);
                },
                error: function (msg) {
                    jAlert("Error Occured While Printing.Please try again", "Error Message", function (r) {
                        $('#btnsubmit').attr('disabled', true);
                    });
                }
            });
        }



        $(function() {
            var startDate;
            var endDate;
            var monsday
            var tuesday;
            var wedsday;
            var thusday;
            var frisday;

            var selectCurrentWeek = function() {
                window.setTimeout(function() {
                    $('#weekpicker').datepicker('widget').find('.ui-datepicker-current-day a').addClass('ui-state-active')
                }, 1);
            }

            $('#weekpicker').datepicker({
                showOtherMonths: true,
                selectOtherMonths: true,
                onSelect: function(dateText, inst) 
				{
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
                beforeShow: function() {
                    selectCurrentWeek();
                },
                beforeShowDay: function(date) {
                    var cssClass = '';
                    if (date >= startDate && date <= endDate)
                        cssClass = 'ui-datepicker-current-day';
                    return [true, cssClass];
                },
                onChangeMonthYear: function(year, month, inst) {
                    selectCurrentWeek();
                }
            }).datepicker('widget').addClass('ui-weekpicker');

            $('.ui-weekpicker .ui-datepicker-calendar tr').live('mousemove', function() { $(this).find('td a').addClass('ui-state-hover'); });
            $('.ui-weekpicker .ui-datepicker-calendar tr').live('mouseleave', function() { $(this).find('td a').removeClass('ui-state-hover'); });
        });
        $(document).ready(function() 
		{
            var $= jQuery.noConflict();
            $('#trsemester').hide();
            $('#plus').hide();
            $('#ddlbatch').val("0");
		    fngetbatchcode("1");
            $('#ddlbatch').bind('change', function() 
		    {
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
    function fngetBatchCodeOnKeyPress(control) 
	{
        if (control != "") {
            $.ajax
            ({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetBatchCodeOnKeyEnter",
                data: "{BatchCode:'" + $(control)[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    $('#txtbatchno').autocomplete
                    ({
                        source: msg.d,
                        selectFirst: true,
                        select: function(event, ui) {
                            var loc_array = $('#txtbatchno')[0].value.split('|');
                            $('#txtbatchno')[0].value = loc_array[0];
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
	function opentab() 
	{
		window.open('TimeTableCrystal.aspx');
		$('#btnview').attr('disabled',true);
	}
	function fnGetExistingDetails() 
	{
	    
	    if ($('#ddlbatch option:selected').text() == "0" || $('#ddlbatch option:selected').text().toLowerCase()=="select")
		{
		    jAlert('Please enter Section', 'Information Message', function (r) {
				$('#ddlbatch').focus();
			});
	    }
	    else if ($('#ddlclass option:selected').val == "0" || $('#ddlclass option:selected').text().toLowerCase() == "select")
	    {
	        jAlert('Please enter Standard  ', 'Information Message', function (r) {
	            $('#ddlclass').focus();
	        });
	    }
	    else if ($('#ddldivision option:selected').val == "0" || $('#ddldivision option:selected').text().toLowerCase() == "select") {
	        jAlert('Please enter Division  ', 'Information Message', function (r) {
	            $('#ddldivision').focus();
	        });
	    }	    
		else if ($('#startDate').text() == "" || $('#endDate').text() == "" || $('#weekpicker')[0].value == "")
		{
			jAlert('Please select Week', 'Information Message', function(r) {
				$('#weekpicker').focus();
			});
		}
		else {
			var ListDetails1 = [
			$('#ddlbatch option:selected').val(),
			$('#hiddenstartdate')[0].value,
			$('#hiddenenddate')[0].value,
			$('#monday').text(),
			$('#tueday').text(),
			$('#wedday').text(),
			$('#thuday').text(),
			$('#friday').text(),
			$('#satday').text(),
			$("#ddlsemester option:selected").val(),
			$('#ddlclass option:selected').val() ,
			$('#ddldivision option:selected').text()
		   ];
			var jsonText1 = JSON.stringify({ ilist1: ListDetails1 });
			$.ajax({
				type: "POST",
				url: "TimeTableReport.aspx/GetExistingTimeTableDetails",
				data: jsonText1,
				contentType: "application/json; charset=utf-8",
				dataType: "json",
				success: function(msg) 
				{
					if (msg.d.length > 0) {
						del('TimeTable');
						addTableRowwithvalue('#TimeTable', msg);
						
						$('#btnsubmit').attr('disabled', false);
						$('#Button3').attr('disabled', false);
					} else {
						del('TimeTable');
						jAlert('Record is not there.', 'Information Message', function (r) { $('#txtgroupname').focus(); });
					}
				},
				error: function() {
					jAlert('Loading Error', 'Error Message', function(r) { del('TimeTable'); $('#txtgroupname').focus(); });
				}
			});

		}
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
		catch (e) {
			alert(e);
		}
	}
	function addTableRowwithvalue(jQtable, msg) 
	{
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
				for (var i = 1; i < n; i++) 
				{
					switch (i) 
					{
						case 0:
							break;
						case 1:
							tds += "<td style=' width:10%;'align='center'>";
							tds += "<input type='text' Style='width:80px' id='txtstarttime_" + count + "' value='" + msg.d[z].StartTime + "' readonly>";
							tds +="<br/>";
							tds += "<input type='text' Style='width:80px' id='txtendtime_" + count + "' value='" + msg.d[z].EndTime + "' readonly>";
							tds += "</td>";
							break;
						case 2:
							tds += "<td style='width:10%;' align='left' >";
							var professor = "";
							var loc_array = msg.d[z].Monday.split('|');
							if (loc_array[2] != " " || loc_array[2] != " ") {
								professor = "(" + loc_array[2] + ")";
							}
							tds += "<div style='background-color:Transparent;text-decoration:none;  height:70px;color:#000000;text-align:center;Font-size:12px;font-family: Verdana;'>" + loc_array[0] + "<br/>" + professor + "</div>";
							tds += "</td>";
							break;
						case 3:
							tds += "<td style='width:10%;'align='left' >";
							var professor = "";
							var loc_array = msg.d[z].Tuesday.split('|');
							if (loc_array[2] != " " || loc_array[2] != " ") {
								professor = "(" + loc_array[2] + ")";
							}
							tds += "<div style='background-color:Transparent; height:70px;color:#000000;text-align:center;text-decoration:none;font-family: Verdana;Font-size:12px'>" + loc_array[0] + "<br/>" + professor + "</div>";
							tds += "</td>";
							break;
						case 4:
							tds += "<td style='width:10%;'align='left' >";
							var professor = "";
							var loc_array = msg.d[z].Wednesday.split('|');
							if (loc_array[2] != " " || loc_array[2] != " ") {
								professor = "(" + loc_array[2] + ")";
							}
							tds += "<div style='background-color:Transparent; height:70px;color:#000000;text-align:center;text-decoration:none;font-family: Verdana;Font-size:12px'>" + loc_array[0] + "<br/>" + professor + "</div>";
							tds += "</td>";
							break;
						case 5:
							tds += "<td style='width:10%;'align='left' >";
							var professor = "";
							var loc_array = msg.d[z].Thursday.split('|');
							if (loc_array[2] != " " || loc_array[2] != " ") {
								professor = "(" + loc_array[2] + ")";
							}
							tds += "<div style='background-color:Transparent; height:70px;color:#000000;text-align:center;text-decoration:none;font-family: Verdana;Font-size:12px'>" + loc_array[0] + "<br/>" + professor + "</div>";
							tds += "</td>";
							break;
						case 6:
							tds += "<td style='width:10%;'align='left' >";
							var professor = "";
							var loc_array = msg.d[z].Friday.split('|');
							if (loc_array[2] != " " || loc_array[2] != " ") {
								professor = "(" + loc_array[2] + ")";
							}
							tds += "<div style='background-color:Transparent; height:70px;color:#000000;text-align:center;text-decoration:none;font-family: Verdana;Font-size:12px'>" + loc_array[0] + "<br/>" + professor + "</div>";
							tds += "</td>";
							break;
						case 7:

							tds += "<td style='width:10%;'align='left' >";
							var professor = "";
							var loc_array = msg.d[z].Saturday.split('|');
							if (loc_array[2] != " " || loc_array[2] != " ") {
								professor = "(" + loc_array[2] + ")";
							}
							tds += "<div style='background-color:Transparent; height:70px;color:#000000;text-align:center;text-decoration:none;font-family: Verdana;Font-size:12px'>" + loc_array[0] + "<br/>" + professor + "</div>";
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
	function fnClearForm() 
	{
		$('#ddlbatch').val("0");
		$('#weekpicker')[0].value = "";
		$('#btnview').attr('disabled',false);
		$('#btnsubmit1').attr('disabled',false);
		$('#startDate').text("");
		$('#endDate').text("");
		$('#ddlbatch').val("0");
		$('#ddlsemester')[0].value = "";
		$('#monday').text("");
		$('#tueday').text("");
		$('#wedday').text("");
		$('#thuday').text("");
		$('#friday').text("");
		$('#satday').text("");
		del('TimeTable');
	}
    </script>
    <input type="hidden" id="hiddenstartdate" enableviewstate="true" />
    <input type="hidden" id="hiddenenddate" enableviewstate="true" />
<%--    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Class TT >>REPORT FOR CLASS TIME TABLE </span>--%>
        <div class="header" style="padding-left: 44%">
        <table style="font-size: 16px;">
            <tr>
                <td id="g43">
                    <a href="TimeTableReport.aspx">
                        <input type="radio" value="9" checked="checked" id="rbtmonth" class="inputRadio" name="menu" onclick="window.open('TimeTableReport.aspx','_self');" />&nbsp;&nbsp;CLASS 
                        </a>&nbsp;&nbsp;
                </td>
                <td id="g44">
                    <a href="ProfessorLectureDetails.aspx">
                        <input type="radio"  value="3" id="rbtcomputer" class="inputRadio"
                            name="menu" onclick="window.open('ProfessorLectureDetails.aspx','_self');" />&nbsp;&nbsp;TEACHER&nbsp;&nbsp;
                        </a>
                </td>
              <td id="Td1" >
                    <a href="../Document/Examtimetable.aspx">
                        <input type="radio"  value="3" id="Radio1" class="inputRadio"
                            name="menu" onclick="window.open('../Document/Examtimetable.aspx','_self');" />&nbsp;&nbsp;<%--EXAM--%>
                        </a>
                </td>
            </tr>
        </table>
        
    </div>
    <div style="float: left; margin-top: -5px; margin-left: -5px; width: 30px; z-index: 9;">
    </div>
    <div class="form">
        <table class="data-table" id="table1" style="width:50%;">
            <tr>
                <td align="right">
                    Section
                </td>
                <td>
                    <select id="ddlbatch" style="width: 150px;" name="D1">
                        <option value="0">Select</option>
                    </select>
                </td>
                 <td class="Label" align="right">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" colspan="3">
                    <select id="ddlclass" style="width: 150px">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
           <%-- <tr>
               
            </tr>--%>
            <tr>
                <td class="Label" align="right">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                    <select id="ddldivision" style="width: 150px">
                        <option>Select</option>
                    </select>
                </td>
                 <td class="Label" align="right">
                    Select Week: &nbsp&nbsp
                </td>
                <td class="Label" align="left">
                    <input type="text" id="weekpicker" name="newsdate" style="width: 150px" style="color: White;"  placeholder="plz click and select"  enableviewstate="true"
                        readonly />
                        <br />
                    <label>
                       <%-- Week :--%></label>
                    <span id="startDate" style="display:none"></span> <span id="endDate" style="display:none"></span>
                </td>
            </tr>
           <%-- <tr>
               
            </tr>--%>
            <tr id="trsemester">
                <td class="style2" align="right">
                    &nbsp;Semester :
                </td>
                <td class="Label" align="left">
                    &nbsp;<select class="inputText" id="ddlsemester" style="width: 150px" name="D1">
                        <option value="">SELECT</option>
                        <option value="1">First Semester</option>
                        <option value="2">Second Semester</option>
                        <option value="3">First Unit</option>
                        <option value="4">Second Unit</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td colspan="9" align="center">
                    <input type="button" value="Submit" class="button" id="btnsubmit" onclick="fnGetExistingDetails()" />
                    <input class="button" id="Button3"  type="button" style="background-color:orange" onclick="fnPrint();" disabled="disabled" value=" Print"  />
                  <%--  <input type="reset" value="Clear" class="button btn-danger" id="btnclear" onclick="fnClearForm()" />--%>
                   <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
    </div>
    <div align="center" style="margin-left: 30px;">
        <table id="AddRemoveRows" align="left">
            <tr>
                <td colspan="4" class="Label" align="left">
                    <input id="plus" type="button" value="+&nbsp;" onclick="fnAddBlankRows('#TimeTable',0)"
                        style="height: 20px; width: 50px; text-align: center;" title='Add Group details'
                        onmouseover='this.tiltle' />
                </td>
            </tr>
        </table>
        <table id="TimeTable">
            <tr class="alt">
                <td style="width: 10%;" align="center">
                    TIME
                </td>
                <td style="width: 15%;" align="center">
                    MONDAY
                    <br />
                    <span id="monday"></span>
                </td>
                <td style="width: 15%;" align="center">
                    TUESDAY<br />
                    <span id="tueday"></span>
                </td>
                <td style="width: 15%;" align="center">
                    WEDNESDAY
                    <br />
                    <span id="wedday"></span>
                </td>
                <td style="width: 15%;" align="center">
                    THURSDAY
                    <br />
                    <span id="thuday"></span>
                </td>
                <td style="width: 15%;" align="center">
                    FRIDAY
                    <br />
                    <span id="friday"></span>
                </td>
                <td style="width: 15%;" align="center">
                    SATURDAY<br />
                    <span id="satday"></span>
                </td>
            </tr>
        </table>
    </div>
    <div align="center" id="wait" style="display: none;"> 
           <div id="ChaleKy" style="width: 100vw;height: 100vh;position: fixed;top: 0px;left: 0px;z-index: 1000;display: flex;justify-content: center;align-items: center;background-color: rgba(0, 0, 0, 0.5);">
        <img src="../img/loader.gif" style="width: 80px; height: 80px;"></div>  
        </div>
</asp:Content>

