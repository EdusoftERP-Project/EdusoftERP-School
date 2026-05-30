<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="ExpenditureMaster1.aspx.cs" Inherits="Master_ExpenditureMaster" Title="SHRI G P M DEGREE COLLEGE" %>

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
    $(document).ready(function() {
     $('#txtexpenditurename').focus();
            $('#txtexpenditurename').bind('keydown', function(e) {
              if($('input[name=radiobutton]:checked').val()=="2"){
                       if($('#txtexpenditurename')[0].value!=""){
                                          
                           fnGetExistingExpenditureDetails();
                      
                    }
                }
            });
    
    });
    function fninsertexpendituredetails() {
    var chk=0;
     if($('#chkisselected')[0].checked==true)
     {
        chk=1;
     }
     else
     {
        chk=0;
     }
            if ($('#txtexpenditurename')[0].value == "") {
                jAlert('Please enter expenditure name', 'Warning Message', function(r) {
                    $('#txtexpenditurename').focus();
                });
                return;
            }
            
            
            var ListDetails = [
            //$('#txtcompanyexpensecode')[0].value,
               $('#txtexpenditurename')[0].value,
               chk,
               $('input[name=radiobutton]:checked').val(),
               $('#hiddenExpenditureCode')[0].value
               ];
            var jsonText = JSON.stringify({ ilist: ListDetails });
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "ExpenditureMaster.aspx/InsertupdateExpenditureDetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg.d != "") {
                        if (msg.d != "Error") {
                            switch (msg.d) {
                                case "150":
                                    jAlert('Expenditure details already exists.', 'Information Message', function(r) {
                                    });
                                    break;
                                case "100":
                                    jAlert('Expenditure details inserted.', 'Information Message', function(r) {
                                        $('#btnsubmit').prop('disabled', 'disabled');
                                    });
                                    break;
                                case "50":
                                    jAlert('Expenditure details updated.', 'Information Message', function(r) {
                                    });
                                    break;
                                default:
                                    jAlert('Expenditure details not updated.', 'Information Message', function(r) {
                                    });
                                    break;
                            }
                        }
                        else {
                            jAlert('Error occured while inserting expenditure details', 'Error Message', function(r) {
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
            $('#btnsubmit').prop('disabled', 'disabled');
        }
        function fngetExpenditureName(control) {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetExpenditure_NamewithDetails",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                   $(control).autocomplete({ source: msg.d,
                    select: function(event, ui) {
                            var loc_array = ui.item.value.split('|');
                            $(control)[0].value = LTrim(RTrim(loc_array[1]));
                              $("#txtexpenditurecode")[0].value = LTrim(RTrim(loc_array[0]));                            
                            return false;
                        }
                     });
                },
                error: function(msg) {
                    jAlert('Error Description:'+msg.d, 'Error Message', function(r) {control.focus();
                    });
                    return;
                }
            });
        }
        function fnGetExistingExpenditureDetails() {
         if($('#txtexpenditurename')[0].value==""){
                jAlert('Please enter expenditure name', 'Warning Message', function(r) {
                    $('#txtexpenditurename').focus();
                });
                return;
          }
     
            $.ajax({
                type: "POST",
                url: "ExpenditureMaster.aspx/GetExistingExpenditureDetails",
                data: "{Expenditure_Name:'" + $('#txtexpenditurename')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg)
                {  
                    if (msg.d.length > 0) 
                    {
                    
                     $('#txtexpenditurename').autocomplete(
                        {
                         source: msg.d,
                         select: function(event, ui) 
                            {
                            var loc_array = ui.item.value.split('|');
                             $("#txtexpenditurecode")[0].value = LTrim(RTrim(loc_array[0])); 
                            $('#hiddenExpenditureCode')[0].value = LTrim(RTrim(loc_array[0]));
                            $('#txtexpenditurename')[0].value=  LTrim(RTrim(loc_array[1]));          
                             
                              if(LTrim(RTrim(loc_array[2]))==1)
                              {
                              $('#chkisselected')[0].checked=true;

                               }
                               else
                               {
                               $('#chkisselected')[0].checked=false;
                               }
                            return false;
                            }
                     });
                    
                      
                    }
                },
                error: function() {
                jAlert('Loading Error', 'Error Message', function(r) { $('#txtname').focus(); }); 
                }
            });
        }
        function AssignvalueTextBoxes(item) {
               $('#hiddenExpenditureCode')[0].value=item.Expenditure_Code;
               $('#txtexpenditurename')[0].value=item.Expenditure_Name;
               $('#chkisselected')[0].value=item.Is_Cancel_Expenditure;
        }
        function OnRadioClick(ratio) {

                if (ratio.value == "2") {
                    //fngetBatchCode($('#txtbatchno'));
                    if($('#txtexpenditurename')[0].value!=""){
                        if($('#txtexpenditurename')[0].value.length > 1){
                            //fngetExpenditure_NameOnKeyPress($('#txtexpenditurename'));
                        }
                    }
                }
                $('#hiddenExpenditureCode')[0].value="";             
                $('#btnsubmit').prop('disabled',null);            
                if (ratio.value == "2") {
                    $('#rbtexisting').attr('checked','checked');
                    $('#rbtnew').prop('checked',null);
                    
                    $('#btnsubmit')[0].value="UPDATE";
                }
                else{
                    $('#btnsubmit')[0].value="SUBMIT";
                    $('#rbtnew').attr('checked','checked');
                    $('#rbtexisting').prop('checked',null);
                    
                }
                 //$('#txtCompanyExpenseCode')[0].value="";
                $('#hiddenExpenditureCode')[0].value = "";
                $('#txtexpenditurecode')[0].value = "";
                 $('#txtexpenditurename')[0].value="";
                 $('#chkisselected')[0].value="";
                  $('#txtexpenditurename').focus();
                
              
               
        }
    
    </script>
    <input type="hidden" id="hiddenExpenditureCode" enableviewstate="true" />
    <div id="breadcrumb">
        <ul class="crumbs">
            <li class="first"><a href="#" style="z-index: 9;"><span></span>MASTER</a></li>
            <li><a href="#" style="z-index: 8;">EXPENDITURE MASTER</a></li>
            <li><a href="#" style="z-index: 7;">*</a></li>
        </ul>
    </div>
    <div class="LeftColumn">
    </div>
    <div class="RightColumn">
        <table class="data-table">
            <tr>
                <td align="center" class="pageheader" colspan="5" valign="middle">
                    <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
                        onclick="OnRadioClick(this);" />&nbsp;&nbsp;ADDITION&nbsp&nbsp<input type="radio"
                            value="2" id="rbtexisting" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" />&nbsp;&nbsp;UPDATION
                </td>
            </tr>
        </table>
        <table class="data-table" id="table1">
            <tr>
                <td colspan="2" class="pageheader">
                    Expenditure Details
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                      Code&nbsp;&nbsp;
                </td>
                <td style="width: 40%;">
                    <input id="txtexpenditurecode" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        class="inputText" style="width: 20%;" value="00" readonly="readonly" />
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                     Name&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtexpenditurename" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        style="width: 70%; text-transform:capitalize;" />
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Is Cancel Expenditure &nbsp;&nbsp;
                </td>
                <td align="left">
                    <input type="checkbox" id="chkisselected" name="cancelexpenditure" value="0" />
                </td>
            </tr>
            </table>
            <table class="data-table">
            <tr>
                <td align="center">
                    <input class="button" id="btnsubmit" value="SUBMIT" type="button" onclick="fninsertexpendituredetails();" />&nbsp&nbsp&nbsp&nbsp&nbsp
                    <input class="button" id="btnclear" value="CLEAR" type="button" onclick="OnRadioClick(rbtnew);" />&nbsp&nbsp&nbsp&nbsp&nbsp
                    <input class="button" id="btnexit" value="EXIT" type="button" onclick="window.location='Mastermenu.aspx'" />
                </td>
            </tr>
        </table>
     </div>
</asp:Content>

