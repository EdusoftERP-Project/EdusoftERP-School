<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="BusMaster.aspx.cs" Inherits="Master_BusMaster"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script type="text/javascript" language="javascript">
     
    $(document).ready(function() 
        {
            $('#txtsource').focus(); fnGetExistingsourceDetails();
            $("#txtEventTime").mask("99:99", { placeholder: 'HH:MM' });
            $("#txtdrop").mask("99:99", { placeholder: 'HH:MM' });

            $('#txtcontact').bind('blur', function (e) {
                debugger;
                if ($('#txtcontact')[0].value != "") {
                    if ($('#txtcontact')[0].value.length < 10) {
                        jAlert('Enter proper contact no ', 'Warnig Message', function (e) { });
                    }
                }
            });

        });
	function OnRadioClick(ratio)
	{
		var Access = '<%= Session["Access"] %>';
		if(Access.toLowerCase()=="f" || Access.toLowerCase()=="m")
		$('#btnsubmit').prop('disabled',null);            
		deleteRow('autocompleteTable');
		$('#table1').show();
		$('#table1 input:text').each(function(index)
        {
            var textbox = $(this)[0];
            if (textbox.alt == "")
                textbox.value = "";
            else
                textbox.value = "00";
        });
		$('#txtsource')[0].value="";
		fnGetExistingsourceDetails();
		  $('#txtdestination')[0].value=="";
		$('#autocompleteTable').hide();
        $('#rbtnew').prop('checked','checked');
        if (ratio.value == "2")
        {
            $('#rbtexisting').prop('checked','checked');
            $('#rbtnew').prop('checked',null);                
            $('#table1').hide();
            $('#autocompleteTable').show();
            fnGetExistingDetails("0");
            $('#btnsubmit')[0].value="Update";
        }
        else
        {
            $('#btnsubmit')[0].value="Submit";
            $('#rbtnew').prop('checked','checked');
            $('#rbtexisting').prop('checked', null);
            $('#table1').show();
            $('#txtsource')[0].value="";
		    $('#txtdestination')[0].value=="";
            $('#autocompleteTable').hide();
            $('#txtlicenseno').focus();                
        }
    }

  

	function fninsertbusdetails() {
	    //debugger;
		if($('#txtsource')[0].value=="")
		{
			 jAlert('Please Enter Source.','Alert', function(r){
				$('#txtdrivername').focus();
			});
			return;
		}
		if($('#txtdestination')[0].value=="")
		{
			 jAlert('Please Enter Destination.','Alert', function(r){
				$('#txthelpername').focus();
			});
			return;
		}
		if($('#txtbusfee')[0].value=="")
		{
			jAlert('Please Enter Bus Fee','Alert', function(r){
				$('#txtlicenseno').focus();
			});
			return;
}

		var ListDetails = [
							$('#txtsource')[0].value,//0
							$('#txtdestination')[0].value,
							$('#txtbusfee')[0].value,//2

							$('input[name=radiobutton]:checked').val(),//3
							$('#hiddenid')[0].value,//4

                         $('#txtbusno')[0].value,//5
                        $('#txtDriver')[0].value,//6
                        $('#txtcontact')[0].value,//7
                        $('#txtRoute')[0].value,//8
                        $('#txtEventTime')[0].value,    //9
                         $('#TimeFormat')[0].value,     //10

                          $('#txtdrop')[0].value,  // drop  11
                         $('#TimeFormat1')[0].value     // drop formate 12
                         
                          ];
							
		var jsonText = JSON.stringify({ ilist: ListDetails });
		$.ajax
		({
            type: "POST",
            data: jsonText,
            url: "BusMaster.aspx/InsertupdateBusDetails",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function(msg) 
            {
                if(msg.d!="")
                {
                    if(msg.d!="Error")
                    {
                        switch(msg.d)
                        {
                        case "25":
                            jAlert('Bus details not inserted.', 'Alert', function (r)
                            {
                            $('#btnsubmit').prop('disabled',null);
                            $('#txtbusno').focus();
                            });
                            break;
                        case "150":
                            jAlert('Bus details already exists.','Alert', function(r)
                            {
                            $('#btnsubmit').prop('disabled',null);
                            $('#txtbusno').focus();
                            });
                            break;
                        case "100":
                            jAlert('Bus details Inserted.', 'Successful', function (r)
                            {
                            $('#btnsubmit').prop('disabled','disabled');
                            window.location.reload();
                            });
                            break;
                         case "50":
                            jAlert('Bus details updated.', 'Alert', function(r)
                            {                                    
                                fnGetExistingDetails("0");
                            });
                            break;
                        case "10":
                            jAlert('Bus details not updated.', 'Alert', function(r) 
                            {
                            });
                            break;
                            default:
                            break;
                        }
                    }
                     else 
                    {
                        jAlert('Error occured while inserting Bus Details', 'Error Message', function(r) 
                        {
                        });
                        return;
                    }
                }
                 else 
                {
                    jAlert('Operation not executed, contact to administrator..', 'Error Message', function(r) 
                    {
                    });
                    return;
                }
                
            },
            error: function(msg) 
            {
                jAlert('Error Description:' + msg.d, 'Error Message', function(r)
                {
                });
                return;
            }
        });
    }
   function fnGetExistingsourceDetails()
    {               
        $.ajax
        ({
            type: "POST",
            url: "BusMaster.aspx/GetExistingSourceDetails",
            data: "{}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function(msg) 
            {
                if (msg.d.length > 0) 
                {
                       $('#txtsource')[0].value =msg.d[0].Source ;
                       $('#txtsource').prop('disabled',true);
                } 
                else
                {
                    $('#txtsource')[0].value ="" ;
                    $('#txtsource').prop('disabled',false);
                }
            },
            error: function() 
            {
                jAlert('Loading Error', 'Error Message', function(r) { }); 
            }
        });
    }
    function fnGetExistingDetails(code) {
        //debugger;
        $.ajax
        ({
            type: "POST",
            url: "BusMaster.aspx/GetExistingBusDetails",
            data: "{code:'"+code+"'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function(msg) 
            {
                if (msg.d.length > 0) 
                {
                    if(code=="0")
                    {
                       deleteRow('autocompleteTable');
                       $('#autocompleteTable').show();   
                       addTableRow('#autocompleteTable',msg); 
                       $('#autocompleteTable').show();
                       $('#table1').hide();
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
                    jAlert('Record not found', 'Alert', function(r) { 
                    });
                }
            },
            error: function() 
            {
                jAlert('Loading Error', 'Error Message', function(r) { }); 
            }
        });
    } 
    function fndelAcd(code)
	{
		var username = '<%= Session["UserName"] %>'
		 var Access = '<%= Session["Access"] %>';
		 var alerts = "You don't Have Permission To Delete";
		 if((Access.toLowerCase()=="f" || Access.toLowerCase()=="m") && username.toLowerCase()=="admin")
		 {
			 jAlert('Do you want to delete this details:', 'Confirm Message', function(r)
			 { 
				PromptAlert(code);
			 });
		 }
		 else
		 {
			jAlert(alerts,'Alert',function(r){
			});
		 }
	}
    function PromptAlert(code)
    {
        jConfirm('&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Are u sure,\nYou wants to delete this details', 'Prompt for deletion', function(r) 
        {
            if(r)
            {
                 fnDeleteAcadmicYear(code);
            }
        });  
    }
    function fnDeleteAcadmicYear(code)
    {
         $.ajax({
            type: "POST",
            url: "BusMaster.aspx/DeleteBusDetail",
            data: "{code:'"+code+"'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function(msg) 
            {
                if (msg.d.length > 0) 
                {
                    if(code=="0")
                    {
                        jAlert('Bus details not deleted', 'Alert', function(r) 
                        { 
                             fnGetExistingDetails("0");
                        });
                     }   
                    else
                    {
                        jAlert('Bus details deleted', 'Alert', function(r) 
                        { 
                             fnGetExistingDetails("0");
                        });                              
                    }    
                } 
                else 
                {
                    jAlert('Record not found', 'Alert', function(r) 
                    { 
                         
                    });
                }
            },
            error: function() 
            {
                jAlert('Loading Error', 'Error Message', function(r) { }); 
            }
        });
    }
    function AssignvalueTextBoxes(item) {
        debugger;
		$('#table1').show();
		$('#hiddenid')[0].value = item.ID;
		if(parseInt(item.ID) == "1")
		    $('#txtsource').prop('disabled',null);
		else
		    $('#txtsource').prop('disabled',true);
		$('#txtbusfee')[0].value = item.Amount;
		$('#txtbusno')[0].value = item.Code;
		$('#txtDriver')[0].value = item.uniform;
		$('#txtcontact')[0].value = item.Size;
		$('#txtRoute')[0].value = item.BHR;
		$('#txtEventTime')[0].value = item.StudentCode1;

		$('#txtdrop')[0].value = item.Name1;   // drop time

		$('#txtsource')[0].value = item.Source;
		$('#txtdestination')[0].value = item.Destination;
		$("#TimeFormat").append("<option>" + item.AM + "</option>");
		$("#TimeFormat1").append("<option>" + item.PM + "</option>");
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
                            tds += "<td style='width:10%;'align='left'>";
                            tds += msg.d[z].Source;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:10%;'align='left' >";
                            tds += msg.d[z].Destination;
                            tds += "</td>";
                            break;
                        case 3:

                            tds += "<td style='width:5%;'align='right' >";
                            tds += msg.d[z].Amount + ".00";
                            tds += "</td>";
                            break;
                        case 4:

                            tds += "<td style='width:5%;'align='right' >";
                            tds += msg.d[z].Code;
                            tds += "</td>";
                            break;

                        case 5:

                            tds += "<td style='width:10%;'align='left' >";
                            tds += msg.d[z].uniform;
                            tds += "</td>";
                            break;

                        case 6:

                            tds += "<td style='width:5%;'align='right' >";
                            tds += msg.d[z].Size;
                            tds += "</td>";
                            break;

                        case 7:

                            tds += "<td style='width:5%;'align='right' >";
                            tds += msg.d[z].BHR;
                            tds += "</td>";
                            break;
                        case 8:

                            tds += "<td style='width:5%;'align='right' >";
                            tds += msg.d[z].StudentCode1;
                            tds += "</td>";
                            break;
                        case 9:

                            tds += "<td style='width:5%;'align='right';padding-right: 2px; >";
                            tds += msg.d[z].Name1;
                            tds += "</td>";
                            break;

                        case 10:
                            tds += "<td style='width:12%;' align='center'>";
                            var Access = '<%= Session["Access"] %>';
                            if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                                tds += "<a href='#'  onclick='fnGetExistingDetails(" + msg.d[z].ID + ")' class='btn btn-info btn-xs' style='margin-right: 8px;'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
                            var User = '<%=Session["UserName"]%>';
                            if (User !== "Admin") {
                                debugger;
                                $('#moti2').hide();
                            }
                            else {
                                tds += "<a href='#' id=moti2 onclick='PromptAlert(" + msg.d[z].ID + ")' class='btn btn-danger btn-xs'><b>Delete</b>&emsp;<span class='glyphicon glyphicon-trash'></a>"
                                tds += "</td>";
                            }
                            break;

                        //                                case 5: 
                        //                                    tds += "<td style='width:5%;' align='center'>"; 
                        //                                    var username = '<%= Session["UserName"] %>' 
                        //                                    var Access = '<%= Session["Access"] %>'; 
                        //                                    if((Access.toLowerCase()=="f" || Access.toLowerCase()=="m") || username.toLowerCase()=="admin") 
                        //                                          tds += "<a href='#' onclick='fndelAcd("+msg.d[z].ID+")' class='table-delete'></a>" 
                        //                                    else 
                        //                                          tds += "<a href='#' class='table-delete'></a>" 
                        //                                            tds += "</td>"; 
                        //                                            break;                           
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
    <input type="hidden" id="hiddenid" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
         Masters >> Bus Fee Details</span>
 <div class="header" style="background-color: LIGHTSEAGREEN;color:FloralWhite;padding-left:0px;">
 <center>
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
            onclick="OnRadioClick(this);" />&nbsp;&nbsp;CREATE&nbsp;&nbsp;<input type="radio" value="2"
                id="rbtexisting" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" />&nbsp;&nbsp;UPDATE
      </center>
    </div>
    <div class="form">
        <table class="table table-striped table-condensed data-table" id="table1" style="width:100%">
            
            <tr>
                <td align="right" class="col-sm-2" style="width:32%">
                    Source
                </td>
                <td style="width: 193px">
                    <input id="txtsource" class="form-control input-sm" style="width:180px;" onKeyPress="return ValidateAlpha(event);" />
                </td>
                <td class="col-sm-2" align="right" 
                    style="width:77px; top: 0px; left: 620px; height: 21px;">
                  &nbsp;Destination
                </td>
                <td style="width: 157px">
                    <input id="txtdestination"  class="form-control input-sm" style="width:146px;"  
                        onKeyPress="return ValidateAlpha(event);"/>
                </td>



            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width:32%">
                 Bus Monthly Fee
                </td>
                <td style="width: 193px">
                    <input id="txtbusfee" onkeypress="return BusFeeNum(event);" placeholder="0.00"  class="form-control input-sm" style="width:180px;"  class="form-control input-sm"/>
                </td>
                     <td class="col-sm-2" align="Right" 
                    style="width:77px; top: 0px; left: 620px; height: 21px;">
                  &nbsp;Bus No
                </td>
                <td style="width: 157px">
                    <input id="txtbusno"  class="form-control input-sm" style="width:145px;"/>
                </td>







            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width:32%">
                 Driver Name
                </td>
                <td style="width: 193px">
                    <input id="txtDriver" style="width:180px;" onKeyPress="return ValidateAlpha(event);" class="form-control input-sm" />
                </td>

                <td class="col-sm-2" align="Right" 
                    style="width:77px; top: 0px; left: 620px; height: 21px;">
                    &nbsp;Contact No
                </td>
                <td style="width: 157px">
                    <input id="txtcontact"  class="form-control input-sm"  style="width:144px;" 
                        maxlength="10"  onkeydown="return Numericvalidation();"/>
                </td>




            </tr>

            <tr>
             <td class="col-sm-2" align="Right" 
                    style="width:0%; top: 0px; left: 400px; height: 21px;">
                    &nbsp;Route No
                </td>
                <td>
                    <input id="txtRoute"  class="form-control input-sm" style="width:180px;"  maxlength="10"  onkeydown="return Numericvalidation();"/>
                </td>
                <td class="col-sm-2" align="Right" 
                    style="width:77px; top: 0px; left: 300px; height: 21px;">
                    &nbsp;Pick Time
                </td>
         
                <td style="width: 157px">

                    <input id="txtEventTime"  class="form-control input-sm" style="width:109px;"  
                        onkeydown="return Numericvalidation();"/>
                </td>
            <td>
                <select id="TimeFormat" style="width: 65px;" class="form-control input-sm">
                                <option id="1">AM</option>
                                <option id="2">PM</option>
                            </select>
          </td>
   
            </tr>
            <tr>
             
                
                <td colspan="3" class="col-sm-2" align="Right" style="width:77px; top: 0px; left: 300px; height: 21px;">
                    &nbsp;Drop Time
                </td>
         
                <td style="width: 157px">

                    <input id="txtdrop" class="form-control input-sm" style="width:109px;" onkeydown="return Numericvalidation();">
                </td>
            <td>
                <select id="TimeFormat1" style="width: 65px;" class="form-control input-sm ddlbox">
                                <option id="Option1" style="display: block;">AM</option>
                                <option id="Option2">PM</option>
                            </select>
          </td>
   
            </tr>
           


            <tr>
                <td colspan="9" align="center">
                    <input type="button" value="Submit" class="btn btn-primary" id="btnsubmit" onclick="fninsertbusdetails()" />
                   <%-- <input type="reset" value="Clear" class="btn btn-primary" value="1" id="btnclear" onclick="OnRadioClick(this)" />--%>
                     <input type="reset" value="Clear" class="btn btn-primary" value="1" id="btnclear" onclick="location.reload();" />
                    <input class="btn btn-primary" id="Button1" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="table table-condensed table-bordered data-table" align="center" style="width:100%;display: none;">
            <tr>
                <td style="width: 5%; color:Blue; font-family:Book Antiqua;" align="center">
                    <b>Sr No.</b>
                </td>
                <td style="width: 10%; color:Blue; font-family:Book Antiqua;" align="left">
                   <b> Source</b>
                </td>
                <td style="width: 10%; color:Blue; font-family:Book Antiqua;" align="left">
                    <b>Destination</b>
                </td>

                <td align="center" style="width: 5%; color:Blue; font-family:Book Antiqua;">
                   <b> Amount</b>
                </td>

                <td align="center" style="width: 5%; color:Blue; font-family:Book Antiqua;">
                   <b>  Bus No</b>
                </td>

                <td align="left" style="width: 10%; color:Blue; font-family:Book Antiqua;">
                   <b> Driver Name</b>
                </td>
                 <td align="center" style="width: 5%; color:Blue; font-family:Book Antiqua;">
                   <b>  Contact No</b>
                </td>
                 <td align="center" style="width: 5%; color:Blue; font-family:Book Antiqua;">
                   <b> Route No</b>
                </td>
                <td align="center" style="width: 5%; color:Blue; font-family:Book Antiqua;">
                   <b>Pick Time</b>
                </td>
                 <td align="center" style="width: 5%; color:Blue; font-family:Book Antiqua;">
                   <b>Drop Time</b>
                </td>

                <td  style="width: 5%;color:Blue; font-family:Book Antiqua;" align="center">
                    <b>Update</b>
                </td>
                <%--<td style="width: 5%;">
                    Delete
                </td>--%>
            </tr>
        </table>
    </div>
</asp:Content>
