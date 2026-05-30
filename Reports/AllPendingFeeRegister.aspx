<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" 
CodeFile="AllPendingFeeRegister.aspx.cs" Inherits="Reports_AllPendingFeeRegister"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <script type="text/javascript" language="javascript">
    $(document).ready(function()
	{
	    $('#ddlbatch').focus();
	    $('#trfee').hide();
	    $('#trfee1').hide();
//	    $('#btnsubmit').click(function()
//	    {
//	        if($('input[name=radiobutton]:checked').val() == "2")
//	        {
//	            fngetindividualfees();
//	        }
//	    });
        fngetbatchcode($('input[name=radiobutton]:checked').val());
		$('#ddlbatch').bind('change', function() 
		{
			deleteRow('autocompleteTable');
			if ($(this).val() != "0") 
			{
				fngetStandard($('#ddlbatch option:selected').text());
			}
		});
        $('#ddlclass').bind("change", function() 
		{
			if ($(this).val() != "0") 
			{
				fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
			}
        });
        $('#ddlfeetype').bind("change", function() 
		{
		    if ($(this).val() == "13") 
		    {
		        $('#ddlmonth').prop('disabled',false);
			    $('#ddlmonth').children('option').remove();
			    $("#ddlmonth").append('<option value="13">' + "SELECT" + '</option>');
                $("#ddlmonth").append('<option value="14">' + "SEM-I" + '</option>');
                $("#ddlmonth").append('<option value="15">' + "SEM-II" + '</option>');
            }
            else if ($(this).val() == "12")
            {
                $('#ddlmonth').prop('disabled',true);
            }
			else
			{
			    $('#ddlmonth').prop('disabled',false);
			    $('#ddlmonth').children('option').remove();
			    $("#ddlmonth").append('<option value="0">' + "SELECT" + '</option>');
                $("#ddlmonth").append('<option value="1">' + "June" + '</option>');
                $("#ddlmonth").append('<option value="2">' + "July" + '</option>');
                $("#ddlmonth").append('<option value="3">' + "August" + '</option>');
                $("#ddlmonth").append('<option value="4">' + "September" + '</option>');
                $("#ddlmonth").append('<option value="5">' + "October" + '</option>');
                $("#ddlmonth").append('<option value="6">' + "November" + '</option>');
                $("#ddlmonth").append('<option value="7">' + "December" + '</option>');
                $("#ddlmonth").append('<option value="8">' + "January" + '</option>');
                $("#ddlmonth").append('<option value="9">' + "February" + '</option>');
                $("#ddlmonth").append('<option value="10">' + "March" + '</option>');
                $("#ddlmonth").append('<option value="11">' + "April" + '</option>');
                $("#ddlmonth").append('<option value="12">' + "May" + '</option>');
            }
		});
        $('#txtapplicant').bind('keydown',function(e)
        {
            if($('#txtapplicant')[0].value > 1)
            {
                if ($('#ddlbatch option:selected').val() != "0") 
                {
                    fngetStudentCode($('#txtapplicant')[0].value);
                }
            }
        });
    });	
	function fngetindividualfees()
	{
	    var ulr="";
	    if($('#ddlfeetype option:selected').val() != "20")
	        ulr = "AllPendingFeeRegister.aspx/GetIndividualPendingfees";
	    else
	        ulr = "AllPendingFeeRegister.aspx/GetIndividualPendingfeesall";
	    deleteRow('autocompleteTable');
		$.ajax({
			type: "POST",
			data: "{batchcode:'" + $('#ddlbatch option:selected').text() + "',ClassID:'"+$('#ddlclass option:selected').val()+"',Division:'"+$('#ddldivision option:selected').text()+"',Applicant: '" + $('#txtapplicant')[0].value + "',feetype: '" + $('#ddlfeetype option:selected').val() + "',month: '" + $('#ddlmonth option:selected').val() + "'}",
			url: ulr,
			contentType: "application/json;charset=utf-8",
			dataType: "json",
			success: function(msg) 
	        {
		        if (msg.d != "null" && msg.d != null)
		        {
			        if (msg.d.length > 0)                        
			        {
				        if($('input[name=radiobutton]:checked').val() == "2")
				        {
					        if($('#ddlfeetype option:selected').val() == "9") //month
					        {
						        $('#autocompleteAll').hide();
						        $('#autocompleteExam').hide();
						        $('#autocompleteComputer').hide();
						        $('#autocompleteTerm').hide();
						        $('#autocompleteBus').hide();
						        $('#autocompleteDance').hide();
						        $('#autocompleteInstallmnt').hide();
						        $('#autocompleteMonth').show();
						        addTableRowMonth('#autocompleteMonth',msg);
					        }
					        if($('#ddlfeetype option:selected').val() == "3") //computer
					        {
						        $('#autocompleteExam').hide();
						        $('#autocompleteMonth').hide();
						        $('#autocompleteTerm').hide();
						        $('#autocompleteBus').hide();
						        $('#autocompleteAll').hide();
						        $('#autocompleteDance').hide();
						        $('#autocompleteInstallmnt').hide();
						        $('#autocompleteComputer').show();
						        addTableRowComputer('#autocompleteComputer',msg);
					        }
					        if($('#ddlfeetype option:selected').val() == "4") //term
					        {
						        $('#autocompleteExam').hide();
						        $('#autocompleteComputer').hide();
						        $('#autocompleteMonth').hide();
						        $('#autocompleteAll').hide();
						        $('#autocompleteBus').hide();
						        $('#autocompleteDance').hide();
						        $('#autocompleteInstallmnt').hide();
						        $('#autocompleteTerm').show();
						        addTableRowTerm('#autocompleteTerm',msg);
					        }
					        if($('#ddlfeetype option:selected').val() == "10") //dance
					        {
						        $('#autocompleteExam').hide();
						        $('#autocompleteComputer').hide();
						        $('#autocompleteMonth').hide();
						        $('#autocompleteAll').hide();
						        $('#autocompleteBus').hide();
						        $('#autocompleteInstallmnt').hide();
						        $('#autocompleteTerm').hide();
						        $('#autocompleteDance').show();
						        addTableRowDance('#autocompleteDance',msg);
					        }
					        if($('#ddlfeetype option:selected').val() == "11") //bus
					        {
						        $('#autocompleteExam').hide();
						        $('#autocompleteAll').hide();
						        $('#autocompleteComputer').hide();
						        $('#autocompleteMonth').hide();
						        $('#autocompleteTerm').hide();
						        $('#autocompleteDance').hide();
						        $('#autocompleteInstallmnt').hide();
						        $('#autocompleteBus').show();
						        addTableRowBus('#autocompleteBus',msg);
					        }
					        if($('#ddlfeetype option:selected').val() == "13") //Exam
					        {
						        $('#autocompleteBus').hide();
						        $('#autocompleteComputer').hide();
						        $('#autocompleteAll').hide();
						        $('#autocompleteMonth').hide();
						        $('#autocompleteTerm').hide();
						        $('#autocompleteDance').hide();
						        $('#autocompleteInstallmnt').hide();
						        $('#autocompleteExam').show();
						        addTableRowExam('#autocompleteExam',msg);
					        }
					        if($('#ddlfeetype option:selected').val() == "20") //term
					        {
						        $('#autocompleteExam').hide();
						        $('#autocompleteComputer').hide();
						        $('#autocompleteMonth').hide();
						        $('#autocompleteBus').hide();
						        $('#autocompleteDance').hide();
						        $('#autocompleteTerm').hide();
						        $('#autocompleteInstallmnt').hide();
						        $('#autocompleteAll').show();
						        addTableRowAll('#autocompleteAll',msg);
					        }
					        if($('#ddlfeetype option:selected').val() == "12") //term
					        {
						        $('#autocompleteExam').hide();
						        $('#autocompleteComputer').hide();
						        $('#autocompleteMonth').hide();
						        $('#autocompleteBus').hide();
						        $('#autocompleteDance').hide();
						        $('#autocompleteTerm').hide();
						        $('#autocompleteAll').hide();
						        $('#autocompleteInstallmnt').show();
						        addTableRowInstall('#autocompleteInstallmnt',msg);
					        }
					        $('#btndownload').attr('disabled', null);
					        $('#btnview').attr('disabled', null);
//					        $('#btnsubmit').attr('disabled','disabled');
			        	    $('#btnaddemail').show();
                            $('#btnaddmobile').show();
				        }
				        else 
				        {
					        jAlert('Record not found.', 'Information Message', function(r)
					        {
						        $('#ddlbatch').focus();
					        });
				        }
			        } 
			        else
			        {
				        jAlert('Record not found.', 'Information Message', function(r)
				        {
					        $('#ddlbatch').focus();
				        });
			        }
		        }
		        else if($('#ddlfeetype option:selected').val() == "3")
		        {
			        jAlert('Computer fee not assign.', 'Information Message', function(r)
			        {
				        $('#ddlbatch').focus();
			        });
		        }
		        else if($('#ddlfeetype option:selected').val() == "13")
		        {
			        jAlert('Exam fee not assign.', 'Information Message', function(r)
			        {
				        $('#ddlbatch').focus();
			        });
		        }
		        else if($('#ddlfeetype option:selected').val() == "10")
				{
			    	
		    	    jAlert('&nbsp;&nbsp;&nbsp;&nbsp;Dance master not created or \nStudent not registered for dance.','Information Message',function(r)
		    	    {
		    	    });
		    	    return;
				}
				else if($('#ddlfeetype option:selected').val() == "11")
				{
			    	
		    	    jAlert('&nbsp;&nbsp;&nbsp;&nbsp;Bus master not created or \nStudent not registered for Bus.','Information Message',function(r)
		    	    {
		    	    });
		    	    return;
				}
	        },
			error: function(msg) 
			{
				jAlert('Loading Error.', 'Information Message', function(r)
				{
				    $('#ddlbatch').focus();
				});
				$('#btndownload').attr('disabled', 'disabled');
				$('#btnview').attr('disabled', 'disabled');
			}
		});
	}
	
	function fngetStudentCode(control) {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetStudentCode_Newwithstudencode",
                data: "{isCondition:4,surname:'"+ control +"'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    $($('#txtapplicant')).autocomplete
                    ({
                        source: msg.d,
                        select: function(event, ui) {
                            var loc_array = ui.item.value.split('|');
                            $('#txtname')[0].innerHTML=LTrim(RTrim(loc_array[0])) +' '+LTrim(RTrim(loc_array[1]));
                            $('#txtapplicant    ')[0].value = LTrim(RTrim(loc_array[5]));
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
//	function OnRadioClick(ratio)
//	{
//		$('#table1 input:text').each(function(index) 
//		{
//			var textbox = $(this)[0];
//			if (textbox.alt == "")
//				textbox.value = "";
//			else
//				textbox.value = "000";
//		});
//		var Access = '<%= Session["Access"] %>';
//		if(Access.toLowerCase()=="f" || Access.toLowerCase()=="m")
//		$('#btnsubmit').attr('disabled',null);
//		$('#txtapplicant')[0].value="YYY";
//		$('#btnsubmit')[0].value="Submit";
//		$('#txtname')[0].innerHTML="";
//		$('#rbtnew').attr('checked','checked');
//		$('#rbtexisting').attr('checked',null);
//		$('#ddlbatch').focus();
//		if(ratio.value=="2")
//		{
//		    $('#txtbatch')[0].innerHTML="Enter Batch";
//		    $('#txtclass')[0].innerHTML="Enter Standard";
//		    $('#txtdivision')[0].innerHTML="Enter Division";
//		}
//	}
	function fngetdata() 
	{
		deleteRow('autocompleteTable');
		$.ajax({
			type: "POST",
			data: "{batchcode:'" + $('#ddlbatch option:selected').text() + "',ClassID:'"+$('#ddlclass option:selected').val()+"',Division:'"+$('#ddldivision option:selected').text()+"',Applicant: '" + $('#txtapplicant')[0].value + "',radio: '" + $('input[name=radiobutton]:checked').val() + "'}",
			url: "AllPendingFeeRegister.aspx/GetPendingfees",
			contentType: "application/json;charset=utf-8",
			dataType: "json",
			success: function(msg) 
			{
				if (msg != "null" && msg != null) 
				{
					if (msg.d != "null" && msg.d != null)
					{
						if (msg.d.length > 0)                        
						{
							addTableRow('#autocompleteTable',msg);
							$('#autocompleteTable').show();
							$('#btndownload').attr('disabled', null);
							$('#btnview').attr('disabled', null);
//							$('#btnsubmit').attr('disabled','disabled');
						} 
						else 
						{
							$('#btndownload').attr('disabled', 'disabled');
							$('#btnview').attr('disabled', 'disabled');
							jAlert('Record not found.', 'Information Message', function(r)
							{
								$('#txtstartdate').focus();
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
	function addTableRow(jQtable, msg)
	{
		var table = document.getElementById(jQtable.replace('#', ''));
		jQtable = $(jQtable);
        var termfee=0, installfee=0, totalfee=0, busfee=0, dancefee=0, monthfee=0, computerfee=0, examfee=0 ;
        for(var z=0;z< msg.d.length;z++)
        {   
            var count = table.rows.length;
            jQtable.each(function() 
			{
                var $table = $(this);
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
                            tds += "<td style='width:21%;'align='left' >";
                            tds += msg.d[z].Name;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:5%;'align='left' >";
                            tds += msg.d[z].strClass;
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:5%;'align='left' >";
                            tds += msg.d[z].RollNumber;
                            tds += "</td>";
                            break;
                         case 4:
                            tds += "<td style='width:10%;'align='left' >";
                            if(parseInt(msg.d[z].num) == "0")
                            {
                                tds += msg.d[z].Source;
                                monthfee += msg.d[z].monthfee ;
                            }
                            else
                                tds += 0.00;
                            tds += "</td>";
                            break;
                         case 5:
                            tds += "<td style='width:10%;'align='left' >";
                            if(parseInt(msg.d[z].num) == "0")
                            {
                                tds += msg.d[z].Destination;
                                computerfee += msg.d[z].ComputerFee ;
                            }
                            else
                                tds += 0.00;
                            tds += "</td>";
                            break;
                         case 6:
                            tds += "<td style='width:5%;'align='right' >";
                            if(parseInt(msg.d[z].num) == "0")
                            {
                                tds += msg.d[z].TermFee1 + ".00";
                                installfee += msg.d[z].TermFee1;
                            }
                            else
                                tds += 0.00;
                            tds += "</td>";
                            break;
                         case 7:
                            tds += "<td style='width:5%;'align='right' >";
                            if(parseInt(msg.d[z].num) == "0")
                            {
                                tds += msg.d[z].TermFee2 + ".00";
                                termfee += msg.d[z].TermFee2;   
                            }
                            else
                                tds += 0.00;
                            tds += "</td>";
                            break;
                         case 8:
                            tds += "<td style='width:10%;'align='left' >";
                            if(parseInt(msg.d[z].BusNo) == "101")
                            tds += "--";
                            else
                            {
                                tds += msg.d[z].BusNo;
                                busfee +=msg.d[z].Busfee;
                            }
                            tds += "</td>";
                            break;
                         case 9:
                            tds += "<td style='width:10%;'align='left' >";
                            if(parseInt(msg.d[z].DanceType) == "101")
                            tds +="--";
                            else
                            {
                                tds += msg.d[z].DanceType;
                                dancefee += msg.d[z].DanceFee;
                            }
                            tds += "</td>";
                            break;
                        case 10:
                            tds += "<td style='width:10%;'align='left' >";
                            if(parseInt(msg.d[z].num) == "0")
                            {
                                tds += msg.d[z].Exam;
                                examfee += msg.d[z].ExamFee;
                            }
                            else
                                tds += 0.00;
                            tds += "</td>";
                            break;
                        case 11:
                            tds += "<td style='width:10%;'align='right' >";
                            if(parseInt(msg.d[z].num) == "0")
                            {
                                tds += parseFloat(parseFloat(msg.d[z].TermFee1) + parseFloat(msg.d[z].TermFee2) + parseFloat(msg.d[z].Busfee) + 
                                       parseFloat(msg.d[z].ComputerFee) + parseFloat(msg.d[z].monthfee) + 
                                       parseFloat(msg.d[z].TutionFee) + parseFloat(msg.d[z].DanceFee) + parseFloat(msg.d[z].ExamFee)) + ".00";
                                
                                totalfee += parseFloat(msg.d[z].TermFee1) + parseFloat(msg.d[z].TermFee2) + parseFloat(msg.d[z].Busfee) + 
                                       parseFloat(msg.d[z].ComputerFee) + parseFloat(msg.d[z].monthfee) + 
                                       parseFloat(msg.d[z].TutionFee) + parseFloat(msg.d[z].DanceFee) + parseFloat(msg.d[z].ExamFee);
                            }
                            else
                                tds +=0.00;
                            tds += "</td>";
                            break;
                    }
                }
                tds += '</tr>';

                if ($('tbody', this).length > 0) 
				{
                    $('tbody', this).append(tds);
                }
                else 
				{
                    $(this).append(tds);
                }
            });
        }
        jQtable.each(function()
		{
			var $table = $(this);      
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
						 case 1:
							tds += "<td colspan='4' align='center'><b>TOTAL</b>";
							tds += "</td>";
							break;
						case 2:
							tds += "<td style='width:5%;' align='left' >";
							tds += "<b>" + monthfee + ".00</b>";
							tds += "</td>";
							break;    
						case 3:
							tds += "<td style='width:5%;' align='left' >";
							tds += "<b>" + computerfee + ".00</b>";
							tds += "</td>";
							break;
						case 4:
							tds += "<td style='width:5%;' align='right' >";
							tds += "<b>" + installfee + ".00</b>";
							tds += "</td>";
							break;    
						case 5:
							tds += "<td style='width:5%;' align='right' >";
							tds += "<b>" + termfee + ".00</b>";
							tds += "</td>";
							break;
						case 6:
							tds += "<td style='width:5%;' align='left' >";
							tds += "<b>" + busfee + ".00</b>";
							tds += "</td>";
							break;    
						case 7:
							tds += "<td style='width:5%;' align='left' >";
							tds += "<b>" + dancefee + ".00</b>";
							tds += "</td>";
							break;
						case 8:
							tds += "<td style='width:5%;'align='left' >";
							tds += "<b>" + examfee + ".00</b>";
							tds += "</td>";
							break;
						case 9:
							tds += "<td style='width:5%;'align='right' >";
							tds += "<b>" + totalfee + ".00</b>";
							tds += "</td>";
							break;
					}
				}
			tds += '</tr>';
			if ($('tbody', this).length > 0) 
			{
				$('tbody', this).append(tds);
			}
			else
			{
				$(this).append(tds);
			}
		});
	}
	function ShowmodaldialogueBox() 
	{
		$.ajax({
			type: "POST",
			data:"{month: '" + $('#ddlmonth option:selected').val() +"',feetype: '" + $('#ddlfeetype option:selected').val() + "',radio: '" + $('input[name=radiobutton]:checked').val() + "'}",
			url: "AllPendingFeeRegister.aspx/ViewFile",
			contentType: "application/json;charset=utf-8",
			dataType: "json",
			success: function() 
	        {   
	            if($('input[name="radiobutton"]:checked').val() == "1")
	            {
		            window.open('../reports/ReportViewer.aspx?FileName=AllFeePendingRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
		        }
		        else
		        {
				    if($('#ddlfeetype option:selected').val() == "3")
					    window.open('../reports/ReportViewer.aspx?FileName=ComputerPendingfeeRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
					else if($('#ddlfeetype option:selected').val() == "4")
					    window.open('../reports/ReportViewer.aspx?FileName=TermPendingfeeRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                    else if($('#ddlfeetype option:selected').val() == "9")
           			    window.open('../reports/ReportViewer.aspx?FileName=TuitionPendingfeeRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                    else if($('#ddlfeetype option:selected').val() =="10")
          			    window.open('../reports/ReportViewer.aspx?FileName=DancePendingfeeRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                    else if($('#ddlfeetype option:selected').val() =="11")
            		    window.open('../reports/ReportViewer.aspx?FileName=BusPendingfeeRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
            		else if($('#ddlfeetype option:selected').val() =="13" && $('#ddlmonth option:selected').val() == "14")
            		    window.open('../reports/ReportViewer.aspx?FileName=Sem-IPendingfeeRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
            		else if($('#ddlfeetype option:selected').val() =="13" && $('#ddlmonth option:selected').val() == "15")
            		    window.open('../reports/ReportViewer.aspx?FileName=Sem-IIPendingfeeRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
            		else if($('#ddlfeetype option:selected').val() =="20")
            		    window.open('../reports/ReportViewer.aspx?FileName=PendingFeeRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
	                else if($('#ddlfeetype option:selected').val() =="12")
            		    window.open('../reports/ReportViewer.aspx?FileName=InstallmentPendingfeeRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');		   
			    }
			},
			error: function() 
			{
				$('#btndownload').attr('disabled', 'disabled');
				$('#btnview').attr('disabled', 'disabled');
			}
		});
	}
	function deleteRow(tableID) 
	{
		try 
		{
			var table = document.getElementById(tableID);
			var rowCount = table.rows.length;

			for (var i = 1; i < rowCount; i++) 
			{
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
    function fnclear()
	{
		$('#ddlbatch').val("0");
		$('#txtname')[0].innerHTML="";
		$('#ddlbatch').focus();
		$('#ddlclass').val("0");
		$('#ddldivision').val("0");
		$('#btnaddemail').hide();
		$('#btnaddmobile').hide();
		$('#txtapplicant')[0].value="YYY";
		$('#btnsubmit').attr('disabled',null);
		$('#autocompleteMonth').hide();
		$('#autocompleteTable').hide();
	    $('#autocompleteComputer').hide();
	    $('#autocompleteTerm').hide();
	    $('#autocompleteBus').hide();
	    $('#autocompleteInstallmnt').hide();
	    $('#autocompleteDance').hide();
	    $('#autocompleteExam').hide();
	    $('#autocompleteAll').hide();
	}
	function OnRadioClick(ratio) 
	{
	    $('#ddlbatch').val("0");
	    $('#ddlclass').val("0");
	    $('#ddldivision').val("0");
	    $('#txtbatch')[0].innerHTML="";
	    $('#txtclass')[0].innerHTML="";
	    $('#txtdivision')[0].innerHTML="";
	    $('#txtapplicant')[0].value="YYY";
	    $('#trfee').hide();
	    $('#ddlmonth').prop('disabled', false);
	    $('#rbtnew').prop('checked', 'checked');
	    $('#rbtexisting').prop('checked', null);
	    $('#btnaddemail').hide();
		$('#btnaddmobile').hide();
	    deleteRow('autocompleteMonth');
	    deleteRow('autocompleteComputer');
	    deleteRow('autocompleteTerm');
	    deleteRow('autocompleteInstallmnt');
	    deleteRow('autocompleteBus');
	    deleteRow('autocompleteDance');
	    deleteRow('autocompleteExam');
	    deleteRow('autocompleteAll');
	    $('#autocompleteExam').hide();
	    $('#autocompleteAll').hide();
	    $('#autocompleteTerm').hide();
	    $('#autocompleteInstallmnt').hide();
	    $('#autocompleteMonth').hide();
        $('#autocompleteAll').hide();
        $('#autocompleteBus').hide();
        $('#autocompleteDance').hide();
	    $('#trfee1').hide();
	    $('#btnsubmit').attr('disabled',null);
	    deleteRow('autocompleteTable');
	    $('#ddlbatch').focus();
	    if(ratio.value == "1")
	    {
	        $('#ddlbatch').val("0");
	        $('#ddlclass').val("0");
	        
		    $('#btnsubmit').attr('disabled',null);
		    $('#ddldivision').val("0");
		    $('#btnsubmit').attr('disabled',null);
		    $('#trfee').hide();
		    $('#trfee1').hide();
		    $('#txtname')[0].innerHTML="";
		    $('#txtapplicant')[0].value="YYY";
		    deleteRow('autocompleteTable');
		    $('#ddlbatch').focus();
	    }
	    if(ratio.value == "2")
	    {
	        $('#ddlbatch').val("0");
		    $('#ddlclass').val("0");
		    $('#ddldivision').val("0");
		    $('#rbtexisting').prop('checked', 'checked');
		    $('#rbtnew').prop('checked', null);
		    $('#trfee').show();
		    $('#trfee1').show();
		    $('#txtapplicant')[0].value="YYY";
		    $('#txtname')[0].innerHTML="";
		    $('#txtbatch')[0].innerHTML="PLEASE ENTER BATCH";
		    $('#txtclass')[0].innerHTML="PLEASE SELECT STANDARD";
		    $('#txtdivision')[0].innerHTML="PLEASE SELECT DIVISION";
		    $('#autocompleteTable').hide();
		    $('#ddlbatch').focus();
		    deleteRow('autocompleteMonth');
		    deleteRow('autocompleteComputer');
		    deleteRow('autocompleteTerm');
		    deleteRow('autocompleteBus');
		    deleteRow('autocompleteInstallmnt');
		    deleteRow('autocompleteDance');
		    deleteRow('autocompleteExam');
		    deleteRow('autocompleteAll');
		    $('#btnsubmit').attr('disabled',null);
		    
	    }
	}
	function addTableRowAll(jQtable, msg)
	{
		var table = document.getElementById(jQtable.replace('#', ''));
		jQtable = $(jQtable);
        var monthfee=0, termfee=0, installfee=0, examfee=0, computerfee=0 ;
        for(var z=0;z< msg.d.length;z++)
        {   
            var count = table.rows.length;
            jQtable.each(function() 
			{
                var $table = $(this);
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
                            tds += "<td style='width:5px;'align='center'>";
                            tds += count;
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:170px;'align='left' >";
                            tds += msg.d[z].Name;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:10px;'align='left' >";
                            tds += msg.d[z].RollNumber;
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:45px;'align='left' >";
                            tds += msg.d[z].Destination;
                            tds += "</td>";
                            break;
                         case 4:
                            tds += "<td style='width:45px;'align='right' >";
                            tds += msg.d[z].monthfee + ".00";
                            monthfee += msg.d[z].monthfee;
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='width:45px;'align='left' >";
                            tds += msg.d[z].UniformType ;
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='width:45px;'align='right' >";
                            tds += msg.d[z].ComputerFee + ".00";
                            computerfee += msg.d[z].ComputerFee;
                            tds += "</td>";
                            break;
                        case 7:
                            tds += "<td style='width:45px;'align='right' >";
                            tds += msg.d[z].TermFee + ".00";
                            termfee += msg.d[z].TermFee;
                            tds += "</td>";
                            break;
                        case 8:
                            tds += "<td style='width:45px;'align='left' >";
                            tds += msg.d[z].Source;
                            tds += "</td>";
                            break;
                        case 9:
                            tds += "<td style='width:45px;'align='right' >";
                            tds += msg.d[z].ExamFee + ".00";
                            examfee += msg.d[z].ExamFee;
                            tds += "</td>";
                            break;
                    }
                }
                tds += '</tr>';

                if ($('tbody', this).length > 0) 
				{
                    $('tbody', this).append(tds);
                }
                else 
				{
                    $(this).append(tds);
                }
            });
        }
        jQtable.each(function()
		{
			var $table = $(this);      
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
						 case 1:
							tds += "<td colspan='4' align='center'><b>TOTAL</b>";
							tds += "</td>";
							break;
						case 2:
							tds += "<td style='width:5%;' align='right' >";
							tds += "<b>" + monthfee + ".00</b>";
							tds += "</td>";
							break; 
						case 3:
							tds += "<td style='width:5%;' align='right' >";
							tds += "</td>";
							break;   
						case 4:
							tds += "<td style='width:5%;' align='right' >";
							tds += "<b>" + computerfee + ".00</b>";
							tds += "</td>";
							break;
						case 5:
							tds += "<td style='width:5%;' align='right' >";
							tds += "<b>" + termfee + ".00</b>";
							tds += "</td>";
							break;
						case 6:
							tds += "<td style='width:5%;'align='right' >";
							tds += "</td>";
							break;    
						case 7:
							tds += "<td style='width:5%;' align='right' >";
							tds += "<b>" + examfee + ".00</b>";
							tds += "</td>";
							break;
					}
				}
			tds += '</tr>';
			if ($('tbody', this).length > 0) 
			{
				$('tbody', this).append(tds);
			}
			else
			{
				$(this).append(tds);
			}
		});
	}
	function addTableRowMonth(jQtable, msg)
	{
		var table = document.getElementById(jQtable.replace('#', ''));
		jQtable = $(jQtable);
        var tuitionfees = 0;
        for(var z=0;z< msg.d.length;z++)
        {   
            var count = table.rows.length;
            jQtable.each(function() 
			{
                var $table = $(this);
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
                            tds += "<td style='width:20%;'align='left' >";
                            tds += msg.d[z].Name;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:5%;'align='left' >";
                            tds += msg.d[z].RollNumber;
                            tds += "</td>";
                            break;
                         case 3:
                            tds += "<td style='width:15%;'align='left' >";
                            tds += msg.d[z].Destination;
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='width:15%;'align='right' >";
                            tds += msg.d[z].monthfee + ".00";
                            tuitionfees += msg.d[z].monthfee;
                            tds += "</td>";
                            break;
                    }
                }
                tds += '</tr>';

                if ($('tbody', this).length > 0) 
				{
                    $('tbody', this).append(tds);
                }
                else 
				{
                    $(this).append(tds);
                }
            });
        }
        jQtable.each(function()
		{
			var $table = $(this);      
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
						 case 1:
							tds += "<td colspan='4' align='center'><b>TOTAL</b>";
							tds += "</td>";
							break;
						case 2:
							tds += "<td style='width:5%;' align='right' >";
							tds += "<b>" + tuitionfees + ".00</b>";
							tds += "</td>";
							break;    
					}
				}
			tds += '</tr>';
			if ($('tbody', this).length > 0) 
			{
				$('tbody', this).append(tds);
			}
			else
			{
				$(this).append(tds);
			}
		});
	}
	function addTableRowComputer(jQtable, msg)
	{
		var table = document.getElementById(jQtable.replace('#', ''));
		jQtable = $(jQtable);
        var computerfees = 0;
        for(var z=0;z< msg.d.length;z++)
        {   
            var count = table.rows.length;
            jQtable.each(function() 
			{
                var $table = $(this);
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
                            tds += "<td style='width:20%;'align='left' >";
                            tds += msg.d[z].Name;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:5%;'align='left' >";
                            tds += msg.d[z].RollNumber;
                            tds += "</td>";
                            break;
                       case 3:
                            tds += "<td style='width:15%;'align='left' >";
                            tds += msg.d[z].Destination;
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='width:15%;'align='right' >";
                            tds += msg.d[z].ComputerFee + ".00";
                            computerfees += msg.d[z].ComputerFee;
                            tds += "</td>";
                            break;
                    }
                }
                tds += '</tr>';

                if ($('tbody', this).length > 0) 
				{
                    $('tbody', this).append(tds);
                }
                else 
				{
                    $(this).append(tds);
                }
            });
        }
        jQtable.each(function()
		{
			var $table = $(this);      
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
						 case 1:
							tds += "<td colspan='4' align='center'><b>TOTAL</b>";
							tds += "</td>";
							break;
						case 2:
							tds += "<td style='width:5%;' align='right' >";
							tds += "<b>" + computerfees + ".00</b>";
							tds += "</td>";
							break;    
					}
				}
			tds += '</tr>';
			if ($('tbody', this).length > 0) 
			{
				$('tbody', this).append(tds);
			}
			else
			{
				$(this).append(tds);
			}
		});
	}
	function addTableRowTerm(jQtable, msg)
	{
		var table = document.getElementById(jQtable.replace('#', ''));
		jQtable = $(jQtable);
        var termfees = 0;
        for(var z=0;z< msg.d.length;z++)
        {   
            var count = table.rows.length;
            jQtable.each(function() 
			{
                var $table = $(this);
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
                            tds += "<td style='width:20%;'align='left' >";
                            tds += msg.d[z].Name;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:5%;'align='left' >";
                            tds += msg.d[z].RollNumber;
                            tds += "</td>";
                            break;
                         case 3:
                            tds += "<td style='width:15%;'align='right' >";
                            tds += msg.d[z].TermFee + ".00";
                            termfees += msg.d[z].TermFee;
                            tds += "</td>";
                            break;
                    }
                }
                tds += '</tr>';

                if ($('tbody', this).length > 0) 
				{
                    $('tbody', this).append(tds);
                }
                else 
				{
                    $(this).append(tds);
                }
            });
        }
        jQtable.each(function()
		{
			var $table = $(this);      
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
						 case 1:
							tds += "<td colspan='3' align='center'><b>TOTAL</b>";
							tds += "</td>";
							break;
						case 2:
							tds += "<td style='width:5%;' align='right' >";
							tds += "<b>" + termfees + ".00</b>";
							tds += "</td>";
							break;    
					}
				}
			tds += '</tr>';
			if ($('tbody', this).length > 0) 
			{
				$('tbody', this).append(tds);
			}
			else
			{
				$(this).append(tds);
			}
		});
	}
	function addTableRowDance(jQtable, msg)
	{
		var table = document.getElementById(jQtable.replace('#', ''));
		jQtable = $(jQtable);
        var dancefee = 0;
        for(var z=0;z< msg.d.length;z++)
        {   
            var count = table.rows.length;
            jQtable.each(function() 
			{
                var $table = $(this);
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
                            tds += "<td style='width:20%;'align='left' >";
                            tds += msg.d[z].Name;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:5%;'align='left' >";
                            tds += msg.d[z].RollNumber;
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:15%;'align='left' >";
                            tds += msg.d[z].Destination;
                            tds += "</td>";
                            break;
                         case 4:
                            tds += "<td style='width:15%;'align='right' >";
                            tds += msg.d[z].DanceFee + ".00";
                            dancefee += msg.d[z].DanceFee ;
                            tds += "</td>";
                            break;
                    }
                }
                tds += '</tr>';

                if ($('tbody', this).length > 0) 
				{
                    $('tbody', this).append(tds);
                }
                else 
				{
                    $(this).append(tds);
                }
            });
        }
        jQtable.each(function()
		{
			var $table = $(this);      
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
						 case 1:
							tds += "<td colspan='4' align='center'><b>TOTAL</b>";
							tds += "</td>";
							break;
						case 2:
							tds += "<td style='width:5%;' align='right' >";
							tds += "<b>" + dancefee + ".00</b>";
							tds += "</td>";
							break;    
					}
				}
			tds += '</tr>';
			if ($('tbody', this).length > 0) 
			{
				$('tbody', this).append(tds);
			}
			else
			{
				$(this).append(tds);
			}
		});
	}
	function addTableRowExam(jQtable, msg)
	{
		var table = document.getElementById(jQtable.replace('#', ''));
		jQtable = $(jQtable);
        var examfee = 0;
        for(var z=0;z< msg.d.length;z++)
        {   
            var count = table.rows.length;
            jQtable.each(function() 
			{
                var $table = $(this);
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
                            tds += "<td style='width:5%; 'align='center'>";
                            tds += count;
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:20%; 'align='left' >";
                            tds += msg.d[z].Name;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:5%; 'align='left' >";
                            tds += msg.d[z].RollNumber;
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:15%; 'align='left' >";
                            tds += msg.d[z].Source;
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='width:15%; 'align='right' >";
                            tds += msg.d[z].ExamFee + ".00";
                            examfee += msg.d[z].ExamFee ;
                            tds += "</td>";
                            break;
                    }
                }
                tds += '</tr>';

                if ($('tbody', this).length > 0) 
				{
                    $('tbody', this).append(tds);
                }
                else 
				{
                    $(this).append(tds);
                }
            });
        }
        jQtable.each(function()
		{
			var $table = $(this);      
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
						 case 1:
							tds += "<td colspan='4' align='center'><b>TOTAL</b>";
							tds += "</td>";
							break;
						case 2:
							tds += "<td style='width:5%;' align='right' >";
							tds += "<b>" + examfee + ".00</b>";
							tds += "</td>";
							break;    
					}
				}
			tds += '</tr>';
			if ($('tbody', this).length > 0) 
			{
				$('tbody', this).append(tds);
			}
			else
			{
				$(this).append(tds);
			}
		});
	}
	function addTableRowBus(jQtable, msg)
	{
		var table = document.getElementById(jQtable.replace('#', ''));
		jQtable = $(jQtable);
        var busfee = 0;
        for(var z=0;z< msg.d.length;z++)
        {   
            var count = table.rows.length;
            jQtable.each(function() 
			{
                var $table = $(this);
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
                            tds += "<td style='width:20%;'align='left' >";
                            tds += msg.d[z].Name;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:5%;'align='left' >";
                            tds += msg.d[z].RollNumber;
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:15%;'align='left' >";
                            tds += msg.d[z].Destination;
                            tds += "</td>";
                            break;
                         case 4:
                            tds += "<td style='width:15%;'align='right' >";
                            tds += msg.d[z].Busfee + ".00";
                            busfee += msg.d[z].Busfee ;
                            tds += "</td>";
                            break;
                    }
                }
                tds += '</tr>';

                if ($('tbody', this).length > 0) 
				{
                    $('tbody', this).append(tds);
                }
                else 
				{
                    $(this).append(tds);
                }
            });
        }
        jQtable.each(function()
		{
			var $table = $(this);      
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
						 case 1:
							tds += "<td colspan='4' align='center'><b>TOTAL</b>";
							tds += "</td>";
							break;
						case 2:
							tds += "<td style='width:5%;' align='right' >";
							tds += "<b>" + busfee + ".00</b>";
							tds += "</td>";
							break;    
					}
				}
			tds += '</tr>';
			if ($('tbody', this).length > 0) 
			{
				$('tbody', this).append(tds);
			}
			else
			{
				$(this).append(tds);
			}
		});
	}
	function addTableRowInstall(jQtable, msg)
	{
		var table = document.getElementById(jQtable.replace('#', ''));
		jQtable = $(jQtable);
        var installfee = 0;
        for(var z=0;z< msg.d.length;z++)
        {   
            var count = table.rows.length;
            jQtable.each(function() 
			{
                var $table = $(this);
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
                            tds += "<td style='width:20%;'align='left' >";
                            tds += msg.d[z].Name;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:5%;'align='left' >";
                            tds += msg.d[z].RollNumber;
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:15%;'align='right' >";
                            tds += msg.d[z].InstallmentFee + ".00";
                            installfee += msg.d[z].InstallmentFee ;
                            tds += "</td>";
                            break;
                    }
                }
                tds += '</tr>';

                if ($('tbody', this).length > 0) 
				{
                    $('tbody', this).append(tds);
                }
                else 
				{
                    $(this).append(tds);
                }
            });
        }
        jQtable.each(function()
		{
			var $table = $(this);      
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
						 case 1:
							tds += "<td colspan='3' align='center'><b>TOTAL</b>";
							tds += "</td>";
							break;
						case 2:
							tds += "<td style='width:5%;' align='right' >";
							tds += "<b>" + installfee + ".00</b>";
							tds += "</td>";
							break;    
					}
				}
			tds += '</tr>';
			if ($('tbody', this).length > 0) 
			{
				$('tbody', this).append(tds);
			}
			else
			{
				$(this).append(tds);
			}
		});
	}
	function fnsubmit()
	{
	    deleteRow('autocompleteMonth');
	    deleteRow('autocompleteComputer');
	    deleteRow('autocompleteTerm');
	    deleteRow('autocompleteBus');
	    deleteRow('autocompleteDance');
	    deleteRow('autocompleteExam');
	    deleteRow('autocompleteAll');
	    deleteRow('autocompleteInstallmnt');
	    if($('input[name=radiobutton]:checked').val() == "1")
        {
            fngetdata();
        }
	    if($('input[name=radiobutton]:checked').val() == "2")
        {
            fngetindividualfees();
        }
	}
