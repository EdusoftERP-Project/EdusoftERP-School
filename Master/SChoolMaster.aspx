<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="SChoolMaster.aspx.cs" Inherits="Master_SChoolMaster"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
<script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script type="text/javascript" language="javascript">
        $(document).ready(function() {
            $('#txtschoolname').focus();
//          
            $('#txtcode').attr('disabled', 'disabled');
            $('#trcode').hide();

            //new

            $('#autocompleteTable').show();
            $('#table1').hide();
            $('#btnsubmit')[0].value = "Update";         
            GetExistingDetails1("0");

            //end
           var Controlarr=new Array("#btnsubmit","rbtexisting","","","");
           fnAccessApply(Controlarr);
                        
            $('#txtschoolname').bind('keyup', function(e) {
                if($('#txtschoolname')[0].value!=""){
                   if ($('input[name=radiobutton]:checked').val() == "2") { 
                       if($('#txtschoolname')[0].value.length  >=1 ){
                          fngetSchoolCode($('#txtschoolname'));
                       }
                   }    
                }
            });
                
            $('#txtcode').bind('keydown', function(e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('input[name=radiobutton]:checked').val() == "2") {
                        if ($('#txtcode')[0].value == "") {
                            jAlert('Please enter code', 'Information Message', function(r) {
                                $('#txtcode').focus();
                            });
                            return;
                        }
                        else {
                            fnGetExistingDetails();
                        }
                    }
                    else {
                        if ($('#txtcode')[0].value == "") {
                            jAlert('Please enter code', 'Information Message', function(r) {
                                $('#txtcode').focus();
                            });
                            return;
                        }
                    }
                }
            });
        });

        function OnRadioClick(ratio) {
            debugger;
            $('#txtcode').attr('disabled', 'disabled');
            $('#hiddenCode')[0].value = "";
            $('#table1 input:text,textarea').each(function(index) {
                var textbox = $(this)[0];

                textbox.value = "";

            });
            $('#trcode').hide();
            $('#btnsubmit').prop('disabled', null);
            if (ratio.value == "2") {
                
                $('#rbtexisting').attr('checked', 'checked');
                $('#rbtnew').prop('checked', null);
                $('#autocompleteTable').show();
                $('#table1').hide();
                $('#btnsubmit')[0].value = "Update";
                $('#trcode').hide();
                GetExistingDetails1("0");
                $('#txtcode').prop('disabled', null);
                $('#txtschoolname').focus();
            }
            else {
                $('#table1').show();
                $('#autocompleteTable').hide();
                $('#btnsubmit')[0].value = "Submit";
                $('#rbtnew').attr('checked', 'checked');
                $('#trcode').hide();
                $('#rbtexisting').prop('checked', null);
                $('#txtcode')[0].value = '000';
                $('#txtcode').attr('disabled', 'disabled');
                $('#txtschoolname').focus();
            }

        }


        function fngetSchoolCode() {
            $.ajax({
                type: "POST",
                url: "SChoolMaster.aspx/GetSchoolCode",
                data: "{SchoolName:'"+$('#txtschoolname')[0].value+"'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    $('#txtschoolname').autocomplete
                    ({
                        source: msg.d,
                        select: function(event, ui) {
                            var loc_array = ui.item.value.split('|');

                            $('#txtschoolname')[0].value = LTrim(RTrim(loc_array[1]));
                            $('#txtindexnumber')[0].value = LTrim(RTrim(loc_array[0]));
                            $('#txtcode')[0].value = LTrim(RTrim(loc_array[2]));
                            $('#txtaddress')[0].value = LTrim(RTrim(loc_array[3]));
                            $('#txtcontact')[0].value=LTrim(RTrim(loc_array[4]));
                            $('#txtschoolname').focus();
                            return false;
                        }
                    });
                },
                error: function(msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
                    });
                    return;
                }
            });
        }
        function fninsertSchool() {
            debugger;
            if ($('#txtschoolname')[0].value == "") {
                jAlert('Please enter school name', 'Information Message', function(r) {
                    $('#txtschoolname').focus();
                });
                return;
            }
            //if ($('#txtindexnumber')[0].value == "") {
            //    jAlert('Please enter govt. index number', 'Information Message', function(r) {
            //        $('#txtindexnumber').focus();
            //    });
            //    return;
            //}

            var ListDetails = [
                $('#txtschoolname')[0].value,
                $('#txtindexnumber')[0].value,
                $('#txtaddress')[0].value,
                $('#txtcode')[0].value,
                $('input[name=radiobutton]:checked').val(),
                $('#txtcontact')[0].value,
                ];
            $('#btnsubmit').prop('disabled','disabled');
            var jsonText = JSON.stringify({ ilist: ListDetails });

            //call ajax methode tom update
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "SChoolMaster.aspx/InsertupdateSchoolDetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg.d != "") {
                        if (msg.d != "Error") {
                            if (msg.d != "null" && msg.d != null) {
                                if (msg.d == "-2") {
                                    jAlert('School details already exists.', 'Information Message', function(r) {
                                        $('#btnsubmit').prop('disabled', null);
                                        $('#txtcode').focus();
                                    });
                                }
                                else {
                                    switch ($('input[name=radiobutton]:checked').val()) {
                                        case "1":
                                            jAlert('School details Inserted..', 'Information Message', function (r) {
                                                window.location.reload();
//                                                $('#txtcode')[0].value = msg.d;
                                            });
                                            break;
                                        case "2":
                                            jAlert('School details Updated.', 'Information Message', function (r) {
                                               // window.location.reload();
                                                GetExistingDetails1("0");
                                                $('#autocompleteTable').show();
                                                $('#table1').hide();
                                               // $('#txtcode').focus();
                                            });
                                            break;
                                        default:
                                            jAlert('School details  not Updated.', 'Information Message', function(r) {
                                                $('#txtcode').focus();
                                            });
                                            break;
                                    }
                                }
                            }
                            else {
                                jAlert('Error occured while inserting school Details', 'Error Message', function(r) {
                                    $('#txtcode').focus();
                                });
                                return;
                            }
                        }
                        else {
                            jAlert('Error occured while inserting school Details', 'Error Message', function(r) {
                                $('#txtcode').focus();
                            });
                            return;
                        }
                    }
                    else {
                        jAlert('Operation not executed, contact to administrator..', 'Error Message', function(r) {
                            //ClearForm();
                        });
                        return;
                    }
                },
                error: function(msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
                        //ClearForm();
                    });
                    return;
                }
            });
        }
        ///////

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



        function GetExistingDetails1(ID) {
            debugger;

            $.ajax({
                type: "POST",
                url: "SChoolMaster.aspx/GetExistingDetails1",
                data: "{ID:'" + ID + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {
                        if (ID == "0") {
                            $('#table1').hide();
                            deleteRow('autocompleteTable');
                            $('#autocompleteTable').show();
                            addTableRow('#autocompleteTable', msg);
                            $('#autocompleteTable').show();
                        }
                        else {
                            $('#table1').show();
                            deleteRow('autocompleteTable');
                            $('#autocompleteTable').hide();
                            AssignvalueTextBoxes(msg.d[0]);
                        }
                    }
                    else {
                        jAlert('Record not found', 'Information Message', function (r) { $('#txtorgadd').focus(); });
                    }
                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) { $('#txtorgadd').focus(); });
                }
            });
        }

        function addTableRow(jQtable, msg) {
            debugger;
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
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
                                tds += "<td style='width:3%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
//                            case 1:
//                                tds += "<td style='width:15%;'align='left' >";
//                                tds += msg.d[z].ID;
//                                tds += "</td>";
//                                break;
                            case 1:
                                tds += "<td style='width:25%;'align='left' >";
                                tds += msg.d[z].School;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:8%;display:none;'align='left' >";
                                tds += msg.d[z].GovtNumber;
                                tds += "</td>";
                                break;

                            case 3:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Address;
                                tds += "</td>";
                                break;
                                               
                            case 4:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].PhoneData; 
                                tds += "</td>";
                                break;

                         

                            case 5:
                                tds += "<td style='width:3%;' align='center'>";
                                //var Access = '<%= Session["Access"] %>';
                               // if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                                    tds += "<a href='#'  onclick='GetExistingDetails1(" + msg.d[z].ID + ")' class='btn btn-info btn-xs'><b>EDIT</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>&nbsp;&nbsp;&nbsp;&nbsp;"
                                var User = '<%=Session["UserName"]%>';
                                if (User.toLowerCase().trim() == "admin" || User.toLowerCase().trim() == "superadmin") {
                                    debugger;
                                    tds += "<td style='width:3%;' align='center'>";
                                    tds += "<a href='#' id=moti onclick='PromptAlert(" + msg.d[z].ID + ")' class='btn btn-danger btn-xs'><b>Delete</b>&emsp;<span class='glyphicon glyphicon-trash'></a>"
                                    tds += "</td>";                                    
                                }
                                else {
                                    $('#moti').hide();
                                }    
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

        function PromptAlert(ID) {
            jConfirm('Are u sure, wants to delete this details', 'Alert', function (r) {
                if (r) {
                    fndeleteschooltype(ID);
                }
            });
        }

        function fndeleteschooltype(ID) {
            $.ajax(
               {
                   type: "POST",
                   url: "SChoolMaster.aspx/Deletemoti",
                   data: "{moti:'" + ID + "'}",
                   contentType: "application/json; charset=utf-8",
                   dataType: "json",
                   success: function (msg) {
                       if (msg.d.length > 0) {
                           if (msg.d == "0") {
                               jAlert('Previos School Master details not deleted, Section have students.', 'Alert', function (r) {
                                   GetExistingDetails1("0");                                 
                               });
                           }
                           if (msg.d == "100") {
                               jAlert('Previos School Master details deleted', 'Alert', function (r) {                                 
                                   GetExistingDetails1("0");                                
                               });
                           }                         
                       }
                       else {
                           jAlert('Record not found', 'Alert', function (r) {
                               $('#txtcode').focus();
                           });
                       }
                   },
                   error: function () {
                       jAlert('Loading Error', 'Error Message', function (r) { });
                   }
               });
        } 

        function fnGetExistingDetails() {
            $.ajax({
                type: "POST",
                url: "SChoolMaster.aspx/GetExistingSchoolDetails",
                data: "{SchoolCode:'" + $('#txtcode')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg)    {
                    if (msg.d.length > 0) {
                          AssignvalueTextBoxes(msg.d[0]);
                    } else {
                    jAlert('Record not found', 'Information Message', function(r) { $('#txtcode').focus(); });

                    }
                },
                error: function() {
                jAlert('Loading Error', 'Error Message', function(r) { $('#txtcode').focus(); }); 
                }
            });
    }


        function AssignvalueTextBoxes(item) {
            $('#hiddenCode')[0].value = item.ID;
            $('#txtcode')[0].value = item.ID;
            $('#txtschoolname')[0].value = item.School;
            $('#txtindexnumber')[0].value = item.GovtNumber;
            $('#txtaddress')[0].value = item.Address;
            $('#txtcontact')[0].value = item.PhoneData;
        }
        function ValidateAlpha(evt)
	    {
		    var keyCode = (evt.which) ? evt.which : evt.keyCode
		    if ((keyCode < 65 || keyCode > 90) && (keyCode < 97 || keyCode > 123) && keyCode != 32 && keyCode == 46 && keyCode == 44 && keyCode == 39 && keyCode == 38)
    		 
		    return false;
			    return true;
	    }
    </script>

    <input type="hidden" id="hiddenCode" enableviewstate="true" />
