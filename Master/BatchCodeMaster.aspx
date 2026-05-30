<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="BatchCodeMaster.aspx.cs" Inherits="Master_BatchCodeMaster"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
     <style>
      .data-table
        {
            font-family:Book Antiqua;
        }
   
      .table table-condensed
        {
            font-family:Book Antiqua;
        }
        
             .switch {
  position: relative;
  display: inline-block;
  width: 100px;
  height: 34px;
}

.switch input {display:none;}

.slider {
  position: absolute;
  cursor: pointer;
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  background-color: #ca2222;
  -webkit-transition: .4s;
  transition: .4s;
   border-radius: 34px;
}

.slider:before {
  position: absolute;
  content: "";
  height: 26px;
  width: 26px;
  left: 4px;
  bottom: 4px;
  background-color: white;
  -webkit-transition: .4s;
  transition: .4s;
  border-radius: 50%;
}

input:checked + .slider {
  background-color: #2ab934;
}

input:focus + .slider {
  box-shadow: 0 0 1px #2196F3;
}

input:checked + .slider:before {
  -webkit-transform: translateX(36px);
  -ms-transform: translateX(36px);
  transform: translateX(65px);
}
        
        </style>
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
    <script type="text/javascript" language="javascipt">
        $(document).ready(function () {
            $('#txtbatchno').focus();
            //            GetMenusDetails();
          //  $('#btnsubmit').prop('disabled', 'disabled');
          //  $('#rbtnew').prop('disabled', 'disabled');


            $("#table1").hide();
            $("#autocompleteTable").show();
            $('#txtbatchno').focus();
            $('#rbtexisting').prop('checked', 'checked');
            $('#rbtnew').prop('checked', null);
            $('#btnsubmit')[0].value = "Update";
            fnGetExistingDetails("0");           
            $('#btnsubmit').prop('disabled', 'disabled');
            $('#moti').hide();
            $('#ismoti').hide();
            $('#isSection').hide();
            
        });       
        
        function OnRadioClick(ratio) {
            debugger;
            //$('#ddlclass')[0].value = "0";
            $('#table1 input:text').each(function(index) {
                //$('#txtbatchfor')[0].innerHTML = "";
                var textbox = $(this)[0];
                if (textbox.alt == "")
                    textbox.value = "";
                else
                    textbox.value = "0.00";
            });
            $('#btnsubmit').prop('disabled', 'disabled');
            $('#btnsubmit').prop('disabled','disabled');
            $('#txtbatchno').focus();
            var Access = '<%= Session["Access"] %>';
            if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                $('#btnsubmit').prop('disabled','disabled');
            deleteRow('autocompleteTable');
            //            
            if (ratio.value == "2") {
                $("#table1").hide();
                $("#autocompleteTable").show();
                $('#txtbatchno').focus();
                $('#rbtexisting').prop('checked', 'checked');
                $('#rbtnew').prop('checked', null);
                $('#btnsubmit')[0].value = "Update";
                fnGetExistingDetails("0");
                $('#btnsubmit').prop('disabled', 'disabled');
            }
            else {
                $('#ddlclass').children('option').remove();
                $("#table1").show();
                $("#autocompleteTable").hide();
                $('#txtbatchno').prop('disabled',null);
        
                $('#rbtnew').prop('checked', 'checked');
                $('#rbtexisting').prop('checked', null);
                $('#txtbatchno').focus();
                $('#btnsubmit').prop('disabled', 'disabled');
            }
        }
        function GetMenusDetails() 
	    {   
	        var arr=[];
		    $.ajax({
			    type: 'POST',
                dataType: 'json',
                contentType: 'application/json',
                url: "../MasterPage/Default.aspx/GetSubMMenuAccess",
                data: '{Type: "' + 32 + '"}',
			    success: function(msg)
			    {
				    if(msg.d.length > 0)
				    {
    				    var id="", pre=0, pri=0, sec=0;
				  	    for(var i=0; i < msg.d.length; i++)
				        {
				            var ad=[msg.d[i].MenuID];
			                arr.push(ad);
			                if(parseInt(ad) == "32")
			                    pre=1;
			                if(parseInt(ad) == "33" )
                                pri = 1 ;
                           if(parseInt(ad) == "34")
                                sec = 1 ;
				        }
				        if(parseInt(msg.d.length) > "1" && parseInt(pre) == "1")
				        {
				            for(var k = 32;k < 35; k++)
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
                        
                        if(data=="BatchCodeMaster.aspx" && parseInt(pre) == "1")
                            return false;
                        else if(data=="BatchMaster.aspx" && parseInt(pri) == "1")
                            return false;
                        else if(data=="frmclassmaster.aspx" && parseInt(sec) == "1")
                            return false;
                                
				        if(parseInt(pre) == "1")
				            window.parent.location = "../Master/BatchCodeMaster.aspx";
				        else if(parseInt(pre) != "1" && parseInt(pri) == "1")
				            window.parent.location = "../Master/BatchMaster.aspx";
				        else if(parseInt(pre) != "1" && parseInt(sec) == "1")
				            window.parent.location = "../Master/frmclassmaster.aspx";
				    }
				    else
				    {
				        for(var k = 32;k < 35; k++)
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
        function fngetClassCodeOnKeyPress(control) {
            if ($(control)[0].value != "") {
                $.ajax({
                    type: "POST",
                    url: "../MasterPage/Default.aspx/GetClassCodeOnKeyEnter",
                    data: "{ClassCode:'" + $(control)[0].value + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function(msg) {
                        $(control).autocomplete({ source: msg.d, selectFirst: true,
                            select: function(event, ui) {
                                var loc_array = ui.item.value.split('|');
                                $(control)[0].value = LTrim(RTrim(loc_array[0]));
                                $('#txtbatchno')[0].value = LTrim(RTrim(loc_array[1]));
                                $('#txtbatchfor')[0].innerHTML = LTrim(RTrim(loc_array[2]));
                                $('#hiddenBatchID')[0].value = LTrim(RTrim(loc_array[3]));
                                $('#hiddenClassID')[0].value = LTrim(RTrim(loc_array[4]));
                                $('#txtromankey')[0].value = LTrim(RTrim(loc_array[6]));
                                $('#txtclassnumber')[0].value = LTrim(RTrim(loc_array[7]));
                                $('#txtdivision')[0].value = LTrim(RTrim(loc_array[8]));


                                return false;
                            }
                        });
                    },
                    error: function(msg) {
                        jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
                            control.focus();
                        });
                        return;
                    }
                });
            }
        }
        function fnkeypress(control) {
            if (event.keyCode == 13) {
                if ($('input[name=radiobutton]:checked').val() == "2") {
                    if ($('#txtbatchno')[0].value == "") {
                        jAlert('Please enter Section', 'Information Message', 'theme:error', function (r) {
                            control.focus();
                        });
                        return;
                    }
                    else {
                        fnGetExistingDetails("0");
                    }
                }
                else {
                    keypress(control);
                }
            }
        }
        function fninsertBatch() {
            if ($('#txtbatchno')[0].value == "") {
                jAlert('Please enter Section ', 'Information Message', function (r) {
                    $('#txtbatchno').focus();
                });
                return;
            }

            var ListDetails =
             [$('#txtbatchno')[0].value,
             $('input[name=radiobutton]:checked').val(),
             $('#hiddenBatchID')[0].value,
             batchcode];
            $('#btnsubmit').prop('disabled', 'disabled');
          
            var jsonText = JSON.stringify({ ilist: ListDetails });

            //call ajax methode tom update
            $.ajax
            ({
                type: "POST",
                data: jsonText,
                url: "BatchcodeMaster.aspx/InsertupdateBatchDetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg.d != "") {
                        if (msg.d != "Error") {
                            switch (msg.d) {
                                case "150":
                                    jAlert('Section already exists.', 'Information Message', function(r) {
                                        //$('#hiddenBatchID')[0].value="";
                                        $('#btnsubmit').prop('disabled', 'disabled');
                                        
                                        $('#txtbatchno').focus();
                                        $('#txtbatchno')[0].value="";
                                    });
                                    break;
                                case "100":

                                    jAlert('Section inserted.', 'Information Message', function (r) {
                                   
                                    });

                                    break;
                                case "456":
                                    jAlert('&nbsp;&nbsp;&nbsp;Section cannot be updated.\n&nbsp;&nbsp;&nbsp;Admission had taken in this Section', 'Information Message', function(r)
                                    {
                                        $('#btnsubmit').prop('disabled', 'disabled');
                                  
                                    });
                                    break; 
                                case "50":
                                    jAlert('Section updated.', 'Information Message', function (r) {
                                      
                                    });
                                    break;
                                default:
                                    jAlert('Section not updated.', 'Information Message', function (r) {

                                    });
                                    break;
                            }
                        }
                        else {
                            jAlert('Error occured while inserting Section details', 'Error Message', function (r) {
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



        function fnGetExistingDetails(CLASS_ID) {

            $.ajax({
                type: "POST",
                url: "BatchCodeMaster.aspx/GetExistingBatchDetails",
                data: "{CLASS_ID:'" + CLASS_ID + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg.d.length > 0) {
                        if (CLASS_ID == "0") {
                            deleteRow('autocompleteTable');
                            $('#autocompleteTable').show();
                            addTableRow('#autocompleteTable', msg);
                            $('#autocompleteTable').show();
                            //                            AssignvalueTextBoxes(msg.d[0]);
                        }
                        else {
                            deleteRow('autocompleteTable');
                            $('#autocompleteTable').hide();
                            AssignvalueTextBoxes(msg.d[0]);
                        }
                    }
                    else {
                        jAlert('Record not found', 'Information Message', function(r) { $('#txtorgid').focus(); });
                    }
                },
                error: function() {
                    jAlert('Loading Error', 'Error Message', function(r) { $('#txtorgid').focus(); });
                }
            });

        }
        var batchcode = "";
        function AssignvalueTextBoxes(item) {
            // $('#hiddenBatchID')[0].value=item.BatchID;
            $('#hiddenBatchID')[0].value = item.BatchID;
            $('#txtbatchno')[0].value = item.BatchCode;
            batchcode = item.BatchCode;
        }

        //on batchcode enter
        function fngetdatafordelete() {
            $('#autocompleteTable').show();
            deleteRow('autocompleteTable');

            var loc_array = $('#txtbatchcode')[0].value.split('|');
            $('#txtbatchcode')[0].value = loc_array[0];
            $.ajax({
                type: "POST",
                url: "frmclassmaster.aspx/GetExistingBatchDetailsOnEnter",
                data: "{BatchCode:'" + $('#txtbatchcode')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                addTableRow('#autocompleteTable', msg);
                            } else {
                                jAlert('Record not found.', 'Information Message', function(r) {
                                    $('#txtclass').focus();
                                });
                            }
                        }
                    }
                },
                error: function(msg) {
                    alert(msg.d);
                    $('#autocompleteTable').hide();
                    $('#ddlclass').focus();
                }
            });
        }


        //on batchcode enter
        function fngetdataOnBatchCodeEnter(control) {
            $('#autocompleteTable').show();
            deleteRow('autocompleteTable');

            var loc_array = $(control)[0].value.split('|');
            $(control)[0].value = loc_array[0];
            $.ajax({
                type: "POST",
                url: "frmclassmaster.aspx/GetExistingBatchDetailsOnEnter",
                data: "{BatchCode:'" + $(control)[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                addTableRow('#autocompleteTable', msg);
                            } else {
                                jAlert('Record not found.', 'Information Message', function(r) {
                                    $(control).focus();
                                });
                            }
                        }
                    }
                },
                error: function(msg) {
                    alert(msg.d);
                    $('#autocompleteTable').hide();
                    $(control).focus();
                }
            });
        }
        //add /del col in table
        function addTableRow(jQtable, msg) {
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function() {
                    var $table = $(this);
                    // Number of td's in the last table row         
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
                            //case 1:
                            //    tds += "<td style='width:25%;'align='left' >";
                            //    tds += msg.d[z].BatchCode;
                            //    tds += "</td>";
                            //    break;
                            case 1:                               
                                var username = '<%=Session["Name"]%>';
                                debugger;                               
                                if (username.toLowerCase() == "superadmin" || username.toLowerCase() == 'superadmin ') {                                    
                                    tds += "<td style='width:0%;' align='left' >";
                                    tds += "<input name='grnumer' id='txtSectionID_" + msg.d[z].BatchID + "_" + msg.d[z].BatchCode + "'  type='text'   class='form-control input-sm' style='width:90%;' value='" + msg.d[z].BatchCode + "' /></td>";
                                    tds += "</td>";
                                }
                                else {                                    
                                    tds += "<td style='width:25%;'align='left' >";
                                    tds += msg.d[z].BatchCode;
                                    tds += "</td>";
                                }
                                
                                break;
                            case 2:
                                <%--   tds += "<td style='width:5%;'align='center' >";
                                var Access = '<%= Session["Access"] %>';
                                var username = '<%= Session["UserName"] %>'
                                if ($('input[name=radiobutton]:checked').val() == "2") {
                                  if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m") $('#btnsubmit').prop('disabled', 'disabled');
                                        tds += "<a href='#' onclick='Update(" + msg.d[z].BatchID + ")' class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
                               
                                }--%>                                
                                var username = '<%=Session["Name"]%>';
                                debugger;
                                if (username.toLowerCase() == "superadmin" || username.toLowerCase() == 'superadmin ')
                                {
                                    $('#moti').show();
                                    tds += "<td style='width:0%;' align='center' >";
                                    tds += "<input name='grnumer' id='txtBatchID_" + msg.d[z].BatchID + "_" + msg.d[z].BatchCode + "'  type='text'   class='form-control input-sm' style='width:50%;' value='" + msg.d[z].Alternateno + "' /></td>";
                                    tds += "</td>";
                                }
                                else
                                {
                                    $('#moti').hide();
                                }
                                break;
                            case 3:
                                var username = '<%=Session["Name"]%>';
                                debugger;
                                if (username.toLowerCase() == "superadmin" || username.toLowerCase() == 'superadmin ') {
                                    $('#ismoti').show();
                                    if (msg.d[z].IDCardFee == "1")
                                    {
                                        tds += "<td style='width:4%;'align='center'><label class='switch'><input type='checkbox' id='" + msg.d[z].BatchID + "' onclick='MotiToggel(this);' checked='checked' ><div class='slider round'></div></label></td> ";
                                    } else
                                    {
                                        tds += "<td style='width:4%;'align='center'><label class='switch'><input type='checkbox' id='" + msg.d[z].BatchID + "' onclick='MotiToggel(this);'><div class='slider round'></div></label></td> ";
                                    }                                 
                                }
                                else {
                                    $('#ismoti').hide();
                                }
                                break;

                            case 4:
                                var username = '<%=Session["Name"]%>';
                                debugger;
                                if (username.toLowerCase() == "superadmin" || username.toLowerCase() == 'superadmin ') {
                                    $('#isSection').show();
                                    var isDisabled = msg.d[z].IDCardFee == "0" ? 'disabled' : '';
                                    if (msg.d[z].AccountType != "") {                                       
                                        GetCategoryUpdate(msg.d[z].BatchID, msg.d[z].AccountType);
                                        tds += "<td style='width:10%;'>";
                                        tds += "<select class='form-control input-sm ddlCategory' type='select' name='category' id='ddlCategory_" + msg.d[z].BatchID + "' onchange='TeacherData(this);' value='' " + isDisabled +">";
                                        tds += "</select>";
                                        tds += "</td>";
                                    } else {
                                        GetCategory(msg.d[z].BatchID);
                                        tds += "<td style='width:10%;'>";
                                        tds += "<select class='form-control input-sm ddlCategory' type='select' name='category' id='ddlCategory_" + msg.d[z].BatchID + "' onchange='TeacherData(this);' " + isDisabled +">";
                                        tds += "</select>";
                                        tds += "</td>";
                                    }                                    
                                }
                                else {
                                    $('#isSection').hide();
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
            $('#autocompleteTable input:text').each(function (index) {
                debugger;
                var textbox = $(this)[0];
                //keypress(textbox);
                Funmoti(textbox);
            });
        }

        function keypress(control) {
            debugger;
            $(control).bind('keydown', function (e) {
                var key = e.which;
                if (key != 13) {
                    if 
				    (
                        (key >= 48 && key <= 57) || (key >= 96 && key <= 105) ||
                        (key == 8) || (key == 9) || (key == 12) || (key == 27) ||
                        (key == 37) || (key == 39) || (key == 46)) {
                        return true;
                    }
                    else {
                        return false;
                    }
                }
            });
        }
        //moti
        function Funmoti(control) {
            debugger;                
            $(control).bind('keyup', function (e) {
                debugger;
                var key = e.which;
                var id = e.target.id;
                var splitValue = id.split('_');
                if (key == 13) {
                    debugger;
                    var id_sq = $(this)[0].value;                     
                    //id_sq = $('#' + e.target.id + '')[0].value;
                    if (splitValue[0] == "txtBatchID") {
                        fnupdateSequence(id_sq, splitValue[1], splitValue[2]);
                    }
                    else {
                        fnupdateBatchName(id_sq, splitValue[1], splitValue[2]);
                    }
                }               
            });
        }
        function GetCategoryUpdate(count, selectedUsername) {
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "BatchCodeMaster.aspx/GetCategory",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "[]") {
                        var parsedData = JSON.parse(msg.d);
                        var $ddl = $("#ddlCategory_" + count);
                        $ddl.empty();
                        $ddl.append("<option value=''>--Select--</option>");
                        $.each(parsedData, function (index, obj) {
                            var selected = (obj.username === selectedUsername) ? "selected" : "";
                            $ddl.append("<option value='" + obj.username + "' " + selected + ">" + obj.FirstName + "</option>");
                        });
                    } else {
                        //jAlert("Please Assign Division First", "Alert!", function (r) { });
                    }
                },
                error: function () {
                    jAlert("Error Occurred. Please Try Again", "Error Message", function (r) { });
                }
            });
        }        
        function TeacherData(control) {
            debugger;
            var id = control.id;
            var Aru = id.split('_');
            var selectedValue = $('#' + id).val(); // This gives you the selected value
            var selectedText = $('#' + id + ' option:selected').text(); // This gives you the selected text
            $.ajax({
                type: "POST",
                dataType: "json",
                contentType: "application/json; charset=utf-8",
                data: "{ID:'" + Aru[1]  + "',Status:'" + selectedValue + "'}",
                url: "BatchCodeMaster.aspx/UpdateVisibilitySection",
                success: function (msg) {
                    //jAlert("Product Details Updated Successfully", "Message", function (r) {
                    //    window.location.reload();
                    //});
                },
                error: function (msg) {
                    jAlert("Error Occured Load", "Error Message", function (r) {
                        $("#wait").hide();
                    });
                }
            });
        }
        function GetCategory(count) {
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "BatchCodeMaster.aspx/GetCategory",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "[]") {
                        debugger;
                        $("#ddlCategory_" + count + "").empty();
                        $("#ddlCategory_" + count + "").append("<option value='0'>--Select--</option>");
                        $.each(JSON.parse(msg.d), function (index, obj) {                            
                            $("#ddlCategory_" + count + "").append("<option value='" + obj.username + "'>" + obj.FirstName + "</option>");
                        });
                    }
                    else {
                        jAlert("Please Assign Teacher First", "Error Message", function (r) {
                        });
                    }
                },
                error: function (msg) {
                    jAlert("Error Occured.Please Try Again", "Error Message", function (r) {
                    });
                }
            });
        }

        function MotiToggel(control) {
            debugger;
            var id = control.id;
            var value = 0;
            if ($(control).is(":checked") == true) {
                value = 1;
            }
            $.ajax({
                type: "POST",
                dataType: "json",
                contentType: "application/json; charset=utf-8",
                data: "{ID:'" + id + "',Status:'" + value + "'}",
                url: "BatchCodeMaster.aspx/UpdateVisibilityToggelSection",
                success: function (msg) {
                    //jAlert("Product Details Updated Successfully", "Message", function (r) {
                    //    window.location.reload();
                    //});
                },
                error: function (msg) {
                    jAlert("Error Occured Load", "Error Message", function (r) {
                        $("#wait").hide();
                    });
                }
            });
        }
        function Funmoti(control) {
            debugger;
            $(control).on('change', function (e) {              
                    debugger;
                    var splitValue = control.id.split('_');
                    if (control.value != "")
                        var id_sq = $(this)[0].value;
                if (splitValue[0] == "txtBatchID") {
                    fnupdateSequence(id_sq, splitValue[1], splitValue[2]);
                }
                else {
                    fnupdateBatchName(id_sq, splitValue[1], splitValue[2]);
                }
            });
        }
        //end
        //For Vertical
        $.fn.focusNextInputField = function () {
            debugger;            
            return this.each(function() {
                var fields = $(this).parents('form:eq(0),body').find('input');
                var index = fields.index(this);
                if (index >= -1 && (index + 0) < fields.length) {
                    if (fields.eq(index + 0)[0].disabled == false)
                        fields.eq(index + 0).focus();
                }
                return false;
            });
        };                
        function fnupdateSequence(id_sq, BatchID, BatchName) {
                debugger;
                $('#wait').show();                               
                var ListDetails = [id_sq,
                BatchID, BatchName];
                var jsonText = JSON.stringify({ ilist: ListDetails });
                $.ajax
                ({
                    type: "POST",
                    data: jsonText,
                    url: "BatchCodeMaster.aspx/InsertupdateSequenceDetails",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        if (msg.d != "") {
                            if (msg.d != "Error") {
                                if (msg.d != "null" && msg.d != null) {                                    
                                        switch ($('input[name=radiobutton]:checked').val()) {
                                            case "143":
                                                $('#wait').hide();  
                                                $('#' + id_sq).focusNextInputField();
                                                $('#' + id_sq).css("background-color", "#ffffcc");
                                                $('#wait').hide();
                                                break;
                                            case "2":
                                                $('#wait').hide();  
                                                $('#' + id_sq).focusNextInputField();
                                                $('#' + id_sq).css("background-color", "#ffffcc");
                                                $('#wait').hide();
                                                break;
                                            default:
                                                $('#wait').hide();  
                                                jAlert('Sequence No. details  not updated.', 'Information Message', function (r) {
                                                });
                                                break;
                                        }
                                    }
                                }                                                                                    
                        }
                        else {
                            $('#wait').hide();  
                            jAlert('Operation not executed, contact to administrator..', 'Error Message', function (r) {
                            });
                            return;
                        }
                    },
                    error: function (msg) {
                        $('#wait').hide();  
                        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                        });
                        return;
                    }
                });
        }

        function fnupdateBatchName(id_sq, BatchID, BatchName) {
            debugger;            
            $('#wait').show();
            var ListDetails = [id_sq,
                BatchID, BatchName];
            var jsonText = JSON.stringify({ ilist: ListDetails });
            $.ajax
                ({
                    type: "POST",
                    data: jsonText,
                    url: "BatchCodeMaster.aspx/InsertupdateSectionDetails",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;                        
                        if (msg.d != "" && msg.d != "null" && msg.d != null && msg.d != "Error") {
                            jAlert('Record Updated', 'Information Message', function (r) { });
                           
                        }
                        else {
                        }                       
                    },
                    error: function (msg) {
                        $('#wait').hide();
                        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                        });
                        return;
                    }
                });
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

        function PromptAlert(strClassID) {
            jConfirm('Are u sure, wants to delete this details', 'Prompt for deletion', function(r) {
                if (r) {
                    fndeleteClass(strClassID);
                }
            });
        }
        function Update(CLASS_ID) {
            $.ajax({
                type: "POST",
                url: "BatchCodeMaster.aspx/GetExistingBatchDetails",
                data: "{CLASS_ID:'" + CLASS_ID + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        $('#table1').show();

                        $('#btnsubmit').prop('disabled', 'disabled');
                          $('#txtbatchcode').prop('disabled',null);
                       
                        $('#autocompleteTable').hide();
                        //                        fnGetExistingDetails(DanceType);
                        AssignvalueTextBoxes(msg.d[0]);

                    }
                    else
                        jAlert('Record not found', 'Information Message', function (r) {
                            //                            $ ('#txtdancetype').focus();
                        });
                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) { $('#txtbatchcode').focus(); });
                }
            });
        }

        
        
        
    </script>

    <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
   
   <%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