//	function getdeatils()
//    {
//        if($('input[name="radiobutton"]:checked').val() == 1)
//        {
//            window.location='Downloadfile.aspx?Heading=All Fee Pending Register';
//        }
//        else
//        {
//            if($('#ddlfeetype option:selected').val() == "3")
//                window.location='Downloadfile.aspx?Heading=Computer Fee Pending Register';
//            else if($('#ddlfeetype option:selected').val() == "4")
//                window.location='Downloadfile.aspx?Heading=Term Fee Pending Register';
//            else if($('#ddlfeetype option:selected').val() =="9")
//                window.location='Downloadfile.aspx?Heading=Tuition Fee Pending Register';
//            else if($('#ddlfeetype option:selected').val() =="10")
//                window.location='Downloadfile.aspx?Heading=Dance Fee Pending Register';
//            else if($('#ddlfeetype option:selected').val() =="11")
//                window.location='Downloadfile.aspx?Heading=Bus Fee Pending Register';
//            else if($('#ddlfeetype option:selected').val() =="13" && $('#ddlmonth option:selected').val() == "14")
//                window.location='Downloadfile.aspx?Heading=Sem-I Pending Fee Register';
//            else if($('#ddlfeetype option:selected').val() =="13" && $('#ddlmonth option:selected').val() == "15")
//                window.location='Downloadfile.aspx?Heading=Sem-II Pending Fee Register';
//            else if($('#ddlfeetype option:selected').val() =="20")
//                window.location='Downloadfile.aspx?Heading=Pending Fee Register';
//            else if($('#ddlfeetype option:selected').val() =="12")
////                window.location='Downloadfile.aspx?Heading=Installment Pending Fee Register';
//                window.location='Downloadfile.aspx/NormalExcelFileAllFeePending?Heading=Installment Pending Fee Register&Name=Installment';
//        }
//    }
function getdeatils()
    {
        if($('input[name="radiobutton"]:checked').val() == 1)
        {
            window.location = 'Downloadfile.aspx?Heading=All Fee Pending Register';
            //&Name=All Fee Pending Register
        }
        else
        {
            if($('#ddlfeetype option:selected').val() == "3")
                window.location='Downloadfile.aspx/NormalExcelFileAllFeePending?Heading=Computer Fee Pending Register&Name=Computer';
            else if($('#ddlfeetype option:selected').val() == "4")
                window.location='Downloadfile.aspx/NormalExcelFileAllFeePending?Heading=Term Fee Pending Register&Name=TermII';
            else if($('#ddlfeetype option:selected').val() =="9")
                window.location='Downloadfile.aspx/NormalExcelFileAllFeePending?Heading=Tuition Fee Pending Register&Name=Tuition';
            else if($('#ddlfeetype option:selected').val() =="10")
                window.location='Downloadfile.aspx/NormalExcelFileAllFeePending?Heading=Dance Fee Pending Register&Name=Dance';
            else if($('#ddlfeetype option:selected').val() =="11")
                window.location='Downloadfile.aspx/NormalExcelFileAllFeePending?Heading=Bus Pending Fee Register&Name=Bus';
            else if($('#ddlfeetype option:selected').val() =="13" && $('#ddlmonth option:selected').val() == "14")
                window.location = 'Downloadfile.aspx?Heading=Sem-I Pending Fee Register&name=""';
            else if($('#ddlfeetype option:selected').val() =="13" && $('#ddlmonth option:selected').val() == "15")
                window.location = 'Downloadfile.aspx?Heading=Sem-II Pending Fee Register&name=""';
            else if ($('#ddlfeetype option:selected').val() == "20")
                window.location = 'Downloadfile.aspx/NormalExcelFilePendingALL?Heading=Pending Fee Register&Name=PendingFee';
//                window.location = 'Downloadfile.aspx?Heading=Pending Fee Register&name="PendingFee"';
            else if($('#ddlfeetype option:selected').val() =="12")
                window.location='Downloadfile.aspx/NormalExcelFileAllFeePending?Heading=Installment Pending Fee Register&Name=Installment';
        }
    }
    </script>