<%--    <span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
      Masters  >>Previous School Details </span>--%>
    <div class="header" style="background-color:darkcyan;color:FloralWhite;padding-left:0px; font-family:Book Antiqua">
    <center>
                    <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
                        onclick="OnRadioClick(this);" />&nbsp;&nbsp;+CREATE&nbsp;&nbsp;<input type="radio" value="2"
                            id="rbtexisting" class="inputRadio"  checked="checked"  name="radiobutton" onclick="OnRadioClick(this);"  style="display:none;"/><%--&nbsp;&nbsp;UPDATE--%>
                            </center>
    </div>
    <div class="form">
        <table class=" data-table" width="100%" id="table1" style=" font-family:Book Antiqua">
            
            <tr id="trcode">
                <td class="col-sm-2" align="right">
                    Code&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtcode"  class="form-control input-sm"  readonly="readonly" onkeydown="return Numericvalidation();" value="000" />
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 37%;">
                    School Name<span style="color:red;">*</span>&nbsp;&nbsp;
                </td>
                <td colspan="3">
                    <input id="txtschoolname" style="width: 43%;"onblur="DoBlur(this);" <%-- onkeydown="fncharactervalidation(this);"--%> class="form-control input-sm" /> 
             
                </td>
            </tr>
            <tr style="display:none;">
                <td class="col-sm-2" align="right" style="width: 37%;display:none;">
                    Govt Index No&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtindexnumber" class="form-control input-sm" 
          style="width: 43%;" onblur="DoBlur(this);" />
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 37%;">
                    Address&nbsp;&nbsp;
                </td>
                <td>
                    <%--<textarea id="txtaddress" cols="0" rows="0" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        class="inputText" style="height: 50px; width: 90%;"></textarea>--%>
                         <%--<input type="text" id="txtaddress" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        class="inputText" style="width: 89%; height: 20px;" />--%>
                        
                        <textarea  id="txtaddress"  cols="70" class="form-control"  rows="5" style="width: 43%;" ></textarea>
                </td>
            </tr>
             <tr>
                <td class="col-sm-2" align="right" style="width: 37%;">
                    Contact Number&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtcontact" style="width:180px" onkeydown="fnNumericvalidation(this);" 
                      value="0" class="form-control input-sm" maxlength="11" />
                </td>
            </tr>
            <tr>
                <td>
                </td>
                <td colspan="3" align="left">
                    <input class="btn btn-primary" id="btnsubmit" value="Submit" type="button" onclick="fninsertSchool();" />
                    <input class="btn btn-danger" id="btnclear" value="Refresh" type="button"  onclick="location.reload();" />
                    <input class="btn btn-primary" id="btnexit" value="Exit" type="button"     onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="table table-condensed table-bordered data-table" style="width: 100%; display: none;">
            <tr>
                <td class="Label" align="center" style="width: 3%; color:Blue; font-weight:bold;">
                    Sr No
                </td> 
                <td class="Label" align="left" style="width: 20%; color:Blue; font-weight:bold;">
                    School Name
                </td>
                <td class="Label" align="left" style="width: 8%; color:Blue; font-weight:bold;display:none;">
                  Govt Index No
                </td>
                <td class="Label" align="left" style="width: 20%; color:Blue; font-weight:bold;">
                    Address
                </td>
                <td class="Label" align="left" style="width: 5%; color:Blue; font-weight:bold;">
                    Contact Number
                  </td>
                <td class="Label" align="center" style="width: 3%; color:Blue; font-weight:bold;">
                Update
                 </td>
               <td class="Label" align="center" style="width: 3%; color:Blue; font-weight:bold;">
                 Delete
                 </td>
            </tr>
        </table>



    </div>
</asp:Content>
