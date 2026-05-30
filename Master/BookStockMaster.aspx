<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="BookStockMaster.aspx.cs" Inherits="Master_BookStockMaster"  %>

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
    </style>
    <script type="text/javascript" language="javascript">
    
   $(document).ready(function()
    {
    var Controlarr=new Array("#btnsubmit","","");
	    fnAccessApply(Controlarr);
        $('#btndownload').hide();
		$('#txtdate').mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
		$('#txtbatchno').focus();
		addTableRow('#WorkBookTable',0);
		$('#rbtnew').attr('checked', 'checked');
		$("#txtdate").blur(function() 
		{
			return validateDate($("#txtdate")[0].value, $("#txtdate"));
		});
        $('#txtdate')[0].value=fngetDate();
		$('#tabs li a:not(:first)').addClass('inactive');
		$('#tabs li a').click(function() 
		{
			var t = $(this).attr('href');
			$('#tabs li a').addClass('inactive');
			$(this).removeClass('inactive');
			$('.tab-section:visible').hide();
			$(this.hash).show();
			switch (t) 
			{                           
				case "#Workbook":
						$('#Workbook').show();
						$('#txtbatchno').focus();
						OnRadioClick($('#rbtnew')[0]);
						$('#rbtnew').attr('checked', 'checked');
						$('#rbtexisting').prop('checked', null);
			    break;
				case "#Notebook":
						$('#Notebook').show();
						$('#txtbatchno_notebook').focus();
						OnRadioClick($('#rbtnew_notebook')[0]);
						$('#rbtnew_notebook').attr('checked', 'checked');
						$('#rbtexisting_notebook').prop('checked', null);
				break;
			    case "#Order_books":
						$('#Order_books').show();
						OnRadioClick($('#rbtnew_order')[0]);
						$('#rbtnew_order').attr('checked', 'checked');
						$('#rbtexisting_order').prop('checked', null);
						OnRadioClick(1);
						$('#txtbatchno_order').focus()
			}
				return false;
		});//end click 
		$('#txtbatchno').bind('keyup', function(e) 
		{
		    if($('#txtbatchno')[0].value != "")
		    fngetBatchCodeOnKeyPress($('#txtbatchno')[0].value);
		});
		$('#txtbatchno_notebook').bind('keyup', function(e) 
		{
		    if($('#txtbatchno_notebook')[0].value != "")
            fngetBatchCodeOnKeyPress($('#txtbatchno_notebook')[0].value);
        });
        $('#txtbatchno_order').bind('keyup', function(e) 
        {
            if($('#txtbatchno_order')[0].value != "")
            fngetBatchCodeOnKeyPress($('#txtbatchno_order')[0].value);
        });
	    $('#ddlclass').bind('change',function ()
	    {
			if ($('input[name=radiobutton]:checked').val() == "2") 
			{
				fnGetExistingDetails();  
			}
		});
		$('#ddlclass_notebook').bind('change',function ()
	    {
			if ($('input[name=radiobutton1]:checked').val() == "4") 
			{
				fnGetExistingDetailsNoteBook();  
			}
								   
		});
    });

    function fngetBatchCodeOnKeyPress(control) 
	{
		$.ajax
		({
			type: "POST",
			url: "../MasterPage/Default.aspx/GetBatchCodeOnKeyEnter",
			data: "{BatchCode:'" + control + "'}",
			contentType: "application/json; charset=utf-8",
			dataType: "json",
			success: function(msg) 
			{
			    if($('#txtbatchno')[0].value != "" && $('#txtbatchno')[0].value > "2")
			    {
				    $('#txtbatchno').autocomplete
				    ({
					    source: msg.d,
                        selectFirst: true,
                        select: function(event, ui) 
                        {
                             var loc_array = $('#txtbatchno')[0].value.split('|');
                                $('#txtbatchno')[0].value = loc_array[0];
                            fngetStandard($('#txtbatchno')[0].value);
                            return false;
                        }
				    });
				}
				if($('#txtbatchno_notebook')[0].value != "" && $('#txtbatchno_notebook')[0].value > "2")
				{
				    var ratio=$('input[name=radiobutton1]:checked').val();
				    $('#txtbatchno_notebook').autocomplete
				    ({
					    source: msg.d,
                        selectFirst: true,
                        select: function(event, ui) 
                        {
                             var loc_array = $('#txtbatchno_notebook')[0].value.split('|');
                                $('#txtbatchno_notebook')[0].value = loc_array[0];
                            fngetStandardclass($('#txtbatchno_notebook')[0].value,ratio);
                            return false;
                        }
				    });
				}
				if($('#txtbatchno_order')[0].value != "" && $('#txtbatchno_order')[0].value > "2")
				{
			        $('#txtbatchno_order').autocomplete
			        ({
				        source: msg.d,
                        selectFirst: true,
                        select: function(event, ui) 
                        {
                            var loc_array = $('#txtbatchno_order')[0].value.split('|');
                                $('#txtbatchno_order')[0].value = loc_array[0];
                            fngetStandardclass($('#txtbatchno_order')[0].value);
                            return false;
                        }
			        });
				}
			},
			error: function(msg) {
				jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
					control.focus();
				});
				return;
			}
		});
	}
	function OnRadioClick(ratio) 
	{
            $('#btndownload').hide();
			$('#btnsubmit_order').attr('disabled', null);
			$('#ddlclass').unbind("change");
			deleteRow('NoteBookTable', 0);
			$('#ddlclass_order').prop('disabled', null)
			$('#btnsubmit').prop('disabled',null);
			$('#btnSubmit_NoteBook').prop('disabled',null);
			deleteRow('WorkBookTable',0);
			deleteRow('OrderTable',0);
		if (ratio.value == "2") 
		{
			$('#btnsubmit')[0].value = "Update";
			$('#ddlclass').val("0");
			$('#txtbatchno')[0].value="";
			$('#btnsubmit').prop('disabled',null);
			addTableRow('#WorkBookTable',0);
			$('#txtbatchno').focus();
		}
		else if(ratio.value == "1") 
		{ 
		
			$('#btnsubmit')[0].value = "Submit";
			$('#rbtnew').attr('checked', 'checked');
			$('#rbtexisting').prop('checked', null);
			$('#btnsubmit').prop('disabled',null);
			addTableRow('#WorkBookTable',0);
			$('#ddlclass').val("0");
			$('#txtbatchno')[0].value="";
			$('#txtbatchno').focus();
		}
		if (ratio.value == "4")
		{
			addTableRowNotebook('#NoteBookTable',0);
			$('#btnSubmit_NoteBook')[0].value = "Update";
			$('#ddlclass_notebook').val("0");
			$('#btnSubmit_NoteBook').prop('disabled',null);
			$('#txtbatchno_notebook')[0].value="";
			$('#txtbatchno_notebook').focus();
		}
        else if(ratio.value == "3") 
        {
			addTableRowNotebook('#NoteBookTable',0);
			$('#btnSubmit_NoteBook')[0].value = "Submit";
			$('#ddlclass_notebook').val("0");
			$('#btnSubmit_NoteBook').prop('disabled',null);
			$('#txtbatchno_notebook')[0].value="";
			$('#txtbatchno_notebook').focus();
        }
        else if(ratio.value == "1") 
        { 
            $('#ddlclass_order').val("0");
            $('#txtbatchno_order')[0].value="";
        } 
        else if(ratio.value == "6")
        {
            $('#ddlclass_order').val("0");
            $('#txtbatchno_order').focus();
            $('#txtbatchno_order')[0].value="";
            $('#btnsubmit_order').prop('disabled',null);
            fnGetOrderDetails();
			$('#OrderTable')[0].value = "Update";
        }
        else if(ratio.value == "5")
        {
            $('#ddlclass_order').val("0");
            $('#txtbatchno_order').focus();
            $('#txtbatchno_order')[0].value="";
            $('#btnsubmit_order').prop('disabled',null);
            addTableRowOrderbook('#OrderTable',0);
			$('#OrderTable')[0].value = "Update";
        }  
	}
	function addTableRow(jQtable, count) 
	{
		var table = document.getElementById(jQtable.replace('#', ''));
		jQtable = $(jQtable);
		count = table.rows.length ;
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
						tds += createcheckBox(count, "_" + count);
						tds += "</td>";
						break;
					case 1:
						tds += "<td style='width:5%;'align='center'>";
						tds += count;
						tds += "</td>";
						break;
					case 2:
						tds += "<td style='width:10%;'align='center' >";
						tds += createTextboxwithvalue(count, "subject", "250px", '');
						tds += "</td>";
						break;
				   case 3:
						tds += "<td style='width:5%;'align='center' >";
						tds += createTextboxwithvalue(count, "Workbook_name", "250px", '');
					 
						tds += "</td>";
						break;
					case 4:
						tds += "<td style='width:5%;'align='left' >";
						tds += createTextboxwithvalue(count, "publication", "250px", '');
						tds += "</td>";
						break;
					case 5:
						tds += "<td style='width:5%;'align='left' >";
						tds += createNumericTextbox(count, "rate", "40px", 4);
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
		$('#WorkBookTable tr:last input:text').each(function(index) {
			var textbox = $(this)[0];
			keypress(textbox);
		});
   
	}
	function keypress(control) 
	{
		$(control).bind('keydown', function(e) 
		{
			var key = e.which;
			if (control.id.indexOf('txtNumeric') != -1) 
			{
				if (key != 13) 
				{
					if 
					(
						(key >= 48 && key <= 57) || (key >= 96 && key <= 105) ||
						(key == 8) || (key == 9) || (key == 12) || (key == 27) ||
						(key == 37) || (key == 39) || (key == 46)|| (key == 65) || (key == 78)) 
						{
						return true;
					}
					else {
						return false;
					}
				}
				else if (key == 13) 
				{
					if (control.value != "") {
						$('#' + control.id).focusNextInputField();
					}
				}
			}
			else 
			{
				if (key == 13) 
				{
					if (control.value != "") {
						$('#' + control.id).focusNextInputField();
					}
				}
			}
		});
	}
	$.fn.focusNextInputField = function() 
	{
		return this.each(function() 
		{
			var fields = $(this).parents('form:eq(0),body').find('input');
			var index = fields.index(this);
			if (index > -1 && (index + 1) < fields.length) 
			{
				if (fields.eq(index + 1)[0].disabled == false)
					fields.eq(index + 1).focus();
				else if (fields.eq(index + 2)[0].disabled == false)
					fields.eq(index + 2).focus();    
			}
			return false;
		});
	};
	function deleteRow(tableID, isCheck) 
	{
		try 
		{
			var table = document.getElementById(tableID);
			var rowCount = table.rows.length;

			for (var i = 1; i < rowCount; i++) 
			{
				var row = table.rows[i];
				if (isCheck == 1) {
					var chkbox = row.cells[0].childNodes[0];
					if (null != chkbox && true == chkbox.checked) {
						table.deleteRow(i);
						rowCount--;
						i--;
					}
				} else 
				{
					table.deleteRow(i);
					rowCount--;
					i--;
				}
			}
		} 
		catch (e) 
		{
			alert(e);
		}
	}
	function fnGetExistingDetails()
	{
		if ($('input[name=radiobutton]:checked').val() == "2") 
		{
            if($('#txtbatchno')[0].value=="")
			{
			    jAlert('Please Enter Section.', 'Information Message', function (r) {
                $('#txtbatch').focus();
                });
                return;
			}
            else 
			if($('#ddlclass option:selected').text()=="0")
			{
                jAlert('Please select class.', 'Error Message', function(r) {
                $('#ddlclass').focus();
                });
                return;
            }
            $.ajax({
                type: "POST",
                url: "BookStockMaster.aspx/GetExistingDetails",
                data: "{strclass:'"+$('#ddlclass option:selected').text()+"'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) 
				{
                    if (msg.d.length > 0) 
					{                        
                        addTableRowwithvalue('#WorkBookTable', msg);
                    } 
					else 
					{
                        deleteRow('WorkBookTable', 0);
                        jAlert('Record not found', 'Information Message', function(r) { });

                    }
                },
                error: function() 
				{
                    jAlert('Loading Error', 'Error Message', function(r) { deleteRow('CodeTable', 0);  });
                }
            });
		}
	}
	function addTableRowwithvalue(jQtable, msg) 
	{
		deleteRow('WorkBookTable', 0);
		var table = document.getElementById(jQtable.replace('#', ''));
		jQtable = $(jQtable);
		for (var z = 0; z < msg.d.length; z++) 
		{
			var count = table.rows.length ;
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
							tds += createcheckBox(count, "_" + count);
							tds += "</td>";
							break;
						case 1:
							tds += "<td style='width:5%;'align='center'>";
							tds += count;
							tds += "</td>";
							break;
						case 2:
							tds += "<td style='width:10%;'align='center' >";
							tds += createTextboxwithvalue(count, "subject", "250px", msg.d[z].Subject);
							tds += "</td>";
							break;
						case 3:
							tds += "<td style='width:5%;'align='center' >";
							tds += createTextboxwithvalue(count, "Workbook_name", "250px", msg.d[z].Workbook_name);
						 
							tds += "</td>";
							break;
						case 4:
							tds += "<td style='width:5%;'align='left' >";
							tds += createTextboxwithvalue(count, "publication", "250px", msg.d[z].Publication);
							tds += "</td>";
							break;
						case 5:
							tds += "<td style='width:5%;'align='left' >";
							tds += createNumericTextboxwithvalue(count, "rate", "40px", 6,msg.d[z].Rate);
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
	  //add keydownenven to textbox
		$('#WorkBookTable input:text').each(function(index) 
		{
			var textbox = $(this)[0];
			keypress(textbox);
		});
   
	}
	function fninsertWorkbook()
	{
		var table = document.getElementById('WorkBookTable');

		var count = table.rows.length
		if($('#txtbatchno')[0].value=="")
		{
		    jAlert('Please enter the Section code', 'Error Message', function (r) {
				   $('#txtbatchno').focus();  
			   });
				return;
		}
		else if($('#ddlclass option:selected').text()=="0")
		{
				jAlert('Please Select the class ', 'Error Message', function(r) {
					 $('#ddlclass').focus(); 
			   });
				return;
		}
		if (count == 1) 
		{
			alert('Please add course details.');
			return;
		}
		var result;
		var rows = $('#WorkBookTable tr:gt(0)');
		if ($('input[name=radiobutton]:checked').val() == "2")
			FunctionDelete();
		rows.each(function(index)
		{
			var subject="",name="",publication="",rate=0;
			$(this).children("td").each(function() 
			{
				if (this.childNodes.length > 0) 
				{
					if (this.childNodes[0].type == "text") 
					{
						if (this.childNodes[0].name == "subject") 
						{
							subject = this.childNodes[0].value;
							if (subject == "") {
								jAlert('Please enter subject name', 'Information Message', function(r) {
									this.childNodes[0].focus();
								});
								return;
							}
						}
						else if (this.childNodes[0].name == "Workbook_name") 
						{
							name = this.childNodes[0].value;
							if (name == "") {
								jAlert('Please enter workbook name', 'Information Message', function(r) {
									this.childNodes[0].focus();
								});
								return;
							}
						}
						else if (this.childNodes[0].name == "publication") 
						{
							publication = this.childNodes[0].value;
							if (publication == "") {
								jAlert('Please enter publication name', 'Information Message', function(r) {
									this.childNodes[0].focus();
								});
								return;
							}
						}
						else if (this.childNodes[0].name == "rate") 
						{
							rate = this.childNodes[0].value;
							if (rate == "") {
								jAlert('Please enter the rate', 'Information Message', function(r) {
									this.childNodes[0].focus();
								});
								return;
							}
						}
						if (name != "" && publication != "" && rate != "" ) 
						{
							var ListDetails =[
												$('#ddlclass option:selected').text(),
												subject,name,publication,rate,
												$('input[name=radiobutton]:checked').val()
										     ];
							$('#btnsubmit').prop('disabled','disabled');
							var jsonText = JSON.stringify({ ilist: ListDetails });
							$.ajax
							({
								type: "POST",
								data: jsonText,
								url: "BookStockMaster.aspx/InsertupdateWorkBookDetails",
								contentType: "application/json; charset=utf-8",
								dataType: "json",
								async: false,
								success: function(msg)
								{
									result = msg.d;
								},
								error: function(msg) 
								{
									jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
									});
									return;
								}
							});
						}
					}
				}
			});
		});
		if (result != "") 
		{
			if (result != "Error") 
			{
				if (result != "null" && result != null) 
				{
					if (result == "-2") {
						jAlert('Workbook details already exists.', 'Information Message', function(r) {
						});
					}
					else {
						switch (result) {
							case "1":
								jAlert('Workbook details inserted.', 'Information Message', function(r) {
								});
								break;
							case "2":
								jAlert('Workbook details updated.', 'Information Message', function(r) {
								});
								break;
							default:
								jAlert('Workbook details not updated.', 'Information Message', function(r) {
								});
								break;
						}
					}
				}
				else {
					jAlert('Error occured while inserting course details', 'Error Message', function(r) {
					});
					return;
				}
			}
			else {
				jAlert('Error occured while inserting Workbook details', 'Error Message', function(r) {
				});
				return;
			}
		}
		else 
		{
			jAlert('Operation not executed, contact to administrator..', 'Error Message', function(r) {
			});
			return;
		}
	}
	function FunctionDelete() 
	{
		$.ajax({
			type: "POST",
			url: "BookStockMaster.aspx/FunctionDelete",
			data: "{strclass:'"+$('#ddlclass option:selected').text()+"'}",
			contentType: "application/json; charset=utf-8",
			dataType: "json",
			async: false,
			success: function(msg) 
			{

			},
			error: function() {
				jAlert('Loading Error', 'Error Message', function(r) { //$('#txtbatchno').focus();
				 });
			}
		});
	}
	function fninsertNoteBook() 
	{
		var table = document.getElementById('NoteBookTable');
		var count = table.rows.length;
		if($('#txtbatchno_notebook')[0].value=="")
		{
		    jAlert('Please enter the Section code', 'Error Message', function (r) 
			{
			   $('#txtbatchno_notebook').focus();  
			});
			return;
		}
		else if($('#ddlclass_notebook option:selected').val()=="0")
		{
			jAlert('Please Select the class ', 'Error Message', function(r) {
				 $('#ddlclass_notebook').focus(); 
			});
			return;
		}
		if (count == 1) 
		{
				alert('Please add course details.');
		}
		var result;
		var rows = $('#NoteBookTable tr:gt(0)');
		if ($('input[name=radiobutton1]:checked').val() == "4")
		FunctionDeleteNoteBook();
		rows.each(function(index) 
		{
			var notebook="",pages="",quantity="",rate=0,subject="";
			$(this).children("td").each(function() 
			{
				if (this.childNodes.length > 0) 
				{
					if (this.childNodes[0].type == "text") 
					{
					  //  alert(this.childNodes[0].value);
						if (this.childNodes[0].name == "notebook") 
						{
							notebook = this.childNodes[0].value;
							if (notebook == "") 
							{
								jAlert('Please enter notebook name', 'Information Message', function(r) {
									this.childNodes[0].focus();
								});
								return;
							}
						}
						else if (this.childNodes[0].name == "subject") 
						{
							subject = this.childNodes[0].value;
							if (subject == "") 
							{
								jAlert('Please enter the subject', 'Information Message', function(r) {
									this.childNodes[0].focus();
								});
								return;
							}
						}
					   else if (this.childNodes[0].name == "pages") 
					   {
							pages = this.childNodes[0].value;
							if (pages == "") 
							{
								jAlert('Please enter the pages', 'Information Message', function(r) {
									this.childNodes[0].focus();
								});
								return;
							}
						}
//						else if (this.childNodes[0].name == "quantity") 
//						{
//							quantity = this.childNodes[0].value;
//							if (quantity == "") 
//							{
//								jAlert('Please enter the quantity', 'Information Message', function(r) {
//									this.childNodes[0].focus();
//								});
//								return;
//							}
//						}
						else if (this.childNodes[0].name == "rate")
						{
							rate = this.childNodes[0].value;
							if (rate == "") 
							{
								jAlert('Please enter the rate', 'Information Message', function(r) {
									this.childNodes[0].focus();
								});
								return;
							}
						}
//						if (notebook != "" && pages != "" && quantity != "" && rate != "" && subject!="") {
                        if (notebook != "" && pages != ""  && rate != "" && subject!="") {
						var ListDetails = [
								$('#ddlclass_notebook option:selected').text(),
								notebook,pages,0,rate,subject];
						$('#btnSubmit_NoteBook').prop('disabled','disabled');
						var jsonText = JSON.stringify({ ilist: ListDetails });
							$.ajax
							({
								type: "POST",
								data: jsonText,
								url: "BookStockMaster.aspx/InsertupdateNoteBookDetails",
								contentType: "application/json; charset=utf-8",
								dataType: "json",
								async: false,
								success: function(msg)
								{
									result = msg.d;
								},
								error: function(msg) 
								{
									jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
									});
									return;
								}
							});
						}
					}
				}
			});
		});
		if (result != "") 
		{
			if (result != "Error") 
			{
				if (result != "null" && result != null) 
				{
					if (result == "-2") {
						jAlert('Notebook details already exists.', 'Information Message', function(r) {
						 });
					}
					else
					{
						switch (result) {
							case "1":
								jAlert('Notebook details inserted.', 'Information Message', function(r) {
//									$('#ddlclass_notebook').prop('disabled','disabled');
								});
								break;
							case "4":
								jAlert('Notebook details updated.', 'Information Message', function(r) {
//								    $('#ddlclass_notebook').prop('disabled','disabled');
								});
								break;
							default:
								jAlert('Notebook details not updated.', 'Information Message', function(r) {
							  
								});
								break;
						}
					}
				}
				else 
				{
					jAlert('Error occured while inserting course details', 'Error Message', function(r) {
						//$('#txtbatchno').focus();
					});
					return;
				}
			}
			else {
				jAlert('Error occured while inserting course details', 'Error Message', function(r) {
					//$('#txtbatchno').focus();
				});
				return;
			}
		}
		else {
			jAlert('Operation not executed, contact to administrator..', 'Error Message', function(r) {
				//ClearForm();
			});
			return;
		}
	}
	function FunctionDeleteNoteBook() 
	{
		$.ajax({
			type: "POST",
			url: "BookStockMaster.aspx/FunctionDeleteNoteBook",
			data: "{strclass:'"+$('#ddlclass_notebook option:selected').val()+"'}",
			contentType: "application/json; charset=utf-8",
			dataType: "json",
			async: false,
			success: function(msg) 
			{
			},
			error: function() 
			{
				jAlert('Loading Error', 'Error Message', function(r) { //$('#txtbatchno').focus();
				 });
			}
		});
	}
	function fnGetExistingDetailsNoteBook()
	{
	    if($('#txtbatchno_notebook')[0].value=="")
		{
		    jAlert('Please Enter Section.', 'Information Message', function (r) 
			{
				$('#txtbatch_notebook').focus();
			});
			return;
		}
		else if($('#ddlclass_notebook option:selected').val()=="0")
		{
			jAlert('Please select class.', 'Information Message', function(r) 
			{
				$('#ddlclass_notebook').focus();
			});
			return;
	   }
		$.ajax({
			type: "POST",
			url: "BookStockMaster.aspx/GetExistingDetailsNoteBook",
			data: "{strclass:'"+$('#ddlclass_notebook option:selected').text()+"'}",
			contentType: "application/json; charset=utf-8",
			dataType: "json",
			success: function(msg) 
			{
				if (msg.d.length > 0) 
				{                        
					addTableRowwithvalueNoteBook('#NoteBookTable', msg);
				} 
				else 
				{
					deleteRow('NoteBookTable', 0);
					jAlert('Record not found', 'Information Message', function(r) { });

				}
			},
			error: function() {
				jAlert('Loading Error', 'Error Message', function(r) { deleteRow('CodeTable', 0);  });
			}
		});
	}
	function addTableRowNotebook(jQtable, count) 
	{
		var table = document.getElementById(jQtable.replace('#', ''));
		jQtable = $(jQtable);
		count = table.rows.length ;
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
						tds += createcheckBox(count, "_" + count);
						tds += "</td>";
						break;
					case 1:
						tds += "<td style='width:5%;'align='center'>";
						tds += count;
						tds += "</td>";
						break;
					case 2:
						tds += "<td style='width:10%;'align='center' >";
						tds += createTextboxwithvalue(count, "subject", "300px",'');
						tds += "</td>";
						break
					case 3:
						tds += "<td style='width:10%;'align='center' >";
					 tds += createTextboxwithvalue(count, "notebook", "300px", '');
						tds += "</td>";
						break;
						
				   case 4:
						tds += "<td style='width:5%;'align='center' >";
						tds += createNumericTextbox(count, "pages", "50px", 3);
					 
						tds += "</td>";
						break;
//					case 5:
//						tds += "<td style='width:5%;'align='center' >";
//						tds += createNumericTextbox(count, "quantity", "50px", 4);
//						tds += "</td>";
//						break;
					case 5:
						tds += "<td style='width:5%;'align='left' >";
						tds += createNumericTextbox(count, "rate", "50px", 4);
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
		//add keydownenven to textbox
		$('#NoteBookTable tr:last input:text').each(function(index) {
			var textbox = $(this)[0];
			keypress(textbox);
		});
	}
	function addTableRowwithvalueNoteBook(jQtable, msg) 
	{
		deleteRow('NoteBookTable', 0);
		var table = document.getElementById(jQtable.replace('#', ''));
		jQtable = $(jQtable);
		for (var z = 0; z < msg.d.length; z++) 
		{
			var count = table.rows.length ;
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
							tds += createcheckBox(count, "_" + count);
							tds += "</td>";
							break;
						case 1:
							tds += "<td style='width:5%;'align='center'>";
							tds += count;
							tds += "</td>";
							break;
						 case 2:
							tds += "<td style='width:10%;'align='center' >";
							tds += createTextboxwithvalue(count, "subject", "300px",msg.d[z].Subject );
							tds += "</td>";
							break
						case 3:
							tds += "<td style='width:10%;'align='center' >";
						 tds += createTextboxwithvalue(count, "notebook", "300px",msg.d[z].Notebook_name );
							tds += "</td>";
							break;
							
					   case 4:
							tds += "<td style='width:5%;'align='center' >";
							tds += createNumericTextboxwithvalue(count, "pages", "50px", 3,msg.d[z].page );
						 
							tds += "</td>";
							break;
//						case 5:
//							tds += "<td style='width:5%;'align='center' >";
//							tds += createNumericTextboxwithvalue(count, "quantity", "50px", 4,msg.d[z].Quantity );
//							tds += "</td>";
//							break;
						case 5:
							tds += "<td style='width:5%;'align='left' >";
							tds += createNumericTextboxwithvalue(count, "rate", "50px", 4,msg.d[z].Rate);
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
		//add keydownenven to textbox
		$('#NoteBookTable input:text').each(function(index) {
			var textbox = $(this)[0];
			keypress(textbox);
		});
	}
	function addTableRowOrderbook(jQtable, count) 
	{
//		var table = document.getElementById(jQtable.replace('#', ''));
//		jQtable = $(jQtable);
//		count = table.rows.length ;
//		jQtable.each(function() 
//		{
//			var $table = $(this);
//			// Number of td's in the last table row         
//			var n = $('tr:last td', this).length + 1;
//			var tds;
//			if (((count) % 2) === 0)
//				tds = "<tr class='odd'>";
//			else
//				tds = "<tr class='even'>";
//			for (var i = 0; i < n; i++) 
//			{
//				switch (i) 
//				{
//					case 0:
//						tds += "<td style='width:5%;'align='center'>";
//						tds += createcheckBox(count, "_" + count);
//						tds += "</td>";
//						break;
//					case 1:
//						tds += "<td style='width:5%;'align='center'>";
//						tds += count;
//						tds += "</td>";
//						break;
//					case 2:
//						tds += "<td style='width:10%;'align='center' >";
//						tds += createTextboxwithvalue(count, "subject", "300px",'');
//						tds += "</td>";
//						break
//					case 3:
//						tds += "<td style='width:10%;'align='center' >";
//					 tds += createTextboxwithvalue(count, "Name", "300px", '');
//						tds += "</td>";
//						break;
//						
//				   case 4:
//						tds += "<td style='width:5%;'align='center' >";
//						tds += createNumericTextbox(count, "Publication", "50px", 3);
//					 
//						tds += "</td>";
//						break;
//					case 5:
//						tds += "<td style='width:5%;'align='center' >";
//						tds += createNumericTextbox(count, "Rate", "50px", 4);
//						tds += "</td>";
//						break;
//					case 6:
//						tds += "<td style='width:5%;'align='left' >";
//						tds += createNumericTextbox(count, "rate", "50px", 4);
//						tds += "</td>";
//						break;
//				}
//			}

//			tds += '</tr>';

//			if ($('tbody', this).length > 0) {
//				$('tbody', this).append(tds);
//			}
//			else {
//				$(this).append(tds);
//			}

//		});
//		//add keydownenven to textbox
//		$('#NoteBookTable tr:last input:text').each(function(index) {
//			var textbox = $(this)[0];
//			keypress(textbox);
//		});
	}
	function fnGetOrderDetails()
	{
        if ($('#txtbatchno_order')[0].value=="")
		{
		    jAlert('Please Enter Section.', 'Information Message', function (r) 
			{
				$('#txtbatchno_order').focus();
			});
			return;
		}
		else if($('#ddlclass_order option:selected').val()=="0")
		{
			jAlert('Please select class.', 'Information Message', function(r) 
			{
				$('#ddlclass_order').focus();
			});
			return;
	    }
        $.ajax({
                type: "POST",
                url: "BookStockMaster.aspx/GetOrderDetails",
                data: "{strclass:'"+$('#ddlclass_order option:selected').text()+"',Ordered_date:'"+$('#txtdate')[0].value+"',isUpdated:'"+ $('input[name=radiobutton2]:checked').val() +"'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) 
                {
                    if (msg.d.length > 0) 
                    {
                        if ($('input[name=radiobutton2]:checked').val() == "6")
                        {
                            addTableRowOrder('#OrderTable', msg,1);
                        }
                        else                        
                            addTableRowOrder('#OrderTable', msg,0);
                    } 
                    else 
                    {
                        deleteRow('OrderTable', 0);
                        jAlert('Record not found', 'Information Message', function(r) { });
                    }
                },
                error: function()
                 {
                    jAlert('Loading Error', 'Error Message', function(r) {});
                }
		  });
	}
	function addTableRowOrder(jQtable, msg,isUpdated) 
	{
		deleteRow('OrderTable');
	    var table = document.getElementById(jQtable.replace('#', ''));
		jQtable = $(jQtable);
		for (var z = 0; z < msg.d.length; z++) 
		{
			var count = table.rows.length ;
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
							tds += "<td style='width:5%;'align='center' >";
							tds += count;
							tds += "</td>";
							break;
						case 1:
							tds += "<td style='width:10%;'align='center' >";
							tds += msg.d[z].Subject;
							tds += "</td>";
							break;      
						case 2:
							tds += "<td style='width:10%;'align='center' >";
							 tds += msg.d[z].Name;
							tds += "</td>";
							break;
						case 3:
							tds += "<td style='width:10%;'align='center' >";
							 tds += msg.d[z].Publication;
							tds += "</td>";
							break;
					    case 4:
							tds += "<td style='width:5%;'align='center' >";
							tds += msg.d[z].Rate;
							tds += "</td>";
							break;
					    case 5:
							tds += "<td style='width:5%;'align='center' >";
								if(msg.d[z].Name=="-")
								{
									tds +="-";
								}
								else
								{
									if(isUpdated==1)
									{
										tds += "<input name='quantity' id='txtQuantity" +"_" + msg.d[z].Order_ID_wb + "_" +msg.d[z].Workbook_ID+"_" +"1"+ "' type='text'  onfocus='DoFocus(this);' onblur='DoBlur(this);' class='inputText' maxlength='4' style='width:50px;'/>";
									}
									else
									{
										 tds += "<input name='quantity' id='txtQuantity" +"_" + msg.d[z].ID + "_" +msg.d[z].Workbook_ID+"_" +"1"+ "' type='text'  onfocus='DoFocus(this);' onblur='DoBlur(this);' class='inputText' maxlength='4' style='width:50px;' />";
									}
								}
							tds += "</td>";
							break;
					    case 6:
							tds += "<td style='width:2%;'align='center' >";
							tds += "</td>";
							break;
					    case 7:
							tds += "<td style='width:10%;'align='center' >";
							tds += msg.d[z].NoteBookName;
							tds += "</td>";
							break;
					    case 8:
							tds += "<td style='width:5%;'align='center' >";
							tds += msg.d[z].page;
							tds += "</td>";
							break;
					    case 9:
							tds += "<td style='width:5%;'align='center' >";
							if(msg.d[z].NotebookRate=="-")
							{
								tds +="-";
							}
							else
							{
//								var rate = parseInt(msg.d[z].NotebookRate);
//								var quantity=parseInt(msg.d[z].Quantity);
//								rate= parseFloat(rate/quantity);
								tds += msg.d[z].NotebookRate;
							}
						   tds += "</td>";
							break;
					    case 10:
							tds += "<td style='width:5%;'align='center' >";
							if(msg.d[z].Quantity=="-")
							{
								tds +="-";
							}
							else
							{
								if(isUpdated==1)
								{
									tds += "<input name='quantity' id='txtQuantity" +"_" + msg.d[z].Order_ID_nb + "_" +msg.d[z].Notebook_ID+"_" +"2"+ "' type='text'  onfocus='DoFocus(this);' onblur='DoBlur(this);' class='inputText' maxlength='4' style='width:50px;' />";
								}
								else{
									tds += "<input name='quantity' id='txtQuantity" +"_" + msg.d[z].ID + "_" +msg.d[z].Notebook_ID+"_" +"2"+ "' type='text'  onfocus='DoFocus(this);' onblur='DoBlur(this);' class='inputText' maxlength='4' style='width:50px;'/>";
								}
							}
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
	 //add keydownenven to textbox
		$('#OrderTable input:text').each(function(index) 
		{
			var textbox = $(this)[0];
			keypress(textbox);
		});
	}
    function fnInsertUpdateOrder() 
    {
		if ($('#txtdate')[0].value == "") 
		{
			jAlert('Please enter Date', 'Information Message', function(r) {
				$('#txtdate').focus();
			});
			return;
		}
		else if ($('#txtbatchno_order')[0].value == "") 
		{
		    jAlert('Please enter Section code', 'Information Message', function (r) {
				$('#txtbatchno_order').focus();
			});
			return;
		}
		else if($('#ddlclass_order option:selected').val()=="0")
		{
			jAlert('Please Select the class ', 'Information Message', function(r) {
				 $('#ddlclass_order').focus(); 
			});
			return;
		}
		var table = document.getElementById('OrderTable');
		var count = table.rows.length
	    if (count == 1) 
	    {
			alert('Please add course details.');
		}
		var result;
		var rows = $('#OrderTable tr:gt(0)');
		rows.each(function(index) 
		{
			var quantity,quantity_notebook;
			$(this).children("td").each(function() 
			{
				if (this.childNodes.length > 0) 
				{
					if (this.childNodes[0].type == "text") 
					{
					  //  alert(this.childNodes[0].value);
						if (this.childNodes[0].name == "quantity")
						{
							notebook = this.childNodes[0].value;
							var splitValue = this.childNodes[0].id.split('_');
							if (notebook == "") 
							{
								jAlert('Please enter the quantity', 'Information Message', function(r) {
									this.childNodes[0].focus();
								});
								return;
							}
						}
						 
						    var ListDetails = [
						
                        $('#ddlclass_order option:selected').text(),
						splitValue[2],
						splitValue[3],
						notebook,
						$('#txtdate')[0].value,
						$('input[name=radiobutton2]:checked').val(),
						splitValue[1]];
						$('#btnsubmit_order').prop('disabled','disabled');
						var jsonText = JSON.stringify({ ilist: ListDetails });

						$.ajax
						({
							type: "POST",
							data: jsonText,
							url: "BookStockMaster.aspx/InsertupdateOrderDetails",
							contentType: "application/json; charset=utf-8",
							dataType: "json",
							async: false,
							success: function(msg) 
							{
								result = msg.d;
							},
							error: function(msg) 
							{
								jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
									//ClearForm();
								});
								return;
							}
						});
				    }
				}
			});
		});
		if (result != "") 
		{
			if (result != "Error") 
			{
				if (result != "null" && result != null) 
				{
					if (result == "-2") 
					{
						jAlert('Books details already exists.', 'Information Message', function(r) {
						});
					}
					else 
					{
						switch (result)
						{
							case "1":
								jAlert('Books details inserted.', 'Information Message', function(r) 
								{
									$('#btnsubmit_order').prop('disabled', 'disabled');
//									$('#ddlclass_order').prop('disabled', 'disabled')

								});
								break;
							case "4":
								jAlert('Books details updated.', 'Information Message', function(r) {
								   $('#btnsubmit_order').prop('disabled', 'disabled');
//									$('#ddlclass_order').prop('disabled', 'disabled')
								});
								break;
							default:
								jAlert('Books details not updated.', 'Information Message', function(r) 
								{
									$('#btnsubmit_order').prop('disabled', null);
//									$('#btndownload').prop('disabled', 'disabled');
								});
								break;
						}
					}
				}
				else 
				{
					jAlert('Error occured while inserting course details', 'Error Message', function(r) {
						//$('#txtbatchno').focus();
					});
					return;
				}
			}
			else {
				jAlert('Error occured while inserting course details', 'Error Message', function(r) {
					//$('#txtbatchno').focus();
				});
				return;
			}
		}
		else 
		{
			jAlert('Operation not executed, contact to administrator..', 'Error Message', function(r) {
				//ClearForm();
			});
			return;
		}
	}
	function fnDownloadFile() 
	{
		$.ajax({
			type: "POST",
			url: "BookStockMaster.aspx/DownloadFile",
			data: "{strclass:'"+$('#ddlclass_order option:selected').val()+"',date:'"+$('#txtdate')[0].value+"'}",
			contentType: "application/json; charset=utf-8",
			dataType: "json",
			success: function(msg) 
			{
					getExcelFile(0);
			},
			error: function() 
			{
				jAlert('Loading Error', 'Error Message', function(r) { //$('#txtbatchno').focus();
				 });
			}
		});
	}
    </script>
    
    <input type="hidden" id="hiddenNoteBookID" enableviewstate="true" />
    <input type="hidden" id="hiddenWorkBookID" enableviewstate="true" />
    <div class="form" id="dvform">
    <div class="header" style="padding-left:38%;background-color:#060613">
    <a href="BookStockMaster.aspx" > <input type="radio" value="9" id="rbtmonth"  class="inputRadio"  checked="checked"
            name="menu" onclick="window.open('BookStockMaster.aspx','_self');" />&nbsp;&nbsp;BOOK STOCK&nbsp;&nbsp;</a>
        <a href="UniformSetMaster.aspx"><input type="radio" value="3"  id="rbtcomputer" class="inputRadio"
           name="menu" onclick="window.open('UniformSetMaster.aspx','_self');" />&nbsp;&nbsp;UNIFORM STOCK</a>
           </div>
        <ul id="tabs">
            <li><a  href="#Workbook">Work-Book Master</a></li>
            <li><a  href="#Notebook">Note-Book Master </a></li>
            <li><a  href="#Order_books">Order Books Master </a></li>
        </ul>
        <div id="Workbook" class="tab-section">
            <div class="header" style="background-color:#D6E5F5;color:#050D14;">
                <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
                    onclick="OnRadioClick(this);" />&nbsp;&nbsp;ADDITION
                <input type="radio" value="2" id="rbtexisting" class="inputRadio" name="radiobutton"
                    onclick="OnRadioClick(this);" />&nbsp;&nbsp;UPDATION
            </div>
            <table class="data-table" width="100%" id="table1">
                <tr>
                    <td class="Label" align="right" style="width: 40%;">
                        Section Code&nbsp;&nbsp;
                    </td>
                    <td>
                        <input id="txtbatchno" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" style="width: 130px"/>
                    </td>
                    <td class="Label" align="left" colspan="2">
                        <table>
                            <tr>
                                <td class="Label" id="txtbatchfor">
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td class="Label" align="right">
                        Standard&nbsp;&nbsp;
                    </td>
                    <td class="Label" align="left" colspan="2">
                        <select id="ddlclass" onchange="fnGetExistingDetails()" style="width: 130px;">
                            <option value="0">Select</option>
                        </select>
                    </td>
                </tr>
                <tr>
                    <td colspan="4" style="height: 10px;">
                    </td>
                </tr>
                <tr>
                    <td colspan="4" class="Label" align="left">
                        <input id="plus" type="button" value="+&nbsp;" onclick=" addTableRow('#WorkBookTable',0);"
                            style="height: 20px; width: 30px; text-align: center;" title='Add subject details'
                            onmouseover='this.tiltle' />
                        <input id="minus" type="button" value="&nbsp;-&nbsp;" onclick="deleteRow('WorkBookTable',1)"
                            style="height: 20px; width: 30px; text-align: center;" title='Remove checked enter subject details'
                            onmouseover='this.tiltle' />
                    </td>
                </tr>
            </table>
            <table class="data-table" id="WorkBookTable">
                <tr>
                    <td class="Label" style="width: 1%;" align="center">
                    </td>
                    <td class="Label" style="width: 5%;" align="center">
                        Sr
                    </td>
                    <td class="Label" style="width: 20%;" align="center">
                        Subjects
                    </td>
                    <td class="Label" style="width: 20%;" align="center">
                        Work-Book Name
                    </td>
                    <td class="Label" style="width: 20%;" align="center">
                        Publication
                    </td>
                    <td class="Label" style="width: 5%;" align="center">
                        Rate
                    </td>
                </tr>
            </table>
            <table class="data-table">
                <tr>
                    <td align="center">
                        <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fninsertWorkbook();" />
                        <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="OnRadioClick(rbtnew);" />
                        <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                    </td>
                </tr>
            </table>
        </div>
        <div id="Notebook" class="tab-section" style="display: none">
            <div class="header" style="background-color:#D6E5F5;color:#050D14;">
                <input type="radio" value="3" id="rbtnew_notebook" checked="checked" class="inputRadio"
                    name="radiobutton1" onclick="OnRadioClick(this);" />&nbsp;&nbsp;ADDITION
                <input type="radio" value="4" id="rbtexisting_notebook" class="inputRadio" name="radiobutton1"
                    onclick="OnRadioClick(this);" />&nbsp;&nbsp;UPDATION
            </div>
            <table class="data-table" width="100%" id="table2">
                <tr>
                    <td class="Label" align="right" style="width: 40%;">
                        SectionCode&nbsp;&nbsp;
                    </td>
                    <td>
                        <input id="txtbatchno_notebook" onfocus="DoFocus(this);" onblur="DoBlur(this);" style="width: 130px" class="inputText" />
                    </td>
                    <td class="Label" align="left" colspan="2">
                        <table>
                            <tr>
                                <td class="Label" id="Td1">
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td class="Label" align="right">
                        Standard&nbsp;&nbsp;
                    </td>
                    <td class="Label" align="left" colspan="2">
                        <select id="ddlclass_notebook" style="width: 130px;">
                            <option value="0">Select</option>
                        </select>
                    </td>
                </tr>
                <tr>
                    <td colspan="4" style="height: 10px;">
                    </td>
                </tr>
                <tr>
                    <td colspan="4" class="Label" align="left">
                        <input id="Button1" type="button" value="+&nbsp;" onclick="addTableRowNotebook('#NoteBookTable',0);"
                            style="height: 20px; width: 30px; text-align: center;" title='Add subject details'
                            onmouseover='this.tiltle' />
                        <input id="Button2" type="button" value="&nbsp;-&nbsp;" onclick="deleteRow('NoteBookTable',1)"
                            style="height: 20px; width: 30px; text-align: center;" title='Remove checked enter subject details'
                            onmouseover='this.tiltle' />
                    </td>
                </tr>
            </table>
            <table class="data-table" id="NoteBookTable">
                <tr>
                    <td class="Label" style="width: 1%;" align="center">
                    </td>
                    <td class="Label" style="width: 5%;" align="center">
                        Sr
                    </td>
                    <td class="Label" style="width: 20%;" align="center">
                        Subject
                    </td>
                    <td class="Label" style="width: 20%;" align="center">
                        Note-Book Name
                    </td>
                    <td class="Label" style="width: 5%;" align="center">
                        Pages
                    </td>
                    <%--<td class="Label" style="width: 5%;" align="left">
                        Quantity
                    </td>--%>
                    <td class="Label" style="width: 5%;" align="left">
                        Rate
                    </td>
                </tr>
            </table>
            <table class="data-table">
                <tr>
                    <td align="center">
                        <input class="button" id="btnSubmit_NoteBook" value="Submit" type="button" onclick="fninsertNoteBook();" />
                        <input class="button" id="btnClear_NoteBook" value="Clear" type="button" onclick="OnRadioClick(rbtnew_notebook);" />
                    </td>
                </tr>
            </table>
        </div>
        <div id="Order_books" class="tab-section" style="display: none">
            	<div class="header" style="background-color:#D6E5F5;color:#050D14;">
                    <input type="radio" value="5" id="rbtnew_order" checked="checked" class="inputRadio" name="radiobutton2"
                        onclick="OnRadioClick(this);" />&nbsp;&nbsp;ADDITION
                    <input type="radio" value="6" id="rbtexisting_order" class="inputRadio" name="radiobutton2"
                        onclick="OnRadioClick(this);" />&nbsp;&nbsp;UPDATION
                </div>
            <table class="data-table" width="100%" id="table3">
                <tr>
                    <td class="Label" align="right" style="width: 40%;">
                        Date
                    </td>
                    <td>
                        <input id="txtdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" style="width: 130px" class="inputText" />
                    </td>
                </tr>
                <tr>
                    <td class="Label" align="right" style="width: 40%;">
                        SectionCode&nbsp;&nbsp;
                    </td>
                    <td>
                        <input id="txtbatchno_order" onfocus="DoFocus(this);" style="width: 130px" onblur="DoBlur(this);" class="inputText" />
                    </td>
                </tr>
                <tr>
                    <td class="Label" align="right">
                        Standard&nbsp;&nbsp;
                    </td>
                    <td class="Label" align="left" colspan="2">
                        <select id="ddlclass_order" onchange="fnGetOrderDetails(6)" style="width: 130px;">
                            <option value="0">Select</option>
                        </select>
                    </td>
                </tr>
            </table>
            <table class="data-table" id="OrderTable">
                <tr>
                    <td class="Label" style="width: 5%;" align="center">
                        Sr
                    </td>
                    <td class="Label" style="width: 10%;" align="center">
                        Subjects
                    </td>
                    <td class="Label" style="width: 10%;" align="center">
                        Work-Book
                    </td>
                    <td class="Label" style="width: 10%;" align="center">
                        Publication
                    </td>
                    <td class="Label" style="width: 5%;" align="center">
                        Rate
                    </td>
                    <td class="Label" style="width: 5%;" align="center">
                        Quantity
                    </td>
                    <td class="Label" style="width: 2%;" align="center">
                    </td>
                    <td class="Label" style="width: 10%;" align="center">
                        Note-Book
                    </td>
                    <td class="Label" style="width: 5%;" align="center">
                        Pages
                    </td>
                    <td class="Label" style="width: 5%;" align="center">
                        Rate
                    </td>
                    <td class="Label" style="width: 5%;" align="center">
                        Quantity
                    </td>
                </tr>
            </table>
            <table class="data-table">
                <tr>
                    <td align="center">
                        <input class="button" id="btnsubmit_order" value="Submit" type="button" onclick="fnInsertUpdateOrder();" />
                        <input class="button" id="btndownload" value="DownLoad File" type="button" disabled="disabled"
                            onclick="fnDownloadFile()" />
                        <input class="button" id="Button4" value="Clear" type="button" onclick="OnRadioClick(rbtnew_order);" />
                    </td>
                </tr>
            </table>
        </div>
    </div>
    </asp:Content>