<input type="hidden" id="hiddenbatchid" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
       Reports >> Pending Fee Register </span>
    <div class="header" style="padding-left:38%;background-color:#060613;color:FloralWhite;">
            <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
                onclick="OnRadioClick(this);" />&nbsp;&nbsp;All FEES
            <input type="radio" value="2" id="rbtexisting" class="inputRadio" name="radiobutton"
                onclick="OnRadioClick(this);" />&nbsp;&nbsp;INDIVIDUAL FEES
    </div>
    <div class="form">
        <table class="data-table" id="table1">
            <tr>
                <td align="right" class="Label" style="width: 389px">
                    Section
                </td>
                <td style="width: 236px">
                    <select id="ddlbatch" style="width: 134px;">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td id="txtbatch" align="left" colspan="2"></td>
            </tr>
            <tr>
                <td align="right" class="Label" style="width: 389px">
                    Standard 
                </td>
                <td style="width: 236px">
                    <select id="ddlclass" style="width: 133px;">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td id="txtclass" align="left" colspan="2"></td>
            </tr>
            <tr>
                <td align="right" class="Label" style="width: 389px">
                    Division</td>
                <td style="width: 236px">
                    <select id="ddldivision" style="width: 133px;">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td id="txtdivision" align="left" colspan="2"></td>
            </tr>
            <tr>
                <td align="right" class="Label" style="width: 389px">
                    Student Code
                </td>
                <td style="width: 236px">
                    <input id="txtapplicant" onfocus="DoFocus(this);" onblur="DoBlur(this);" value="YYY" class="inputText" style="width: 133px"/>
                </td>
                <td id="txtname" align="left" colspan="2"></td>
            </tr>
            <tr id="trfee">
                <td align="right" class="Label" style="width: 389px">
                    Fee Type
                </td>
                <td style="width: 236px">
                     <select class="inputText" id="ddlfeetype" style="width: 133px;">
                     <option value="0">SELECT</option>
                     <option value="20">ALL FEES</option>
                     <option value="9">TUITION</option>
                     <option value="3">COMPUTER</option>
                     <option value="4">TERM-II</option>
                     <option value="12">INSTALLMENT</option>
                     <option value="11">BUS</option>
                     <option value="10">DANCE</option>
                     <option value="13">EXAM</option>
                     </select>
                </td>
            </tr>
            <tr id="trfee1">
            <td align="right" class="Label" style="width: 389px">
                    Month
                    </td>
                    <td style="width: 236px">
                <select class="inputText" id="ddlmonth" style="width:133px;">
                        
                    </select>
                </td>
            </tr>
            <tr>
                <td colspan="9" align="center">
                    <input type="button" value="Submit" class="button" id="btnsubmit" onclick="fnsubmit()" />
                    <input class="button" id="btnview" value="Display File" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />
                        <input class="button" id="btndownload" value="DownLoad File" type="button" onclick="getdeatils();"
                        disabled="disabled" />
                    <input type="button" value="Clear" class="button btn-danger" id="btnclear" onclick="OnRadioClick(0);" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
        <div style="overflow:auto">
        <table id="autocompleteTable" class="data-table" style="width: 100%;">
            <tr>
                <td style="width: 5%;">
                    <b>Sr No</b>
                </td>
                <td style="width: 19%;">
                   <b> Name</b>
                </td>
                <td style="width:5%;">
                   <b> Std</b>
                </td>
                <td style="width: 5%;">
                   <b> RN</b>
                </td>
                <td style="width: 10%;">
                   <b> Tuition</b>
                   </td>
                <td style="width: 10%;">
                   <b> Computer</b>
                </td>
                <td style="width: 5%;">
                   <b>Installment</b>
                </td>
                <td style="width: 5%;">
                  <b>  Term II</b>
                </td>
                <td style="width: 10%;">
                   <b> Bus</b>
                </td>
                <td style="width: 10%;">
                   <b> Dance</b>
                </td>
                <td style="width: 10%;">
                   <b> Exam</b>
                </td>
                <td style="width: 10%;">
                  <b> Total Fee<br /> Pending</b>
                </td> 
            </tr>
        </table>
    </div>
    <table id="autocompleteMonth" class="data-table" align="center" style="width: 70%; display:none;">
            <tr>
                <td style="width: 5%;">
                   <b> Sr No</b>
                </td>
                <td style="width: 20%;">
                   <b> Name</b>
                </td>
                <td style="width: 5%;">
                   <b> RN</b>
                </td>
                <td style="width: 15%;">
                   <b> Month</b>
                </td>
                <td style="width: 15%;" align="right">
                  <b>  Tuition Fee</b>
                </td>
                <%--<td style="width: 25px;">
                    Fee Pending
                </td> --%>
            </tr>
    </table>
    <table id="autocompleteComputer" class="data-table" align="center" style="width: 70%; display:none;">
            <tr>
                <td style="width: 5%;">
                   <b> Sr No</b>
                </td>
                <td style="width: 20%;">
                  <b>  Name</b>
                </td>
                <td style="width: 5%;">
                  <b>  RN</b>
                </td>
                <td style="width: 15%;">
                  <b>  Month</b>
                </td>
                <td style="width: 15%;" align="right">
                  <b>  Computer Fee</b>
                </td>
                <%--<td style="width: 25px;">
                    Fee Pending
                </td> --%>
            </tr>
    </table>
    <table id="autocompleteTerm" class="data-table" align="center" style="width: 70%; display:none;">
            <tr>
                <td style="width: 5%;">
                   <b> Sr No</b>
                </td>
                <td style="width: 20%;">
                   <b> Name</b>
                </td>
                <td style="width: 5;">
                   <b> RN</b>
                </td>
                <td style="width: 15%;" align="right">
                   <b> Term-II Fee</b>
                </td>
               <%-- <td style="width: 25px;">
                    Fee Pending
                </td> --%>
            </tr>
    </table>
    <table id="autocompleteBus" class="data-table" align="center" style="width: 70%; display:none;">
            <tr>
                <td style="width: 5%;">
                    <b>Sr No</b>
                </td>
                <td style="width: 20%;">
                   <b> Name</b>
                </td>
                <td style="width: 5%;">
                   <b> RN</b>
                </td>
                <td style="width: 15%;">
                  <b> Month</b>
                </td>
                <td style="width: 15%;" align="right">
                   <b> Bus Fee</b>
                </td>
                <%--<td style="width: 25px;">
                    Fee Pending
                </td>--%> 
            </tr>
    </table>
    <table id="autocompleteDance" class="data-table" align="center" style="width: 70%; display:none;">
            <tr>
                <td style="width: 5%;">
                   <b> Sr No</b>
                </td>
                <td style="width: 20%;">
                  <b>  Name
                </td></b>
                <td style="width: 5%;">
                  <b>  RN</b>
                </td>
                <td style="width: 15%;">
                   <b> Month </b>
                </td>
                <td style="width: 15%;" align="right">
                   <b> Dance Fee</b>
                </td>
                <%--<td style="width: 25px;">
                    Fee Pending
                </td> --%>
            </tr>
    </table>
    <table id="autocompleteExam" class="data-table" align="center" style="width:70%; display:none;">
            <tr>
                <td style="width: 5px;">
                   <b> Sr No</b>
                </td>
                <td style="width: 172px;">
                   <b> Name</b>
                </td>
                <td style="width: 10px;">
                   <b> RN</b>
                </td>
                <td style="width: 10px;">
                   <b> Exam</b>
                </td>
                <td style="width: 45px;" align="right">
                   <b> Exam Fee</b>
                </td>
                <%--<td style="width: 25px;">
                    Fee Pending
                </td> --%>
            </tr>
    </table>
    <table id="autocompleteAll" class="data-table" align="center" style="width: 100%; display:none;">
            <tr>
                <td style="width: 5%;">
                    <b>Sr No</b>
                </td>
                <td style="width: 20%;">
                   <b> Name</b>
                </td>
                <td style="width: 5%;">
                   <b> Roll No</b>
                </td>
                <td style="width: 10%;">
                    <b>Tuition Month</b>
                </td> 
                <td style="width: 10%;" align="right">
                   <b> Tuition Fee</b>
                </td> 
                <td style="width: 10%;">
                   <b> Comp- Month</b>
                </td>
                <td style="width: 10%;" align="right">
                   <b> Comp- Fee</b>
                </td>
                <td style="width: 10%;" align="right">
                   <b> Term-II</b>
                </td>
                <td style="width: 10%;">
                   <b> Exam</b>
                </td>
                <td style="width: 10%;" align="right">
                   <b> Exam Fee</b>
                </td>
            </tr>
    </table>
    <table id="autocompleteInstallmnt" class="data-table" align="center" style="width: 70%; display:none;">
            <tr>
                <td style="width: 5%;">
                    <b>Sr No</b>
                </td>
                <td style="width: 25%;">
                   <b> Name</b>
                </td>
                <td style="width: 5%;">
                   <b> RN</b>
                </td>
                <td style="width: 15%;" align="right">
                   <b> Installment Fee</b>
                </td>
               <%-- <td style="width: 25px;">
                    Fee Pending
                </td> --%>
            </tr>
    </table>
    </div>
 <div style="float: left; margin-top: -5px; margin-left: 30px; width: 100%; z-index: 9;">
        <table style="width: 100%;">
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                    <input class="button" style="display: none;" id="btnaddmobile" value="SEND SMS" type="button"
                        onclick="addmobile('autocompleteTable',1);" />
                </td>
                <td>&nbsp;&nbsp;
                    <input class="button" style="display: none;" id="btnaddemail" value="SEND E-MAIL"
                        type="button" onclick="addemail('autocompleteTable',1);" />
                </td>
            </tr>
        </table>
    </div>
</asp:Content>

