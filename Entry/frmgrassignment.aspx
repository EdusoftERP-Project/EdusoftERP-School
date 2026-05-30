<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="frmgrassignment.aspx.cs" Inherits="Entry_frmgrassignment"  %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript" language="javascript">
        $(document).ready(function() {
            $('#ddlbatch').focus();
            fngetbatchcode("3");
            $('#ddlbatch').bind('change', function () {
                deleteRow('autocompleteTable');
                if ($(this).val() != "0") {
                    fngetStandard($('#ddlbatch option:selected').text());
                }
            });
            var batches = ["Pre-Primary", "Primary", "Secondary"];

//             $('#txtbatchno').bind('keyup', function(e) {
//                if ($('#txtbatchno')[0].value.length > 1) {
//                    if ($('#txtbatchno')[0].value != "") {
//                        fngetBatchCodeOnKeyPress($('#txtbatchno')[0].value);
//                    }
//                }
//            });
            $('#ddlclass').bind("change", function() {
                if ($(this).val() != "0") {
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                }
            });
            var array;
//            array = new Array("A", "B", "C", "D");
//            autocomplete($('#txtdivision'), array);
            var Controlarr = new Array("", "#rbtexisting", "", "", "");
            fnAccessApply(Controlarr);
        });
        
        function OnRadioClick(ratio) 
        {
            $('#hiddenBatchID')[0].value = "";
            $('#table1 input:text,checkbox').each(function(index)
            {
                var textbox = $(this)[0];
                textbox.value = "";
            });
            $('#btnsubmit').attr('disabled', false);
            $('#ddlbatch').val("0");
//            $('#txtbatchno')[0].value="YYY";  
            $('#ddldivision').get(0).options.length=0
            $('#ddldivision').get(0).options[0] = new Option("Select", "0");  
            deleteRow('autocompleteTable');
            $('#ddlclass').val("0");
            fngetbatchcode("3");
            if (ratio.value == "2")
            {
                $('#rbtexisting').prop('checked', 'checked');
                $('#rbtnew').prop('checked', null);
                $('#ddlbatch').val("0");
                fngetbatchcode("3");
            }
            else
            {
                $('#rbtnew').prop('checked', 'checked');
                $('#rbtexisting').prop('checked', null);
                window.location.reload();
            }
            $('#ddlbatch').focus();
        }  
        
