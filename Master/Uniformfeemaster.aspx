<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="Uniformfeemaster.aspx.cs" Inherits="Master_Uniformfeemaster"  %>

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
      .tush{
          margin: 0px auto;
            width: 20%;
            margin-bottom: 10px;
            border: 1px solid #bfcfd8;
      }
</style>
    <script type="text/javascript" language="javascript">
     $(document).ready(function() 
	{
		var Controlarr=new Array("#btnsubmit","","#rbtdeletion","","");
		fnAccessApply(Controlarr);
		$('#txtuniformtype').focus();
//		GetMenuSubmDetails("50");
		$('#txtuniformtype').bind('keyup', function(e)
		{
			if(LTrim($('#txtuniformtype')[0].value)!="")
			{
				if($('#txtuniformtype')[0].value.length >=1 )
				{
					fnGetUniformType();
				}    
			}
		});
		 //New add
         $('#rbtexisting').attr('checked', 'checked');
         $('#rbtnew').prop('checked', null);
         $('#table1').hide();
         $('#autocompleteTable').show();
         fnGetExistingDetails("0");
		 $('#btnsubmit')[0].value = "Update";
		 
		 $('#IPButtton').hide();
         $('#tableADD').hide();
         $('#tableADDClick').hide();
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
		 //end
	});   
    function OnRadioClick(ratio) 
    {
        debugger;
	    fnclear();
		var Access = '<%= Session["Access"] %>';
		if(Access.toLowerCase()=="f" || Access.toLowerCase()=="m")
	$('#btnsubmit').prop('disabled',null);            
		deleteRow('autocompleteTable');
        $('#txtuniformtype').prop('disabled', null);
        $('#txtsize1').hide();
        $('#txtnewaddmission1').hide();
        $('#txtaddrow').hide();
     
        if (ratio.value == "2") {
            $('#txtsize1').show();
            $('#txtnewaddmission1').show();

         
            fnGetUniformTypeBind("0");
			$('#rbtexisting').attr('checked','checked');
			$('#rbtnew').prop('checked',null);                
			$('#table1').hide();
			$('#autocompleteTable').show();
			fnGetExistingDetails("0");
			$('#btnsubmit')[0].value = "Update";
			$('#IPButtton').show();
            $('#tableADD').hide();
            $('#tableADDClick').hide();
		}
		else {
			fnclear();
			$('#IPButtton').show();
            $('#tableADD').show();
            $('#txtaddrow').show();
            $('#tableADDClick').show();
            $('#IPButtton').hide();
			$('#btnsubmit')[0].value="Submit";
			$('#rbtnew').attr('checked','checked');
			$('#rbtexisting').prop('checked', null);
			$('#table1').show();
			$('#autocompleteTable').hide();
			$('#txtuniformtype').focus();
            fnGetUniformTypeBind("0");
		}
	}
	function fnGetExistingDetails(ID)
	{
	   $.ajax({
			type: "POST",
			url: "Uniformfeemaster.aspx/GetExistingDetails",
			data: "{ID:"+ID+"}",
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
                        $('#IPButtton').show();
                        $('#tableADD').hide();
                        $('#tableADDClick').hide();
					} 
				} 
				else 
				{
					jAlert('Record not found', 'Alert', function(r) {  });
				}
			},
			error: function() 
			{
				jAlert('Loading Error', 'Error Message', function(r) { }); 
			}
		});       
  
	}  
	function fnGetUniformType()
	{
		 $.ajax({
			type: "POST",
			url: "Uniformfeemaster.aspx/GetUniformType",
			data:"{type:'" + $('#txtuniformtype')[0].value + "'}",
			contentType: "application/json; charset=utf-8",
			dataType: "json",
			success: function(msg) 
			{
				$('#txtuniformtype').autocomplete({ source: msg.d ,
					select: function(event, ui) 
					{
						var loc_array = ui.item.value.split('|');
						$('#txtuniformtype')[0].value = LTrim(RTrim(loc_array[0])); 
						$('#hiddenUniformType')[0].value = LTrim(RTrim(loc_array[1])); 
						return false;
					}
				   
				});
				 
			},
			error: function() 
			{
				jAlert('Error occured while fetching details.', 'Error Message', function(r) 
				{
				});
				return;
			}
		});
        }

        function fninsertBatch() {
            if ($('input[name=radiobutton]:checked').val() == "1") {
                fninsertBatch2();
            }
            else {
                fninsertBatch1();
            }
        }
	function fninsertBatch1() 
    {
        debugger;
		if($('#txtuniformtype')[0].value==""){
			jAlert('Please enter Uniform Type', 'Alert', function(r) {
				$('#txtuniformtype').focus();
			});
			return;
		}
		if($('#txtsize')[0].value==""){
			jAlert('Please enter Uniform Size', 'Alert', function(r) {
				$('#txtsize').focus();
			});
			return;
		}
		if($('#txtnewaddmission')[0].value==""){
			jAlert('Please enter Amount', 'Alert', function(r) {
				$('#txtnewaddmission').focus();
			});
			return;
		}
		var ListDetails = [
					   $('#hiddenUniformType')[0].value,
					   $('#txtsize')[0].value,
					   $('#txtnewaddmission')[0].value,
					   $('input[name=radiobutton]:checked').val(),
					   $('#hiddenID')[0].value
							   ];
		$('#btnsubmit').prop('disabled','disabled');
		var jsonText = JSON.stringify({ ilist: ListDetails });
		$.ajax({
			type: "POST",
			data: jsonText,
			url: "Uniformfeemaster.aspx/InsertupdateOtherFeeDetails",
			contentType: "application/json; charset=utf-8",
			dataType: "json",
			success: function(msg) 
			{
				if (msg.d != "") 
				{
					if (msg.d != "Error") 
					{
						switch (msg.d) 
						{
							case "150":
								jAlert('&nbsp;Uniform fee details cannot be updated.\n&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Uniform issue to student.', 'Alert', function(r) 
								{
									location.reload();
								});
								break;
							case "333":
								jAlert('Uniform details already existed.', 'Alert', function(r) 
                                {
                                    location.reload();
								});
								break;
							case "100":
							    jAlert('Uniform details Inserted.', 'Successful', function (r) 
                                {
                                    location.reload();
								});
								break;
							case "50":
								jAlert('Uniform details Updated.', 'Alert', function(r) 
                                {
                                    location.reload();
								});
								break;
							default:
								jAlert('Uniform details Not Updated.', 'Alert', function(r) 
								{
                                    location.reload();
								});
								break;
						}
					}
					else 
					{
						jAlert('Error occured while inserting Uniform details', 'Error Message', function(r) 
                        {
                            location.reload();
						});
						return;
					}
				}
				else {
					jAlert('Operation not executed, contact to administrator..', 'Error Message', function(r) 
                    {
                        location.reload();
					});
					return;
				}
			},
			error: function(msg) 
			{
				jAlert('Error Description:' + msg.d, 'Error Message', function(r)
                {
                    location.reload();
				});
				return;
				return;
			}
		});
        }


        function fninsertBatch2() {
            debugger;
            if ($('#txtuniformtype')[0].value == "") {
                jAlert('Please enter Uniform Type', 'Alert', function (r) {
                    $('#txtuniformtype').focus();
                });
                return;
            }
           
            $('#btnsubmit').attr('disabled', 'disabled');
            var table = document.getElementById("txtav");

            var rowCount = table.rows.length;
            var colCount = table.rows[0].cells.length;
            var newrowcount = 0;
            var currentcount = 0;
            var arrronumber = [];
            for (var i = 1; i < rowCount; i++) {
                if (table.rows[i].cells[1].getElementsByTagName("input")[0].value != '') {
                    arrronumber.push(i);
                    newrowcount++;
                    var ListDetails = [
                        $('#txtuniformtype option:selected').val(),
                        table.rows[i].cells[1].getElementsByTagName("input")[0].value,
                        table.rows[i].cells[2].getElementsByTagName("input")[0].value,
                        $('input[name=radiobutton]:checked').val(),
                        $('#hiddenID')[0].value
                    ];
                    $('#btnsubmit').prop('disabled', 'disabled');
                    var jsonText = JSON.stringify({ ilist: ListDetails });
                    $.ajax({
                        type: "POST",
                        data: jsonText,
                        url: "Uniformfeemaster.aspx/InsertupdateOtherFeeDetails",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            if (msg.d != "") {
                                if (msg.d != "Error") {
                                    currentcount++;
                                    if (currentcount == newrowcount) {
                                        $('#wait').hide();
                                        jAlert('Uniform details Inserted.', 'Information Message', function (r) {

                                            window.location.reload()
                                        });
                                    }
                                }
                                else {
                                    jAlert('Error occured while inserting Uniform details', 'Error Message', function (r) {
                                        location.reload();
                                    });
                                    return;
                                }
                            }
                            else {
                                jAlert('Operation not executed, contact to administrator..', 'Error Message', function (r) {
                                    location.reload();
                                });
                                return;
                            }
                        },
                        error: function (msg) {
                            jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                                location.reload();
                            });
                            return;
                            return;
                        }
                    });
                }
            }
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
							tds += "<td style='width:5%;'align='left'>";
							tds += count;
							tds += "</td>";
							break;
						case 1:
							tds += "<td style='width:20%;'align='left' >";
							tds += msg.d[z].Name;                                        
							tds += "</td>";
							break;
						case 2:
							tds += "<td style='width:10%;'align='left' >";
							tds += msg.d[z].Size;
							tds += "</td>";
							break;
						case 3:
							tds += "<td style='width:10%;'align='right' >";
							tds += msg.d[z].NewAmount + ".00";
							tds += "</td>";
							break;						
						case 4:
							var username = '<%= Session["UserName"] %>'
							var Access = '<%= Session["Access"] %>';
							tds += "<td style='width:9%;'align='center' >";														
							    tds += "<a href='#' onclick='fnGetExistingDetails(" + msg.d[z].ID + ")' class='btn btn-info btn-xs' style=' margin-right: 16px;'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"							
							    tds += "</td>";							     
									break;    
                        case 5:
                            var username = '<%= Session["UserName"] %>'
                            var Access = '<%= Session["Access"] %>';
							tds += "<td style='width:9%;'align='center' >";																				    
							tds += "<a href='#' onclick='fndelAcd(" + msg.d[z].ID + ")' class='btn btn-danger btn-xs'><b>Delete</b>&emsp;<span class='glyphicon glyphicon-trash'></a>"                           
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
	function AssignvalueTextBoxes(item) 
    {
        debugger;
		$('#table1').show();
		$('#hiddenID')[0].value=item.ID;    
		$('#txtsize')[0].value=item.Size;
        $('#txtnewaddmission')[0].value = item.NewAmount;
        fnGetUniformTypeBind(item.Name);
        //avnish
/*        $('#txtuniformtype').children('option').remove();*/
      //  $("#txtuniformtype").append("<option>" + (item.Name) + "</option>");
		//$('#txtuniformtype')[0].value=item.Name ;
		$('#hiddenUniformType')[0].value=item.num ;
		   
	}
    function fndelAcd(ID)
	{
		PromptAlert(ID);
	}
	function fnDeleteAcadmicYear(ID)
	{
		 $.ajax({
			type: "POST",
			url: "Uniformfeemaster.aspx/Deletebatch",
			data: "{ID:'"+ID+"'}",
			contentType: "application/json; charset=utf-8",
			dataType: "json",
			success: function(msg) 
			{
				if (msg.d.length > 0) 
				{
                    if (ID == "0") {
                        jAlert('Uniform Fees details not deleted', 'Alert', function (r) {
                            $('#txtcode').focus();
                            fnGetExistingDetails("0");
                        });
                    }
                    else {
                        jAlert('Uniform Fees details deleted', 'Alert', function (r) {
                            fnGetExistingDetails("0");
                        });
                    }
				} 
				else 
				{
					jAlert('Record not found', 'Alert', function(r) 
					{ 
						 $('#txtuniformtype').focus(); 
					});
				}
			},
			error: function() 
			{
				jAlert('Loading Error', 'Error Message', function(r) { }); 
			}
		});
	}
    function PromptAlert(ID)
	{
		jConfirm('Are u sure, wants to delete this Detail', 'Prompt for deletion', function(r)
		{
			if(r)
			{
				 fnDeleteAcadmicYear(ID);
			}
		});  
	}
	function fnclear()
	{
		$('#txtuniformtype')[0].value=""; 
		$('#txtsize')[0].value=""; 
		$('#txtnewaddmission')[0].value="";
		}        
        function fnGetUniformTypeBind(selectval) {
            debugger;
            $.ajax
                ({
                    type: "POST",
                    url: "Uniformfeemaster.aspx/GetUniformkType",
                    data: "",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
						if (msg.d.length > 0) {
							$('#txtuniformtype').empty();
                            $('#txtuniformtype').get(0).options.length = 0
                            var $select = $('#txtuniformtype');
                            $('#txtuniformtype').get(0).options[0] = new Option("Select", "0");
                            $.each(msg.d, function (index, item) {
                                debugger;
                                var option = new Option(item.BookType, item.ID);
                                if (item.BookType == selectval || item.ID == selectval) {
                                    option.selected = true;
                                }
                                $select.append(option);
                            });
                        }
                        else {
                            jAlert('Record not found', 'Alert', function (r) {
                                $('#txtuniformtype').focus();

                            });
                        }
                    },
                    error: function (msg) {
                        jAlert('Loading Error' + msg.d, 'Error Message', function (r) {
                            $('#txtuniformtype').focus();
                        });
                        return;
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


        function AddRow() {
            debugger
            $('#txtav').show();
            $('#IPButtton').show();
            var table = document.getElementById("txtav").getElementsByTagName('tbody')[0];
            var newRow = table.insertRow();
            var count = table.rows.length + 1;
            var cell1 = newRow.insertCell(0);
            var cell2 = newRow.insertCell(1);
            var cell3 = newRow.insertCell(2);
            
            var cell4 = newRow.insertCell(3);

            // Adding textboxes to each cell
            cell1.innerHTML = table.rows.length;
            cell2.innerHTML = '<input id="txtdivision' + count + '" class="form-control input-sm"  onKeyPress="return ValidateAlpha(event);" style="width: 133px;" />';
            cell3.innerHTML = '<input id="txtstrength' + count + '" class="form-control input-sm" style="width: 134px" value="0" onkeydown="fnNumericvalidation(this);" onblur="DoBlur1(this);" onkeyup="OnRadioClick1(this);" />';

            cell4.innerHTML = '<button class="btn btn-danger" onclick="RemoveRow(this);">Remove</button>';

            newRow.querySelectorAll('input').forEach(function (input) {
                input.addEventListener('keydown', function (event) {
                    if (event.key === "Enter") {
                        event.preventDefault();
                    }
                });
            });
        }


        function RemoveRow(button) {
            debugger;
            var row = button.closest('tr');
            row.remove();
        }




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
<input type="hidden" id="hiddenUniformType" enableviewstate="true" />
    <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
    <input type="hidden" id="hiddenID" enableviewstate="true" />
    <input type="hidden" id="hiddenCode" enableviewstate="true" />
    <%--<span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
     
        Master >> Uniform Fee Master</span>--%>
    <div class="header" style="color:Black;padding-left:0px;">
        <center ><table >
            <tr>
                <td id="g50" <%--style="display:none;"--%>>
                    <a href="UniformTypeMaster.aspx" > <input type="radio" value="9" id="rbtmonth"  class="inputRadio"  
                    name="menu" onclick="window.open('UniformTypeMaster.aspx','_self');" />&nbsp;&nbsp;UNIFORM TYPE&nbsp;&nbsp;</a>
                </td>
                <td id="g51" <%--style="display:none;"--%>>
                    <a href="Uniformfeemaster.aspx"><input type="radio" value="3" checked="checked" id="rbtcomputer" class="inputRadio" 
                    name="menu" onclick="window.open('Uniformfeemaster.aspx','_self');" />&nbsp;&nbsp;UNIFORM FEE</a>
                </td>
            </tr>
        </table></center>
    </div>
    <div class="header" style="background-color:#D6E5F5;color:FloralWhite; font-family:Book Antiqua;padding-left:0px;">
    <center>
        <input type="radio" value="1" id="rbtnew"  class="inputRadio" name="radiobutton"
            onclick="OnRadioClick(this);" />&nbsp;&nbsp;+CREATE
            
            <input type="radio" value="2"id="rbtexisting" checked="checked" style="display:none;" class="inputRadio" name="radiobutton" 
            onclick="OnRadioClick(this);" /><%--&nbsp;&nbsp;UPDATE--%>
            </center>   
              
    </div>
    <%--new table from --%>
    <div class="form">
        <%--tushar--%>
               <table class="table table-condensed table-bordered " width="32%" id="table1" style=" font-family:Book Antiqua;width: 32%;margin: 0px auto;">
            <tr>
                <td colspan="4" style="height: 5px;">
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="">
                    Uniform Type&nbsp;&nbsp;
                </td>
                <td>
                   <%-- <input id="txtuniformtype" onKeyPress="return ValidateAlpha(event);"  
                    class="form-control input-sm" style="width:230px;"  style="width: 35%;" />--%>					

					 <select id="txtuniformtype" style="width: 134px;font-family:Book Antiqua" class="form-control input-sm">                      
                    </select>
                </td>
            </tr>
           
           <tr id="txtsize1">
                <td class="Label" align="right" style="">
                    Size/Standard &nbsp;&nbsp;
                </td>
                <td >
                    <input id="txtsize" style="width:230px;"  class="form-control input-sm" />
                </td>
            </tr>
           
            <tr  id="txtnewaddmission1">
                <td class="Label" align="right" style="">
                    Amount&nbsp;&nbsp;
                </td>
                <td colspan="3">
                    <input id="txtnewaddmission"  onkeydown="fnNumericvalidation(this);" style="width:230px;"
                    placeholder="0.00"  class="form-control input-sm" />
                </td>
            </tr>
            <%--<tr>
                <td class="Label" align="right">
                    Renew Addmission&nbsp;&nbsp;
                </td>
                <td colspan="3">
                    <input id="txtrenewaddmission"   class="form-control input-sm" />
                </td>
            </tr>--%>
                   <tr id="txtaddrow" style="display:none"> <td colspan="2">
				     <input class="btn btn-primary" id="btadd" value="+" type="button" onclick="AddRow();">
			                     </td></tr>
         
           
        </table>


        		<table class="table table-condensed table-bordered data-table" style="width: 42%; display: none; font-family:Book Antiqua;text-align:center;" id="txtav">
			 <thead> <tr><th style="background-color: rgb(32, 178, 170);text-align: center;">Sr No</th>
				<th style="background-color: rgb(32, 178, 170);text-align: center;">Size/Standard</th>
				 <th style="background-color: rgb(32, 178, 170);text-align: center;">Amount</th>
				 <th style="background-color: rgb(32, 178, 170);text-align: center;">Actions</th></tr> </thead><tbody></tbody></table>

    <table style="width:100%; font-family:Book Antiqua" id="IPButtton">
				 <tr>
                <td colspan="4" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fninsertBatch();" />                   
                     <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="location.reload();"/>
               <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
				</table>

        <table id="autocompleteTable" class="table table-condensed table-bordered data-table" align="center" style="width:80%; display: none; font-family:Book Antiqua">
            <tr style="color:Blue">
                <td style="width: 5%;" align="center">
                   <b> Sr No</b>
                </td>
                <td style="width: 20%;" align="left">
                  <b>  Uniform Type</b>
                </td>
                 <td style="width: 10%;" align="left">
                  <b>  Size</b>
                </td>
                <td style="width: 10%;" align="right">
                   <b> Total Fee</b>
                </td>
                <%--<td style="width: 20%;">
                    ReNew Admission Fee
                </td>--%>
                <td style="width: 5%;" align="center">
                   <b>Update</b> 
                </td>
                <td style="width: 5%;" align="center">
                  <b>Delete</b> 
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
