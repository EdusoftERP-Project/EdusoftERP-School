<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="Booktypefeemaster.aspx.cs" Inherits="Master_Bookfeemaster"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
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
        
		$('#ddlbatch').focus(); 
//		GetMenuSubmDetails("45");  
		$('#rbtcomputer').prop('checked',true);
		fnGetBookType(0);   
		fngetbatchcode($('input[name=radiobutton]:checked').val());
		var Controlarr=new Array("#btnsubmit","#rbtexisting","#rbtdeletion","","");
		fnAccessApply(Controlarr);           
		$('#ddlbatch').bind('change', function() 
		{
			deleteRow('autocompleteTable');
			if ($(this).val() != "0") 
			{
				fngetStandard($('#ddlbatch option:selected').text());
			}
		});
		$('#ddlbatchcode').bind('change', function()
		{   
			deleteRow('autocompleteTable');
			//if ($(this).val() != "0") 
			//{
			  fngetdataOnBatchCodeEnter($('#ddlbatchcode option:selected').val());
			//}
		});
         $('#tableADD').hide();
         $('#tableADDClick').hide();
         
         $('#updateShown').hide();
         $('#chkselectall').bind('change', function (e) {
             debugger;
             var a;
             var cnt = $('input[class="checkbox"]:checked').length;
             if ($("#chkselectall").is(':checked')) {
                 $('input[class="checkbox"]').attr("checked", "checked");

             }
             else {
                 $('input[class="checkbox"]').attr("checked", false);
             }
         });
		 $('#ddlbatch').focus();
		 //New add
         $('#table1').hide();
         $('#table2').show();
         $('#btnsubmit').hide();
         $('#ddlbatchcode').val("0");
         $('#ddlbatchcode').focus();
         $('#rbtexisting').attr('checked', 'checked');
         $('#rbtnew').prop('checked', null);
         $('#btnsubmit')[0].value = "Update";
         fngetbatchcode($('input[name=radiobutton]:checked').val());
         $('#autocompleteTable').show();
		 deleteRow('autocompleteTable');
         fngetdataOnBatchCodeEnter($('#ddlbatchcode option:selected').val());
		 //end
      
    }); 
	function OnRadioClick(ratio) 
	{
		$('#ddlbatch').focus();
		$('#ddlbatch').val("0");
		var textbox = $(this)[0];
		if (textbox.alt == "")
			textbox.value = "";
		else
			textbox.value = "000";
					
		var Access = '<%= Session["Access"] %>';
		if(Access.toLowerCase()=="f" || Access.toLowerCase()=="m")
		$('#btnsubmit').prop('disabled',null);    
		$('#btnsubmit').show();                
		$('#ddlbooktype').val("0");    
		$('#txtnewamount')[0].value = "";
        fngetbatchcode($('input[name=radiobutton]:checked').val());
		if (ratio.value == "2") 
        {
            debugger;
            $('#updateShown').show();
			$('#tableADD').hide();
            $('#tableADDClick').hide();
			$('#table1').hide();
			$('#table2').show();
			$('#btnsubmit').hide();
			$('#ddlbatchcode').val("0");
			$('#ddlbatchcode').focus();
			$('#rbtexisting').attr('checked','checked');
			$('#rbtnew').prop('checked',null);   
			$('#btnsubmit')[0].value="Update";
			fngetbatchcode($('input[name=radiobutton]:checked').val());
			$('#autocompleteTable').show();
			deleteRow('autocompleteTable');
		}
		else
		{
			
			$('#tableADD').show();
            $('#tableADDClick').show();
			$('#table1').show();
			$('#table2').hide();
			$('#ddlbatch').val("0");
			$('#autocompleteTable').hide();
			$('#rbtnew').attr('checked','checked');
			$('#rbtexisting').prop('checked',null); 
			$('#btnsubmit')[0].value="Submit";
			$('#hiddenID')[0].value="";
			$('#ddlclass').get(0).options.length=0
			$('#ddlclass').get(0).options[0] = new Option("Select", "0");
			$('#table1 input:text').each(function(index) 
			{
			   var textbox = $(this)[0];
				if (textbox.alt == "")
					textbox.value = "";
				else
					textbox.value = "000";
			});
			$('#ddlbatch').focus();
		}  
	}
	function fnGetBookType(selectval) 
	{
		$.ajax
		({
			type: "POST",
			url: "Booktypefeemaster.aspx/GetBookType",
			data: "",
			contentType: "application/json; charset=utf-8",
			dataType: "json",
			success: function(msg) 
			{
				if (msg.d.length > 0) 
				{
				   $('#ddlbooktype').get(0).options.length=0
				   $('#ddlbooktype').get(0).options[0] = new Option("Select", "0");
				   $.each(msg.d, function(index, item) 
				   {
						$('#ddlbooktype').get(0).options[$('#ddlbooktype').get(0).options.length] = new Option(item.BookType, item.ID);
				   });
				   $('#ddlbooktype').bind("change",function()
				   {
						if($(this).val()!="0")
						{   
//						    if($('input[name=radiobutton]:checked').val()=="2")     
//							    fngetdataOnBatchCodeEnter();
						}  
				   });    
				   $('#ddlbooktype').val(selectval);                  
				   
				}
				else 
				{
					jAlert('Record not found', 'Alert', function(r) 
					{
						$('#ddlbooktype').focus();
						
					});
				}
			},
			error: function(msg) {
				jAlert('Loading Error' + msg.d, 'Error Message', function(r) {
					$('#ddlbooktype').focus();
				});
				return;
			}
		});
        }

        function fninsertBatch() {
            debugger;
            if ($('input[name=radiobutton]:checked').val() != "2") {
                fninsertcourse();
            }
            else {
                fninsertBatch1();
            }
        }
	function fninsertBatch1() 
	{
		if($('#ddlbatch option:selected').val() =="0"){
		    jAlert('Please select Section', 'Alert', function (r) {
				$('#ddlbatch').focus();
			});
			return;
		}
		if($('#ddlclass option:selected').val() == "0")
		{
			 jAlert('Please select standard', 'Alert', function(r) {
				$('#ddlclass').focus();
			});
			return;
		}
		if($('#ddlbooktype option:selected').val()=="0"){
			jAlert('Please select book type', 'Alert', function(r) {
				$('#ddlbooktype').focus();
			});
			return;
		}
		if($('#txtnewamount')[0].value =="")
		{
			jAlert('Please enter amount', 'Alert', function(r) {
				$('#txtnewamount').focus();
			});
			return;
		}                                                             
		var ListDetails = [
		   $('#ddlbatch option:selected').val(),
		   $('#ddlclass option:selected').val(),
		   $('#ddlbooktype option:selected').val(),
		   $('#txtnewamount')[0].value,
		   $('input[name=radiobutton]:checked').val(),
		   $('#hiddenID')[0].value,
		   $('#hiddenBatchID')[0].value
		   ];
		   $('#btnsubmit').prop('disabled','disabled');
		var jsonText = JSON.stringify({ ilist: ListDetails });
		$.ajax({
		    type: "POST",
		    data: jsonText,
		    url: "Booktypefeemaster.aspx/InsertupdateBookTypeFeeDetails",
		    contentType: "application/json; charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        if (msg.d != "") {
		            if (msg.d != "Error") {
		                switch (msg.d) {
		                    case "140":
		                        jAlert('Record already existed.', 'Alert', function (r) {
		                            $('#btnsubmit').prop('disabled', null);
		                            $('#ddlbatch').focus();
		                        });
		                        break;
		                    case "150":
		                        jAlert('&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Cannot be updated.\n&nbsp;Details already exists or Book issued.', 'Alert', function (r) {
		                            $('#btnsubmit').prop('disabled', null);
		                            $('#ddlbatch').focus();
		                        });
		                        break;
		                    case "100":
		                        jAlert('Book Fee details inserted.', 'Alert', function (r) {
		                            window.location.reload();
		                        });
		                        break;
		                    case "50":
		                        jAlert('Book Fee details updated.', 'Alert', function (r) {
		                            window.location.reload();
		                        });
		                        break;
		                    default:
		                        jAlert('Book Fee details not updated.', 'Alert', function (r) {
		                        });
		                        break;
		                }
		            }
		            else {
		                jAlert('Error occured while inserting book Fee details', 'Error Message', function (r) {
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
	function fnGetExistingotherDetails(ID) 
	{
		$.ajax
		({
			type: "POST",
			url: "Booktypefeemaster.aspx/GetExistingotherpefeetyDetails",
			data: "{ID:'" + ID + "',batchcode:'" + $('#ddlbatchcode option:selected').val() + "'}",
			contentType: "application/json; charset=utf-8",
			dataType: "json",
			success: function(msg) 
			{
				if (msg.d.length > 0) 
				{
				$('#table1').show();
				$('#table2').hide();
                    $('#autocompleteTable').hide();
                    $('#updateShown').show();
					AssignvalueTextBoxes(msg.d[0]);
				} else {
				
					jAlert('Record not found', 'Alert', function(r) { $('#ddlbatch').focus(); });

				}
			},
			error: function() {
			jAlert('Loading Error', 'Error Message', function(r) { $('#ddlbatch').focus(); }); 
			}
		});
	}
	function AssignvalueTextBoxes(item)
	{
	    $('#hiddenID')[0].value=item.num;
		//$('#ddlbatch')[0].value = item.BatchCode;
        $('#ddlbatch').children('option').remove();
        $("#ddlbatch").append("<option>" + (item.BatchCode) + "</option>");
	    $('#ddlclass').children('option').remove();
	    $('#ddlclass').children('option').remove();
		$("#ddlclass").append("<option>" + (item.strClass) + "</option>");
		$('#hiddenBatchID')[0].value=item.ID;
	    fnGetBookType(item.ActivityID);      
	    $('#ddlbooktype').val(item.BookType);
	    $('#txtnewamount')[0].value=item.NEWAmount;
	    $('#btnsubmit').show();             
	}        
	function fngetdataOnBatchCodeEnter(control)
	{
		$.ajax
		({
			type: "POST",
			url: "Booktypefeemaster.aspx/GetExistingBookTypeFeeDetailsOnEnter",
		    data: "{BatchCode:'" + control + "'}",
			contentType: "application/json; charset=utf-8",
			dataType: "json",
			success: function(msg) 
			{
				if (msg != "null" && msg != null) 
				{
					if (msg.d != "null" && msg.d != null) {
						if (msg.d.length > 0) 
						{
							addTableRow('#autocompleteTable', msg);
						} 
						else 
						{
							jAlert('Record not found.', 'Alert', function(r) {
								$('#ddlbatchcode').focus(); 
							});
						}
					 }
				}
			},
			error: function(msg) {
				alert(msg.d);
				$('#autocompleteTable').hide();
				$('#ddlbatch').focus();    
			}
		});
	}               
	function addTableRow(jQtable, msg) 
	{
        deleteRow('autocompleteTable');
		var table = document.getElementById(jQtable.replace('#', ''));
		jQtable = $(jQtable);
        for(var z=0;z< msg.d.length;z++)
		{   
            var count = table.rows.length;
            jQtable.each(function () {
                var $table = $(this);
                var n = $('tr:last td', this).length + 1;
                var tds;
                if (((count) % 2) === 0)
                    tds = "<tr class='odd'>";
                else
                    tds = "<tr class='even'>";
                for (var i = 0; i < n; i++) {
                    switch (i) {
                        case 0:
                            tds += "<td style='width:5%;'align='left'>";
                            tds += count;
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:20%;'align='left' >";
                            tds += msg.d[z].strClass;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:5%;'align='left' >";
                            tds += msg.d[z].BookType;
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:5%;'align='right' >";
                            tds += msg.d[z].PaidFee + ".00";
                            tds += "</td>";
                            break;
                        case 4:
                            break;
                        case 5:
                            var Access = '<%= Session["Access"] %>';
                            tds += "<td style='width:5%;'align='center' >";
                            if ($('input[name=radiobutton]:checked').val() == "2") {
                                if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                                    tds += "<a href='#' onclick='fnGetExistingotherDetails(" + msg.d[z].ID + "," + msg.d[z].Class + ")' class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
                            }                          
							break;
                        case 6:
                            var Access = '<%= Session["Access"] %>';
                            tds += "<td style='width:5%;'align='center' >";
                            if ($('input[name=radiobutton]:checked').val() == "2") {
                                if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")                                    
                                    tds += "<a href='#' onclick=\"PromptAlert(" + msg.d[z].ID + ", '" + msg.d[z].strClass.toString().replace(/'/g, "\\'") + "')\" class='btn btn-danger btn-xs'><b>Delete</b>&emsp;<span class='glyphicon glyphicon-trash'></span></a>";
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
        function PromptAlert(ID, strClass)
	{
		jConfirm('Are you sure, you want to delete this fee type', 'Prompt for deletion', function(r){
			if(r){
                fndeletebooktypefee(ID, strClass);
			}
		});  
	}
        function fndeletebooktypefee(ID, strClass)
	{
	    $.ajax
		({
			type:"POST",
			url:"Booktypefeemaster.aspx/Deletebatch",
			data:"{ID:'"+ID+"',Class_name:'"+strClass+"'}",
			contentType:"application/json; charset=utf-8",
			dataType:"json",
			success:function(msg)
			{
				switch(msg.d)
				{
					case "100":
						jAlert('Book fee deleted successfully', 'Record Deleted', function(r) {
							//if($('#ddlbatchcode option:selected').val()!="0")
							//{
								//	fngetdataOnBatchCodeEnter('#ddlbatchcode');
							//}
                            fngetdataOnBatchCodeEnter($('#ddlbatchcode option:selected').val());
						});
					break;
					case "50":
						jAlert('Book Details not deleted, Section have students.', 'Record not Deleted', function(r) {$('#ddlbatchcode').focus()});
						break;
					case "0":
					case "-1":
						jAlert('Book Details not deleted.', 'Record not Deleted', function(r) {}); 
					break;
				}
			},
			error: function(){
				 jAlert('Error occured while deleting record.', 'Error occured', function(r) {}); 
			}
		});
		}
        function addTableRowCodeTable(jQtable, count) {
			debugger;
            if ($('#ddlbatch option:selected').val() == "0") {
                jAlert('Please select Section', 'Alert', function (r) {
                    $('#ddlbatch').focus();
                });
                return;
            }
            if ($('#ddlclass option:selected').val() == "0") {
                jAlert('Please select standard', 'Alert', function (r) {
                    $('#ddlclass').focus();
                });
                return;
            }
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            var count = table.rows.length;
            jQtable.each(function () {
                debugger;
                var $table = $(this);
                // Number of td's in the last table row         
                var n = 6;
                var tds;
                if (((count) % 2) === 0)
                    tds = "<tr class='odd'>";
                else
                    tds = "<tr class='even'>";
                for (var i = 0; i < n; i++) {
                    switch (i) {
                        case 0:
                            tds += "<td style='width:10%;'align='center'>";
							//tds += createcheckBox(count, "_" + count);
                            tds += "<input type='checkbox'  class='checkbox' name=checkbox" + count + " id='chk_" + count + "' value='' /> ";
                            GetBooktype(count);
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:10%;'align='center'>" + count + "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:40%;'align='center'>";
                            tds += "<select type='select' name='booktype' id='ddlbooktype_" + count + "' class='form-control input-sm' style='width:80%; '>";
                            tds += "</select>";
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:40%;' align='center'>";                            
                            tds += "<input type='text' class='form-control input-sm' name='newamount' id='txtnewamount_" + count + "' onkeydown='fnNumericvalidation(this);' style='width:80%;'  placeholder='0.00'/>";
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
		function deleteRowCodeTable(tableID, isCheck) {
			debugger;
			try {
				var table = document.getElementById(tableID);
				var rowCount = table.rows.length;

				for (var i = 0; i < rowCount; i++) {
					var row = table.rows[i];
					if (isCheck == 0) {
						var chkbox = row.cells[0].childNodes[0];
						if (null != chkbox && true == chkbox.checked) {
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

			} catch (e) {
				alert(e);
			}
		}
        function GetBooktype(count) {
            //alert('aa');
            $.ajax({
                type: "POST",
                data: "{}",
                url: "Booktypefeemaster.aspx/GetBookTypeARu",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d == "[]") {
                        jAlert("Please create Book type Master first", "Message", function (r) {
                        });
                    }
                    else {
                        debugger;
                        $("#ddlbooktype_" + count + "").append("<option value='0'>--Select--</option>");
                        $.each(JSON.parse(msg.d), function (index, obj) {
                            $("#ddlbooktype_" + count + "").append("<option value='" + obj.id + "'>" + obj.BookType + "</option>");
                        });
                    }
                },
                error: function (msg) {
                }
            });
        }
        //================================================START INSERT=====================================================================
        function fninsertcourse() {
            debugger;
            $('#wait').show();
            var table = document.getElementById('tableADDClick');
            var count = table.rows.length

            if (count == 0) {
                alert('Please add Book Fees details.');
                return;
            }
            debugger;
            if ($('#ddlbatch option:selected').val() == "0") {
                jAlert('Please select Section', 'Information Message', function (r) {
                    $('#wait').hide();
                    $('#ddlbatch').focus();
                });
                return;
            }
            debugger;
            if ($('#ddlclass option:selected').val() == "0") {
                jAlert('Please select standard.', 'Information Message', function (r) {
                });
                $('#wait').hide();
                $('#ddlclass').focus();
                return;
            }            
            var result;
            var rows = $("#tableADDClick tr:gt(0)");
            rows.each(function (index) {
                debugger;
                var booktype = "", newamount = "";
                $(this).children("td").each(function () {
                    debugger;
                    if (this.childNodes.length > 0) {
                        if (this.childNodes[0].type == "select-one" || this.childNodes[0].type == "text") {
                            if (this.childNodes[0].name == "booktype") {

                                booktype = this.childNodes[0].value;
                                if (booktype == "") {
                                    jAlert('Please select book type master', 'Information Message', function (r) {
                                        this.childNodes[0].focus();
                                    });
                                    return;
                                }
                            }
                            else if (this.childNodes[0].name == "newamount") {

                                newamount = this.childNodes[0].value;
                                if (newamount == "") {
                                    jAlert('Please enter amount', 'Information Message', function (r) {
                                        this.childNodes[0].focus();
                                    });
                                    return;
                                }
                            }

                            if (booktype != "" && newamount != "") {
                                debugger;
                                var rtn = "success";
                                var ListDetails = [                                   
                                $('#ddlbatch option:selected').val(),
                                    $('#ddlclass option:selected').val(),
                                    booktype,                                           //3
                                    newamount,
                                    $('input[name=radiobutton]:checked').val(),
                                    $('#hiddenID')[0].value,
                                    $('#hiddenBatchID')[0].value
                                ];		
                                $('#btnsubmit').prop('disabled', 'disabled');
                                var jsonText = JSON.stringify({ ilist: ListDetails });
                                $.ajax({
                                    type: "POST",
                                    data: jsonText,
                                    url: "Booktypefeemaster.aspx/InsertupdateDetailsNew",
                                    contentType: "application/json; charset=utf-8",
                                    dataType: "json",
                                    async: false,
                                    success: function (msg) {

                                        if (msg.d == "-2") {
                                            $('#btnsubmit').prop('disabled', 'disabled');
                                            result = "1";
                                            $('#wait').hide();
                                        } else {
                                            $('#btnsubmit').prop('disabled', 'disabled');
                                            result = msg.d;
                                            $('#wait').hide();
                                        }
                                    },
                                    error: function (msg) {
                                        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                                            $('#wait').hide();
                                        });
                                        //  $('#wait').hide();
                                        return;
                                    }
                                });
                            }
                        }
                    }
                });
            });
            //            e.StopProgation;

            if (result != "") {
                if (result != "Error") {
                    if (result != "null" && result != null) {
                        if (result == "-2") {
                            jAlert('Book type already exists or book fee already exists .', 'Information Message', function (r) {
                                $('#btnsubmit').prop('disabled', null);
                                $('#txtcode').focus();
                                $('#wait').hide();
                            });
                        }
                        else {
                            switch ($('input[name=radiobutton]:checked').val()) {
                                case "1":
                                    jAlert('Record inserted.', 'Information Message', function (r) {
                                        $('#wait').hide();
                                    });
                                    break;
                                case "2":
                                    jAlert('Record  updated.', 'Information Message', function (r) {
                                        $('#wait').hide();
                                    });
                                    break;
                                default:
                                    jAlert('Record  not updated.', 'Information Message', function (r) {
                                        $('#wait').hide();
                                    });
                                    break;
                            }
                        }
                    }
                    else {
                        jAlert('Please add Book Type for Fee', 'Alert', function (r) {
                            $('#wait').hide();
                        });
                        return;
                    }
                }
                else {
                    jAlert('Please add Book Type for Fee', 'Alert', function (r) {
                        $('#wait').hide();
                    });
                    return;
                }
            }
            else {
                jAlert('Sorry Technical issue please inform administrator', 'Error Message', function (r) {
                    $('#wait').hide();
                });
                return;
            }
        }
        //================================================END INSERT=====================================================================

    </script>

    <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
    <input type="hidden" id="hiddenID" enableviewstate="true" />
    <input type="hidden" id="hiddenCode" enableviewstate="true" />
   <%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Master >> Book Fee Details </span>--%>
        <div class="header" style="padding-left:0%; font-family:Book Antiqua">
        <table align="center" style="font-size: 16px;">
        <tr>
            <td id="g45"> <%--style="display:none;"--%>
            <a href="BookTypeMaster.aspx" > <input type="radio" value="9" id="rbtmonth"  class="inputRadio"
                name="menu" onclick="window.open('BookTypeMaster.aspx','_self');" />&nbsp;&nbsp;BOOK TYPE&nbsp;&nbsp;</a>
           </td>
           <td id="g46"> <%--style="display:none;"--%>
            <a href="Booktypefeemaster.aspx"><input type="radio" value="3" id="rbtcomputer" class="inputRadio" checked="checked" 
               name="menu" onclick="window.open('Booktypefeemaster.aspx','_self');" />&nbsp;BOOK FEE</a>
         </td>
          </tr>
          </table>
           </div>
    <div class="header" style="background-color:#D6E5F5;color:#050D14; padding-left:0px;font-family:Book Antiqua">
    <center>
        <input type="radio" value="1" id="rbtnew" class="inputRadio" name="radiobutton"
            onclick="OnRadioClick(this);" />&nbsp;&nbsp;+CREATE&nbsp;&nbsp;<input type="radio" value="2"
                id="rbtexisting" class="inputRadio" checked="checked" style="display:none;" name="radiobutton" onclick="OnRadioClick(this);" /><%--&nbsp;&nbsp;UPDATE--%>
                </center>
    </div>
    <div class="form">
        <table class=" data-table " width="100%" id="table1" style="font-family:Book Antiqua">
            <tr>
                <td colspan="4" style="height: 5px;">
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 40%;font-family:Book Antiqua">
                    Section&nbsp;&nbsp;&nbsp;
                </td>
                <td style="width: 10%;">
                    <select id="ddlbatch" style="width: 134px;font-family:Book Antiqua" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                <%--<td class="Label" align="left" colspan="2" id="txtbatchfor">
                </td>
            </tr>
            <tr>--%>
                <td class="col-sm-2" align="right" style="width: 10%;font-family:Book Antiqua">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" colspan="2" style="width: 40%;">
                    <select id="ddlclass" style="width: 134px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr id="updateShown">
                <td class="col-sm-2" align="right" style="width: 40%;">
                    Book Type&nbsp;&nbsp;
                </td>
                <td colspan="1" style="width: 10%;">
                    <select style="width: 134px;" id="ddlbooktype" class="form-control input-sm">
                        <option value="0">SELECT</option>
                        <%--<option value="WORKBOOK">WORKBOOK</option>
                        <option value="NOTEBOOK">NOTEBOOK</option>
                        <option value="FULL SET">FULL SET</option>
                        <option value="SINGLE WORKBOOK">SINGLE WORKBOOK</option>--%>
                    </select>
                </td>
            <%--</tr>
            <tr>--%>
                <td class="col-sm-2" align="right" style="width: 10%;">
                    &nbsp;Amount&nbsp;&nbsp;
                </td>
                <td colspan="1" style="width: 40%;">
                    <input id="txtnewamount" class="form-control input-sm"
                        onkeydown="fnNumericvalidation(this);" style="width:133px;" placeholder="0.00"/>
                </td>
            </tr>
            <%--<tr>
                <td class="Label" align="right">
                    Fee For ReNew Admission&nbsp;&nbsp;
                </td>
                <td colspan="3">
                    <input id="txtrenewamount" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        onkeydown="fnNumericvalidation(this);" />
                </td>
            </tr>--%>
            <tr>
                <td colspan="4" style="height: 5px;">
                </td>
            </tr>
            </table>
        <table class="data-table" style="width: 100%; display: none;" id="table2">
            <tr>
                <td class="col-sm-2" align="right" style="width: 43%;">
                    Section&nbsp;&nbsp;
                </td>
                <td>
                    <select id="ddlbatchcode" style="width: 134px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
        </table>
    
        <table id="autocompleteTable" class="table table-condensed table-bordered data-table" align="center" style="width:80%;display: none; font-family:Book Antiqua">
            <tr align="center">
                <td align="left" style="width: 5%; color:Blue; font-weight:bold;" >
                    <b>Sr No</b>
                </td>
               <%-- <td style="width: 15%;" align="left">
                    <b>Batch</b>
                </td>--%>
                <td style="width: 10%; color:Blue; font-weight:bold;" align="left">
                    <b>Standard</b>
                </td>
                <td style="width: 15%; color:Blue; font-weight:bold;" align="left">
                    <b>Book Type</b>
                </td>
                <td style="width: 20%; color:Blue; font-weight:bold;" align="right">
                    <b>Amount</b>
                </td>
                <%--<td style="width: 20%;">
                    Fee Amount
                </td>--%>
               <td align="center" style="width: 12%; color:Blue; font-weight:bold;">
                <b>Update</b>
                </td>
				<td align="center" style="width: 12%; color:Blue; font-weight:bold;">
                <b>Delete</b>
                </td>
            </tr>
        </table>
		 <table id="tableADD" class="table table-condensed table-bordered data-table" style="width:50%;"> 
                <tr>
                    <td class="" align="left">
                        <input id="plus" type="button" value="+ &nbsp;" onclick="addTableRowCodeTable('#tableADDClick',0)"
                            style="height: 30px; width: 30px; text-align: center;" title='Add subject details'
                            onmouseover='this.tiltle' />
                        <input id="minus" type="button" value="- &nbsp;" onclick="deleteRowCodeTable('tableADDClick',0)"
                            style="height: 30px; width: 30px; text-align: center;" title='Remove checked enter subject details'
                            onmouseover='this.tiltle' />
                         <br/>
                    </td> 
                </tr>
              </table>
              <table class="table table-condensed table-bordered data-table" id="tableADDClick" style="width:50%;">
                <tr >                  
					  <td align="center" style="width: 5%; color:Blue; font-weight:bold;" >  
						  <input id="chkselectall" type="checkbox" />
                </td>
                     <td align="center" style="width: 5%; color:Blue; font-weight:bold;" >
                    <b>Sr No</b>
                </td>
                    <td style="width: 15%; color:Blue; font-weight:bold;" align="center">
                    <b>Book Type</b>
                </td>
                <td style="width: 20%; color:Blue; font-weight:bold;" align="center">
                    <b>Amount</b>
                </td>
                
                </tr>
              </table>
		    <table style="width:100%; font-family:Book Antiqua">
            <tr>
                <td colspan="4" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fninsertBatch();" />
                    <%--<input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="OnRadioClick(rbtnew);" />--%>
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
