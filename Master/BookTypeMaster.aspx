<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="BookTypeMaster.aspx.cs" Inherits="Master_othermaster"  %>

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
//        GetMenusDetails();
        $('#txtbooktype').focus();
		$('#txtbooktype').bind('keydown', function(e) 
		{
			var key = e.which;
			if (key == 13) {
				e.preventDefault();
				if($('input[name=radiobutton]:checked').val()=="2"){
					 fngetdataOnBookTypeEnter('#txtbooktype');
				}
			}
		});
	    var Controlarr=new Array("#btnsubmit","","#rbtdeletion","","");
	    fnAccessApply(Controlarr);
		$('#txtbooktype').bind('keydown', function(e) 
		{
			var key = e.which;
			if (key == 13) 
			{
				e.preventDefault();
				if($('input[name=radiobutton]:checked').val()=="3"){
				   if($('#txtbooktype')[0].value!=""){
						if($('#txtbooktype')[0].value.length > 0){
							fngetdataOnBookTypeEnter('#txtbooktype');
						}
						else 
							fngetdatafordelete('#txtbooktype');
				   }
				}
			}
		});
		//Add start
        $('#rbtexisting').attr('checked', 'checked');
        $('#rbtnew').prop('checked', null);
        $('#table1').hide();
        $('#table2').hide();
        $('#btnsubmit')[0].value = "Update";
        fnGetExistingDetails("0");
		//end
	});
	function GetMenusDetails() 
	{   
		var arr=[];
		$.ajax({
			type: 'POST',
			dataType: 'json',
			contentType: 'application/json',
			url: "../MasterPage/Default.aspx/GetSubMMenuAccess",
			data: '{Type: "' + 45 + '"}',
			success: function(msg)
			{
				if(msg.d.length > 0)
				{
					var id="", pre=0, pri=0, sec=0;
					for(var i=0; i < msg.d.length; i++)
					{
						var ad=[msg.d[i].MenuID];
						arr.push(ad);
						if(parseInt(ad) == "45")
							pre=1;
						if(parseInt(ad) == "46" )
							pri = 1 ;
					}
					if(parseInt(msg.d.length) > "1" && parseInt(pre) == "1")
					{
						for(var k = 45;k < 47; k++)
						{
							  var b=true;
							  for (var p= 0; p < arr.length; p++)
							  {
								  if(k==arr[p])
								  {
									   b=false;
									   var id="#g"+k;
									   $(id).show();
								  }
							  }
							  if(b)
							  {
								 var id="#g"+k;
								 $(id).hide();
							  }
						 }
					}
					var data=document.location.pathname.match(/[^\/]+$/)[0];
					if(data=="BookTypeMaster.aspx" && parseInt(pre) == "1")
						return false;
					
					if(parseInt(pre) == "1")
						window.parent.location = "../Master/BookTypeMaster.aspx";
					else if(parseInt(pre) != "1" && parseInt(pri) == "1")
						window.parent.location = "../Master/Booktypefeemaster.aspx";
				}
				else
				{
					for(var k = 45;k < 47; k++)
					{
						var id="#g"+k;
						$(id).show();
					}
				}
			},
			error: function()
			{
				jAlert('Error occured.','Error Message',function(r)
				{
				});
			}
		});
	}
	function fnGetExistingDetails(ID) 
	{
		$.ajax({
			type: "POST",
			url: "BookTypeMaster.aspx/GetExistingBatchDetails",
			data: "{ID: '" + ID + "'}",
			contentType: "application/json; charset=utf-8",
			dataType: "json",
			success: function(msg) 
			{
				if (msg.d.length > 0) 
				{
					if (ID == "0") 
					{
						deleteRow('autocompleteTable');
						$('#autocompleteTable').show();
						addTableRow('#autocompleteTable', msg);
						$('#autocompleteTable').show();
						$('#table1').hide(); 
						$('#table2').hide();
					}
					else {
						deleteRow('autocompleteTable');
						$('#autocompleteTable').hide();
						AssignvalueTextBoxes(msg.d[0]);
					}
				}
				else {
					jAlert('Record not found', 'Alert', function(r) { $('#txtorgid').focus(); });
				}
			},
			error: function() {
				jAlert('Loading Error', 'Error Message', function(r) { $('#txtorgid').focus(); });
			}
		});
	}
	function OnRadioClick(ratio) 
	{
		if (ratio.value == "3")
		{              
			$('#table1').show();
			$('#table2').hide();
			$('#txtbatchcode').focus();
			$('#autocompleteTable').show();
			deleteRow('autocompleteTable');
		}
		else
		{                
			$('#table1').show();
			$('#table2').hide();
			$('#autocompleteTable').hide();
			$('#hiddenID')[0].value="";
			$('#table1 input:text').each(function(index)
			{
				var textbox = $(this)[0];
				if (textbox.alt == "")
					textbox.value = "";
				else
					textbox.value = "000";
			});
			var Access = '<%= Session["Access"] %>';
			if(Access.toLowerCase()=="f" || Access.toLowerCase()=="m")
			$('#btnsubmit').prop('disabled',null);   
			$('#txtbooktype').focus();                
			
			if (ratio.value == "2") 
			{
				$('#rbtexisting').attr('checked','checked');
				$('#rbtnew').prop('checked',null);          
				$('#table1').hide();          
				$('#table2').hide();
				$('#btnsubmit')[0].value="Update";
				fnGetExistingDetails("0");
			}
			else
			{
				$('#btnsubmit')[0].value="Submit";
				$('#table1').show();
				$('#table2').show();
				$('#rbtnew').attr('checked','checked');
				$('#rbtexisting').prop('checked',null);
				$('#txtbooktype').focus();
			}
		  }  
	}
	function fninsertBatch() 
	{
		if($('#txtbooktype')[0].value==""){
			jAlert('Please enter Book type', 'Alert', function(r) {
				$('#txtbooktype').focus();
			});
			return;
		}
		var ListDetails = [             
		   $('#txtbooktype')[0].value,
		   $('input[name=radiobutton]:checked').val(),
		   $('#hiddenID')[0].value];
		   $('#btnsubmit').prop('disabled','disabled');
		var jsonText = JSON.stringify({ ilist: ListDetails });
		$.ajax({
			type: "POST",
			data: jsonText,
			url: "BookTypeMaster.aspx/InsertupdateOtherFeeDetails",
			contentType: "application/json; charset=utf-8",
			dataType: "json",
			success: function(msg) 
			{
				if (msg.d != "") 
				{
					if (msg.d != "Error") 
					{
						switch (msg.d) {
							case "150":
								jAlert('&nbsp;Book type details cannot be updated.\n&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Fee assign to this type.', 'Alert', function(r) {
									$('#btnsubmit').prop('disabled',null);
								});
								break;
							case "333":
								jAlert('Book details already existed.', 'Alert', function(r) {
								});
								break;
							case "100":
							    jAlert('Book details inserted.', 'Alert', function (r) {
							        window.location.reload();
								});
								break;
							case "50":
							    jAlert('Book details updated.', 'Alert', function (r) {
							        window.location.reload();
								});
								break;
							default:
								jAlert('Book details not updated.', 'Alert', function(r) {                                    
								});
								break;
						}
					}
					else {
						jAlert('Error occured while inserting Book Details', 'Error Message', function(r) {
						});
						return;
					}
				}
				else {
					jAlert('Operation not executed, contact to administrator..', 'Error Message', function(r) {
					});
					return;
				}
			},
			error: function(msg) {
				jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
				});
				return;
				return;
			}
		});
	}
	function AssignvalueTextBoxes(item) 
	{
	    $('#hiddenID')[0].value=item.ID;
	    $('#txtbooktype')[0].value=item.UniformType;
	    $('#table1').show(); 
		$('#table2').show();
	}
	function fngetdatafordelete(control) 
	{
		$('#autocompleteTable').show();
		deleteRow('autocompleteTable');    
		$.ajax({
			type: "POST",
			url: "BookTypeMaster.aspx/GetExistingotherDetails",
			data: "{ID:'" + $(control)[0].value + "'}",
			contentType: "application/json; charset=utf-8",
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
						} 
						else 
						{
							jAlert('Record not found.', 'Alert', function(r) 
							{
								$(control).focus();
							});
						}
					}
				}
			},
			error: function(msg) {
				$('#autocompleteTable').hide();
				$(control).focus();    
			}
		});
	}   
	function fngetdataOnBookTypeEnter(control) 
	{
		$('#autocompleteTable').show();
		deleteRow('autocompleteTable'); 
		$.ajax
		({
			type: "POST",
			url: "BookTypeMaster.aspx/GetExistingOtherDetailsOnEnter",
			data: "{Type:'" + $(control)[0].value + "'}",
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
							jAlert('Record not found.', 'Alert', function(r) {
								$(control).focus();
							});
						}
					 }
				}
			},
			error: function(msg) {
				$('#autocompleteTable').hide();
				$(control).focus();    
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
                            tds += "<td style='width:5%;'align='center'>";
                            tds += count;
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:5%;'align='left' >";
                            tds += msg.d[z].UniformType;
                            tds += "</td>";
                            break;
                        case 2:
                            var Access = '<%= Session["Access"] %>';
                            tds += "<td style='width:9%;'align='center' >";
                            if ($('input[name=radiobutton]:checked').val() == "2") {
                                if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                                    tds += "<a href='#' onclick='fnGetExistingDetails(" + msg.d[z].ID + ")' class='btn btn-info btn-xs' style=' margin-right: 16px;'><b>Edit</b>	&nbsp;<span class='glyphicon glyphicon-edit'></span></a>"                                
                            }
                            else {
                                if (Access.toLowerCase() == "f")
                                    tds += "<a href='#' onclick='PromptAlert(" + msg.d[z].ID + ")' class='table-delete'></a>"

                            }
                            //							tds += "</td>";

							break;
                        case 3:
                            var Access = '<%= Session["Access"] %>';
                            tds += "<td style='width:9%;'align='center' >";
                            if ($('input[name=radiobutton]:checked').val() == "2") {
                                if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")                                  
                                var GroupID = '<%=Session["GroupID"]%>';
                                if (GroupID != "1") {
                                    debugger;
                                    $('#moti').hide();
                                }
                                else {
                                    tds += "<a href='#' id=moti onclick='PromptAlert(" + msg.d[z].ID + ")' class='btn btn-danger btn-xs'><b>Delete</b>&emsp;<span class='glyphicon glyphicon-trash'></a>"
                                    tds += "</td>";
                                }
                            }
                            else {
                                if (Access.toLowerCase() == "f")
                                    tds += "<a href='#' onclick='PromptAlert(" + msg.d[z].ID + ")' class='table-delete'></a>"

                            }
                            //							tds += "</td>";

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
	function PromptAlert(ID)
	{
		jConfirm('Are You Sure, You Want To Delete This Book Details', 'Prompt for deletion', function(r)
		{
			if(r)
			{
				fndeletebatch(ID);
			}
		});  
	}        
    function fndeletebatch(ID)
    {
	   $.ajax
	   ({
			type:"POST",
			url:"BookTypeMaster.aspx/Deletebatch",
			data:"{ID:'"+ID+"'}",
			contentType:"application/json; charset=utf-8",
			dataType:"json",
			success:function(msg)
			{
				switch(msg.d)
				{
					case "100":
						jAlert('Book Details deleted successfully', 'Record Deleted', function(r) 
						{
								$('#autocompleteTable').show();
								deleteRow('autocompleteTable'); 
								//fngetdataOnBookTypeEnter('#txtbooktype');
                            fnGetExistingDetails("0");
						});
					break;
					case "50":
						jAlert('Book Details not deleted, Section have students.', 'Record not Deleted', function(r) {$('#txtbatchcode').focus()});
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
    </script>

    <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
    <input type="hidden" id="hiddenID" enableviewstate="true" />
    <input type="hidden" id="hiddenCode" enableviewstate="true" />
    <%--<span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Masters  >> Book Fee Details </span>--%>
        <div class="header" style="padding-left:0%; font-family:Book Antiqua">
        <table align="center" style="font-size: 16px;">
        <tr>
            <td id="g45" <%--style="display:none;"--%>>
            <a href="BookTypeMaster.aspx" > <input type="radio" value="9" id="rbtmonth" checked="checked" class="inputRadio"
                name="menu" onclick="window.open('BookTypeMaster.aspx','_self');" />&nbsp;&nbsp;BOOK TYPE</a>&nbsp;&nbsp;
           </td>
           <td id="g46" <%--style="display:none;"--%>>
            <a href="Booktypefeemaster.aspx"><input type="radio" value="3" id="rbtcomputer" class="inputRadio"  
               name="menu" onclick="window.open('Booktypefeemaster.aspx','_self');" />&nbsp;&nbsp;BOOK FEE</a>
         </td>
          </tr>
          </table>
           </div>
    <div class="header" style="background-color:#D6E5F5;color:#050D14; font-family:Book Antiqua;padding-left:0px;">
    <center>
        <input type="radio" value="1" id="rbtnew" class="inputRadio" name="radiobutton"
            onclick="OnRadioClick(this);" />&nbsp;&nbsp;+CREATE&nbsp;&nbsp;<input type="radio" value="2"
                id="rbtexisting" class="inputRadio" checked="checked"  style="display:none;" name="radiobutton" onclick="OnRadioClick(this);" />&nbsp;&nbsp;<%--UPDATE<input
                    type="radio" value="3" id="rbtdelelation" class="inputRadio" name="radiobutton"
                    onclick="OnRadioClick(this);" />&nbsp;&nbsp;DELETION--%>
                    </center>
    </div>
    <div class="form">
        <table class="  data-table " width="100%" id="table1" align="center" style="font-family:Book Antiqua">
            <tr>
                <td class="col-sm-2" align="right" style="width:35%">
                    Book
                    Type&nbsp;&nbsp;
                </td>
                <td colspan="4">
                    <input id="txtbooktype" style="width:300px;" class="form-control input-sm" />
                </td>
            </tr>  
            <tr>
                <td align="center" colspan="4">
                    <input class="btn btn-primary" id="btnsubmit" value="Submit" type="button" onclick="fninsertBatch();" />
                   <%-- <input class="btn btn-danger" id="btnclear" value="Clear" type="button" onclick="OnRadioClick(rbtnew);" />--%>
                     <input class="btn btn-danger" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <input class="btn btn-primary" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
            </table>
        <%-- <table class="data-table" width="100%" id="table2">             
            <tr>
                <td align="center">
                    <input class="btn btn-primary" id="btnsubmit" value="Submit" type="button" onclick="fninsertBatch();" />
                    <input class="btn btn-primary" id="btnclear" value="Clear" type="button" onclick="OnRadioClick(rbtnew);" />
                    <input class="btn btn-primary" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>--%>
        <table id="autocompleteTable" class="table table-condensed table-bordered data-table" align="center" style="width:80%;display: none; font-family:Book Antiqua">
            <tr style="color:Blue">
                <td align="center" style="width: 5%; color:Blue; font-weight:bold;">
                    <b>Sr No</b>
                </td>               
                <td align="left" style="width: 25%; color:Blue; font-weight:bold;">
                   <b> Book Type</b>
                </td>               
                <td align="center" style="width: 5%; color:Blue; font-weight:bold;">
                <b>Update</b>
                </td>
				<td align="center" style="width: 5%; color:Blue; font-weight:bold;">
                <b>Delete</b>
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
