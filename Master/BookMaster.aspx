<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="BookMaster.aspx.cs" Inherits="Master_BookMaster"  %>
    

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <link href="../App_Themes/datepicker.css" rel="stylesheet" type="text/css" />

    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>

    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>

    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>

   <%-- <script src="../js/bootstrap-datepicker.js" type="text/javascript"></script>--%>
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
      	color:#E8FAFA;
      }
      a:hover 
      {
      	color:#ABD5DA;
      	text-decoration:none;
      }
</style>
    <script type="text/javascript" language="javascript">

        $(document).ready(function () {
            $('#trchkdetails1').hide();
            $('#trchkdetails2').hide();
            $('#trchkdetails3').hide();
            $('#trchkdetails4').hide();

            fnGetCategory();
            $('#txtbookcode').hide();
            GetMenuSubmDetails("48");
            var Controlarr = new Array("#btnsubmit", "#rbtexisting", "", "", "");
            fnAccessApply(Controlarr);
            $('#txtbookname').focus();
           // $('#txtyear').mask('9999', { placeholder: 'yyyy' });
            $('#txtbookname').focus();
            $('#txtchequedate').blur(function () {
                return validateDate($("#txtchequedate")[0].value, "#txtchequedate")
             });

            $("#txtdate").blur(function () {
                return validateDate($("#txtdate")[0].value, "#txtdate");
            });
            $("#txtdate").blur(function () {
                return validateDate($("#txtdate")[0].value, "#txtdate");
            });
            $('#txtdate').datepicker({
                showOn: "button",
                buttonImage: "../Images/calendar.gif",
                buttonImageOnly: true,
                buttonText: "Select date",
                dateFormat: 'dd/mm/yy'
            });

            $("#txtdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtchequedate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $('#txtdate')[0].value = fngetDate();
            $('#txtbookcodename').bind('keydown', function (e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('input[name=radiobutton]:checked').val() == "3") {
                        if ($('#txtbookcodename')[0].value != "") {
                            if ($('#txtbookcodename')[0].value.length < 3) {
                                fngetdataOnBatchCodeEnter();
                            }
                            else
                                fngetdatafordelete();
                        }
                    }
                }
            });
        });

        function fnpaymentmode(control) {
       
            if (control.value == "1") {
                $('#trchkdetails1').hide();
                $('#trchkdetails2').hide();
                $('#trchkdetails3').hide();
                $('#trchkdetails4').hide();



            }
            else {
                $('#trchkdetails1').show();
                $('#trchkdetails2').show();
                $('#trchkdetails3').show();
                $('#trchkdetails4').show();

            }
        }


	function validateDate(FromDate, FieldName) 
	{
		if (FromDate != "") {
			var filter = new RegExp("(0[123456789]|10|11|12|13|14|15|16|17|18|19|20|21|22|23|24|25|26|27|28|29|30|31)([/])(0[123456789]|10|11|12)([/])([1-2][0-9][0-9][0-9])");
			if (filter.test(FromDate)) {
			}
			else {
				jAlert('Please Enter valid date', 'Enter Valid Date', function(r) {
					$(FieldName)[0].value = "";
					$(FieldName).focus();
				});
			}
		}
	}
	function OnRadioClick(ratio) 
	{
		$('#hiddenID')[0].value="";
		$('#tdtotal')[0].innerHTML="";
		$('#table1 input:text').each(function(index) {
			var textbox = $(this)[0];
				textbox.value = "";
		});
		var Access = '<%= Session["Access"] %>';
		if(Access.toLowerCase()=="f" || Access.toLowerCase()=="m")
		$('#btnsubmit').prop('disabled',null);
		$('#ddlcategory').val("0");
		$('#txtbookcode').hide();
		$('#txtbookcode')[0].value="B";
		if (ratio.value == "3") 
		{
			$('#autocompleteTable').show();
			deleteRow('autocompleteTable'); 
		}
		else
		{
			$('#autocompleteTable').hide();
			if (ratio.value == "2") 
			{
				$('txtbookcode').prop('disabled',null);
				$('#txtbookcode')[0].value="";
				
				if($('#txtbookcode')[0].value!="")
				{
					if($('#txtbookcode')[0].value.length > 1){
						fngetBookcode($('#txtbookcode'));
					}    
				}
			}
			if (ratio.value == "2") 
			{
				$('#rbtexisting').attr('checked','checked');
				$('#rbtnew').prop('checked',null);                
				$('#table1').hide();
				$('#autocompleteTable').show();
				fnGetExistingDetails("0");
				$('#btnsubmit')[0].value="Update"; 
			}
			else
			{
				$('#btnsubmit')[0].value="Submit";
				$('#rbtnew').attr('checked','checked');
				$('#rbtexisting').prop('checked', null);
				$('#table1').show();
				$('#autocompleteTable').hide();
				$('#txtbooknames').focus();
				
			}
		} 
	}
	function fngetBookcode() 
	{
		$.ajax({
			type: "POST",
			url: "../MasterPage/Default.aspx/GetBooks",
			data: "{BookName:'"+$('#txtbookcode')[0].value+"'}",
			contentType: "application/json; charset=utf-8",
			dataType: "json",
			success: function(msg) 
			{
				$('#txtbookcode').autocomplete({ source: msg.d,
					select: function(event, ui) 
					{
							var loc_array = ui.item.value.split('|');
							$('#txtbookcode')[0].value = LTrim(RTrim(loc_array[0]));   
							$('#hiddenID')[0].value=LTrim(RTrim(loc_array[2]));    
							$('#txtbookcode').bind('keydown', function(e) 
							{
								var key = e.which;
								if (key == 13) {
								e.preventDefault();
								if($('input[name=radiobutton]:checked').val()=="2"){
								   if($('#txtbookcode')[0].value!=""){
									   fnGetExistingDetails();
								    }
								}
							}
						});
							return false;
					}
				});
			},
			error: function(msg) {
				jAlert('Error Description:'+msg.d, 'Error Message', function(r) {control.focus();
				});
				return;
			}
		});
	}
	function fninsertBookDetails() {
    debugger
		if($('#txtbookname')[0].value==""){
			jAlert('Please enter book name', 'Information Message', function(r) {
				$('#txtbookname').focus();
			});
			return;
		}
			
		if($('#ddlcategory option:selected').val()=="" || $('#ddlcategory option:selected').val() == "0"){
			jAlert('Please select category', 'Information Message', function(r) {
				$('#ddlcategory').focus();
			});
			return;
		}
		if($('#txtprice')[0].value=="" || parseFloat($('#txtprice')[0].value) == "0.00"){
			jAlert('Please enter amount', 'Information Message', function(r) {
				$('#txtprice').focus();
			});
			return;
		}
		if($('#txtquantity')[0].value==""){
			jAlert('Please enter quantity', 'Information Message', function(r) {
				$('#txtquantity').focus();
			});
			return;
		}
		if($('#txtracknumber')[0].value==""){
			jAlert('Please enter rack number', 'Information Message', function(r) {
				$('#txtracknumber').focus();
			});
			return;
		}
		var ListDetails = [
		   $('#txtbookname')[0].value,
		   $('#txtauthor')[0].value,
		   $('#txtISBN')[0].value,
		   $('#ddlcategory option:selected').val(),              
		   $('#txtyear')[0].value,
		   $('#txtdate')[0].value,//5
		   $('#tdtotal')[0].innerHTML,
		   $('#txtprice')[0].value,
		   $('#txtquantity')[0].value,
		   $('#txtpublicationname')[0].value,
		   $('#hiddenID')[0].value,
		   $('input[name=radiobutton]:checked').val(),
		   $('#txtbookcode')[0].value,//12
		   $('#txtracknumber')[0].value,
           $('#txttax')[0].value,
           $('#txtvendorname')[0].value,
           $('#txtbankname')[0].value,
           $('#txtbranchname')[0].value,
           $('#txtchequeno')[0].value,
           $('#txtchequedate')[0].value

		   ];
		$('#btnsubmit').prop('disabled','disabled');
		var jsonText = JSON.stringify({ ilist: ListDetails });
		$.ajax({
		    type: "POST",
		    data: jsonText,
		    url: "BookMaster.aspx/InsertupdateBookDetails",
		    contentType: "application/json; charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        debugger;
		        if (msg.d != "") {
		            if (msg.d != "Error") {
		                switch (msg.d) {
		                    case "-2":
		                        jAlert('Book Details already exists.', 'Information Message', function (r) {
		                            $('#btnsubmit').prop('disabled', null);
		                            $('#txtbookname').focus();
		                        });
		                        break;
		                    case "-3":
		                        jAlert('Book Details updated.', 'Information Message', function (r) {
		                        });
		                        break;
		                    case "null":
		                        jAlert('Book Details not updated.', 'Information Message', function (r) {
		                        });
		                        break;
		                    default:
		                        debugger;
		                        jAlert('Book Details inserted.', 'Information Message', function (r) {
		                            $('#txtbookcode')[0].value = msg.d;
		                        });
		                        OnRadioClick(ratio);
		                        break;
		                }
		            }
		            else {
		                jAlert('Error occured while inserting book details', 'Error Message', function (r) {
		                });
		                return;
		            }
		        }
		        else {
		            jAlert('Operation not executed, contact to administrator..', 'Error Message', function (r) {
		            });
		            return;
		        }
		    },
		    error: function (msg) {
		        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
		        });
		        return;
		        return;
		    }
		});
	}
	function fnGetExistingDetails(ID) 
	{
		$.ajax({
			type: "POST",
			url: "BookMaster.aspx/GetExistingBookDetails",
			data: "{ID:'" + ID + "'}",
			contentType: "application/json; charset=utf-8",
			dataType: "json",
			success: function(msg)  
			{
				if (msg.d.length > 0) 
				{
					if(ID=="0")
					{
						deleteRow('autocompleteTable');
					   $('#autocompleteTable').show();   
					   addTableRow('#autocompleteTable',msg); 
					   $('#autocompleteTable').show();
					}   
					else
					{
						deleteRow('autocompleteTable');
						$('#autocompleteTable').hide();
						AssignvalueTextBoxes(msg.d[0]);
					}  
				} 
				else 
				{
					jAlert('Record not found', 'Information Message', function(r) { $('#txtcode').focus(); });
				}
			},
			error: function() {
			jAlert('Loading Error', 'Error Message', function(r) { $('#txtbookcode').focus(); }); 
			}
		});
	}
	function AssignvalueTextBoxes(item) {
    debugger
		   $('#table1').show();
		   $('#txtbookcode')[0].value=item.BatchCode;
		   $('#txtbookname')[0].value=item.BookName;
		   $('#txtauthor')[0].value=item.Author;
		   $('#txtISBN')[0].value=item.ISBN;
		   $('#ddlcategory').val(item.Category);             
		   $('#txtyear')[0].value=item.PublishYear;
		   $('#txtdate')[0].value=item.Date;
		   $('#tdtotal')[0].innerHTML=item.TotalFee;
		   $('#txtprice')[0].value=item.TutionFee;
		   $('#txtquantity')[0].value=item.Quantity;
		   $('#txtpublicationname')[0].value=item.Publication;
		   $('#hiddenID')[0].value=item.ID;
		   $('#txtracknumber')[0].value=item.Remarks;
		   $('#txtbookname').focus();
		   $('#txttax')[0].value = item.ServiceTax;
		   $('#txtvendorname')[0].value = item.vendor;
		   $('#txtbankname')[0].value = item.BankName;
		   $('#txtbranchname')[0].value = item.BranchName;
		   $('#txtchequeno')[0].value = item.cheque;
		   if ($('#txtchequeno')[0].value == "0" || $('#txtchequeno')[0].value == "" || $('#txtchequeno')[0].value == "null") {
		       $('#RadioCash').attr('checked', 'checked');
		   }
		   else {

		       $('#RadioCheque').attr('checked', 'checked');
		       fnpaymentmode('#RadioCheque');
           }
		   $('#txtchequedate')[0].value = item.ChequeDate;
	}
	function fngetdatafordelete() 
	{
		$('#autocompleteTable').show();
		deleteRow('autocompleteTable');
		var loc_array =$('#txtbookcode')[0].value.split('|');
		$('#txtbookcode')[0].value = loc_array[0];
		$.ajax({
			type: "POST",
			url: "BookMaster.aspx/GetExistingBookDetails",
			data: "{BookCode:'" + $('#txtbookcode')[0].value + "'}",
			contentType: "application/json; charset=utf-8",
			dataType: "json",
			success: function(msg) 
			{
				if (msg != "null" && msg != null) 
				{
					if (msg.d != "null" && msg.d != null) {
						if (msg.d.length > 0) {
							addTableRow('#autocompleteTable',msg);                            
						} else {
							jAlert('Record not found.', 'Information Message', function(r) {
								$('#txtbookcode').focus();
							});
						}
					 }
				}
			},
			error: function(msg) {
				alert(msg.d);
				$('#autocompleteTable').hide();
				$('#txtbookcode').focus();    
			}
		});
	}   
	function fngetdataOnBatchCodeEnter() 
	{
		$('#autocompleteTable').show();
		deleteRow('autocompleteTable');
		var loc_array =$('#txtbookcode')[0].value.split('|');
		$('#txtbookcode')[0].value = loc_array[0];
		$.ajax({
			type: "POST",
			url: "BookMaster.aspx/GetExistingBookOnEnter",
			data: "{BookCode:'" + $('#txtbookcode')[0].value + "'}",
			contentType: "application/json; charset=utf-8",
			dataType: "json",
			success: function(msg) 
			{
				if (msg != "null" && msg != null) {
					if (msg.d != "null" && msg.d != null) {
						if (msg.d.length > 0) {
							addTableRow('#autocompleteTable',msg);                            
						} else {
							jAlert('Record not found.', 'Information Message', function(r) {
								$('#txtbookcode').focus();
							});
						}
					 }
				}
			},
			error: function(msg) {
				alert(msg.d);
				$('#autocompleteTable').hide();
				$('#txtbookcode').focus();    
			}
		});
	}               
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
                var n = $('tr:last td', this).length + 1;
                var tds;
                if (((count) % 2) === 0)
                    tds = "<tr class='odd'>";
                else
                    tds = "<tr class='even'>";
                    for (var i = 0; i < n; i++) 
					{
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].BookName;
                                tds += "</td>";
                                break;
                           case 2:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Author;
                                tds += "</td>";
                                break;     
                           case 3:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].ISBN;
                                tds += "</td>";
                                break;
                                
                            case 4:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Publication;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].PublishYear;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Quantity;
                                tds += "</td>";
                                break;           
                           case 7:
                                tds += "<td style='width:10%;' align='center'>";
                                var Access = '<%= Session["Access"] %>';
                                if(Access.toLowerCase()=="f" || Access.toLowerCase()=="m")
                                      tds += "<a href='#'  onclick='fnGetExistingDetails("+ msg.d[z].ID+")' class='table-edit'></a>"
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
		} 
		catch (e) {
			alert(e);
		}
	}   
	function PromptAlert(ID)
	{
		jConfirm('Are you sure, you want to delete this book', 'Prompt for deletion', function(r){
			if(r){
				fndeletecategory(CategoryID);
			}
		});  
	}
    function fndeletebook(ID)
	{
		$.ajax(
		{
			type:"POST",
			url:"BookMaster.aspx/DeleteBook",
			data:"{BookCode:'"+$('#txtbookcodename')[0].value+"',ID:'"+ID+"'}",
			contentType:"application/json; charset=utf-8",
			dataType:"json",
			success:function(msg)
			{
				switch(msg.d)
				{
					case "100":
						jAlert('Book deleted successfully', 'Record Deleted', function(r) {
							if($('#txtbookcodename')[0].value!=""){
								if($('#txtbookcodename')[0].value.length < 3){
									fngetdataOnBatchCodeEnter();
								}
								else 
									fngetdatafordelete();
						   }
						});
					break;
					case "50":
						jAlert('Book transaction details exists,Can not delete book.', 'Record not Deleted', function(r) {$('#txtbatchcode').focus()});
						break;
					case "0":
					case "-1":
						jAlert('Book not deleted.', 'Record not Deleted', function(r) {}); 
					break;
				}
			},
			error: function()
			{
				 jAlert('Error occured while deleting record.'+msg, 'Error occured', function(r) {}); 
			}
		});
	}
	function fnGetCategory() 
	{
		$.ajax({
			type: "POST",
			url: "../MasterPage/Default.aspx/GetCategoryDetails",
			data: "{}",
			contentType: "application/json; charset=utf-8",
			dataType: "json",
			success: function(msg) 
			{
				if (msg.d.length > 0) 
				{
					$('#ddlcategory').get(0).options.length=0
					$('#ddlcategory').get(0).options[0] = new Option("Select", "0");
				   $.each(msg.d, function(index, item) {
						$('#ddlcategory').get(0).options[$('#ddlcategory').get(0).options.length] = new Option(item.Category, item.ID);
					});
				}
				else {
					jAlert('Please create category master', 'Information Message', function(r) {
						$('#ddlcategory').focus();
					});
				}
			},
			error: function(msg) {
				jAlert('Loading Error' + msg.d, 'Error Message', function(r) {
					$('#ddlclass').focus();
				});
				return;
			}
		});
	} 
	function onblurCalculation(fld) 
	{
    debugger;
		fld.className = 'normalfld';
		if(fld.value=="")
			fld.value="0.00";
		var totalamount;

		if ($('#txttax')[0].value == "" || $('#txttax')[0].value==0) {
		    totalamount = parseInt($('#txtquantity')[0].value == "" ? "0" : $('#txtquantity')[0].value) * parseFloat($('#txtprice')[0].value);
		}
		else {
		    totalamount = (parseInt($('#txtquantity')[0].value == "" ? "0" : $('#txtquantity')[0].value) * parseFloat($('#txtprice')[0].value)) +((parseInt($('#txtquantity')[0].value == "" ? "0" : $('#txtquantity')[0].value) * parseFloat($('#txtprice')[0].value)) * (parseFloat($('#txttax')[0].value))) / 100;
		}


        $('#tdtotal')[0].innerHTML = totalamount;
		if ($('#tdtotal')[0].innerHTML.indexOf('.') == -1) 
		{
			$('#tdtotal')[0].innerHTML = totalamount + ".00";
		}
		if(fld.id!="txtquantity")
		if (fld.value.indexOf('.') == -1) 
		{
			fld.value = fld.value + ".00";

}


}


