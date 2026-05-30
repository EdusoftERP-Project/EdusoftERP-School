<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" 
CodeFile="StudentRegisterforDanceEntry.aspx.cs" Inherits="Entry_StudentRegisterforDanceEntry" 
 %>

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
			$("#txtdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
			$('#txtapplicant').focus();
			fnGetDanceType();
			$('#table1').hide();
			$('#autocompleteTable').hide();
			$('#txtreceiptno').bind('keyup', function(e)
			 {
				if ($('#txtreceiptno')[0].value != "") 
				{
					if ($('#txtreceiptno')[0].value.length >= 2) 
					{
						fngetReceiptNo($('#txtreceiptno'));
					}
				}
            });
        //Add new Aru
        $('#rbtexisting').prop('checked', 'checked');
        $('#rbtnew').prop('checked', null);
        $('#btnsubmit')[0].value = "Update";
        $('#autocompleteTable').show();
        $('#table2').hide();
        $('#table1').show();
        fngetdata("0");
        //end
//			$('#txtapplicant').bind('keyup', function(e) 
//		{
//			if($('#txtapplicant')[0].value!="")
//			{
//			   if($('#txtapplicant')[0].value.length>=1)
//			   {
//					fngetStudentCode($('#txtapplicant'));
//			   }    
////			}
//		});
$('#txtapplicant').bind('keyup', function (e) {
    if ($('#txtapplicant')[0].value != "") {
        if ($('#txtapplicant')[0].value.length == 10) {
            var key = e.which;
            if (key == 13) {
                fnGetStudentRef();
            }
        }
        else if ($('#txtapplicant')[0].value.length >= 1 && $('#txtapplicant')[0].value.length < 6) {
            fngetStudentCode($('#txtapplicant'));
        }
    }

});
function fnGetStudentRef() {
    debugger;

    $.ajax({
        type: "POST",
        url: "StudentRegisterforDanceEntry.aspx/GetStudentCodeFromRef",
        data: "{RefNO:'" + $("#txtapplicant")[0].value + "'}",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (msg) {
            if (msg.d == "-10") {
                jAlert('Record Not Found', 'ERROR MESSAGE', function (r) {
                });
            }
            else {
                var studentcode = msg.d;
                $('#txtapplicant')[0].value = studentcode;
                fngetdataOnStudentCodeEnter();
            }
        },
        error: function (msg) {
        }
    });

}


			$('#txtdancefee').attr('disabled','disabled');
			$('#txtdate')[0].value = fngetDate();
			$('#txtapplicant').bind('keydown', function(e) 
		    {
			    var key = e.which;
			    if (key == 13) 
			    {
				    e.preventDefault();
				    if ($('#txtapplicant')[0].value == "") 
				    {
					    jAlert('Please enter value', 'Alert', function(r) 
					    {
						    $('#txtapplicant').focus();
					    });
					    return;
				    }
				    else 
				    {
				       if($('#txtapplicant')[0].value.length<5)
				       {
						    if($('input[name="Chknewupdate"]:checked').val()=="1")
							    fngetdataOnStudentCodeEnter();
					    }        
				    }
			    }
		    });  
			$("#txtdate").click(function() 
			{
				return validateDate($("#txtdate")[0].value, "#txtdate");
			});
			$("#txtdate").blur(function() 
			{
				if ($("#txtdate")[0].value != "")
					return validateDate($("#txtdate")[0].value, "#txtdate");
				else
					$("#txtdate").focus();
			});
		});
		