//         function fngetBatchCodeOnKeyPress(control) {
//            if (control != "") {
//                $.ajax
//                ({
//                    type: "POST",
//                    url: "../MasterPage/Default.aspx/GetBatchCodeOnKeyEnter",
//                    data: "{BatchCode:'" + control + "'}",
//                    contentType: "application/json; charset=utf-8",
//                    dataType: "json",
//                    success: function(msg) {
//                        $('#txtbatchno').autocomplete
//                        ({
//                            source: msg.d,
//                            selectFirst: true,
//                            select: function(event, ui) {
//                                var loc_array = $('#txtbatchno')[0].value.split();
//                                $('#txtbatchno')[0].value = LTrim(RTrim(loc_array[0]));
//                                fngetStandard($('#txtbatchno')[0].value);
////                                fngetSubjectCode($('#txtsubjectCode'));
//                                return false;
//                            }
//                        });
//                    },
//                    error: function(msg) {
//                        jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
//                            control.focus();
//                        });
//                        return;
//                    }
//                });
//            }
//        }


        function fngetbatchcode(radio) {
            debugger;
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetBatchcodemaster",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (parseInt(radio) == "1") {
                        if (msg.d.length > 0 || msg.d[0] != "") {
                            $('#ddlbatch').children('option').remove();
                            $("#ddlbatch").append('<option value="0">Select</option>');
                            for (var i = 0; i < msg.d.length; i++) {
                                $("#ddlbatch").append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
                            }
                        }
                    }
                    else if (parseInt(radio) == "2") {
                        if (msg.d.length > 0 || msg.d[0] != "") {
                            $('#ddlbatchcode').children('option').remove();
                            $("#ddlbatchcode").append('<option value="0">Select</option>');
                            for (var i = 0; i < msg.d.length; i++) {
                                $("#ddlbatchcode").append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
                            }
                        }
                    }
                    else if (parseInt(radio) == "3") {
                        if (msg.d.length > 0 || msg.d[0] != "") {
                            $('#ddlbatch').children('option').remove();
                            $("#ddlbatch").append('<option value="0">Select</option>');
                            //$("#ddlbatch").append('<option value="1">YYY</option>');
                            for (var i = 0; i < msg.d.length; i++) {
                                $("#ddlbatch").append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
                            }
                        }
                    }
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                    });
                    return;
                }
            });
        }

              
        function fngetdataforgrnumber() 
        {
            if ($('#ddlbatch option:selected').val() == "0")
            {
                jAlert('Please select Section', 'Information Message', function (r)
                {
                    $('#ddlbatch').focus();
                });
                 return;
            }           
            deleteRow('autocompleteTable');
            $.ajax
            ({
                type: "POST",
                data: "{BatchCode:'" + $('#ddlbatch option:selected').text() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "',Isupdate:" + $('input[name=radiobutton]:checked').val() + "}",
                url: "frmgrassignment.aspx/Getdataforgrnumber",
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
					            deleteRow('autocompleteTable');
					            $('#hiddenBatchID')[0].value=msg.d[0].ID;                              
					            addTableRowDetails('#autocompleteTable',msg);
					            $('#ddlclass').focus();
					            $('#btnsubmit').attr('disabled',true);
				            }
				            else
				            {
					            jAlert('Record not found', 'Information Message', function(r) {
					            });
					            return;
				            }
			            }
		            }
	            },
                error: function(msg) 
                {
                    alert(msg.d);
                }
            });
        }        
        function addTableRowDetails(jQtable, msg) 
        {
            deleteRow('autocompleteTable');
            var Access = '<%= Session["Access"] %>';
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
                        switch (i) 
                        {
                            case 0:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:25%;'align='left' >";
                                tds += msg.d[z].Name
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].strClass+"/"+ msg.d[z].Division;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
//                            case 4:
//                                tds += "<td style='width:5%;'align='center' >";
//                                tds += msg.d[z].Date;
//                                tds += "</td>";
//                                break;
                             case 4:
                              tds += "<td style='width:5%;'align='center' >";   
                             if(Access.toLowerCase()=="f" || Access.toLowerCase()=="m")
                             {
                                if(parseFloat(msg.d[z].GRNumber) == "0")
                                    tds += "<input name='grnumer' id='txt_" + msg.d[z].StudentCode + "_" + msg.d[z].ReceiptNo + "' type='text'  class='form-control input-sm' style='width:75px;'  maxlength='6' value=''/></td>";
                                else
                                    tds += "<input name='grnumer' id='txt_" + msg.d[z].StudentCode + "_" + msg.d[z].ReceiptNo + "' type='text'  class='form-control input-sm' style='width:75px;'  maxlength='6' value='" + msg.d[z].GRNumber + "'/></td>";
                             }
                             else
                                 tds += "<input name='grnumer' id='txt_" + msg.d[z].StudentCode + "_" + msg.d[z].ReceiptNo + "' type='text'   class='form-control input-sm' style='width:75px;'  maxlength='6' value='" + msg.d[z].GRNumber + "' disabled='disabled'/></td>";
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
            $('#autocompleteTable input:text').each(function(index) 
            {
                var textbox = $(this)[0];
                keypress(textbox);
                fnkeydown(textbox);
            });
        }
        function keypress(control) 
	    {
		    $(control).bind('keydown', function(e) 
		    {
			    var key = e.which;
			    if (key != 13) 
			    {
				    if 
				    (
					    (key >= 48 && key <= 57) || (key >= 96 && key <= 105) ||
					    (key == 8) || (key == 9) || (key == 12) || (key == 27) ||
					    (key == 37) || (key == 39) || (key == 46)) 
					    {
					    return true;
				    }
				    else {
					    return false;
				    }
			    }
		    });
	    }
       function fnkeydown(control) 
       {
            $(control).bind('keydown', function(e) 
            {
                var key = e.which;
                debugger;
                if (key == 13 || key == 9 || key == 11)
                {
                    var splitValue = control.id.split('_');
                    if (control.value != "") 
                    {
                        fninsertmarks(splitValue[1],splitValue[2], control.value, control);
                    }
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
        
        
        $.fn.focusNextInputField = function() {
            return this.each(function() {
                var fields = $(this).parents('form:eq(0),body').find('input');
                var index = fields.index(this);
                if (index > -1 && (index + 1) < fields.length) {
                    if (fields.eq(index + 1)[0].disabled == false)
                        fields.eq(index + 1).focus();
                }
                return false;
            });
        };
        function fninsertmarks(StudentCode,ReceiptNo, GrNumber, control) 
        {
            if ($('#ddlbatch option:selected').val() == "0")
            {
                jAlert('Please select Section', 'Information Message', function (r) 
                {
                    $('#ddlbatch').focus();
                });
            }
            var ListDetails = [$('#ddlbatch option:selected').text(), 
                                StudentCode, 
                                ReceiptNo, 
                                GrNumber, 
                                $('input[name=radiobutton]:checked').val(), 
                                $('#ddlclass option:selected').val()];

            var jsonText = JSON.stringify({ ilist: ListDetails });
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "frmgrassignment.aspx/InsertupdateMarkDetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) 
                {
                    if (msg.d != "") {
                        if (msg.d != "Error") {
                            if (msg.d != "null" && msg.d != null) {
                                if (msg.d == "-2") {
                                    $('#' + control.id).focusNextInputField();
                                    $(control).css("background-color", "#79B791");
                                }
                                
                                if (msg.d == "-3") 
                                {
//                                    jAlert('GR Number Inserted.', 'Information Message', function(r) {
//                                        $(control).focus();
//                                    });
                                }
                                if (msg.d == "101") {
                                    jAlert('Student code does not exist.', 'Information Message', function (r) {
                                        $('#' + control.id).focusNextInputField();
                                        $(control).css("background-color", "#ffd43b");
                                    });
                                }
                                if (msg.d == "10") {
                                    jAlert('GR Number Already Existed.', 'Information Message', function (r) {
                                        $('#' + control.id).focusNextInputField();
                                        $(control).css("background-color", "#3bffed");
                                    });
                                }
                                if (msg.d == "102") 
                                {
                                    jAlert('Student code does not exist, GR Number Already Existed.', 'Information Message', function(r) {
                                        $('#' + control.id).focusNextInputField();
                                        $(control).css("background-color", "#fa5352");
                                        $(control)[0].value = ""; control.focus();
                                    });
                                }
                                if (msg.d == "103") {
                                    jAlert('GR Updated.', 'Information Message', function (r) {
                                        $('#' + control.id).focusNextInputField();
                                        $(control).css("background-color", "#51cf66");
                                    });
                                }
                                else {
                                    switch ($('input[name=radiobutton]:checked').val()) {
                                        case "1":
                                            $('#' + control.id).focusNextInputField();
                                                $(control).css("background-color", "#ffffcc");
                                            break;
                                        case "2":
                                            $('#' + control.id).focusNextInputField(); //$('#txtcode').focus();  
                                                $(control).css("background-color", "#ffffcc");                                          
                                            break;
                                        default:
                                            jAlert('Gr Number not updated.', 'Information Message', function (r) {
                                                $('#' + control.id).focusNextInputField();
                                                $(control).css("background-color", "#fa5352");
                                            });
                                            break;
                                    }
                                }
                            }
                            else {
                                jAlert('Error occured while updated gr number', 'Error Message', function(r) {
                                });
                                return;
                            }
                        }
                        else {
                            jAlert('Error occured while  updated gr number', 'Error Message', function(r) {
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
                }
            });
        }        
    </script>

    <input type="hidden" id="hiddenReceiptNo" enableviewstate="true" />
    <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
   <%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">  
        <b> Entries >> Update G.R. Number </b></span>--%>
    <div class="header" style="color:FloralWhite; padding-left:0px;">
    <center>
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
            name="radiobutton" />&nbsp;&nbsp;ADD&nbsp;&nbsp;<input type="radio" value="2" id="rbtexisting"
                class="inputRadio" onclick="OnRadioClick(this);" name="radiobutton" />&nbsp;&nbsp;UPDATE
                </center>
    </div>
    <div class="form">
        <table class="table table-striped table-condensed data-table" style="width: 100%;">
            <tr>
                <td class="col-sm-2" align="right" style="width:35%;">
                    Section&nbsp;&nbsp;
                </td>
                <td style="width:15%;">
                   <select id="ddlbatch" style="width: 145px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            
           
                <td class="col-sm-2" align="right" style="width:15%;">
                    Standard&nbsp;&nbsp;
                </td>
                <td style="width:45%;">
                    <select id="ddlclass" style="width: 145px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width:35%;">
                    Division&nbsp;&nbsp;
                </td>
                <td >
                    <select id="ddldivision" style="width: 145px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td colspan="2" style="color:Red"> &nbsp;&nbsp;&nbsp;&nbsp;Note:- Press Enter key For Save Record </td>
            </tr>
            <tr>
                <td colspan="4" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdataforgrnumber();" />
                  <%--  <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="OnRadioClick(rbtnew);" />
                <input class="button " id="Button1" value="Exit" type="button" style="background-color:lightgrey"onclick="window.location='../Home/HomeDashboard'" />--%>
                        <input class="button" id="btnclear" value="Refresh" type="button" onclick="location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location = '../Home/HomPg.aspx'" />
                </td>
            </tr>
        </table>
        
        <table id="autocompleteTable" align="center" class="table table-condensed table-bordered data-table" style="width: 80%;">
            <tr>
                <td class="Label" style="width: 5%;color:#2A11CB ;" align="center">
                   <b>  Sr No</b>
                </td>
                 
                
                <td class="Label" style="width: 20%;color:#2A11CB ;" align="left">
                   <b> Student Name</b>
                </td>
               <td class="Label" style="width: 5%;color:#2A11CB ;" align="center">
                   <b>Standard/Division</b>
                </td>
                <td class="Label" style="width: 5%;color:#2A11CB ;" align="center">
                   <b>Roll No</b>
                </td>
                <%--<td style="width: 5%;">
                    Date
                </td>--%>
                <td class="Label" style="width: 5%;color:#2A11CB ;" align="center">
                  <b>GR No</b>
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