<%--     Masters  >> Section/Standard/Division Master </span>--%>
   <%--  Masters  >> Academic Fees Details </span>--%>

        
     <div class="header" style="padding-left:0%;background-color:LIGHTSEAGREEN; font-family:Book Antiqua">
            <table align="center" style="font-size: 16px;">
        <tr>
            <td id="g32" <%--style="display:none;"--%>>
            <a href="BatchCodeMaster.aspx" > <input type="radio" checked="checked" value="9" id="rbtmonth" class="inputRadio"
                name="menu" onclick="window.open('BatchCodeMaster.aspx','_self');" />&nbsp;&nbsp;SECTION&nbsp;&nbsp;</a>&nbsp;&nbsp;
            </td>
            <td id="g33" <%--style="display:none;"--%>>
            <a href="BatchMaster.aspx"><input type="radio"  value="3"  id="rbtcomputer" class="inputRadio" 
               name="menu" onclick="window.open('BatchMaster.aspx','_self');" />&nbsp;&nbsp;STANDARD</a>&nbsp;&nbsp;
           </td>
           <td id="g34" <%--style="display:none;"--%>>
            <a href="frmclassmaster.aspx"><input type="radio" value="3"  id="Radio1" class="inputRadio" 
               name="menu" onclick="window.open('frmclassmaster.aspx','_self');" />&nbsp;&nbsp;DIVISION</a>&nbsp;&nbsp;
            </td>
            <td id="g35" <%--style="display:none;"--%>>
            <a href="SchoolAndEndDateMaster.aspx"><input type="radio" value="3"  id="SchoolStartEnd" class="inputRadio" 
               name="menu" onclick="window.open('SchoolAndEndDateMaster.aspx','_self');" />&nbsp;&nbsp;START & END DATE</a>&nbsp;&nbsp;
            </td>
       </tr>
       </table>
        </div>


        
    <div class="header" style="background-color:#D6E5F5;color:#050D14; font-family:Book Antiqua; padding-left:0px; display:none;">
    <center>
    <span style="display:none;">
        <input  type="radio" value="1" id="rbtnew" class="inputRadio"  name="radiobutton" 
            onclick="OnRadioClick(this); " disabled="disabled" /> &nbsp;&nbsp;ADDITION&nbsp;&nbsp;</span>
            <input type="radio" value="2" id="rbtexisting" checked="checked"  class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);"/>&nbsp;&nbsp;UPDATION 
            </center>
    </div>
    <div class="form">
        <table class="table table-striped table-condensed" width="100%" id="table1" style=" font-family:Book Antiqua">
            <tr>
                <td colspan="4" style="height: 5px;">
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 50%;">
                    Section&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtbatchno" style="width:200px;" class="form-control input-sm" />
                </td>
                <td class="Label" align="left" style="width: 50%;">
                  <span style="color:Red"> Please Enter Section Name</span>
                </td>
            </tr>
            
            <tr>
                <td colspan="4" align="center">
                    <input class="btn btn-primary" id="btnsubmit" value="Submit" type="button" onclick="fninsertBatch();" />
                    <input class="btn btn-danger" id="btnclear" value="Clear" type="button" onclick="OnRadioClick(rbtnew);" />
                    <input class="btn btn-primary" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
        <table class="table table-condensed table-bordered data-table" style="width: 100%; display: none; font-family:Book Antiqua" id="table2">
            <tr>
                <td class="Label" align="right">
                    Section&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtbatchcode" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" />
                </td>
                <td id="remainingstdent">
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="table table-condensed table-bordered data-table" align="center" style="width:70%;display: none; font-family:Book Antiqua">
            <tr>
                <td style="width: 5%; color:Blue; font-weight:bold;" align="center">
                    <b>Sr No</b>
                </td>
                <td style="width: 25%; color:Blue; font-weight:bold;" align="left">
                    <b>Section </b>
                </td>
                <td id="moti" style="width: 8%; color:Blue; font-weight:bold;" align="center">
                    <b>Update Sequence No.</b>
                </td>
                <td id="ismoti" style="width: 4%; color:Blue; font-weight:bold;" align="center">
                    <b>Visibility Section</b>
                </td>
                 <td id="isSection" style="width: 4%; color:Blue; font-weight:bold;" align="center">
                    <b>Assigned Section</b>
                </td>
                <%--<td style="width: 25%;">
                    Delete
                </td>--%>
            </tr>
        </table>
    </div>
</asp:Content>

