<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="UniformTypeMaster.aspx.cs" Inherits="Master_othermaster"  %>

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
//		GetMenusDetails();
		  $('#txtfeetype').focus();

		  //New add
          $('#rbtexisting').attr('checked', 'checked');
          $('#rbtnew').prop('checked', null);
          $('#table1').hide();
          $('#autocompleteTable').show();
          fnGetExistingDetails("0");
          $('#btnsubmit')[0].value = "Update";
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
			data: '{Type: "' + 50 + '"}',
			success: function(msg)
			{
				if(msg.d.length > 0)
				{
					var id="", pre=0, pri=0, sec=0;
					for(var i=0; i < msg.d.length; i++)
					{
						var ad=[msg.d[i].MenuID];
						arr.push(ad);
						if(parseInt(ad) == "50")
							pre=1;
						if(parseInt(ad) == "51" )
							pri = 1 ;
					}
					if(parseInt(msg.d.length) > "1" && parseInt(pre) == "1")
					{
						for(var k = 50;k < 52; k++)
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
					if(data=="UniformTypeMaster.aspx" && parseInt(pre) == "1")
						return false;
					
					if(parseInt(pre) == "1")
						window.parent.location = "../Master/UniformTypeMaster.aspx";
					else if(parseInt(pre) != "1" && parseInt(pri) == "1")
						window.parent.location = "../Master/Uniformfeemaster.aspx";
				}
				else
				{
					for(var k = 50;k < 52; k++)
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
	function OnRadioClick(ratio)
	{
		var Access = '<%= Session["Access"] %>';
		if(Access.toLowerCase()=="f" || Access.toLowerCase()=="m")
		$('#btnsubmit').prop('disabled',null);            
		deleteRow('autocompleteTable');
		if (ratio.value == "2")
		{
			$('#rbtexisting').attr('checked','checked');
			$('#rbtnew').prop('checked',null);                
			$('#table1').hide();
			$('#autocompleteTable').show();
			fnGetExistingDetails("0");
			$('#btnsubmit')[0].value = "Update";
			
		}
		else 
		{
			$('#txtfeetype')[0].value = "";
			$('#btnsubmit')[0].value="Submit";
			$('#rbtnew').attr('checked','checked');
			$('#rbtexisting').prop('checked', null);
			$('#table1').show();
			$('#autocompleteTable').hide();
			$('#txtfeetype').focus();                
		}
	}
	function fninsertBatch() 
	{
		if($('#txtfeetype')[0].value=="")
		{
			jAlert('Please enter uniform type', 'Alert', function(r) 
			{
				$('#txtfeetype').focus();
			});
			return;
		}
		var ListDetails = [
						  $('#txtfeetype')[0].value,
						  $('input[name=radiobutton]:checked').val(),
						  $('#hiddenID')[0].value
						  ];
		$('#btnsubmit').prop('disabled','disabled');
		var jsonText = JSON.stringify({ ilist: ListDetails });
		$.ajax({
			type: "POST",
			data: jsonText,
			url: "UniformTypeMaster.aspx/InsertupdateOtherFeeDetails",
			contentType: "application/json; charset=utf-8",
			dataType: "json",
			success: function(msg) 
			{
				if (msg.d != "") 
				{
					if (msg.d != "Error") {
						switch (msg.d) {
							case "333":
								jAlert('Uniform type details already existed.', 'Alert', function(r) {
									//$('#hiddenBatchID')[0].value="";
									$('#btnsubmit').prop('disabled',null);
                                    $('#txtfeetype').focus(); window.location.reload();
								});
								break;
							case "150":
								jAlert('&nbsp;Uniform type details cannot be updated.\n&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Fee assign to this type.', 'Alert', function(r) 
								{
									//$('#hiddenBatchID')[0].value="";
									$('#btnsubmit').prop('disabled',null);
									$('#txtfeetype').focus();
								});
								break;
							case "100":
							    jAlert('Uniform type details inserted.', 'Successful', function (r) 
								{
									window.location.reload();
									$('#txtfeetype').focus();
								});
								break;
							case "50":
								jAlert('Uniform type details updated.', 'Alert', function(r) 
                                {
                                    window.location.reload();
									$('#txtfeetype').focus();
								});
								break;
							default:
								jAlert('Uniform type details not updated.', 'Alert', function(r) 
                                {
                                    window.location.reload();
									$('#txtfeetype').focus();
								});
								break;
						}
					}
					else {
						jAlert('Error occured while inserting Uniform type details', 'Error Message', function(r) 
                        {
                            window.location.reload();
						$('#txtfeetype').focus();
						});
						return;
					}
				}
				else {
					jAlert('Operation not executed, contact to administrator..', 'Error Message', function(r) 
                    {
                        window.location.reload();
					$('#txtfeetype').focus();
					});
					return;
				}
			},
			error: function(msg) {
				jAlert('Error Description:' + msg.d, 'Error Message', function(r) 
				{
				});
				return;
				return;
			}
		});
	}
	function btnclear() 
	{
	
	}
	function fnGetExistingDetails(ID) 
	{
		$.ajax({
			type: "POST",
			url: "UniformTypeMaster.aspx/GetExistingUniformDetails",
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
					jAlert('Record not found', 'Alert', function(r) { $('#txtcode').focus(); });
				}
			},
			error: function() {
				jAlert('Loading Error', 'Error Message', function(r) { $('#txtfeetype').focus(); }); 
			}
		});
	}
	function PromptAlert(ID) {

	    
		jConfirm('Are u sure, wants to delete this details', 'Prompt for deletion', function(r)
		{
			if(r)
			{
				 fnDeleteAcadmicYear(ID);
			}
		});  
	}
	
	function fndelAcd(ID)
	{   
	      PromptAlert(ID);
	}
	function fnDeleteAcadmicYear(ID) {	   
		 $.ajax({
			type: "POST",
			url: "UniformTypeMaster.aspx/Deletebatch",
			data: "{ID:'"+ID+"'}",
			contentType: "application/json; charset=utf-8",
			dataType: "json",
			success: function(msg) 
			{
				if (msg.d.length > 0) 
				{
					if(ID=="0")
					{
						jAlert('Uniform type details not deleted', 'Alert', function(r) 
						{ 
							$('#txtcode').focus(); 
							 fnGetExistingDetails("0");
						});
					 }   
					else
					{
						jAlert('Uniform type details deleted', 'Alert', function(r) 
						{ 
							  fnGetExistingDetails("0");
						});                              
					}    
				} 
				else 
				{
					jAlert('Record not found', 'Alert', function(r) 
					{ 
						 $('#txtcode').focus(); 
					});
				}
			},
			error: function() 
			{
				jAlert('Loading Error', 'Error Message', function(r) { }); 
			}
		});
	}
	function AssignvalueTextBoxes(item) 
	{
		$('#table1').show();
	    $('#hiddenID')[0].value=item.ID;
	    $('#txtfeetype')[0].value=item.UniformType;
	    $('#txtfeetype').focus();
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
                            tds += "<td style='width:5%;'align='left'>";
                            tds += count;
                            tds += "</td>";
                            break;

                        case 1:
                            tds += "<td style='width:30%;'align='left' >";
                            tds += msg.d[z].UniformType;
                            tds += "</td>";
                            break;

                        case 2:
                            tds += "<td style='width:5%;' align='center'>";
                            var Access = '<%= Session["Access"] %>';
                            if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                                tds += "<a href='#'  onclick='fnGetExistingDetails(" + msg.d[z].ID + ")' class='btn btn-info btn-xs' style=' margin-right: 16px;'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
							var User = '<%=Session["UserName"]%>';
                            if (User.toString().trim().toLowerCase() !== "admin" && User.toString().trim().toLowerCase() !== "superadmin") {
                                debugger;
                                $('#moti1').hide();
                            }
                            else {
                                tds += "<a href='#' id=moti1 onclick='PromptAlert(" + msg.d[z].ID + ")' class='btn btn-danger btn-xs'><b>Delete</b>&emsp;<span class='glyphicon glyphicon-trash'></a>"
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
	function deleteRow(tableID) {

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
    </script>

    <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
    <input type="hidden" id="hiddenID" enableviewstate="true" />
    <input type="hidden" id="hiddenCode" enableviewstate="true" />
   <%-- <span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
  Masters >> Uniform Fee Details</span>--%>
    <div class="header" style="padding-left:0%; font-family:Book Antiqua">
        <table align="center" style="font-size: 16px; font-family:Book Antiqua">
            <tr>
                <td id="g50" <%--style="display:none;"--%>>
                    <a href="UniformTypeMaster.aspx" > <input type="radio" value="9" checked="checked" id="rbtmonth"  class="inputRadio"  
                     name="menu" onclick="window.open('UniformTypeMaster.aspx','_self');" />&nbsp;&nbsp;UNIFORM TYPE</a>&nbsp;&nbsp;
                </td>
                <td id="g51" <%--style="display:none;"--%>>
                    <a href="Uniformfeemaster.aspx"><input type="radio" value="3"  id="rbtcomputer" class="inputRadio" 
                    name="menu" onclick="window.open('Uniformfeemaster.aspx','_self');" />&nbsp;&nbsp;UNIFORM FEE</a>
                </td>
           </tr>
        </table>
    </div>
    <div class="header" style="background-color:#D6E5F5;color:FloralWhite; font-family:Book Antiqua;padding-left:0px;">
    <center style="color:Black">
        <input type="radio" value="1" id="rbtnew"  class="inputRadio" name="radiobutton"
            onclick="OnRadioClick(this);" />&nbsp;&nbsp;+CREATE&nbsp;&nbsp;<input type="radio" value="2"
                id="rbtexisting" class="inputRadio" checked="checked" name="radiobutton" style="display:none;" onclick="OnRadioClick(this);" /><%--&nbsp;&nbsp;UPDATE--%>
                <%--<input type="radio" value="3" id="rbtdelelation" class="inputRadio" name="radiobutton"
                    onclick="OnRadioClick(this);" />&nbsp;&nbsp;DELETION--%>
                    </center>
    </div>
    <div class="form">
        <table class="  data-table " id="table1" style="width: 100%; font-family:Book Antiqua">
           
           
            <tr>
                <td class="Label" align="right">
                    Uniform
                    Type</td>
                <td colspan="6">
                    <input id="txtfeetype"  onKeyPress="return ValidateAlpha(event);"  class="form-control input-sm" style="width:400px;" />&nbsp;&nbsp;
                </td>
            </tr>
           
            <%--<tr>
                <td colspan="4" style="height: 5px;">
                </td>
            </tr>--%>
            <tr>
                <td colspan="4" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fninsertBatch();" />
                    <%--<input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="OnRadioClick(rbtnew);" />--%>
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
     
        <table id="autocompleteTable" class="table table-condensed table-bordered data-table" align="center" style="width:80%;display: none; font-family:Book Antiqua">
            <tr style="color:Blue">
                <td style="width: 5%;" align="center">
                    <b>Sr No</b>
                </td>
              
                <td style="width: 30%;" align="center">
                    <b>Uniform Type</b>
                </td>
               
                <td style="width: 5%;" align="center">
                <b>Update</b>
                </td>
               <%-- <td style="width: 5%;">
                Delete
                </td>--%>
            </tr>
        </table>
    </div>
</asp:Content>
