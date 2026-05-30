<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="DepartmentMaster.aspx.cs" Inherits="HR_DepartmentMaster" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

 <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
    <style>
      .data-table
        {
            font-family:Book Antiqua;
        }
   
      .table table-condensed
        {
            font-family:Book Antiqua;
        }
.table table-bordered
{
            font-family:Book Antiqua;
        }
        </style>

    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" language="javascript">

        $(document).ready(function () {
            $('#wait').hide();
            $('#txtCaste').focus();

            $('#txtPost').bind('keyup', function (e) {
                if ($('#txtPost')[0].value != "") {
                    if ($('#txtPost')[0].value.length >= 1) {
                        fnGetDesignationPost($('#txtPost'));
                    }
                }
            });

            $('#txtPost1').bind('keyup', function (e) {
                if (LTrim($('#txtPost1')[0].value) != "") {
                    if ($('#txtPost1')[0].value.length >= 1) {
                        fngetdata();
                    }
                }
            });

            $('#txtCaste1').bind('keydown', function (e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if (LTrim($('#txtCaste1')[0].value) == "")
                        fngetdata();
                }
            });
        });

        function OnRadioClick(ratio) {
            debugger;
            $('#table1').show();
            $('#autocompleteTable').hide();
            $('#table2').hide();

            $('#hiddenCode')[0].value = "";
            $('#table1 input:text,textarea').each(function (index) {
                var textbox = $(this)[0];

                textbox.value = "";

            });
            $('#btnsubmit').prop('disabled', null);
            if (ratio.value == "2") {
                fngetdata();
                $('#rbtexisting').attr('checked', 'checked');
                $('#rbtnew').prop('checked', null);
                $('#autocompleteTable').show();
                $('#table1').hide();
                $('#table2').show();
                $('#wait').show();
                $('#txtCaste1')[0].value = "";
                $('#txtCaste1').focus();
            }
            else {
                $('#btnsubmit')[0].value = "Submit";
                $('#rbtnew').attr('checked', 'checked');
                $('#rbtexisting').prop('checked', null);
                $('#txtcode')[0].value = '000';
                $('#txtcode').attr('readonly', 'readonly');
                $('#txtCaste').focus();
            }

        }
        function fnGetDesignationPost(control) {
            debugger;
            $.ajax({
                type: "POST",
                url: "DepartmentMaster.aspx/GetDesignationCode",
                data: "{Designation:'" + $(control)[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $(control).autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');

                            $(control)[0].value = LTrim(RTrim(loc_array[0]));
                            $('#txtcode')[0].value = LTrim(RTrim(loc_array[1]));
                            $('#btnsubmit').focus();
                            return false;
                        }
                    });
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;
                }
            });
        }

        function fninsertCaste() {
            if ($('#txtPost')[0].value == "") {
                jAlert('Please enter Department', 'Warning Message', function (r) {
                    $('#txtCaste').focus();
                });
                return;
            }
            var ListDetails = [
                $('#txtPost')[0].value,

                $('#txtcode')[0].value,
                $('input[name=radiobutton]:checked').val()];

            var jsonText = JSON.stringify({ ilist: ListDetails });

            //call ajax methode tom update
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "DepartmentMaster.aspx/InsertupdateCasteDetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "") {
                        if (msg.d != "Error") {
                            if (msg.d != "null" && msg.d != null) {
                                if (msg.d == "-2") {
                                    jAlert('Department details exists', 'Information Message', function (r) {
                                        $('#btnsubmit').prop('disabled', true);

                                    });
                                }
                                else {
                                    switch ($('input[name=radiobutton]:checked').val()) {
                                        case "1":
                                            jAlert('Department details inserted.. Department Code:' + msg.d, 'Information Message', function (r) {
                                                $('#txtcode')[0].value = msg.d;
                                                $('#btnsubmit').prop('disabled', 'disabled');
                                                location.reload("DepartmentMaster.aspx");
                                            });
                                            break;
                                        case "2":
                                            jAlert('Department details updated.', 'Information Message', function (r) {
                                                //$('#txtcode').focus();
                                                $('#btnsubmit').prop('disabled', 'disabled');
                                                location.reload("DepartmentMaster.aspx");
                                                $('#txtCaste1')[0].value = "";                                               
                                                //   fngetdata();
                                            });
                                            break;
                                        case "100":
                                            jAlert('Department details inserted', 'Information Message', function (r) {
                                                $('#txtcode')[0].value = msg.d;
                                                $('#btnsubmit').prop('disabled', 'disabled');
                                                location.reload("DepartmentMaster.aspx");
                                            });
                                            break;
                                        case "200":
                                            jAlert('Department details updated.', 'Information Message', function (r) {
                                                //$('#txtcode').focus();
                                                $('#btnsubmit').prop('disabled', 'disabled');
                                                location.reload("DepartmentMaster.aspx");
                                                $('#txtCaste1')[0].value = "";
                                                //   fngetdata();
                                            });
                                            break;
                                        default:
                                            jAlert('Department details  not updated.', 'Information Message', function (r) {
                                                $('#txtCaste').focus();
                                            });
                                            break;
                                    }
                                }
                            }
                            else {
                                jAlert('Error occured while inserting Department details', 'Error Message', function (r) {
                                    $('#txtCaste').focus();
                                });
                                return;
                            }
                        }
                        else {
                            jAlert('Error occured while inserting Department details', 'Error Message', function (r) {
                                $('#txtCaste').focus();
                            });
                            return;
                        }
                    }
                    else {
                        jAlert('Operation not executed, contact to administrator..', 'Error Message', function (r) {
                            //ClearForm();
                        });
                        return;
                    }
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                        //ClearForm();
                    });
                    return;
                }
            });
        }

        function fnGetExistingDetails() {
            $.ajax({
                type: "POST",
                url: "DepartmentMaster.aspx/GetExistingDetails",
                data: "{DesignationCode:'" + $('#txtcode')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        $('#btnsubmit')[0].value = "Update";
                        $('#txtPost').focus();
                        AssignvalueTextBoxes(msg.d[0]);
                    } else {
                        jAlert('Record not found', 'Information Message', function (r) { fngetdata(); });

                    }
                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) { $('#txtCaste').focus(); });
                }
            });
        }

        function PromptAlert(strCompID, compCode) {
            debugger;
            jConfirm('Are you sure to delete Department - ' + strCompID + ' ?', 'Prompt for deletion', function (r) {
                if (r) {
                    fndeletebatch(strCompID);
                }
            });
        }
        function fndeletebatch(strCompID, strCompName) {
            debugger;
            $.ajax(
               {
                   type: "POST",
                   url: "DepartmentMaster.aspx/Deletebatch",
                   data: "{CompCode:'" + strCompID + "', CompName:'" + strCompName + "'}",
                   contentType: "application/json; charset=utf-8",
                   dataType: "json",
                   success: function (msg) {


                       //jAlert('Department deleted successfully', 'Record deleted', function (r) {
                       //    window.location.reload();
                       //});

                       if (msg.d) {
                           jAlert('Department deleted successfully', 'Record deleted', function (r) {
                               window.location.reload();
                           });
                       }
                       else {
                           jAlert('Sorry Can not delete Admin Department', 'Information Message', function (r) {
                           });

                       }

                   },
                   error: function () {
                       jAlert('Error occured while deleting record.' + msg, 'Error occured', function (r) { });
                   }
               });
        }

        function AssignvalueTextBoxes(item) {
            $('#hiddenCode')[0].value = item.ID;
            $('#txtcode')[0].value = item.ID;
            $('#txtPost')[0].value = item.School;

        }
        //on batchcode enter
        function fngetdata() {
            debugger;
            // $('#wait').show();
            deleteRow('autocompleteTable');
            $.ajax({
                type: "POST",
                url: "DepartmentMaster.aspx/GetDesignationDetails",
                data: "{Designation:'" + $('#txtPost1')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                $('#autocompleteTable').show();
                                $('#table1').hide();

                                $('#table2').show();
                                addTableRow('#autocompleteTable', msg);
                                $('#wait').hide();
                                $('#txtboardname1').focus();
                            } else {
                                $('#wait').hide();
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    //   $('#autocompleteTable').hide();
                                    //    $('#table1').show();
                                    //    $('#table2').hide();
                                });
                            }
                        }
                    }
                },
                error: function (msg) {
                    $('#wait').hide();
                    alert(msg.d);
                    $('#autocompleteTable').hide();
                    $('#table1').show(); $('#table2').hide();
                }
            });
        }
        //add /del col in table
        function addTableRow(jQtable, msg) {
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
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
//                            case 1:
//                                tds += "<td style='width:5%;'align='center' >";
//                                tds += msg.d[z].ID;
//                                tds += "</td>";
//                                break;
                            case 1:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].School;
                                tds += "</td>";
                                break;

                            case 2:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += "<a href='#' onclick='UpdateRecord(" + msg.d[z].ID + ")' class='btn btn-info btn-xs'><b>EDIT</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
                                tds += "</td>";
                                break;

                            case 3:

                                tds += "<td style='width: 5%;'align='center'>";
                                tds += "<a href='#' onclick='PromptAlert(" + msg.d[z].ID + ")' class='btn btn-info btn-xs'><b  style='color:red;'><b >DELETE</b>&emsp;<span class='glyphicon glyphicon-edit'></span> </a>";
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
        function UpdateRecord(ID) {
            debugger;
            deleteRow('autocompleteTable');
            $('#autocompleteTable').hide();
            $('#table1').show(); $('#table2').hide();
            $('#txtcode')[0].value = ID;
           // $('#txtPost')[0].value = School;
            fnGetExistingDetails();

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

<%--=======================================================================================HTML Starts===============================================================--%>
<input type="hidden" id="hiddenCode" enableviewstate="true" />
    <input type="hidden" value="Master" class="pageHead" /> 
   <%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        HR >> Department Master </span>
         HR >> Group/Department Name </span>--%>

    <div class="header"style="color:White;padding-left:0px;font-family: Book Antiqua;">
        <center><table>
            <tr>
                <td  valign="middle">
                    <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
                        onclick="OnRadioClick(this);" />&nbsp;&nbsp;<span style=" font-family:Book Antiqua;">CREATE</span>
                    <input type="radio" value="2" id="rbtexisting" class="inputRadio" name="radiobutton"
                        onclick="OnRadioClick(this);" />&nbsp;&nbsp;<span style=" font-family:Book Antiqua;">UPDATE</span>
                </td>
            </tr>
        </table></center>
        </div>

        <table  id="table1" class="table table-bordered" style="width:90%; font-family: Book Antiqua; " align="center">
            <tr style="display:none">
                <td style="width:42%; padding-left:34%;">
                    Code&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtcode" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        readonly="readonly" onkeydown="return Numericvalidation();" value="" 
                        style="width:15%;"/>
                </td>
            </tr>
            <tr>
                <td style="width:46%; padding-left:31%;">
                  Group/Department Name<span style="color:red">*</span>
                </td>
                <td colspan="3">
                    <input id="txtPost" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        style="width:40%;" />
                </td>
            </tr>
           
           
            <tr>
                
               
                <td colspan="3" align="center">
                    <input class="btn btn-github" id="btnsubmit" value="Submit" type="button" onclick="fninsertCaste();" />
                    <input class="btn btn-github" id="btnclear" value="Clear" type="button" onclick="OnRadioClick(rbtnew);" />
                    <input class="btn btn-github" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'"/>
                </td>
            </tr>
        </table>
        <table class="table table-bordered" style="width:90%; display: none; font-family: Book Antiqua; " id="table2"  align="center">
            <tr>
                <td style="width:42%; padding-left:25%;">
                    DEPARTMENT
                </td>
                <td>
                    <input id="txtPost1" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" 
                    style="width:40%;"/>
                </td>
            </tr>
        </table>
        <table id="autocompleteTable"  align="center" class="table table-bordered" style="width:90%; font-family: Book Antiqua;  display: none;">
            <tr style="color:Blue;">
                <td class="Label" style="width: 5%; font-weight:bold;color:Blue" align="center">
                    Sr No
                </td>
                <td class="Label" style="width: 20%; font-weight:bold;color:Blue" align="left">
                   DEPARTMENT 
                </td>
                
                <td class="Label" style="width: 5%; font-weight:bold;color:Blue" align="center">
                UPDATE
                </td>

                <td class="Label" style="width: 5%; font-weight:bold;color:Blue" align="center">
                DELETE
                </td>
            </tr>
        </table>
        <div align="center" id="wait" style="display: none;">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Verdana; color: #000000;
            position: absolute; top: 45%; left: 40%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="420" height="200" alt="Processing" />

        </div>
    </div>
<%--=======================================================================================HTML Ends===============================================================--%>


</asp:Content>

