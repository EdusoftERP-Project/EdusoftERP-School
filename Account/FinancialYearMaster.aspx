<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="FinancialYearMaster.aspx.cs" Inherits="Account_FinancialYearMaster" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<style>
      .data-table
        {
            font-family:Book Antiqua;
        }
   
      .table table-condensed
        {
            font-family:Book Antiqua;
        }
        </style>

    <script type="text/javascript" language="javascript">
        $(document).ready(function () {

            $("#txtacadmicyear1").mask("99/99/9999", { placeholder: 'dd/MM/yyyy' });
            $("#txtacadmicyear1")[0].value = fngetDate();

            $("#txtacadmicyear2").mask("99/99/9999", { placeholder: 'dd/MM/yyyy' });
            $("#txtacadmicyear2")[0].value = fngetDate();

            $('#txtacadmicyear1').focus();

            $('#txtacadmicyear1').blur(function () {
                var startDate = fngetDate();
                var endDate = fngetDate();
                if ($('#txtacadmicyear1')[0].value == '' || $('#txtacadmicyear1')[0].value < fngetDate) {
                    jAlert('Select proper Date', 'Error Message', function (r) {

                    });
                }
            });

            $('#txtacadmicyear2').blur(function () {
                var startDate = fngetDate();
                var endDate = fngetDate();
                if ($('#txtacadmicyear2')[0].value == "" || $('#txtacadmicyear2')[0].value < fngetDate) {
                    jAlert('Select proper Date', 'Error Message', function (r) {
                        $('#txtacadmicyear2')[0].value = "";
                        $('#txtacadmicyear1').focus();
                    });
                }
            });

            $('#txtcode').bind('keydown', function (e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('input[name=radiobutton]:checked').val() == "2")
                        fnGetExistingDetails();

                    else {
                        if ($('#txtcode')[0].value == "") {
                            jAlert('Please enter value', 'Warning Message', function (r) {
                                $('#txtcode').focus();
                            });
                            return;
                        }
                    }
                }
            });



        });



        function fngetcompanycode() {
            $.ajax
            ({
                type: "POST",
                url: "FinancialYearMaster.aspx.aspx/getcompanyname",
                data: "{companyname:'" + $('#txtcompanyname')[0].value + "'}",
                contentType: "application/json",
                dataType: "json",
                success: function (msg) {
                    $('#txtcompanyname').autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split("|");

                            $('#txtacadmicyear')[0].value = LTrim(RTrim(loc_array[2]));
                            $('#txtcode')[0].value = LTrim(RTrim(loc_array[7]));
                                                      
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

        function OnRadioClick(ratio) {
            $('#hiddenCode')[0].value = "";
            $('#table1 input:text,textarea').each(function (index) {
                var textbox = $(this)[0];
                textbox.value = "";

            });
          
            $('#ShowText').show();
            $('#autocompleteTable').hide();
            $('#btnsubmit').prop('disabled', null);
            if (ratio.value == "2") {
                $('#rbtexisting').attr('checked', 'checked');
                $('#rbtnew').prop('checked', null);
                $('#btnsubmit')[0].value = "Update";
                $('#txtcode').prop('readonly', null);
                $('#txtcode').focus();

                $('#txtacadmicyear1').prop('disabled', true);
                $('#txtacadmicyear2').prop('disabled', true);

                fnGetExistingDetails("0");
            }
            else {
                $('#btnsubmit')[0].value = "Submit";
                $('#rbtnew').attr('checked', 'checked');
                $('#rbtexisting').prop('checked', null);
                $('#txtcode')[0].value = '000';
                $('#txtcode').attr('readonly', 'readonly');
                $('#txtacadmicyear1')[0].value = "";
                $('#txtacadmicyear2')[0].value = "";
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
        function fnGetExistingDetails() {
            debugger;
            $('#autocompleteTable').show();
            deleteRow('autocompleteTable');
            $.ajax({
                type: "POST",
                url: "FinancialYearMaster.aspx.aspx/GetExistingCompanyDetails",

                data: "",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        $('#ShowText').hide();

                        $('#autocompleteTable').show();
                        addTableRow('#autocompleteTable', msg);
                    }
                    else
                        jAlert('Record not found', 'Information Message', function (r) { $('#txtcode').focus(); });
                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) { });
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
                    var n = $('tr:last td', this).length + 1;
                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";

                    for (var i = 0; i < n; i++) {
                        switch (i) {
                            case 0:
                                if (msg.d[z].Isselected == true)
                                    tds += "<td style='width:5%;font-weight:bold; color:Navy' align='center'>";
                                else
                                    tds += "<td style='width:5%;' align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                if (msg.d[z].Isselected == true)
                                    tds += "<td style='width:5%;font-weight:bold; color:Navy' align='center'>";
                                else
                                    tds += "<td style='width:5%;' align='center'>";
                                tds += msg.d[z].ID;
                                tds += "</td>";
                                break;
                            
                            case 4:
                                if (msg.d[z].Isselected == true)
                                    tds += "<td style='width:15%;font-weight:bold; color:Navy' align='center'>";
                                else
                                    tds += "<td style='width:15%;' align='center' >";
                                tds += msg.d[z].Acadmicyear;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%; 'align='center' >";
                                var Access = '<%= Session["Access"] %>';
                                tds += "<a href='#' onclick='Update(" + msg.d[z].ID + ")' class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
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

        function PromptAlert(id, iscondition) {
            debugger;
            var username = '<%=Session["UserId"] %>';

            if (username == "1") {
                jConfirm('Are u sure, wants to delete this borad name.', 'Prompt for deletion', function (r) {
                    if (r) {
                        Delete(id, iscondition);
                    }
                });
            }
            else {
                jAlert('You have not permission to delete', 'Warning Message', function (r) {

                });
            }
        }
        function Delete(id, iscondition) {
            debugger;
            //            jAlert('Before delete the record contact to administrator:', 'Error Message', function(r) { 
            //            });



            $.ajax({
                type: "POST",
                url: "FinancialYearMaster.aspx.aspx/GetData",
                data: "{id:" + id + ",iscondition:" + iscondition + "}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    fnGetExistingDetails();
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;
                }
            });
        }

        function fngetStudentCode(control) {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetSchoolCode",
                data: "{isCondition:1}",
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

        function fninsertcompany() {
            debugger;
            
            if ($('#txtacadmicyear1')[0].value == "") {
                jAlert('Please enter academic year', 'Warning Message', function (r) {
                    $('#txtacadmicyear1').focus();
                });
                return;
            }
            if ($('#txtacadmicyear2')[0].value == "") {
                jAlert('Please enter academic year', 'Warning Message', function (r) {
                    $('#txtacadmicyear2').focus();
                });
                return;
            }

            var ListDetails = [
               $('#txtacadmicyear1')[0].value, //0
               $('#txtacadmicyear2')[0].value, //1
                $('#txtcode')[0].value,  //2
                $('input[name=radiobutton]:checked').val(),  //3
                 ];


            var jsonText = JSON.stringify({ ilist: ListDetails });
            $.ajax({

                type: "POST",
                data: jsonText,
                url: "FinancialYearMaster.aspx/InsertupdateCompanyDetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "") {
                        if (msg.d != "Error") {
                            if (msg.d != "null" && msg.d != null) {
                                if (msg.d == "-2") {
                                    jAlert('academic year already exists.', 'Information Message', function (r) {
                                        $('#btnsubmit').prop('disabled', null);
                                        $('#txtcode').focus();
                                    });
                                }
                                else if (msg.d == "50") {
                                    jAlert('Batch is not inserted.', 'Information Message', function (r) {
                                        $('#btnsubmit').prop('disabled', null);
                                        $('#txtcode').focus();
                                    });
                                }
                                else if (msg.d == "-4") {
                                    jAlert('academic year details updated.', 'Information Message', function (r) {
                                        window.location = '..Account/FinancialYearMaster.aspx';
                                    });
                                }
                                else {
                                    switch ($('input[name=radiobutton]:checked').val()) {
                                        case "1":
                                            jAlert('academic year details inserted.. Company Code:' + msg.d, 'Information Message', function (r) {
                                                $('#txtcode')[0].value = msg.d;
                                            });
                                            break;
                                        case "2":
                                            jAlert('academic year details updated.', 'Information Message', function (r) {
                                                fnGetExistingDetails();
                                            });
                                            break;
                                        default:
                                            jAlert('academic year details  not updated.', 'Information Message', function (r) {
                                                $('#txtcode').focus();
                                            });
                                            break;
                                    }
                                }
                            }
                            else {
                                jAlert('Error occured while inserting academic year details', 'Error Message', function (r) {
                                    $('#txtcode').focus();
                                });
                                return;
                            }
                        }
                        else {
                            jAlert('Error occured while inserting academic year details', 'Error Message', function (r) {
                                $('#txtcode').focus();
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


        function Update(id) {
            $.ajax({
                type: "POST",
                url: "FinancialYearMaster.aspx.aspx/GetExistingData",
                data: "{id:" + id + "}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        $('#ShowText').show();
                        $('#autocompleteTable').hide();
                        AssignvalueTextBoxes(msg.d[0]);
                    }
                    else
                        jAlert('Record not found', 'Information Message', function (r) {
                            $('#txtcode').focus();
                        });
                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) { $('#txtcode').focus(); });
                }
            });
        }

        function AssignvalueTextBoxes(item) {
            debugger;
            $('#hiddenCode')[0].value = item.ID;
            $('#txtcode')[0].value = item.ID;
            
            
//            $('#txtacadmicyear1')[0].value = acdmicyear[0];
//            $('#txtacadmicyear2')[0].value = acdmicyear[1];
            
        }

    </script>
    
    <input type="hidden" id="hiddenCode" enableviewstate="true" />
    <input type="hidden" value="Master" class="pageHead" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Account >> Financial Year Master </span>
    <table width="100%" id="table1" class="table table-condensed">
        <tr>
            <td align="center" class="pageheader" colspan="5" valign="middle">
                <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
                    onclick="OnRadioClick(this);" /><span style="font-family: Book Antiqua;">ADDITION</span>
                <input type="radio" value="2" id="rbtexisting" class="inputRadio" name="radiobutton"
                    onclick="OnRadioClick(this);" /><span style="font-family: Book Antiqua;">UPDATION</span>
            </td>
        </tr>
    </table>
    <div class="form">
        <table class="table table-condensed" width="100%" id="ShowText" border='1'>
            <tr id='coderow' style='display: none;'>
                <td class="col-sm-2" align="right">
                    CODE&nbsp;&nbsp;
                </td>
                <td class="col-sm-2">
                    <input id="txtcode" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        readonly="readonly" style="width: 500px;" onkeydown="return Numericvalidation();" />
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="font-weight: bold;">
                    ACADEMIC YEAR&nbsp;&nbsp;
                </td>
                <td class="col-sm-2">
                    <input id="txtacadmicyear1" class="form-control input-sm" style="max-width: 80px;
                        float: left" /><span style="font-weight: 900; float: left; margin-left: 10px; margin-right: 10px;
                            font-size: 12px">- </span>
                    <input id="txtacadmicyear2" class="form-control input-sm" style="max-width: 80px;
                        float: left" />
                </td>
            </tr>
            <tr>
                <td colspan="4" align="center">
                    <input class="btn btn-primary" id="btnsubmit" value="Submit" type="button" onclick="fninsertcompany();" />
                    <input class="btn btn-primary" id="btnclear" value="Clear" type="button" onclick="window.location='../Account/FinancialYearMaster.aspx'" />
                    <input class="btn btn-primary" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomPg.aspx'" />
                </td>
            </tr>
        </table>
    </div>
    <table id="autocompleteTable" class="table table-condensed table-bordered data-table"
        style="width: 100%; display: none;">
        <tr>
            <td class="Label" style="width: 5%;" align="center">
                Sr No
            </td>
            <td class="Label" style="width: 20%;" align="center">
                Code
            </td>
            <td class="Label" style="width: 10%;" align="center">
                Accounting Financial Year
            </td>
            <td class="Label" style="width: 5%;" align="center">
                Update
            </td>
        </tr>
    </table>

</asp:Content>