//		function fnenternewkeyword() 
//		{
//            if ($('#txtapplicant')[0].value.length < 5) 
//			{
//                if ($('input[name="Chknewupdate"]:checked').val() == "1")
//                    fngetdataOnStudentCodeEnter();
//            }
//        }
        
        function fngetdataOnStudentCodeEnter() 
        {
            $.ajax({
                type: "POST",
                data: "{student:'" + $('#txtapplicant')[0].value + "'}",
                url: "StudentRegisterforDanceEntry.aspx/GetdetailsOnStudentEnter",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function(msg) 
                {
                    if (msg != "null" && msg != null) 
                    {
                        if (msg.d != "null" && msg.d != null) 
                        {
                            if (msg.d.length > 0) {
                                $('#txtsurname')[0].value = msg.d[0].SurName;
                                $('#txtname')[0].value = msg.d[0].Name;
                                $('#txtfathername')[0].value = msg.d[0].FatherName;
                                $('#txtgrnumber')[0].value = msg.d[0].GRNumber;
                                $('#txtbatchno')[0].value = msg.d[0].BatchCode;
                                $('#ddlclass').children('option').remove();
                                $("#ddlclass").append("<option>" + (msg.d[0].strClass) + "</option>");
                                $('#txtdivision')[0].value = msg.d[0].Division;
                                $('#txtrollnumber')[0].value = msg.d[0].RollNumber;
//                                fnGetDanceType();
                                $('#ddldancetype').focus();
                            }
                        }
                    }
                },
                error: function(msg) {
                }
            });
        }
        function OnRadioClick(radio) 
        {
            $('#table2 input:text').each(function(index) 
            {
                var textbox = $(this)[0];
                if (textbox.alt == "")
                    textbox.value = "";
                else
                    textbox.value = "0.00";
            });            
            //$('#txtbatchfor')[0].innerText="";
            var Access = '<%= Session["Access"] %>';
            if(Access.toLowerCase()=="f" ||Access.toLowerCase()=="m")
            $('#autocompleteTable').hide();
            $('#table2').show();
            $('#table1').hide();
            $('#btnaddemail').hide();
		    $('#btnaddmobile').hide();
            $('#btnsubmit').prop('disabled', null);
            $('#btnview').prop('disabled', 'disabled');
            $('#ddlclass').val("0");
		    $('#ddlclass').get(0).options[0] = new Option("Select", "0");
            $('#ddldancetype').val("0");
            $('#txtdancefee')[0].value= '';
            $('#txtdate')[0].value = fngetDate();   
            if (radio.value == "2") 
            {
                $('#rbtexisting').prop('checked', 'checked');
                $('#rbtnew').prop('checked', null);
                $('#btnsubmit')[0].value = "Update";
                $('#autocompleteTable').show();
                $('#table2').hide();
                $('#table1').show();
                fngetdata("0");
            }
            else 
            {
                $('#btnsubmit')[0].value = "Submit";                
                $('#rbtnew').prop('checked', 'checked');
                $('#rbtexisting').prop('checked', null);
                $('#txtapplicant').focus();
                $('#autocompleteTable').hide();
                $('#table2').show();
                $('#table1').hide();
            }
            
        }
        function fnInsertupdateDance()
        {
            if ($('#txtapplicant')[0].value == "") 
            {
                jAlert('Please enter student code or new', 'Alert', function(r) 
                {
                    $('#txtapplicant').focus();
                });
                return;
            }
            if ($('#ddldancetype option:selected').text() == "Select") 
            {
                jAlert('Please Select Dance Type.', 'Alert', function(r)
                {
                    $('#ddldancetype').focus();
                });
                return;
            }            
            $('#btnsubmit').attr('disabled', 'disabled');
            
            var ListDetails = [ $('#txtapplicant')[0].value, 
                                $('#txtbatchno')[0].value,
                                $('#ddlclass option:selected').text(),//2
                                $('#txtdivision')[0].value,
                                $('#txtrollnumber')[0].value,
                                $('#txtgrnumber')[0].value, //5
                                $('#ddldancetype option:selected').text(),
                                $('#txtdancefee')[0].value,
                                $('#txtdate')[0].value,//8
                                $('input[name="Chknewupdate"]:checked').val(),
                                $('#ddldancetype').val()
                              ]; 
            var jsonText = JSON.stringify({ ilist: ListDetails });
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "StudentRegisterforDanceEntry.aspx/InsertupdateDance",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "") {
                        if (msg.d != "Error") {
                            switch (msg.d) {
                                case "50":
                                    jAlert('Student registration details exists.', 'Alert', function (r) {
                                        $('#btnsubmit').prop('disabled', null);
                                    });
                                    break;
                                case "100":
                                    jAlert('Student registration details inserted.', 'Alert', function (r) {
                                        window.location.reload();

                                    });
                                    break;
                                case "150":
                                    jAlert('Student registration details updated.', 'Alert', function (r) {
                                        $('#table2').hide();
                                        $('#table1').hide();
                                        fngetdata("0");
                                    });
                                    break;
                                case "200":
                                    jAlert('Student registration details deleted.', 'Alert', function (r) {
                                        $('#table2').hide();
                                        $('#table1').hide();
                                        fngetdata("0");
                                    });
                                    break;
                                default:
                                    jAlert('Student registration details not updated.', 'Alert', function (r) {

                                    });
                                    break;
                            }
                        }
                        else {
                            jAlert('Error occured while inserting Student registration Details', 'Error Message', function (r) {
                                $('#txtfeetype').focus();
                            });
                            return;
                        }
                    }
                    else {
                        jAlert('Operation not executed, contact to administrator..', 'Error Message', function (r) {
                            $('#txtfeetype').focus();
                        });
                        return;
                    }
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                    });
                    return;
                }
            });
        }
        function fngetdata(code) 
        {
            deleteRow('autocompleteTable');
            $.ajax({
                type: "POST",
                data: "{code:'" + code + "'}",
                url: "StudentRegisterforDanceEntry.aspx/GetDetails",
                contentType: "application/json;charset=utf-8",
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
                           $('#table1').show();
                        }
                        else
                        {
                            
                            deleteRow('autocompleteTable');
                            $('#autocompleteTable').hide();
                            AssignvalueTextBoxes(msg.d[0]);
                            $('#table1').hide();
                        }    
                    } 
                    else 
                    {
                        jAlert('Record not found', 'Alert', function(r) { $('#txtcode').focus(); });
                    }
                },
                error: function(msg) 
				{
                    alert(msg.d);

                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }
        function ShowmodaldialogueBox() 
        {
             $.ajax
			({
                type: "POST",
                url: "StudentRegisterforDanceEntry.aspx/ViewFile",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function() 
                {
                    window.open('../reports/ReportViewer.aspx?FileName=StudentRegisterforDanceEntry.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                },
                error: function() 
                {
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }
		function AssignvalueTextBoxes(item) 
        {
            $('#table2').show();
            $('#hiddenCode')[0].value = item.ID;
            $('#txtapplicant')[0].value = item.StudentCode;
            $('#txtsurname')[0].value = item.SurName;
            $('#txtname')[0].value = item.Name;
            $('#txtfathername')[0].value = item.FatherName;
            $('#txtbatchno')[0].value = item.BatchCode;
            $('#ddlclass').children('option').remove();
            $("#ddlclass").append("<option>" + (item.strClass) + "</option>");
            $('#txtdivision')[0].value = item.Division;
            $('#txtdate')[0].value = item.Date;
//            $('#ddldancetype').val(item.DanceType);
            $('#ddldancetype')[0].value = item.DanceType;
            $('#txtgrnumber')[0].value = item.GRNumber;
            $('#txtrollnumber')[0].value=item.RollNumber;
            $('#txtdancefee')[0].value=item.dancefee;
            $('#autocompleteTable').hide();
            $('#table1').show();
        }
        function addTableRow(jQtable, msg,item) 
		{
		    $('#btnaddemail').show();
		    $('#btnaddmobile').show();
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
                            for (var i = 0; i < 9; i++)
                            {
                                switch(i)
                                {
                                   case 0: 
                                        tds += "<td style='width:5%;'align='center' >";
                                        tds += msg.d[z].ID;                                        
                                        tds += "</td>";
                                        tds += "<td style='width:5%;'align='center' >";
                                        tds += msg.d[z].Date;
                                        tds += "</td>";
                                    break;
                                    case 1: 
                                        tds += "<td style='width:5%;'align='center' >";
                                        tds += msg.d[z].StudentCode;                                        
                                        tds += "</td>";
                                    break;
                                    case 2:
                                        tds += "<td style='width:25%;'align='left' >";
                                        tds += msg.d[z].Name;
                                        tds += "</td>";
                                    break;
                                    case 3:
                                        tds += "<td style='width:5%;' >";
                                        tds += msg.d[z].RollNumber;
                                        tds += "</td>";
                                    break; 
//                                    case 3:
//                                        tds += "<td style='width:10%;' >";
//                                        tds += msg.d[z].BatchCode;
//                                        tds += "</td>";
//                                    break;  
                                    case 4:
                                        tds += "<td style='width:10%;'align='left' >";
                                        tds += msg.d[z].strClass;                                        
                                        tds += "</td>";
                                    break;
                                    case 5:
                                        tds += "<td style='width:15%;' >";
                                        tds += msg.d[z].DanceType;
                                        tds += "</td>";
                                    break;
                                    case 6:
                                        tds += "<td style='width:10%;' align='right'>";
                                        tds += msg.d[z].dancefee +".00";
                                        tds += "</td>"; 
                                    break; 
                                    case 7:
                                        tds += "<td style='width:5%;' align='center'>";
                                        var Access = '<%= Session["Access"] %>';
                                        if(Access.toLowerCase()=="f" || Access.toLowerCase()=="m")
                                            tds += "<a href='#'  onclick='fngetdata(" + msg.d[z].ID + ")' class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
                                        tds += "</td>";
                                    break;  
                                    case 8:
                                        tds += "<td style='width:5px;' align='center'>";
                                        var username = '<%= Session["UserName"] %>';
                                        var Access = '<%= Session["Access"] %>';
                                        if((Access.toLowerCase()=="f" || Access.toLowerCase()=="m") && username.toLowerCase()=="admin")
                                            tds += "<a href='#' onclick='fndelAcd(" + msg.d[z].ID + ")' class='btn btn-danger btn-xs'><b>Delete</b>&emsp;<span class='glyphicon glyphicon-trash'></a>"
                                        else
                                              tds += "<a href='#' class='table-delete'></a>"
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
		function fngetStudentCode(control) 
	{
		$.ajax
		({
			type: "POST",
			url: "../MasterPage/Default.aspx/GetStudentCode_Newwithstudencode",
			data: "{isCondition:24,surname:'"+$(control)[0].value+"'}",
			contentType: "application/json; charset=utf-8",
			dataType: "json",
			success: function(msg) 
			{
				$(control).autocomplete
				({
					source: msg.d,
					select: function(event, ui) 
					{
						var loc_array = ui.item.value.split('|');
						$(control)[0].value = LTrim(RTrim(loc_array[5]));
						fngetdataOnStudentCodeEnter();
						return false;
					}
				});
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
		function fnGetDanceType() 
        {
            $.ajax
            ({
                type: "POST",
                url: "StudentRegisterforDanceEntry.aspx/GetDanceType",
                data: "",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) 
                {
                    if (msg.d.length > 0) 
                    {
                       $('#ddldancetype').get(0).options.length=0;
                       $('#ddldancetype').get(0).options[0] = new Option("Select", "0");
                       $.each(msg.d, function(index, item) 
                        {
                            $('#ddldancetype').get(0).options[$('#ddldancetype').get(0).options.length] = new Option(item.DanceType, item.ID);
                        });
                       
                       $('#ddldancetype').bind("change",function()
                       {
                            if($(this).val()!="0")
                            {        
                                OnDropdownChange(this);
                            }  
                       });    
                            $('#txtapplicant').focus();      
                    }
                    else 
                    {
                        jAlert('Please create Day-Boarding master', 'Alert', function(r) 
                        {
                            $('#ddldancetype').focus();
                            
                        });
                    }
                },
                error: function(msg) 
                {
                    jAlert('Loading Error' + msg.d, 'Error Message', function(r) 
                    {
                        $('#ddldancetype').focus();
                    });
                    return;
                }
            });
        }
        function fnGetdancefees()
        {
            $.ajax
            ({
                type: "POST",
                url: "StudentRegisterforDanceEntry.aspx/GetDanceFees",
                data:"{Dancetype:'"+$('#ddldancetype option:selected')[0].text+"'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function(msg) 
                {
                    if(msg.d=="0" || msg.d=="0.00")
                    {                        
                        jAlert('Please create Day-Boarding master.', 'Alert', function(r) 
                        {
                            $('#ddldancetype').focus();
                        });
                        return;
                    } 
                    else
                    {
                        $('#txtdancefee').attr('disabled','disabled');
                        $('#txtdancefee')[0].value=msg.d;
                    } 
                        $('#txtnoofmonth').focus();   
                },
                error: function()
                {
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });      
        }  
        function PromptAlert(code)
        {
            jConfirm('Are u sure, wants to delete this details', 'Prompt for deletion', function(r)
            {
                if(r)
                {
                    fnDelete(code);
                }
            });  
        }
        function fndelAcd(code)
		{
			PromptAlert(code);
        }
        function fnDelete(code)
        {
             $.ajax({
                type: "POST",
                url: "StudentRegisterforDanceEntry.aspx/DeleteStudentDetails",
                data: "{code:'"+code+"'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) 
                {
                    if (msg.d.length > 0) 
                    {
                        if(code=="0")
                        {
                            jAlert('Student registration details not deleted', 'Alert', function(r) 
                            { 

                            });
                        }   
                        else
                        {
                            jAlert('Student registration details deleted', 'Alert', function(r) 
                            { 
                                fngetdata("0");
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
        function OnDropdownChange(control)
        {
          if(control.value!="0")
            {          
                if ($('#txtapplicant')[0].value == "") 
                {
                    jAlert('Please enter student code or new', 'Alert', function(r) 
                    {
                        $('#txtapplicant').focus();
                    });
                    return;           
                }
               
                if(control.id=="ddldancetype")
                {                  
                    fnGetdancefees();
                }      
            }
			else
			{                   
			    $('#txtdancefee')[0].value="0.00";
			} 
        } 
        function validateDate(FromDate, FieldName) 
        {
            if (FromDate != "")
            {
                var filter = new RegExp("(0[123456789]|10|11|12|13|14|15|16|17|18|19|20|21|22|23|24|25|26|27|28|29|30|31)([/])(0[123456789]|10|11|12)([/])([1-2][0-9][0-9][0-9])");
                if (filter.test(FromDate)) 
                {
                }
                else 
                {
                    jAlert('Please Enter valid date', 'Enter Valid Date', function(r) 
                    {
                        $(FieldName)[0].value = "";
                        $(FieldName).focus();
                    });
                }
            }
        }
    </script>

    <input type="hidden" id="hiddenCode" enableviewstate="true" />
    <%--<span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
       Registration >> Registration For Day-Boarding </span>--%>
       <%-- <span style="color: rgb(128, 0, 0); font-family: &quot;Book Antiqua&quot;; font-size: medium; font-style: normal; font-variant-ligatures: normal; font-variant-caps: normal; font-weight: 700; letter-spacing: normal; orphans: 2; text-align: start; text-indent: 0px; text-transform: none; white-space: normal; widows: 2; word-spacing: 0px; -webkit-text-stroke-width: 0px; background-color: rgb(255, 255, 255); text-decoration-style: initial; text-decoration-color: initial; display: inline !important; float: none;"><span>&nbsp;</span>
         </span>--%>
        <div class="header" style="padding-left:0%;background-color:#060613;display:none;">
        <table align="center" style="font-size: 16px;">
        <tr >
         <td >
                <a href="StudentRegisterforBusEntry.aspx" > 
                <input type="radio" value="9" id="rbtmonth"  class="inputRadio" 
                        name="menu" onclick="window.open('StudentRegisterforBusEntry.aspx','_self');" />&nbsp;&nbsp; BUS</a>
            </td>
            <td>
                <a href="StudentRegisterforDanceEntry.aspx">
                <input type="radio" value="3"  id="rbtcomputer" class="inputRadio" checked="checked"
                       name="menu" onclick="window.open('StudentRegisterforDanceEntry.aspx','_self');" />&nbsp;&nbsp;  DAY BOARDING</a>&nbsp;&nbsp;
            </td>
           
        </tr>
        </table>
        </div>
    <div class="header" style="color:FloralWhite; padding-left:0px; text-align:end">
      <div style="width:96%;font-size:larger;">   
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
            name="Chknewupdate" /> &#43;REGISTER&nbsp;&nbsp;<input type="radio" style="display:none;" value="2" id="rbtexisting"
                class="inputRadio" onclick="OnRadioClick(this);" name="Chknewupdate" /><%--&nbsp;&nbsp;UPDATE --%>
              </div>
    </div>
    <div class="form">
        <table id="table2" class="data-table">
            <tr>
                <td colspan="5" style="height: 5px;">
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 15%">
                    Date&nbsp;&nbsp;
                </td>
                <td style="height: 5px; width: 138px;">
                    <input id="txtdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" style="width:145px;" class="form-control input-sm" />
                </td>
                  <td align="left" colspan="4" rowspan="2">
                    <div  style="font-weight: bold; width:80%; font-size: 12px; text-align: left;">
                      <%--  Enter student id for existing student details in applicant textbox.</div>--%>
                    <%-- <span style="font-size:medium;"> Enter</span> <span style="color:Green; font-size:medium;"> Student Code </span>   <span style="font-size:medium;"> for </span><span style="color:blue; font-size:medium;"> Existing Student Details </span><span style="font-size:medium;"> in </span> <span style="color:Red; font-size:medium;"> Applicant Textbox </span></div>--%>
               <span style="font-size:medium; color:Green;"> &nbsp;&nbsp;&nbsp;&nbsp; Put</span> <span style="color:Green; font-size:medium;"> StudentCode </span> <span style="color:Red; font-size:medium;"> in Applicantbox </span></div>
                </td>
            </tr>
            <tr id="trreceiptno">
                <td align="right" class="Label" style="width: 15%">
                    
                </td>
                <td >
                    <%--<input id="txtreceiptno" onfocus="DoFocus(this);" onblur="onBlurvalidation(this);"
                        class="form-control input-sm" readonly="readonly" value="000" />--%>
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 15%">
                    Applicant&nbsp;&nbsp;
                </td>
                <td style="width: 138px">
                    <input id="txtapplicant" onfocus="DoFocus(this);" style="width:145px;" onblur="DoBlur(this);" class="form-control input-sm" />
                </td>
                <td style="width: 270px" align="right">
                    <input id="txtsurname" onfocus="DoFocus(this);" class="form-control input-sm" onblur="DoBlur(this);" style="width: 200px;
                        " disabled="disabled" />
                </td>
                <td style="width: 270px" align="right">
                    <input id="txtname" onfocus="DoFocus(this);" class="form-control input-sm" onblur="DoBlur(this);" style="width: 200px;
                       " disabled="disabled" />
                </td>
                <td align="right" style="width:270px;">
                    <input id="txtfathername" onfocus="DoFocus(this);" class="form-control input-sm" onblur="DoBlur(this);" style="width: 200px;
                      " disabled="disabled" />
                </td>
            </tr>
            <tr>
                <td style="width: 15%">
                </td>
                <td style="width: 138px">
                </td>
                <td style="width: 270px" align="center" class="col-sm-2">
                   &nbsp;&nbsp;&nbsp;&nbsp;  Surname&nbsp;&nbsp;
                </td>
                <td style="width: 270px" align="center" class="col-sm-2">
                    &nbsp;&nbsp;&nbsp;&nbsp; Student Name&nbsp;&nbsp;
                </td>
                <td style="width: 270px" align="center" class="col-sm-2">
                    &nbsp;&nbsp;&nbsp;&nbsp;  Father Name&nbsp;&nbsp;
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 15%">
                    Section&nbsp;&nbsp;
                </td>
                <td style="width: 138px">
                    <input id="txtbatchno" onfocus="DoFocus(this);" style="width:145px;" disabled="disabled" class="form-control input-sm" />
                </td>
<%--                <td class="Label" id="txtbatchfor" style="width: 275px">
                </td>--%>

                 <td class="col-sm-2" align="right" style="width: 25%">
                    <span> Standard&nbsp;<span style="display:inline-block;">
            

                    <select id="ddlclass" style="width: 145px;" disabled="disabled" class="form-control input-sm">
                        <option value="0">Select</option></span></span>
                    </select>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                   <span> Division&nbsp;<span style="display:inline-block;">
               
                    <input id="txtdivision" onfocus="DoFocus(this);" style="width:145px;" class="form-control input-sm" maxlength="1"
                        disabled="disabled" /></span></span>
                </td>
                
                <td class="col-sm-2" align="right" style="width: 270px; display:none;">
                   <span> G.R No.&nbsp;<span style="display:inline-block;">
                    <input id="txtgrnumber" onfocus="DoFocus(this);" onblur="DoBlur(this);" style="width:145px;" class="form-control input-sm"
                        disabled="disabled" style="background-color: #FFFFCC;" /></span></span>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                   <span> Roll No&nbsp;<span style="display:inline-block;">
                    <input id="txtrollnumber" onfocus="DoFocus(this);" onblur="DoBlur(this);" style="width:145px;" class="form-control input-sm"
                        disabled="disabled" /></span></span>
                </td>



            </tr>

            <tr>
                <td class="col-sm-2" align="right" style="width: 15%">
                    Day Boarding Type&nbsp;&nbsp;
                </td>
                <td style="width: 138px">
                    <select id="ddldancetype" style="width: 145px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                   <span> Monthly Fee<%--Day Boarding Fee--%>&nbsp;<span style="display:inline-block;">
                    <input id="txtdancefee" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" 
                    disabled="disabled" style="width: 145px;"/></span></span>
                </td>
            </tr>
            <tr>
            </tr>
            <td></td>
            <tr>
                <td colspan="5" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fnInsertupdateDance();" />
                   <%-- <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="OnRadioClick(rbtnew);" />--%>
                     <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="window.location.reload();"  />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
            <table id="autocompleteTable" class="data-table" align="center" style="width: 90%; display: none;">
                <tr>
                 <td style="width: 5%;" align="center">
                        <b>Sr.No</b>
                    </td>
                    <td style="width: 5%;" align="center">
                        <b>Date</b>
                    </td>
                    <td style="width: 8%;" align="center">
                        <b>Student Code</b>
                    </td>
                    <td style="width: 25%;" align="center">
                       <b>Student Name</b>
                    </td>
                    <td style="width: 10%;" align="center">
                       <b> Roll No</b>
                    </td>
                    <td style="width: 5%;" align="center">
                        <b>Standard</b>
                    </td>
                    <td style="width: 15%;" align="center">
                       <b> Day Boarding Type</b>
                    </td>
                    <td style="width: 10%;" align="center">
                        <b>Monthly Fee</b>
                    </td>
                    <td style="width:5%" align="center">
                        <b>Update</b>
                    </td>
                     <td style="width:5%" align="center">
                        <b>Delete</b>
                    </td>
                </tr>
            </table>
            <table id="table1" class="data-table" style="display:none;">
                <tr style="display:none;">
                    <td></td>
                    <td align="center" >
                        <input class="button  btn btn-warning" id="btndisplay" value="Display" type="button" onclick="ShowmodaldialogueBox();" />

                        <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                        <input class="button" style="display: none;" id="btnaddmobile" value="SEND SMS" type="hidden"
                        onclick="addmobile('autocompleteTable',1);" />
                        <input class="button" style="display: none;" id="btnaddemail" value="SEND E-MAIL"
                        type="hidden" onclick="addemail('autocompleteTable',1);" />
                    </td>
                </tr>
            </table>
    </div>
</asp:Content>

