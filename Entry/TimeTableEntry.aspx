<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="TimeTableEntry.aspx.cs" Inherits="Entry_TimeTableEntry"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <style type="text/css">
        .fancybox-custom .fancybox-skin
        {
            box-shadow: 0 0 50px #222;
        }
        .style1
        {
            font-size: 0.9em;
            color: #000000;
            font-weight: bold;
            font-family: Verdana;
            font-style: normal;
            line-height: normal;
            font-variant: normal;
            text-transform: none;
        }
        .style2
        {
            font-size: 0.9em;
            color: #000000;
            font-weight: bold;
            font-family: Verdana;
            font-style: normal;
            line-height: normal;
            font-variant: normal;
            text-transform: none;
            width: 305px;
        }
    </style>

    <script src="../fancyapps/lib/jquery.mousewheel-3.0.6.pack.js" type="text/javascript"></script>

    <script src="../fancyapps/source/jquery.fancybox.js" type="text/javascript"></script>

    <%--<script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>--%>
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5"
        media="screen" />
    <style>
        .ui-datepicker
        {
            font-size: 10pt !important;
            border-radius: 0px;
        }
        .ui-corner-all
        {
            border-radius: 0px;
            padding: 0px;
            margin: 0px;
        }
    </style>

    <script language="javascript" type="text/javascript">
        $(function() {
 
            var startDate;
            var endDate;
            var monsday;
            var tuesday;
            var wedsday;
            var thusday;
            var frisday;

            var selectCurrentWeek = function() {
                window.setTimeout(function() {
                    $('#weekpicker').datepicker('widget').find('.ui-datepicker-current-day a').addClass('ui-state-active')
                    //$('#weekpicker1').datepicker()
                }, 1);
                // $('#txtprofessorname').focus();
            }

            $('#weekpicker').datepicker({
                showOtherMonths: true,
                selectOtherMonths: true,
                onSelect: function(dateText, inst) {

                    date = $(this).datepicker('getDate');
                    //$('#hiddencurrentdate')[0].value = date;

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
                    //inserdate
                    //                    $('#weekpicker1').val($.datepicker.formatDate(dateFormat, startDate, inst.settings)
                    //                 + ' - ' + $.datepicker.formatDate(dateFormat, endDate, inst.settings));
                    $('#monday').text($.datepicker.formatDate(dateFormat, monsday, inst.settings));
                    $('#tueday').text($.datepicker.formatDate(dateFormat, tuesday, inst.settings));
                    $('#wedday').text($.datepicker.formatDate(dateFormat, wedsday, inst.settings));
                    $('#thuday').text($.datepicker.formatDate(dateFormat, thusday, inst.settings));
                    $('#friday').text($.datepicker.formatDate(dateFormat, frisday, inst.settings));
                    $('#satday').text($.datepicker.formatDate(dateFormat, endDate, inst.settings));
                    // $('#txtprofessorname').focus();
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

        $(document).ready(function() {
        
         var $= jQuery.noConflict();
            $('#trsemester').hide();
            fngetbatchcode("1");
            $('#ddlclass').bind("change", function() {
                if ($(this).val() != "0") {
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                }
            });
            $('#ddlbatch').bind('change', function() 
		    {
			    if ($(this).val() != "0") 
			    {
				    fngetStandard($('#ddlbatch option:selected').text());
			    }
		    });
            //fancy Strt
            $('.fancybox').fancybox();
            $(".fancybox-effects-a").fancybox({
                helpers: {
                    title: {
                        type: 'outside'
                    },
                    overlay: {
                        speedOut: 0
                    }
                }
            });
        });
	function AnotherFunction(data1) 
	{
		var loc_array1 = data1.split('|');
//		$('#ddlbatch')[0].value = loc_array1[1];
		$('#ddlbatch').children('option').remove();
        $("#ddlbatch").append('<option value="' + loc_array1[1] + '">' + loc_array1[1] + '</option>');
	    $('#ddlclass').children('option').remove();
        $("#ddlclass").append('<option value="' + loc_array1[5] + '">' + loc_array1[5] + '</option>');
        $('#ddldivision').children('option').remove();
        $("#ddldivision").append('<option value="' + loc_array1[6] + '">' + loc_array1[6] + '</option>');
		var d;
		var d1;
		$('#startDate').text(loc_array1[4]);
		if (loc_array1[4] == "")
		{ }
		else 
		{
			loc_array2 = loc_array1[4].split('/');
			var day = loc_array2[0];
			var month = loc_array2[1];
			var year = loc_array2[2];
			d = new Date(year, month-1, day - 1);
			d1 = new Date(year, month-1, day - 1);
			d.setDate(d.getDate());
			d1.setDate(d.getDate() + 6);
			$('#weekpicker')[0].value = (d.getMonth() + 1) + "/" + d.getDate()  + "/" + d.getFullYear() + " - " + (d1.getMonth() + 1) + "/" + d1.getDate() + "/" + d1.getFullYear();
			$('#hiddenstartdate')[0].value = d.getFullYear() + "-" + (d.getMonth() + 1) + "-" + d.getDate();
			$('#hiddenenddate')[0].value = d1.getFullYear() + "-" + (d1.getMonth() + 1) + "-" + d1.getDate();
			$('#endDate').text(d1.getDate() + "/" + (d1.getMonth() + 1) + "/" + d1.getFullYear());
			$('#startDate').text(d.getDate() + "/" + (d.getMonth() + 1) + "/" + d.getFullYear());
			d.setDate(d.getDate() + 1);
			$('#monday').text((d.getDate() < 10 ? "0" : "") + d.getDate() + "/" + ((d.getMonth() + 1) < 10 ? "0" : "") + (d.getMonth() + 1) + "/" + d.getFullYear());
			d.setDate(d.getDate() + 1);
			$('#tueday').text((d.getDate() < 10 ? "0" : "") + d.getDate() + "/" + ((d.getMonth() + 1) < 10 ? "0" : "") + (d.getMonth() + 1) + "/" + d.getFullYear());
			d.setDate(d.getDate() + 1);
			$('#wedday').text((d.getDate() < 10 ? "0" : "") + d.getDate() + "/" + ((d.getMonth() + 1) < 10 ? "0" : "") + (d.getMonth() + 1) + "/" + d.getFullYear());
			d.setDate(d.getDate() + 1);
			$('#thuday').text((d.getDate() < 10 ? "0" : "") + d.getDate() + "/" + ((d.getMonth() + 1) < 10 ? "0" : "") + (d.getMonth() + 1) + "/" + d.getFullYear());
			d.setDate(d.getDate() + 1);
			$('#friday').text((d.getDate() < 10 ? "0" : "") + d.getDate() + "/" + ((d.getMonth() + 1) < 10 ? "0" : "") + (d.getMonth() + 1) + "/" + d.getFullYear());
			d.setDate(d.getDate() + 1);
			$('#satday').text((d.getDate() < 10 ? "0" : "") + d.getDate() + "/" + ((d.getMonth() + 1) < 10 ? "0" : "") + (d.getMonth() + 1) + "/" + d.getFullYear());
		}
		$('#ddlbatch')[0].value = loc_array1[0];
		$('#ddlsemester')[0].value = loc_array1[3];
		$('#ddlclass').children('option').remove();
        $("#ddlclass").append('<option value="' + loc_array1[5] + '">' + loc_array1[5] + '</option>');
        $('#ddldivision').children('option').remove();
        $("#ddldivision").append('<option value="' + loc_array1[6] + '">' + loc_array1[6] + '</option>');
		if (loc_array1[3] == "")
			$("#trsemester").hide();
		fnGetExistingDetails();
	}

	function fnGetExistingDetails() {
	    debugger;
		if ($('#ddlbatch option:selected').val() == "0") {
			jAlert('Please select Batch', 'Information Message', function(r) {
				$('#ddlbatch').focus();
			});
		}
		if ($('#ddlclass option:selected').text() == "0" || $('#ddlclass option:selected').text() == "Select") 
		{
			jAlert('Please select class', 'Information Message', function(r) 
			{
				$('#ddlclass').focus();
			});
			return;
		}
		if ($('#ddldivision option:selected').text() == "0" || $('#ddldivision option:selected').text() == "Select") 
		{
			jAlert('Please select division', 'Information Message', function(r) 
			{
				$('#ddldivision').focus();
			});
			return;
		}
		if ($('#startDate').text() == "" || $('#endDate').text() == "" || $('#weekpicker')[0].value == "") {
			jAlert('Please select Week', 'Information Message', function(r) {
				$('#weekpicker').focus();
			});
		}
		else {
			var ListDetails1 = [

			$('#ddlbatch option:selected').val(),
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
				url: "TimeTableEntry.aspx/GetExistingTimeTableDetails",
				data: jsonText1, 
				contentType: "application/json; charset=utf-8",
				dataType: "json",
				success: function(msg) {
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
	function del(tableID) 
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
			jQtable.each(function() {
				var $table = $(this);
				var n = $('tr:last td', this).length + 1;
				var tds;
				if (((count) % 2) === 0)
					tds = "<tr class='odd1'>";
				else
					tds = "<tr class='even1'>";
				for (var i = 1; i < n; i++) {
					switch (i) {
						case 0:
							break;
						case 1:
							tds += "<td style=' width:10%;'align='center'>";
							tds += "<input type='text' Style='width:70px' id='txtstarttime_" + count + "' value='" + msg.d[z].StartTime + "' readonly>";
							tds += "<br/>";
							tds += "<input type='text' Style='width:70px' id='txtendtime_" + count + "' value='" + msg.d[z].EndTime + "' readonly>";
							tds += "</td>";
							break;
						case 2:
							tds += "<td style='width:13%;' align='left' >";
							var professor = "";
							var loc_array = msg.d[z].Monday.split('|');
							if (loc_array[2] != " " || loc_array[2] != " ") {
								professor = "(" + loc_array[2] + ")";
							}
							tds += "<a  href='../TimeTableEntryPages/EntryCancellation.aspx?id=" + loc_array[1] + "&day=" + 1 + "&batchid=" + $("#ddlbatch")[0].value + "&classid=" + $('#ddlclass option:selected').val() + "&division=" + $('#ddldivision option:selected').text() + "&semester=" + $('#ddlsemester option:selected').val() + "&batchcode=" + $('#ddlbatch option:selected').val() + "&LecDate=" + $('#monday').text() + "&startdate1=" + $('#monday').text() + "' class='fancybox' data-fancybox-type='iframe' style='text-decoration:none' ><div style='background-color:Transparent;text-decoration:none;  height:70px;color:#000000;text-align:center;Font-size:12px;font-family: Verdana;'>" + loc_array[0] + "<br/>" + professor + "</div></a>";
							tds += "</td>";
							break;
						case 3:
							tds += "<td style='width:13%;'align='left' >";
							var professor = "";
							var loc_array = msg.d[z].Tuesday.split('|');
							if (loc_array[2] != " " || loc_array[2] != " ") {
								professor = "(" + loc_array[2] + ")";
							}
							tds += "<a  href='../TimeTableEntryPages/EntryCancellation.aspx?id=" + loc_array[1] + "&day=" + 1 + "&batchid=" + $("#ddlbatch")[0].value + "&classid=" + $('#ddlclass option:selected').val() + "&division=" + $('#ddldivision option:selected').text() + "&semester=" + $('#ddlsemester option:selected').val() + "&batchcode=" + $('#ddlbatch')[0].value + "&LecDate=" + $('#tueday').text() + "&startdate1=" + $('#monday').text() + "' class='fancybox' data-fancybox-type='iframe' style='text-decoration:none'><div style='background-color:Transparent; height:70px;color:#000000;text-align:center;text-decoration:none;font-family: Verdana;Font-size:12px'>" + loc_array[0] + "<br/>" + professor + "</div></a>";
							tds += "</td>";
							break;
						case 4:
							tds += "<td style='width:13%;'align='left' >";
							var professor = "";
							var loc_array = msg.d[z].Wednesday.split('|');
							if (loc_array[2] != " " || loc_array[2] != " ") {
								professor = "(" + loc_array[2] + ")";
							}
							tds += "<a  href='../TimeTableEntryPages/EntryCancellation.aspx?id=" + loc_array[1] + "&day=" + 1 + "&batchid=" + $("#ddlbatch")[0].value + "&classid=" + $('#ddlclass option:selected').val() + "&division=" + $('#ddldivision option:selected').text() + "&semester=" + $('#ddlsemester option:selected').val() + "&batchcode=" + $('#ddlbatch')[0].value + "&LecDate=" + $('#wedday').text() + "&startdate1=" + $('#monday').text() + "' class='fancybox' data-fancybox-type='iframe' style='text-decoration:none'><div style='background-color:Transparent; height:70px;color:#000000;text-align:center;text-decoration:none;font-family: Verdana;Font-size:12px'>" + loc_array[0] + "<br/>" + professor + "</div></a>";
							tds += "</td>";
							break;
						case 5:
							tds += "<td style='width:13%;'align='left' >";
							var professor = "";
							var loc_array = msg.d[z].Thursday.split('|');
							if (loc_array[2] != " " || loc_array[2] != " ") {
								professor = "(" + loc_array[2] + ")";
							}
							tds += "<a  href='../TimeTableEntryPages/EntryCancellation.aspx?id=" + loc_array[1] + "&day=" + 1 + "&batchid=" + $("#ddlbatch")[0].value + "&classid=" + $('#ddlclass option:selected').val() + "&division=" + $('#ddldivision option:selected').text() + "&semester=" + $('#ddlsemester option:selected').val() + "&batchcode=" + $('#ddlbatch')[0].value + "&LecDate=" + $('#thuday').text() + "&startdate1=" + $('#monday').text() + "' class='fancybox' data-fancybox-type='iframe' style='text-decoration:none'><div style='background-color:Transparent; height:70px;color:#000000;text-align:center;text-decoration:none;font-family: Verdana;Font-size:12px'>" + loc_array[0] + "<br/>" + professor + "</div></a>";
							tds += "</td>";
							break;
						case 6:
							tds += "<td style='width:13%;'align='left' >";
							var professor = "";
							var loc_array = msg.d[z].Friday.split('|');
							if (loc_array[2] != " " || loc_array[2] != " ") {
								professor = "(" + loc_array[2] + ")";
							}
							tds += "<a  href='../TimeTableEntryPages/EntryCancellation.aspx?id=" + loc_array[1] + "&day=" + 1 + "&batchid=" + $("#ddlbatch")[0].value + "&classid=" + $('#ddlclass option:selected').val() + "&division=" + $('#ddldivision option:selected').text() + "&semester=" + $('#ddlsemester option:selected').val() + "&batchcode=" + $('#ddlbatch')[0].value + "&LecDate=" + $('#friday').text() + "&startdate1=" + $('#monday').text() + "' class='fancybox' data-fancybox-type='iframe' style='text-decoration:none' ><div style='background-color:Transparent; height:70px;color:#000000;text-align:center;text-decoration:none;font-family: Verdana;Font-size:12px'>" + loc_array[0] + "<br/>" + professor + "</div></a>";
							tds += "</td>";
							break;
						case 7:
							tds += "<td style='width:13%;'align='left' >";
							var professor = "";
							var loc_array = msg.d[z].Saturday.split('|');
							if (loc_array[2] != " " || loc_array[2] != " ") {
								professor = "(" + loc_array[2] + ")";
							}
							tds += "<a  href='../TimeTableEntryPages/EntryCancellation.aspx?id=" + loc_array[1] + "&day=" + 1 + "&batchid=" + $("#ddlbatch")[0].value + "&classid=" + $('#ddlclass option:selected').val() + "&division=" + $('#ddldivision option:selected').text() + "&semester=" + $('#ddlsemester option:selected').val() + "&batchcode=" + $('#ddlbatch')[0].value + "&LecDate=" + $('#satday').text() + "&startdate1=" + $('#monday').text() + "' class='fancybox' data-fancybox-type='iframe' style='text-decoration:none'><div style='background-color:Transparent; height:70px;color:#000000;text-align:center;text-decoration:none;font-family: Verdana;Font-size:12px'>" + loc_array[0] + "<br/>" + professor + "</div></a>";
							tds += "</td>";
							break;
						case 8:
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
	function PromptAlert(control) 
	{
		var array = control.id.split("_");
		var cnt = array[1];
		var srttime = $("#txtstarttime_" + cnt + "")[0].value;
		var endtime = $("#txtendtime_" + cnt + "")[0].value;
		var ListDetails1 = [
			$('#ddlbatch option:selected').val(),
			  srttime,
			 endtime,
			 $("#ddlsemester")[0].value
		   ];
		var jsonText1 = JSON.stringify({ ilist: ListDetails1 });
		$.ajax({
			type: "POST",
			url: "TimeTableEntry.aspx/deleteRows",
			data: jsonText1, 
			contentType: "application/json; charset=utf-8",
			dataType: "json",
			success: function(msg) {
				if (msg.d == "0")
					del('TimeTable');
				else
					fnGetExistingDetails();
			},
			error: function() {
				jAlert('Loading Error', 'Error Message', function(r) { del('TimeTable'); $('#txtgroupname').focus(); });
			}
		});
	}
	function fnAddBlankRows(jQtable, count) {
	    debugger;

		if ($('#ddlbatch option:selected').val() != "0") 
		{
			if ($('#ddlbatch option:selected').val() != "0") 
			{
				$.ajax({
					type: "POST",
					url: "TimeTableEntry.aspx/addNewBlankRows",
					data: "{batchid:'" + $('#ddlbatch option:selected').val() + "',semester:'" + $('#ddlsemester option:selected').val() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "'}",
					contentType: "application/json; charset=utf-8",
					dataType: "json",
					success: function(msg) 
					{
						fnGetExistingDetails();
					},
					error: function(e) {
						jAlert('Loading Error' + e, 'Error Message', function(r) { del('TimeTable'); $('#txtgroupname').focus(); });
					}
				});
			}
		}
		else {
			jAlert('Please enter Batch', 'Information Message', function(r) {
				$('#ddlbatch').focus();
			});
		}
	}
	function deleteRow(tableID, isCheck) 
	{
		try 
		{
                var table = document.getElementById(tableID);
			var rowCount = table.rows.length;
			for (var i = 1; i < rowCount; i++) 
			{
				var row = table.rows[i];
				if (isCheck == 1) 
				{
					var chkbox = row.cells[0].childNodes[0];
					if (null != chkbox && true == chkbox.checked) 
					{
						table.deleteRow(i);
						rowCount--;
						i--;
					}
				} else {
					table.deleteRow(i);
					rowCount--;
					i--;
				}
			}
			CheckCellValue(tableID);
		} catch (e) {
			alert(e);
		}
	}
	function CheckCellValue(tableID) 
	{
		var table = document.getElementById(tableID);
		var rowCount = table.rows.length;
		var rowNumber = 0;
		for (var i = 0; i < rowCount; i++) 
		{
			var row = table.rows[i];
			var srno = row.childNodes[1];
			if (null != srno) {
				if (RTrim(LTrim(srno.innerText)) != RTrim(LTrim("Sr No")) && RTrim(LTrim(srno.innerText)) != "") {
					srno.innerText = parseInt(rowNumber) + 1;
					rowNumber++;
				}
			}
		}
	}
	function ClearForm() 
	{
		$('#ddlbatch').val("0");
		$('#weekpicker')[0].value = "";
		$('#startDate').text("");
		$('#endDate').text("");
		$('#ddlsemester')[0].value = "";
		$('#monday').text("");
		$('#tueday').text("");
		$('#wedday').text("");
		$('#thuday').text("");
		$('#friday').text("");
		$('#satday').text("");
		del('TimeTable');
	}
	function fngetdata() {
	   
		fnGetExistingDetails();
	}
	function OnRadioClick(control) 
	{
		ClearForm();
		if (control.value == 1) 
		{
			$("#trsemester").hide();
			$(control).prop("checked", true);
		}
		else {
			$("#trsemester").show();
			$(control).prop("checked", true);
		}
	}
	function fnClearForm() 
	{
		$('#ddlbatch').val("0");
		$('#ddlbatch').focus();
		$('#ddlsemester')[0].value = "";
		fngetbatchcode("1");
		$('#endDate')[0].innerHTML="";
		$('#ddlclass').val("0");
		$('#ddldivision').val("0");
		$('#startDate')[0].innerHTML="";
		del('TimeTable');
	}
    </script>

    <input type="hidden" id="hiddenstartdate" enableviewstate="true" />
    <input type="hidden" id="hiddenenddate" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Entry >> School Time Table </span>
    <div class="header" style="background-color: #060613; color: FloralWhite;">
    </div>
    <div style="float: left; margin-top: -5px; margin-left: -5px; width: 30px; z-index: 9;">
    </div>
    <div class="form">
        <table class="data-table" id="table1">
            <tr>
                <td align="right">
                    <b>Section</b>
                </td>
                <td>
                    <select id="ddlbatch" style="width: 134px;">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" colspan="3">
                    <select id="ddlclass" style="width: 133px;">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                    <select id="ddldivision" style="width: 133px;">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Select Week: &nbsp&nbsp
                </td>
                <td class="Label" align="left">
                    <input type="text" id="weekpicker" name="newsdate" style="color: White;" enableviewstate="true"
                        readonly />
                    <label>
                        <br />
                        Week :</label>
                    <br />
                    <span id="startDate"></span>- <span id="endDate"></span>
                </td>
            </tr>
            <tr id="trsemester">
                <td class="style2" align="right">
                    &nbsp;Semester :
                </td>
                <td class="Label" align="left">
                    &nbsp;<select class="inputText" id="ddlsemester" style="width: 120px;" name="D1" onchange="fnAddBlankRows()">
                        <option value="">SELECT</option>
                        <option value="1">First Semester</option>
                        <option value="2">Second Semester</option>
                        <option value="3">Third Semester</option>
                        <option value="4">Fourth Semester</option>
                        <option value="5">Fifth Semester</option>
                        <option value="6">Sixth Semester</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td colspan="9" align="center">
                    <input type="button" value="Submit" class="button" id="btnsubmit" onclick="fngetdata()" />
                    <input type="reset" value="Clear" class="button" id="btnclear" onclick="fnClearForm()" />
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
                        style="height: 20px; width: 50px; text-align: center; display: none" title='Add Group details'
                        onmouseover='this.tiltle' />
                </td>
            </tr>
        </table>
        <table id="TimeTable">
            <tr class="alt">
                <td style="width: 10%;" align="center">
                    TIME
                </td>
                <td style="width: 13%;" align="center">
                    MONDAY
                    <br />
                    <span id="monday"></span>
                </td>
                <td style="width: 13%;" align="center">
                    TUESDAY<br />
                    <span id="tueday"></span>
                </td>
                <td style="width: 13%;" align="center">
                    WEDNESDAY
                    <br />
                    <span id="wedday"></span>
                </td>
                <td style="width: 13%;" align="center">
                    THURSDAY
                    <br />
                    <span id="thuday"></span>
                </td>
                <td style="width: 13%;" align="center">
                    FRIDAY
                    <br />
                    <span id="friday"></span>
                </td>
                <td style="width: 13%;" align="center">
                    SATURDAY<br />
                    <span id="satday"></span>
                </td>
                <%-- <td style="width: 15%;" align="center">
                    DELETE
                </td>--%>
            </tr>
        </table>
    </div>
</asp:Content>
