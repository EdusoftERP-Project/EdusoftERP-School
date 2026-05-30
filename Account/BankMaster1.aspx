<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="BankMaster1.aspx.cs" Inherits="Account_BankMaster1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<script src="../Javascript/json2.js" type="text/javascript"></script>

    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>

    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>

    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>

    <script type="text/javascript" src="../Javascript/dateInputmask.js"></script>
    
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
            $('#txtbankifsccode').focus();
            $('#txtbankcode').bind('keydown', function (e) {
                if ($('input[name=radiobutton]:checked').val() == "2") {
                    if ($('#txtbankcode')[0].value != "") {

                        fnGetExistingBankDetails();

                    }
                }
            });

        });
        function fninsertbankdetails() {
            var chk = 0;
            if ($('#chkisselected')[0].checked == true) {
                chk = 1;
            }
            else {
                chk = 0;
            }
            if ($('#txtbankifsccode')[0].value == "") {
                jAlert('Please enter bank ifsc code', 'Warning Message', function (r) {
                    $('#txtbankifsccode').focus();
                });
                return;
            }
            if ($('#txtbankname')[0].value == "") {
                jAlert('Please enter bank name', 'Warning Message', function (r) {
                    $('#txtbankname').focus();
                });
                return;
            }
            if ($('#ddlaccounttype option:selected').val() == "0") {
                jAlert('Please select account type', 'Warning Message', function (r) {
                    $('#ddlaccounttype').focus();
                });
                return;
            }
            if ($('#txtaccountno')[0].value == "") {
                jAlert('Please select account number', 'Warning Message', function (r) {
                    $('#txtaccountno').focus();
                });
                return;
            }

            if ($('#txtbranch')[0].value == "") {
                jAlert('Please enter banks branch', 'Warning Message', function (r) {
                    $('#txtbranch').focus();
                });
                return;
            }
            if ($('#txtlocation')[0].value == "") {
                jAlert('Please enter bank location', 'Warning Message', function (r) {
                    $('#txtlocation').focus();
                });
                return;
            }
            if ($('#txtaddress')[0].value == "") {
                jAlert('Please enter banks address', 'Warning Message', function (r) {
                    $('#txtaddress').focus();
                });
                return;
            }


            var ListDetails = [
            //$('#txtcompanyexpensecode')[0].value,
               $('#txtbankifsccode')[0].value,
               $('#txtbankname')[0].value,
               $('#ddlaccounttype option:selected').val(),
               $('#txtaccountno')[0].value,
                $('#txtbranch')[0].value,
                 $('#txtlocation')[0].value,
                 $('#txtcontactno')[0].value,
                  $('#txtaddress')[0].value,
               chk,
               $('input[name=radiobutton]:checked').val(),
               $('#hiddenBankId')[0].value,
               $('#txtmobileno')[0].value
               ];
            var jsonText = JSON.stringify({ ilist: ListDetails });
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "BankMaster1.aspx/InsertupdateBankDetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "") {
                        if (msg.d != "Error") {
                            switch (msg.d) {
                                case "150":
                                    jAlert('Bank details already exists.', 'Information Message', function (r) {
                                    });
                                    break;
                                case "100":
                                    jAlert('Bank details inserted.', 'Information Message', function (r) {
                                        $('#btnsubmit').prop('disabled', 'disabled');
                                    });
                                    break;
                                case "50":
                                    jAlert('Bank details updated.', 'Information Message', function (r) {
                                    });
                                    break;
                                default:
                                    jAlert('Bank details not updated.', 'Information Message', function (r) {
                                    });
                                    break;
                            }
                        }
                        else {
                            jAlert('Error occured while inserting bank details', 'Error Message', function (r) {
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
            $('#btnsubmit').prop('disabled', 'disabled');
        }
        function fngetBankIFSCCode(control) {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetBank_IFSC_CodewithDetails",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $(control).autocomplete({ source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            $(control)[0].value = LTrim(RTrim(loc_array[1]));
                            // $("#")[0].value = LTrim(RTrim(loc_array[0]));                            
                            return false;
                        }
                    });
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                        control.focus();
                    });
                    return;
                }
            });
        }
        //        function fnGetExistingBankDetails() 
        //        {
        //         if($('#txtbankifsccode')[0].value==""){
        //                jAlert('Please enter bank ifsc code', 'Warning Message', function(r) {
        //                    $('#txtbankifsccode').focus();
        //                });
        //                return;
        //          }
        //     
        //            $.ajax({
        //                type: "POST",
        //                url: "BankMaster.aspx/GetExistingBankDetails",
        //                data: "{Bank_IFSC_Code:'" + $('#txtbankifsccode')[0].value + "'}",
        //                contentType: "application/json; charset=utf-8",
        //                dataType: "json",
        //                success: function(msg)
        //                {  
        //                    if (msg.d.length > 0) 
        //                    {
        //                    
        //                     $('#txtbankifsccode').autocomplete(
        //                        {
        //                         source: msg.d,
        //                         select: function(event, ui) 
        //                            {
        //                                var loc_array = ui.item.value.split('|');
        //                                $('#txtbankcode')[0].value = LTrim(RTrim(loc_array[0]));
        //                                  
        //                              $('#txtbankifsccode')[0].value = LTrim(RTrim(loc_array[1]));
        //                              $('#hiddenBankId')[0].value = LTrim(RTrim(loc_array[0]));
        //                           //   $("#txtbankifsccode")[0].value = LTrim(RTrim(loc_array[1]));

        //                              $('#txtbankname')[0].value = LTrim(RTrim(loc_array[2]));
        //                              var i = LTrim(RTrim(loc_array[3]));
        //                              if (i == "1" || i==1 || i=="saving") {
        //                                  $("#ddlaccounttype")[0].value = 1;
        //                              }
        //                              else if (i == "2" || i==2 || i=="current") {
        //                                $("#ddlaccounttype")[0].value = 2;
        //                              }
        //                              else {

        //                              }
        //                                
        //                              
        //                             // $('#ddlaccounttype :selected').text= LTrim(RTrim(loc_array[3]));
        //                              $('#txtaccountno')[0].value = LTrim(RTrim(loc_array[4]));        
        //                            $('#txtbranch')[0].value=  LTrim(RTrim(loc_array[5]));
        //                            $('#txtlocation')[0].value=  LTrim(RTrim(loc_array[6]));
        //                            $('#txtcontactno')[0].value =LTrim(RTrim(loc_array[7]));
        //                              $('#txtmobileno')[0].value= LTrim(RTrim(loc_array[8]));
        //                             $('#txtaddress')[0].value=  LTrim(RTrim(loc_array[9]));
        //                              if(LTrim(RTrim(loc_array[10]))==1)
        //                              {
        //                              $('#chkisselected')[0].checked=true;

        //                               }
        //                               else
        //                               {
        //                               $('#chkisselected')[0].checked=false;
        //                               }
        //                            return false;
        //                            }
        //                     });
        //                    
        //                      
        //                    }
        //                },
        //                error: function() {
        //                jAlert('Loading Error', 'Error Message', function(r) { $('#txtbankifsccode').focus(); }); 
        //                }
        //            });
        //        }
        //        function fnValidateBankContactNumOnAdditionOnUpdation() 
        //     {
        //         if ($('input[name=radiobutton]:checked').val() == "2") {
        //             fnValidateContactNumOnUpdation();
        //         }
        //         else 
        //         { 
        //          if ($('input[name=radiobutton]:checked').val() == "1") {
        //          fnValidateContactNumOnAddition();
        //         }
        //       }
        //       function fnValidateContactNumOnAddition(value) 
        //        {
        //            var contactNum = $('#txtcontactno')[0].value;
        //            if ($('#txtcontactno')[0].value.length >=8|| $('#txtcontactno')[0].value.length >=12) {
        //                jAlert('Please enter Contact No', 'Error Message', function(r) { });
        //            }
        //                $.ajax
        //                ({
        //                    type: "POST",
        //                    url: "BankMaster.aspx/ValidateContactNumOnAddition",
        //                    data: "{Contact_No:'" + contactNum + "',radiobtnval:" + $('input[name=radiobutton]:checked').val() + "}",
        //                    contentType: "application/json; charset=utf-8",
        //                    dataType: "json",
        //                    success: function(msg) {
        //                        if (msg.d != null || msg.d != "null") {
        //                            if (msg.d == 0) {
        //                                // if ($('input[name=radiobutton]:checked').val() == "1") {
        //                                jAlert('Contact Number Already Exists', 'Error Message', function(r) { });
        //                                $('#btnsubmit').prop('disabled', 'disabled');
        //                                //}
        //                            }
        //                            else {
        //                                $('#btnsubmit').prop('disabled', null);
        //                            }
        //                        }
        //                    },
        //                    error: function(msg) {
        //                        jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
        //                        });
        //                        return;
        //                    }
        //                });
        //            }
        //        }
        //        function fnValidateContactNumOnUpdation(value) 
        //        {
        //            var contactNum = $('#txtcontactno')[0].value;
        //            if ($('#txtcontactno')[0].value.length >=8|| $('#txtcontactno')[0].value.length >=12) {
        //                jAlert('Please enter contact number', 'Error Message', function(r) { });
        //            }
        //            else {
        //                var Bank_Id = 0;
        //                if ($('input[name=radiobutton]:checked').val() == "2") {
        //                    var Bank_Id = $('#hiddenBankId')[0].value;
        //                }
        //                $.ajax
        //                ({
        //                    type: "POST",
        //                    url: "BankMaster.aspx/ValidateContactNumOnUpdation",
        //                    data: "{Contact_No:'" + contactNum + "',BankId:" + $('#hiddenBankId')[0].value + ",radiobtnval:" + $('input[name=radiobutton]:checked').val() + "}",
        //                    contentType: "application/json; charset=utf-8",
        //                    dataType: "json",
        //                    success: function(msg) {
        //                        if (msg.d != null || msg.d != "null") {
        //                            if (msg.d == 0) {
        //                               // if ($('input[name=radiobutton]:checked').val() == "1") {
        //                                    jAlert('Contact Number Already Exists', 'Error Message', function(r) { });
        //                                    $('#btnsubmit').prop('disabled', 'disabled');
        //                                //}
        //                            }
        //                            else {
        //                                $('#btnsubmit').prop('disabled', null);
        //                            }
        //                        }
        //                    },
        //                    error: function(msg) {
        //                        jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
        //                        });
        //                        return;
        //                    }
        //                });
        //            }
        //        }
        function AssignvalueTextBoxes(item) {
            $('#hiddenBankId')[0].value = item.ID;
            $('#txtbankcode')[0].value = item.ID;
            $('#txtbankifsccode')[0].value = item.CompanyExpense_Name;
            $('#txtbankname')[0].value = item.Address;
            $('#ddlaccounttype')[0].value = item.FatherMobile;
            $('#txtaccountno')[0].value = item.Acadmicyear;
            $('#txtbranch')[0].value = item.DD;
            $('#txtlocation')[0].value = item.Email;
            $('#txtcontactno')[0].value = item.ServiceTax;
            $('#txtmobileno')[0].value = item.ContactNo;
            $('#txtaddress')[0].value = item.CompanyAddress;
            $('#chkisselected')[0].value = item.ISBN;
            if (item.ISBN == 1) {
                $('#chkisselected')[0].checked = true;
            }
            else {
                $('#chkisselected')[0].checked = false;
            }
        }
        function fnGetExistingBankDetails() {
            $('#autocompleteTable').show();
            //deleteRow('autocompleteTable');
            $.ajax({
                type: "POST",
                url: "BankMaster1.aspx/GetExistingBankDetailsForaddtable",

                data: "",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        $('#table1').hide();
                        $('#autocompleteTable').show();
                        addTableRow('#autocompleteTable', msg);
                    }
                    else
                        jAlert('Record not found', 'Information Message', function (r) { $('#txtbankifsccode').focus(); });
                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) { });
                }
            });
        }
        function Update(Bank_Id) {
            $.ajax({
                type: "POST",
                url: "BankMaster1.aspx/GetExistingBankDetails",
                data: "{Bank_Id:'" + Bank_Id + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        $('#table1').show();
                        $('#autocompleteTable').hide();
                        AssignvalueTextBoxes(msg.d[0]);
                    }
                    else
                        jAlert('Record not found', 'Information Message', function (r) {
                            $('#txtbankifsccode').focus();
                        });
                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) { $('#txtbankifsccode').focus(); });
                }
            });
        }

        function addTableRow(jQtable, msg) {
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
                            case 2:
                                if (msg.d[z].Isselected == true)
                                    tds += "<td style='width:30%;font-weight:bold; color:Navy' align='center'>";
                                else
                                    tds += "<td style='width:30%;' align='center' >";
                                tds += msg.d[z].CompanyExpense_Name;
                                tds += "</td>";
                                break;
                            case 3:
                                if (msg.d[z].Isselected == true)
                                    tds += "<td style='width:20%;font-weight:bold; color:Navy' align='center'>";
                                else
                                    tds += "<td style='width:20%; 'align='center' >";
                                tds += msg.d[z].Address;
                                tds += "</td>";
                                break;
                            case 4:
                                if (msg.d[z].Isselected == true)
                                    tds += "<td style='width:15%;font-weight:bold; color:Navy' align='center'>";
                                else
                                    tds += "<td style='width:15%;' align='center' >";
                                tds += msg.d[z].DD;
                                tds += "</td>";
                                break;
                            case 5:
                                if (msg.d[z].Isselected == true)
                                    tds += "<td style='width:15%;font-weight:bold; color:Navy' align='center'>";
                                else
                                    tds += "<td style='width:15%;' align='center' >";
                                tds += msg.d[z].CompanyAddress;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%; 'align='center' >";
                                var Access = '<%= Session["Access"] %>';
                                tds += "<a href='#' onclick='Update(" + msg.d[z].ID + ")' class='table-edit'></a>"
                                // tds += "<a href='#' onclick='update_company(abc)' class='table-edit'></a>";
                                //tds += "<a href='#' onclick='Update(" + msg.d[z].CompanyExpense_Name + ")' class='table-edit'></a>"
                                tds += "</td>";
                                break;
                            case 7:
                                if (msg.d[z].Isselected == true)
                                    tds += "<td style='width:15%;font-weight:bold; color:Navy' align='center'>";
                                else
                                    tds += "<td style='width:15%;' align='center' >";
                                if (msg.d[z].ISBN == "1")
                                    tds += "<p style='color:red'>In-Active</p>"
                                else
                                    tds += "<p style='color:green'>Active</p>"
                                tds += "</td>";
                                break;
                            //                            case 7:      
                            //                                if (msg.d[z].Isselected == true)      
                            //                                    tds += "<td style='width:20%;font-weight:bold; color:Navy' align='center'>";      
                            //                                else      
                            //                                    tds += "<td style='width:20%; 'align='center' >";      
                            //                                tds += msg.d[z].CollgCode;      
                            //                                tds += "</td>";      
                            //                                break;      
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
        function OnRadioClick(ratio) {

            //                if (ratio.value == "2") {
            //                    //fngetBatchCode($('#txtbatchno'));
            //                    if($('#txtbankifsccode')[0].value!=""){
            //                        if($('#txtbankifsccode')[0].value.length > 1){
            //                        //alert("a");
            //                            //fngetBank_IFSC_CodeOnKeyPress($('#txtbankifsccode'));
            //                        }
            //                    }
            //                }
            $('#hiddenBankId')[0].value = "";
            $('#table1 input:text').each(function (index) {
                var textbox = $(this)[0];
                textbox.value = "";

            });
            $('#table1 input:text').each(function (index) {
                var textbox = $(this)[0];
                textbox.value = "";

            });
            $('#table1').show();
            $('#autocompleteTable').hide();
            $('#btnsubmit').prop('disabled', null);
            if (ratio.value == "2") {
                $('#rbtexisting').attr('checked', 'checked');
                $('#rbtnew').prop('checked', null);

                $('#btnsubmit')[0].value = "UPDATE";
                fnGetExistingBankDetails("0");
            }
            else {
                $('#btnsubmit')[0].value = "SUBMIT";
                $('#rbtnew').attr('checked', 'checked');
                $('#rbtexisting').prop('checked', null);

            }
            //$('#txtCompanyExpenseCode')[0].value="";
            $('#hiddenBankId')[0].value = "";
            $('#txtbankcode')[0].value = "";
            $('#txtbankifsccode')[0].value = "";
            $('#txtbankname')[0].value = "";
            $('#ddlaccounttype')[0].value = "",
                 $('#txtaccountno')[0].value = "";
            $('#txtbranch')[0].value = "";
            $('#txtlocation')[0].value = "";
            $('#txtcontactno')[0].value = "";
            $('#txtmobileno')[0].value = "";
            $('#txtaddress')[0].value = "";
            $('#chkisselected')[0].value = "";
            $('#txtbankifsccode').focus();



        }
    
    </script>
    <input type="hidden" id="hiddenBankId" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Account >> Bank Master For Bill </span>
    <div class="LeftColumn">
    </div>
    <div class="RightColumn">
        <table class="data-table">
            <tr>
                <td align="center" class="pageheader" colspan="5" valign="middle">
                    <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
                        onclick="OnRadioClick(this);" />&nbsp;&nbsp;<span style=" font-family:Book Antiqua;">ADDITION</span>&nbsp&nbsp<input type="radio"
                            value="2" id="rbtexisting" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" />&nbsp;&nbsp; <span style=" font-family:Book Antiqua;">UPDATION</span>
                </td>
            </tr>
        </table>
        <table class="data-table" id="table1">
            <tr>
                <td colspan="2" class="pageheader">
                    Bank Details
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                     Code&nbsp;&nbsp;
                </td>
                <td style="width: 40%;">
                    <input id="txtbankcode" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        class="inputText" style="width: 30%;" value="00" readonly="readonly"/>
                        <%--<label id="Label6" style="color:Red" >*</label>--%>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                     Bank IFSC Code&nbsp;&nbsp;
                </td>
                <td style="width: 40%;">
                    <input id="txtbankifsccode" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        class="inputText" style="width: 50%; text-transform:capitalize;"/>
                        <label id="lblstar" style="color:Red" >*</label>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                    Bank Name&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtbankname" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        style="width: 90%; text-transform:capitalize;" />
                        <label id="Label1" style="color:Red" >*</label>
                </td>
            </tr>
             <tr>
                <td class="Label" align="right" style="width: 40%;">
                    Type of Account&nbsp;&nbsp;
                </td>
                <td>
                    <select id="ddlaccounttype" class="inputText" style="width:150px">
                        <option selected="selected" value="0">--Select--</option>
                        <option value="1">Saving</option>
                        <option value="2">Current</option>
                    </select>
                        <label id="Label6" style="color:Red" >*</label>
                </td>
            </tr>
             <tr>
                <td class="Label" align="right" style="width: 40%;">
                    Account No&nbsp;&nbsp;
                </td>
                <td>
                   <input id="txtaccountno" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        style="width: 50%;" onkeydown="fnNumericvalidation(this);"/>
                        <label id="Label7" style="color:Red" >*</label>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                     Branch&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtbranch" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        style="width: 50%; text-transform:capitalize;" />
                        <label id="Label2" style="color:Red" >*</label>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                     Location&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtlocation" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        style="width: 50%; text-transform:capitalize;" />
                        <label id="Label3" style="color:Red; ">*</label>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                     Landline No&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtcontactno" onfocus="DoFocus(this);" class="inputText" 
                        maxlength="11" style="width: 50%;" onkeydown="fnNumericvalidation(this);"/>
                        <%--<label id="Label4" style="color:Red; ">*</label>--%>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                     Mobile No&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtmobileno" onfocus="DoFocus(this);" class="inputText"
                        maxlength="10"  style="width: 50%;" onkeydown="fnNumericvalidation(this);"/>
                        <%--<label id="Label8" style="color:Red; ">*</label>--%>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                     Address&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtaddress" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        style="width: 95%; text-transform:capitalize;" />
                          <label id="Label5" style="color:Red; ">*</label>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Bank Cancellation &nbsp;&nbsp;
                </td>
                <td align="left">
                    <input type="checkbox" id="chkisselected" name="cancelbank" value="0" />
                </td>
            </tr>
            <%--</table>
            <table class="data-table">--%>
            <tr>
                <td align="center" colspan="4">
                    <input class="button" id="btnsubmit" value="SUBMIT" type="button" onclick="fninsertbankdetails();" />&nbsp&nbsp&nbsp&nbsp&nbsp
                    <input class="button" id="btnclear" value="CLEAR" type="button" onclick="OnRadioClick(rbtnew);" />&nbsp&nbsp&nbsp&nbsp&nbsp
                    <input class="button" id="btnexit" value="EXIT" type="button" onclick="window.location='Mastermenu.aspx'" />
                </td>
            </tr>
        </table>
         <table id="autocompleteTable" class="data-table" style="width: 100%; display: none;">
            <tr>
                <td style="width: 5%;" align="center">
                    Sr No
                </td>
                <td style="width: 5%;" align="center">
                    Code
                </td>
                <td style="width: 5%;" align="center">
                    IFSCCode
                </td>
                <td style="width: 30%;" align="center">
                    Bank Name
                </td>
                 <td style="width: 15%;" align="center">
                    Branch
                </td>
                <td style="width: 30%;" align="center">
                    Address
                </td>
                <td style="width: 10%;" align="center">
                    Update
                </td>
                <td style="width: 10%;" align="center">
                    Status
                    
                </td>
            </tr>
        </table>
     </div>

</asp:Content>



