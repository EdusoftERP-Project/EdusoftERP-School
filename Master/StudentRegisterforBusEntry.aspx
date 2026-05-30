<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" 
CodeFile="StudentRegisterforBusEntry.aspx.cs" Inherits="Entry_StudentRegisterforBusEntry" 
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
        $(document).ready(function () {
            debugger;
            fndestination();
            $("#txtdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $('#txtapplicant').focus();
            fnGetSource();
            $('#txtbusfee').attr('disabled', 'disabled');
            $('#table1').hide();
            $('#ddlfrommonth').val('1');
            $('#ddltomonth').val('12');
            $('#autocompleteTable').hide();
            $('#txtreceiptno').bind('keyup', function (e) {
                if ($('#txtreceiptno')[0].value != "") {
                    if ($('#txtreceiptno')[0].value.length >= 2) {
                        fngetReceiptNo($('#txtreceiptno'));
                    }
                }
            });

            $('#txtdestination').bind('change', function (e) {
                debugger;
                //                var key = e.which;
                //                if (key == 13) 
                //                {
                //                    e.preventDefault();
                if ($('#txtsource')[0].value != "" && $('#txtdestination')[0].value != "") {
                    if ($('#txtsource')[0].value.length >= "3") {
                        fnGetBusfee();
                    }
                }
                //                }
            });
            $('#txtdate')[0].value = fngetDate();
            $('#txtapplicant').bind('keydown', function (e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtapplicant')[0].value == "") {
                        jAlert('Please enter student code', 'Alert', function (r) {
                            $('#txtapplicant').focus();
                        });
                        return;
                    }
                    else {
                        if ($('#txtapplicant')[0].value.length < 5) {
                            if ($('input[name="Chknewupdate"]:checked').val() == "1")
                                fngetdataOnStudentCodeEnter();
                        }
                    }
                }
            });
            $('#txtdestination').bind('keyup', function (e) {
                if (LTrim($('#txtdestination')[0].value) != "") {
                    if ($('#txtdestination')[0].value.length >= 1) {
                        fnGetDestination();
                    }
                }
            });
//            $('#txtapplicant').bind('keyup', function (e) {
//                if ($('#txtapplicant')[0].value != "") {
//                    if ($('#txtapplicant')[0].value.length >= 1) {
//                        fngetStudentCode($('#txtapplicant'));
//                    }
//                }
            //            });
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
                    url: "StudentRegisterforBusEntry.aspx/GetStudentCodeFromRef",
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

            $("#txtdate").click(function () {
                return validateDate($("#txtdate")[0].value, "#txtdate");
            });
            $("#txtdate").blur(function () {
                if ($("#txtdate")[0].value != "")
                    return validateDate($("#txtdate")[0].value, "#txtdate");
                else
                    $("#txtdate").focus();
            });
        });
		
        function fngetdataOnStudentCodeEnter() 
        {
            $.ajax({
                type: "POST",
                data: "{student:'" + $('#txtapplicant')[0].value + "'}",
                url: "StudentRegisterforBusEntry.aspx/GetdetailsOnStudentEnter",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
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
                                fnGetDestination();
                                fnGetSource();
                                $('#txtsource').focus();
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
            $('#txtbatchfor')[0].innerText="";
            var Access = '<%= Session["Access"] %>';
            if(Access.toLowerCase()=="f" ||Access.toLowerCase()=="m")
            $('#autocompleteTable').hide();
            $('#table2').show();
            $('#table1').hide();
            $('#btnaddemail').hide();
		    $('#btnaddmobile').hide();
            $('#btnsubmit').prop('disabled', null);
            $('#btnview').attr('disabled', 'disabled');
            $('#ddlclass').val("0");
		    $('#ddlclass').get(0).options[0] = new Option("Select", "0");
            $('#txtsource')[0].value="";
            $('#txtdestination')[0].value="";
            $('#txtbusfee')[0].value= '';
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
                $('#txtsource')[0].value="";
                $('#txtdestination')[0].value="";
                $('#table1').hide();
            }
            
        }
        function fnInsertupdateBus() {
            debugger;
            fnGetBusfee();
            if ($('#txtapplicant')[0].value == "") 
            {
                jAlert('Please enter student code', 'Alert', function(r) 
                {
                    $('#txtapplicant').focus();
                });
                return;
            }
            if ($('#txtsource')[0].value == "") 
            {
                jAlert('Please enter Source.', 'Alert', function(r)
                {
                    $('#txtsource').focus();
                });
                return;
            } 
            if ($('#txtdestination')[0].value == "") 
            {
                jAlert('Please enter Destination.', 'Alert', function(r)
                {
                    $('#txtdestination').focus();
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
                                $('#txtsource')[0].value,
                                $('#txtdestination option:selected').text(),//7
                                $('#txtbusfee')[0].value,
                                $('#txtdate')[0].value,//9
                                $('input[name="Chknewupdate"]:checked').val(),
                                $('#ddlfrommonth option:selected').val(), //11
                                $('#ddltomonth option:selected').val()
                              ]; 
            var jsonText = JSON.stringify({ ilist: ListDetails });
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "StudentRegisterforBusEntry.aspx/InsertupdateBus",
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
                                    jAlert('Student registration details inserted.', 'Successful', function (r) {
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
                                    jAlert('Student registration details Deleted.', 'Alert', function (r) {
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
                            jAlert('Error occured while inserting Student registration details', 'Error Message', function (r) {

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
                }
            });
        }
        function fngetdata(code) 
        {
            deleteRow('autocompleteTable');
            $.ajax({
                type: "POST",
                data: "{code:'" + code + "'}",
                url: "StudentRegisterforBusEntry.aspx/GetDetails",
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
                url: "StudentRegisterforBusEntry.aspx/ViewFile",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function() 
                {
                    window.open('../reports/ReportViewer.aspx?FileName=StudentRegisterforbusEntry.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                },
                error: function() 
                {
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }
        function AssignvalueTextBoxes(item) {
        debugger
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
           
            $('#txtsource')[0].value=item.Source;
            //            $('#txtdestination')[0].value=item.Destination;
                        $('#txtdestination').val(item.Jan);
         
            $('#txtbusfee')[0].value=item.Amount;
            $('#txtdate')[0].value = item.Date;
            $('#txtgrnumber')[0].value = item.GRNumber;
            $('#txtrollnumber')[0].value = item.RollNumber;
            $('#ddlfrommonth').val(item.Noofmonth);
            $('#ddltomonth').val(item.TotalNoofMonth);
            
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
                            for (var i = 0; i < 10; i++)
                            {
                                switch(i)
                                {
                                    case 0: 
                                        tds += "<td style='width:5%;'align='center' >";
                                        tds += msg.d[z].StudentCode;                                        
                                        tds += "</td>";
                                    break;
                                    case 1:
                                        tds += "<td style='width:25%;'align='left' >";
                                        tds += msg.d[z].Name;
                                        tds += "</td>";
                                    break;
                                    case 2:
                                        tds += "<td style='width:5%;' >";
                                        tds += msg.d[z].RollNumber;
                                        tds += "</td>";
                                    break; 
//                                    case 3:
//                                        tds += "<td style='width:10%;' >";
//                                        tds += msg.d[z].BatchCode;
//                                        tds += "</td>";
//                                    break;  
                                    case 3:
                                        tds += "<td style='width:5%;'align='left' >";
                                        tds += msg.d[z].strClass;                                        
                                        tds += "</td>";
                                    break;
                                    case 4:
                                        tds += "<td style='width:15%;' >";
                                        tds += msg.d[z].Source;
                                        tds += "</td>";
                                    break;
                                    case 5:
                                        tds += "<td style='width:15%;' >";
                                        tds += msg.d[z].Destination;
                                        tds += "</td>";
                                    break;
                                    case 6:
                                        tds += "<td style='width:15%;' align='right'>";
                                        tds += msg.d[z].Amount +".00";
                                        tds += "</td>";
                                    break;  
                                    case 7:
                                        tds += "<td style='width:5%;' align='center'>";
                                        var Access = '<%= Session["Access"] %>';
                                        if(Access.toLowerCase()=="f" || Access.toLowerCase()=="m")
                                            tds += "<a href='#'  onclick='fngetdata(" + msg.d[z].ID + ")' class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
                                        tds += "</td>";
                                    break;  
                                    case 9:
                                        tds += "<td style='width:5%;' align='center'>";
                                        var Access = '<%= Session["Access"] %>';
                                        var username = '<%= Session["UserName"] %>';
                                        if ((Access.toLowerCase() == "f" || Access.toLowerCase() == "m") && username.toLowerCase() == "admin")
                                              
                                              tds += "<a href='#' onclick='fndelAcd("+ msg.d[z].ID+")' class='btn btn-danger btn-xs'><b>Delete</b>&emsp;<span class='glyphicon glyphicon-trash'></a>"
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
        function fnGetSource()
        {
            $.ajax({
                type: "POST",
                url: "StudentRegisterforBusEntry.aspx/GetSource",
                 data:"{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) 
                {
                    if(msg.d != "null" && msg.d != null)
                    {
                        if(msg.d.length > 0)
                        {
                            $('#txtsource')[0].value = msg.d[0].Source;
                        }
                    }
                },
                error: function() {
                    jAlert('Error occured while fetching details.', 'Error Message', function(r) {
                    });
                    return;
                }
            });       
        } 
        function fnGetDestination()
        {
           $.ajax({
                type: "POST",
                url: "StudentRegisterforBusEntry.aspx/GetDestination",
                 data:"{Destination:'" + $('#txtdestination')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    $('#txtdestination').autocomplete({ source: msg.d });
                },
                error: function() {
                    jAlert('Error occured while fetching details.', 'Error Message', function(r) {
                    });
                    return;
                }
            });     
        } 
        function fnGetBusfee()
        {
            $.ajax
            ({
                type: "POST",
                url: "StudentRegisterforBusEntry.aspx/GetBusfee",
                data:"{Source:'" + $('#txtsource')[0].value + "',Destination:'" + $('#txtdestination option:selected').text() + "'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function(msg) 
                {
                    if(msg.d !="")
                    {
                        if(msg.d.length > 0)
                        {
                            $('#txtbusfee')[0].value=msg.d[0].Amount;
                        }
                    }
                },
                error: function()
                {
                    jAlert('Record not found', 'Alert', function(r) 
                    { 
                         
                    });
                }
            });      
        }
        function PromptAlert(code)
        {
            jConfirm('Are u sure, wants to delete this Details', 'Prompt for deletion', function(r)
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
                url: "StudentRegisterforBusEntry.aspx/DeleteStudentDetails",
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
                             
                        });
                    }
                },
                error: function() 
                {
                    jAlert('Loading Error', 'Error Message', function(r) { }); 
                }
            });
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


       function fndestination()
        {
            $.ajax({
                type: "post",
               url: "StudentRegisterforBusEntry.aspx/getdestionation",
              
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $('#txtdestination').empty();
                    $('#txtdestination').append("<option value='0'>--Select--</option>");
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        $('#txtdestination').append("<option value='" + obj.id + "'>" + obj.Destination + "</option>");
                    });

                },
                Error: function () {
                }
            });
        }


    </script>
    <input type="hidden" id="hiddenCode" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
             Entry >> Registration For Bus </span>
        <div class="header" style="padding-left:0%; background-color:#060613;display:none;"">
        <table align="center" style="font-size: 16px;">
        <tr>
         <td >
            <a href="StudentRegisterforBusEntry.aspx" > 
            <input type="radio" value="9" id="rbtmonth"  class="inputRadio" checked="checked"
                    name="menu" onclick="window.open('StudentRegisterforBusEntry.aspx','_self');" />&nbsp;&nbsp; BUS</a>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
           </td>
           <%--<td>
           <a href="registerclgbus.aspx">
           <input type="radio" value="6" id="rbtexam" class="inputRadio" name="menu" onclick="window.open('registerclgbus.aspx','_self');"/>&nbsp;&nbsp;COLLEGE BUS</a>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
           </td>--%>
            <td style="display:none;">
            <a href="StudentRegisterforDanceEntry.aspx">
            <input type="radio" value="3"  id="rbtcomputer" class="inputRadio" 
                   name="menu" onclick="window.open('StudentRegisterforDanceEntry.aspx','_self');" />&nbsp;&nbsp; DAY BOARDING</a>&nbsp;&nbsp;
            </td>
           
           </tr>
           </table>
           </div>
    <div style="color:FloralWhite; padding-left:0px;" class="header">
    <center>
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
            name="Chknewupdate" />&nbsp;&nbsp;ADD&nbsp;&nbsp;<input type="radio" value="2" id="rbtexisting"
                class="inputRadio" onclick="OnRadioClick(this);" name="Chknewupdate" />&nbsp;&nbsp;UPDATE </center>
    </div>
    <div class="form">
        <table id="table2" style="width:100%" class="data-table">
            <tr>
                <td colspan="5" style="height: 5px;">
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 15%">
                    Date&nbsp;&nbsp;
                </td>
                <td style="height: 5px; width: 138px;">
                    <input id="txtdate" onfocus="DoFocus(this);" style="width: 145px;" onblur="DoBlur(this);" class="form-control input-sm" />
                </td>
                <td align="left" colspan="3" rowspan="2">
                    <div   class="Label" style="font-weight: bold; font-size: 15px; text-align: left;">
                       <span style=" color:green;"> &nbsp;&nbsp;&nbsp;&nbsp; Put Student Code</span> <span style=" color:red;">in Applicantbox</span></div>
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
                    <input id="txtapplicant" onfocus="DoFocus(this);" style="width: 145px;" onblur="DoBlur(this);" class="form-control input-sm" />
                </td>
                <td style="width: 270px"  align="right">
                    <input id="txtsurname" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" style="width: 200px;"
                         disabled="disabled" />
                </td>
                <td style="width: 270px" align="right">
                    <input id="txtname" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" style="width: 200px;"
                        disabled="disabled" />
                </td>
                <td style="width: 270px" align="right">
                    <input id="txtfathername" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" style="width: 200px;"
                         disabled="disabled" />
                </td>
            </tr>
            <tr>
                <td style="width: 15%">
                </td>
                <td style="width: 138px">
                </td>
                <td style="width: 270px" align="center" class="col-sm-2">
                   &nbsp;&nbsp;&nbsp;&nbsp; Surname&nbsp;&nbsp;
                </td>
                <td style="width: 270px" align="center" class="col-sm-2">
                  &nbsp;&nbsp;  &nbsp;&nbsp; Student Name&nbsp;&nbsp;
                </td>
                <td style="width: 270px" align="center" class="col-sm-2">
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                     Father Name&nbsp;&nbsp;
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 15%">
                    Section&nbsp;&nbsp;
                </td>
                <td style="width: 138px">
                    <input id="txtbatchno" onfocus="DoFocus(this);" style="width: 145px;" disabled="disabled" class="form-control input-sm" />
                </td>
<%--                <td class="col-sm-2" id="txtbatchfor" style="width: 275px">
                </td>--%>

                      <td class="col-sm-2" align="right" style="width: 20%">
                    <span>Standard&nbsp;&nbsp;<span style="display:inline-block;">
                
 <select id="ddlclass" style="width: 145px;" disabled="disabled" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select></span></span>
                </td>




                      <td class="col-sm-2" align="right" style="width: 20%">
                   <span> Division&nbsp;&nbsp;<span style="display:inline-block;">
                
                    <input id="txtdivision" onfocus="DoFocus(this);" style="width: 145px;" class="form-control input-sm" maxlength="1"
                        disabled="disabled" /></span></span>
                </td>
                
                <td class="col-sm-2" align="right" style="width: 260px; display:none;">
                   <span> G.R No.&nbsp;<span style="display:inline-block;">
                    <input id="txtgrnumber" onfocus="DoFocus(this);" onblur="DoBlur(this);" style="width: 145px;" class="form-control input-sm"
                        disabled="disabled" /></span></span>
                </td>
                <td class="col-sm-2" align="right" style="width: 250px">
                   <span> Roll No&nbsp;<span style="display:inline-block;">
                    <input id="txtrollnumber" onfocus="DoFocus(this);" onblur="DoBlur(this);" style="width: 145px;" class="form-control input-sm"
                        disabled="disabled" /></span></span>
                </td>


            </tr>
<%--            <tr>
            <td class="col-sm-2" align="right" style="width: 275px">
                    Standard&nbsp;
                    </td>
                <td class="col-sm-2" align="left" style="width: 138px">
                    <select id="ddlclass" style="width: 145px;" disabled="disabled" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>

            </tr>--%>
            <tr>
                <%--<td class="Label" align="right" style="width: 15%">
                    Dance Type&nbsp;&nbsp;
                </td>
                <td style="width: 138px">
                    <select id="ddldancetype" style="width: 130px;" >
                        <option value="0">Select</option>
                    </select>
                </td>--%>
                <td class="col-sm-2" align="right" style="width: 275px">
                    Source From&nbsp;
                </td>
                <td>
                    <input id="txtsource" disabled="disabled" onfocus="DoFocus(this);" style="width: 145px;" onblur="DoBlur(this);" class="form-control input-sm" 
                     />
                </td>
                <td class="col-sm-2" align="right" style="width: 275px">
                   <span> Destination To&nbsp;<span style="display:inline-block;">
                   <%-- <input id="txtdestination" style="width: 145px;" onfocus="DoFocus(this);" onblur="DoBlur(this);fnGetBusfee()" class="form-control input-sm" --%>
                    <select id="txtdestination" style="width: 145px;"  class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                     </span></span>
                </td>
                <td class="col-sm-2" align="right" style="width: 275px">
                   <span> Bus Fee&nbsp;<span style="display:inline-block;">
                    <input id="txtbusfee" style="width: 145px;" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" 
                   disabled="disabled" /></span></span>
                </td>
            </tr><tr>
                <%--<td class="Label" align="right" style="width: 15%">
                    Dance Type&nbsp;&nbsp;
                </td>
                <td style="width: 138px">
                    <select id="ddldancetype" style="width: 130px;" >
                        <option value="0">Select</option>
                    </select>
                </td>--%>
                <td class="col-sm-2" align="right" style="width: 275px">
                     Month From&nbsp;
                </td>
                <td>
                    <select id="ddlfrommonth" style="width: 145px;"  class="form-control input-sm">
                        <%--<option value="0">Select</option>--%>
                        <%--<option value="10">JANUARY</option>
                        <option value="11">FEBRUARY</option>
                        <option value="12">MARCH</option>
                        <option value="1">APRIL</option>
                        <option value="2">MAY</option>
                        <option value="3">JUNE</option>        --G--
                        <option value="4">JULY</option>
                        <option value="5">AUGUST</option>
                        <option value="6">SEPTEMBER</option>
                        <option value="7">OCTOBER</option>
                        <option value="8">NOVEMBER</option>
                        <option value="9">DECEMBER</option>--%>

                         <option value="8">JANUARY</option>
                        <option value="9">FEBRUARY</option>
                        <option value="10">MARCH</option>
                        <option value="11">APRIL</option>
                        <option value="12">MAY</option>
                        <option value="1">JUNE</option>
                        <option value="2">JULY</option>
                        <option value="3">AUGUST</option>
                        <option value="4">SEPTEMBER</option>
                        <option value="5">OCTOBER</option>
                        <option value="6">NOVEMBER</option>
                        <option value="7">DECEMBER</option>
                    </select>
                </td>
                <td class="col-sm-2" align="right" style="width: 275px">
                   <span> To &nbsp;<span style="display:inline-block;">
                   <%-- <input id="txtdestination" style="width: 145px;" onfocus="DoFocus(this);" onblur="DoBlur(this);fnGetBusfee()" class="form-control input-sm" --%>
                    <select id="ddltomonth" style="width: 145px;"  class="form-control input-sm">
                       <%-- <option value="0">Select</option>--%>
                        <%--<option value="10">JANUARY</option>
                        <option value="11">FEBRUARY</option>
                        <option value="12">MARCH</option>
                        <option value="1">APRIL</option>
                        <option value="2">MAY</option>
                        <option value="3">JUNE</option>         -- G---
                        <option value="4">JULY</option>
                        <option value="5">AUGUST</option>
                        <option value="6">SEPTEMBER</option>
                        <option value="7">OCTOBER</option>
                        <option value="8">NOVEMBER</option>
                        <option value="9">DECEMBER</option>--%>

                        <option value="8">JANUARY</option>
                        <option value="9">FEBRUARY</option>
                        <option value="10">MARCH</option>
                        <option value="11">APRIL</option>
                        <option value="12">MAY</option>
                        <option value="1">JUNE</option>
                        <option value="2">JULY</option>
                        <option value="3">AUGUST</option>
                        <option value="4">SEPTEMBER</option>
                        <option value="5">OCTOBER</option>
                        <option value="6">NOVEMBER</option>
                        <option value="7">DECEMBER</option>
                    </select>
                     </span></span>
                </td>
<%--                <td class="col-sm-2" align="right" style="width: 275px">
                   <span> Total Fee&nbsp;<span style="display:inline-block;">
                    <input id="txttotal" style="width: 145px;" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" 
                   disabled="disabled" /></span></span>
                </td>--%>
            </tr>
            <tr>
                <td colspan="5" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fnInsertupdateBus();" />
                    <input class="button" id="btnclear" value="Clear" type="button" <%--onclick="OnRadioClick(rbtnew);--%> onclick="location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
            <table id="autocompleteTable" align="center" class="data-table" style="width: 99%; display: none;">
                <tr>
                    <td style="width: 9%;color:#2A11CB ;" align="center">
                        <b>Student Code</b>
                    </td>
                    <td style="width: 25%;color:#2A11CB ;" align="center">
                       <b>Student Name</b>
                    </td>
                    <td style="width: 10%;color:#2A11CB ;" align="center">
                        <b>Roll No</b>
                    </td>
                   <%-- <td style="width: 10%;">
                        BATCH
                    </td>--%>
                    <td style="width: 5%;color:#2A11CB ;" align="center">
                       <b> Standard</b>
                    </td>
                    <td style="width: 15%;color:#2A11CB ;" align="center">
                       <b> Source</b>
                    </td>
                    <td style="width: 15%;color:#2A11CB ;" align="center">
                       <b> Destination</b>
                    </td>
                    <td style="width: 10%;color:#2A11CB ;" align="center">
                       <b> Bus Fee</b>
                    </td>
                    <td style="width:5%;color:#2A11CB ;" align="center">
                        <b>Update</b>
                    </td>
                    <%--<td style="width:5%">
                        Delete
                    </td>--%>
                </tr>
            </table>
            <table id="table1" class="data-table">
                <tr>
                    <td>
                    </td>
                    <td align="center" >
                        <input class="button btn btn-warning id="btndisplay" value="Display" type="button" onclick="ShowmodaldialogueBox();" />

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

