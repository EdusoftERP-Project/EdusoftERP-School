<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TimeEntry.aspx.cs" Inherits="TimeTableEntryPages_TimeEntry" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>JES ENGLISH SCHOOL</title>

    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>

    <script src="../Javascript/jquery-1.8.3.min.js" type="text/javascript"></script>
    <link rel="stylesheet" type="text/css" href="../App_Themes/Theme1/jquery.alerts.css" />
    
    <script src="../fancyapps/lib/jquery.mousewheel-3.0.6.pack.js" type="text/javascript"></script>

    <script src="../fancyapps/source/jquery.fancybox.js" type="text/javascript"></script>

    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5"
        media="screen" />
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>

    <link href="Style/NewWindow.css" rel="stylesheet" type="text/css" />

    <script type="text/javascript" src="../Javascript/dateInputmask.js"></script>

    <script language="javascript" type="text/javascript">

    $(document).ready(function() 
	{
		$.mask.definitions['H'] = "[0-1]";
		$.mask.definitions['h'] = "[0-9]";
		$.mask.definitions['M'] = "[0-5]";
		$.mask.definitions['m'] = "[0-9]";
		$.mask.definitions['S'] = "[0-9]";
		$.mask.definitions['s'] = "[0-9]";
	});
	function fnCheckValideTime(obj) 
	{
		var filter = new RegExp("(?:[0-1]?[0-9]|[2][1-4]):[0-5]?[0-9]:[0-5]?[0-9]\s?(?:am|pm)?");
		if (filter.test($("#" + obj.id)[0].value)) {
		}
		else 
		{
			jAlert('Please Enter valid Time(HH:MM:SS).', 'Information Message', function(r) {
				$("#" + obj.id).focus();
			});
			return
		}
	}
	function fnsetmask(control) 
	{
		$(control).unmask();
		$.mask.definitions['H'] = "[0-1]";
		$.mask.definitions['h'] = "[0-9]";
		$.mask.definitions['M'] = "[0-5]";
		$.mask.definitions['m'] = "[0-9]";
		$.mask.definitions['S'] = "[0-9]";
		$.mask.definitions['s'] = "[0-9]";
		$.mask.definitions['P'] = "[AaPp]";
		$.mask.definitions['p'] = "[Mm]";
		$(control).mask("Hh:Mm:Ss Pp", { placeholder: 'HH:MM:SS __' });
	}
	function fnUpdateTimeDetails() 
	{
		var ListDetails1 = [
			$('#hiddenBatchID')[0].value,
			$('#txtsrttime')[0].value,
			$('#txtendtime')[0].value,
			$('#hiddenstrttime')[0].value,//3
			$('#hiddenendtime')[0].value,
			$('#hiddensemester')[0].value,//5
			$('#hiddenclass')[0].value,
			$('#hiddendivision')[0].value,
		   ];
		var jsonText1 = JSON.stringify({ ilist: ListDetails1 });
		$.ajax({
			type: "POST",
			url: "TimeEntry.aspx/UpdateTimeDetails",
			data: jsonText1, 
			contentType: "application/json; charset=utf-8",
			dataType: "json",
			success: function(msg) 
			{
				if (msg.d == "112") 
				{
					alert("Incorrect Start or End Time");
				}
				if (msg.d == "113") 
				{
					alert("Data Exist Please remove Existing Data");
				}
				if (window.parent && window.parent.$.fancybox) {
					window.parent.$.fancybox.close();
				} else {
					$('body', top.document).removeClass('fancybox-lock');
					$('.fancybox-overlay', top.document).css('display', 'none');
				}
				if (window.parent && typeof window.parent.fnGetExistingDetails === 'function') {
					window.parent.fnGetExistingDetails();
				} else {
					window.parent.location = "../CLASS_TT/Timetable.aspx";
				}
			},
			error: function() {
				jAlert('Loading Error', 'Error Message', function(r) { deleteRow('GroupTable', 0); $('#txtgroupname').focus(); });
			}
		});
	}
    </script>

    <style type="text/css">
        .style1
        {
            width: 218px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
     <input type="hidden" runat="server" id="hiddensemester" enableviewstate="true" />
    <input type="hidden" runat="server" id="hiddenBatchID" enableviewstate="true" />
    <input type="hidden" runat="server" id="hiddenclass" enableviewstate="true" />
    <input type="hidden" runat="server" id="hiddendivision" enableviewstate="true" />
    <input type="hidden" runat="server" id="hiddenstrttime" enableviewstate="true" />
    <input type="hidden" runat="server" id="hiddenendtime" enableviewstate="true" />
    <div align="center" style="margin: 0px 0px 0px 0px;">
        <table cellpadding="8" cellspacing="8" style="margin: 0px 0px 0px 0px;">
            <tr>
                <td class="style1">
                    <p class="TextHeading">
                        Enter Start Time</p>
                </td>
                <td>
                    <input type="text" runat="server" id="txtsrttime" class="TimeTextBox" placeholder="HH:MM:SS"
                        onblur="fnCheckValideTime(this);" onfocus="fnsetmask(this)" />
                </td>
                <td>
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td class="style1">
                    <p class="TextHeading">
                        Enter End Time</p>
                </td>
                <td>
                    <input type="text" runat="server" id="txtendtime" class="TimeTextBox" placeholder="HH:MM:SS"
                        onblur="fnCheckValideTime(this);" onfocus="fnsetmask(this)" />
                </td>
            </tr>
            <tr>
                <td class="style1">
                </td>
                <td>
                    <input type="button" class="btnSubmit" id="btnupdatetime" value="Update" onclick="fnUpdateTimeDetails()" />
                </td>
            </tr>
        </table>
    </div>
    </form>
</body>
</html>