function btndisplay() {
    debugger




    $.ajax({
        type: "POST",
        data: "{bookCode:'" + $('#txtbookcode')[0].value + "'}",
        url: "Bookmaster.aspx/viewfile",
        contentType: "application/json;charset=utf-8",
        dataType: "json",
        success: function (msg) {
            debugger;
            window.open('../reports/ReportViewer.aspx?FileName=BookMaster.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
//            window.open('..Reports/ReportViewer.aspx?filename=BookMaster.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
        },
        error: function () {

        }
    });

}


    
                            
    </script>
   
    <span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
        Master >> Library Book Master </span>
        <div class="header" style="padding-left:0%;background-color:#060613">
        <table align="center" style="font-size: 16px;">
        <tr>
            <td id="g48" style="display:none;">
            <a href="BookCategoryMaster.aspx" > 
            <input type="radio" value="9" id="rbtmonth"  class="inputRadio" 
                    name="menu" onclick="window.open('BookCategoryMaster.aspx','_self');" />&nbsp; BOOK CATEGORY&nbsp;&nbsp;</a>
            </td>
            <td id="g49" style="display:none;">
            <a href="BookMaster.aspx">
            <input type="radio" value="3" id="rbtcomputer" class="inputRadio" checked="checked"
                   name="menu" onclick="window.open('BookMaster.aspx','_self');" />&nbsp;&nbsp;LIBRARY BOOK</a>
           </td>
           </tr>
           </table>
           </div>
    <div class="header" style="background-color:#D6E5F5;color:#050D14;">
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
            onclick="OnRadioClick(this);" />&nbsp;&nbsp;ADDITION&nbsp;&nbsp;<input type="radio" value="2"
                id="rbtexisting" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" />&nbsp;&nbsp;UPDATION
                <%--<input
                    type="radio" value="3" id="rbtdelelation" class="inputRadio" name="radiobutton"
                    onclick="OnRadioClick(this);" />&nbsp;&nbsp;DELETION--%>
    </div>
    <div class="form">
        <input type="hidden" id="hiddenID" enableviewstate="true" />
        <table class="data-table" id="table1">
            <tr>
                <%--<td class="Label" align="right" style="width: 40%;">
                    Book Code&nbsp;&nbsp;
                </td>--%>
                <td align="left">
                    <input type="text" id="txtbookcode" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        class="inputText" disabled="disabled" value="B" />
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                    Book Title&nbsp;&nbsp;
                </td>
                <td align="left">
                    <input type="text" id="txtbookname" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        style="width: 500px;" class="form-control input-sm" onKeyPress="return ValidateAlpha(event);"/>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                    Author Name&nbsp;&nbsp;
                </td>
                <td align="left">
                    <input type="text" id="txtauthor" class="form-control input-sm" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        style="width: 500px;" onKeyPress="return ValidateAlpha(event);"/>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                    ISBN&nbsp;&nbsp;
                </td>
                <td align="left">
                    <input type="text" id="txtISBN" class="form-control input-sm" onfocus="DoFocus(this);" onblur="DoBlur(this);" style="width: 500px;" />
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                    Book Category&nbsp;&nbsp;
                </td>
                <td align="left">
                    <select id="ddlcategory" style="width: 150px;">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                    Year Of Publishing&nbsp;&nbsp;
                </td>
                <td align="left">
                    <input type="text" id="txtyear" onfocus="DoFocus(this);" onblur="DoBlur(this);" onkeydown="fnNumericvalidation(this);"
                        maxlength="4" class="inputText" />
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                    Publication Name&nbsp;&nbsp;
                </td>
                <td align="left">
                    <input type="text" id="txtpublicationname" class="form-control input-sm" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        style="width: 500px;" onKeyPress="return ValidateAlpha(event);"/>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Arrival Date
                </td>
                <td align="left">
                    <input id="txtdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" />
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Price Of Book
                </td>
                <td align="left">
                    <input id="txtprice" onfocus="DoFocus(this);" onblur="onblurCalculation(this);" class="inputText"
                        onkeydown="fnNumericvalidation(this);" placeholder="0.00" />
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Quantity
                </td>
                <td align="left">
                    <input id="txtquantity" onfocus="DoFocus(this);" onblur="onblurCalculation(this);"
                        class="inputText" onkeydown="fnNumericvalidation(this);" />
                </td>
            </tr>
            <tr>
            <td class="Label" align="right">
            Service Tax
            </td>
            <td>
            <input id="txttax" class="inputText" placeholder="0.00" onblur="onblurCalculation(this);" / >
            </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Total
                </td>
                <td align="left" class="Label" id="tdtotal">
                </td>
            </tr>
            <tr>
            <td class="Label" align="right">
            Vendor Name
            </td>
            <td>
            <input id="txtvendorname" class="inputText" style="width:500px;" class="form-control input-sm" onkeypress="return ValidateAlpha(event);"/>
            </td>
            </tr>
            <tr>
            <td class="Label" align="right">
            Payment Type 
            </td>
            <td>
                <input id="RadioCash" class="Label" value="1" type="radio" checked="checked" name="menu" onclick="fnpaymentmode(this)" />Cash&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <input id="RadioCheque" class="Label" value="2" type="radio" name="menu" onclick="fnpaymentmode(this)" />Cheque
                </td>

            </tr>
            <tr id="trchkdetails1">
            <td class="Label" align="right">
             Bank Name
            </td>
            <td>
            <input id="txtbankname" class="inputText" class="form-control input-sm" onkeypress="return ValidateAlpha(event);"/>
            </td>
            </tr>
            <tr id="trchkdetails2">
            <td class="Label" align="right">
            Branch Name
           </td>
           <td>
           <input id="txtbranchname" class="inputText" class="form-control input-sm" onkeypress="return ValidateAlpha(event);"/>
            </td>
            </tr>
            <tr id="trchkdetails3">
            <td class="Label" align="right">
            Cheque No
            </td>
            <td>
             <input id="txtchequeno" class="inputText" maxlength="6" onkeydown="fnNumericvalidation(this);"/>
            </td>
            </tr>
             <tr id="trchkdetails4">
            <td class="Label" align="right">
           Date
            </td>
            <td>
             <input id="txtchequedate" class="inputText" onblur="DoBlur(this);" onkeydown="fnNumericvalidation(this);"/>
            </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Rack Number&nbsp;&nbsp;
                </td>
                <td align="left">
                    <input id="txtracknumber"   onkeydown="fnNumericvalidation(this);"  onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        value="" />
                </td>
            </tr>
            <tr id="trbutton">
                <td colspan="2" align="center">
                    <input type="button" id="btnsubmit" class="button" value="Submit" onclick="fninsertBookDetails();" />
                    <input type="button" id="btnClear" class="button btn-danger" value="Clear" onclick="OnRadioClick('rbtnew');" />
                     <input type="button" id="Button1" class="button" value="Display" onclick="btndisplay();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
        <table class="data-table" id="table2" style="display: none;">
            <tr>
                <td class="Label" align="right">
                    Book Code
                </td>
                <td align="left">
                    <input type="text" id="txtbookcodename" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        class="inputText" />
                </td>
                <td id="tdbooktitle" class="Label">
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="data-table" style="width: 100%; display: none;">
            <tr>
                <td style="width: 5%;">
                    Sr No
                </td>

                <%--<td style="width: 5%;">
                    Book Code
                </td>--%>
                <td style="width: 20%;">
                    Book Title
                </td>
                <td style="width: 20%;">
                    Author Name
                </td>
                <td style="width: 5%;">
                    ISBN
                </td>
                <td style="width: 20%;">
                    Publication Name
                </td>
                <td style="width: 20%;">
                    Year Of Publish
                </td>
                <%--<td style="width: 20%;">
                    Category
                </td>--%>
                <td style="width: 20%;">
                    Quantity
                </td>
                <td style="width: 5%;">
                Update
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
