<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="VisitorDesignation.aspx.cs" Inherits="Visitor_VisitorDesignation" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
 <%--   <link href="../Content/css/JAlertUI.css" rel="stylesheet" type="text/css" />--%>
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" language="javascript">

        $(document).ready(function () {

            //            var elementName = $('.pageHead').val();
            //            $('#pageHead').text(elementName).attr("href", "../MENUS/MasterMenu.aspx");
            //            $('#subHead').text('School Master');

            $('#wait').hide();
            $('#txtCaste').focus();

            $('#txtCaste').bind('keyup', function (e) {
                if ($('#txtCaste')[0].value != "") {
                    if ($('#txtCaste')[0].value.length >= 1) {
                        fngetCasteCode($('#txtCaste'));
                    }
                }
            });

            $('#txtCaste1').bind('keyup', function (e) {
                if (LTrim($('#txtCaste1')[0].value) != "") {
                    if ($('#txtCaste1')[0].value.length >= 1) {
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
        function fngetCasteCode(control) {
            $.ajax({
                type: "POST",
                url: "VisitorDesignation.aspx/GetCasteCode",
                data: "{Caste:'" + $(control)[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $(control).autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');

                            $(control)[0].value = LTrim(RTrim(loc_array[1]));
                            // $('#txtindexnumber')[0].value = LTrim(RTrim(loc_array[0]));
                            $('#txtcode')[0].value = LTrim(RTrim(loc_array[2]));
                            // $('#txtaddress')[0].value = LTrim(RTrim(loc_array[3]));
                            $('#txtCaste').focus();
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
            if ($('#txtCaste')[0].value == "") {
                jAlert('Please enter Desiganation', 'Warning Message', function (r) {
                    $('#txtCaste').focus();
                });
                return;
            }
            //            if ($('#txtindexnumber')[0].value == "") {
            //                jAlert('Please enter govt. index number', 'Warning Message', function (r) {
            //                    $('#txtindexnumber').focus();
            //                });
            //                return;
            //            }

            var ListDetails = [
                $('#txtCaste')[0].value,

                $('#txtcode')[0].value,
                $('input[name=radiobutton]:checked').val()];

            var jsonText = JSON.stringify({ ilist: ListDetails });

            //call ajax methode tom update
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "VisitorDesignation.aspx/InsertupdateCasteDetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "") {
                        if (msg.d != "Error") {
                            if (msg.d != "null" && msg.d != null) {
                                if (msg.d == "-2") {
                                    jAlert('Desiganation details Inserted', 'Information Message', function (r) {
                                        $('#btnsubmit').prop('disabled', null);
                                        $('#txtCaste').focus();
                                    });
                                }
                                else {
                                    switch ($('input[name=radiobutton]:checked').val()) {
                                        case "1":
                                            jAlert('Desiganation details inserted.. Group Code:' + msg.d, 'Information Message', function (r) {
                                                $('#txtcode')[0].value = msg.d;
                                            });
                                            break;
                                        case "2":
                                            jAlert('Desiganation details updated.', 'Information Message', function (r) {
                                                //$('#txtcode').focus();
                                                $('#txtCaste1')[0].value = "";
                                                //   fngetdata();
                                            });
                                            break;
                                        default:
                                            jAlert('Desiganation details  not updated.', 'Information Message', function (r) {
                                                $('#txtCaste').focus();
                                            });
                                            break;
                                    }
                                }
                            }
                            else {
                                jAlert('Error occured while inserting Desiganation details', 'Error Message', function (r) {
                                    $('#txtCaste').focus();
                                });
                                return;
                            }
                        }
                        else {
                            jAlert('Error occured while inserting Desiganation details', 'Error Message', function (r) {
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

        function fnGetExistingDetailsCaste() {
            $.ajax({
                type: "POST",
                url: "VisitorDesignation.aspx/GetExistingCasteDetails",
                data: "{CasteCode:'" + $('#txtcode')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        $('#btnsubmit')[0].value = "Update";
                        $('#txtCaste').focus();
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

        function AssignvalueTextBoxes(item) {
            $('#hiddenCode')[0].value = item.ID;
            $('#txtcode')[0].value = item.ID;
            $('#txtCaste')[0].value = item.School;

        }
        //on batchcode enter
        function fngetdata() {
            $('#wait').show();
            deleteRow('autocompleteTable');
            $.ajax({
                type: "POST",
                url: "VisitorDesignation.aspx/GetCasteDetails",
                data: "{Caste:'" + $('#txtCaste1')[0].value + "'}",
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
                            case 1:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].ID;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].School;
                                tds += "</td>";
                                break;

                            case 3:
                                tds += "<td style='width:5%;' >";
                                tds += "<a href='#' onclick='UpdateRecord(" + msg.d[z].ID + ")' class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += "<a href='#' onclick='PromptAlert(" + msg.d[z].ID + ")' class='table-delete'></a>"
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
        function UpdateRecord(ID) {
            deleteRow('autocompleteTable');
            $('#autocompleteTable').hide();
            $('#table1').show(); $('#table2').hide();
            $('#txtcode')[0].value = ID;
            fnGetExistingDetailsCaste();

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

        function PromptAlert(ID) {
            jConfirm('Are u sure, wants to delete this Desiganation name.', 'Prompt for deletion', function (r) {
                if (r) {
                    fndeleteschool(ID);
                }
            });
        }
        function fndeleteschool(ID) {
            $.ajax(
               {
                   type: "POST",
                   url: "VisitorDesignation.aspx/DeleteCaste",
                   data: "{school_ID:'" + ID + "'}",
                   contentType: "application/json; charset=utf-8",
                   dataType: "json",
                   success: function (msg) {
                       switch (msg.d) {
                           case "100":
                               jAlert('Desiganation deleted successfully', 'Record deleted', function (r) {
                                   fngetdata();
                               });
                               break;
                           case "0":
                           case "-1":
                               jAlert('Desiganation not deleted.', 'Record not deleted', function (r) { });
                               break;
                       }
                   },
                   error: function () {
                       jAlert('Error occured while deleting record.' + msg, 'Error occured', function (r) { });
                   }
               });
        }
</script>




<input type="hidden" id="hiddenCode" enableviewstate="true" />
    <input type="hidden" value="Master" class="pageHead" /> 
<%--    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
         Visitor >> DESIGANATION MASTER </span>--%>
    <div>
        <table class="table table-condensed">
            <tr>
                <td align="center" class="pageheader" valign="middle">
                    <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
                        onclick="OnRadioClick(this);" />&nbsp;&nbsp;ADDITION
                    <input type="radio" value="2" id="rbtexisting" class="inputRadio" name="radiobutton"
                        onclick="OnRadioClick(this);" />&nbsp;&nbsp;UPDATION
                </td>
            </tr>
        </table>
        <table width="90%" id="table1" class="data-table">
            <tr>
                <td style="width:30%; padding-left:15%;">
                    Code&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtcode" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        readonly="readonly" onkeydown="return Numericvalidation();" value="" 
                        style="width:15%;"/>
                </td>
            </tr>
            <tr>
                <td style="width:30%; padding-left:15%;">
                  Desiganation&nbsp;&nbsp;
                </td>
                <td colspan="3">
                    <input id="txtCaste" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        style="width:40%;" />
                </td>
            </tr>
           
           
            <tr>
                <td>
                </td>
                <td colspan="3" align="left">
                    <input class="btn btn-github" id="btnsubmit" value="Submit" type="button" onclick="fninsertCaste();" />
                    <input class="btn btn-github" id="btnclear" value="Clear" type="button" onclick="OnRadioClick(rbtnew);" />
                    <input class="btn btn-github" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'"/>
                </td>
            </tr>
        </table>
        <table class=" data-table" style="width: 100%; display: none;" id="table2">
            <tr>
                <td style="width:40%; padding-left:20%;">
                    Desiganation &nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtCaste1" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" 
                    style="width:40%;"/>
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class=" data-table" style="width: 100%; display: none;">
            <tr>
                <td style="width: 5%;" align="center">
                    Sr No
                </td>
                <td style="width: 5%;" align="center">
                  Desiganation No
                </td>
                <td style="width: 20%;" align="center">
                   Desiganation 
                </td>
                
                <td style="width: 5%;" align="center">
                </td>
            </tr>
        </table>
    </div>
</asp:Content>

