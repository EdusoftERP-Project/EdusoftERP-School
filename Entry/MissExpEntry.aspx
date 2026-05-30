<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="MissExpEntry.aspx.cs" Inherits="Entry_MissExpEntry"  %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
<script type="text/javascript" language="javascript">
        $(document).ready(function() 
        {        
           onclickMenu(1);
           var array;
            array = new Array("A", "B", "C", "D");
            autocomplete($('#txtdivision'), array);            
            $('#txtapplicant').focus();
            $('#txtdate')[0].innerHTML =  fngetTodaysDate();
            $('#txtapplicant').bind('keyup', function(e) 
            {
                if($('#txtapplicant')[0].value != "")
                {
                   if($('#txtapplicant')[0].value.length >=1 )
                   {
                        fngetStudentCode($('#txtapplicant'));
                    }    
                }
            });
            
            $('#txtbatchcode').bind('keyup', function(e)
            {
                if($('#txtbatchcode')[0].value!="")
                {
                   if($('#txtbatchcode')[0].value.length  >=1 )
                   {
                        fngetBatchCode($('#txtbatchcode'));
                    }    
                }
            });
            
            $("#txtchequedate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });

            $("#txtchequedate").blur(function()
            {
                return validateDate($("#txtchequedate")[0].value, $("#txtchequedate"));
            });
            $("#txtduedate").blur(function() 
            {
                return validateDate($("#txtduedate")[0].value, $("#txtduedate"));
            });

            $('#txtreceiptno').bind('keydown', function(e)
            {
                var key = e.which;
                if (key == 13) 
                {
                    e.preventDefault();
                    if ($('#txtreceiptno')[0].value == "") 
                    {
                        jAlert('Please enter value', 'Information Message', function(r) 
                        {
                            $('#txtreceiptno').focus();
                        });
                        return;
                    }
                    else 
                    {
                        fnGetExistingReceiptDetails();
                    }
                }
            });
            
            $('#txtapplicant').bind('keydown', function(e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtapplicant')[0].value != "" && $('#txtapplicant')[0].value.toLowerCase() != "new") {
                         fngetdataOnStudentCodeEnter($('#txtapplicant'));
                    }
                    else{
                        if($('#txtapplicant')[0].value.toLowerCase() == "new"){
                                $('#tdnewdetails').show();
                                $('#trbatch').hide(); 
                                $('#trgr').hide(); 
                                $('#trrn').hide();
                                
                                $('#txtsurname').prop("disabled", null);
                                $('#txtfathername').prop("disabled", null);
                                $('#txtname').prop("disabled", null);
                                $('#txtsurname').addClass('inputText');
                                $('#txtfathername').addClass('inputText');
                                $('#txtname').addClass('inputText');
                                $('#txtsurname').css("background-color", "#FFFFFF");
                                $('#txtfathername').css("background-color", "#FFFFFF");
                                $('#txtname').css("background-color", "#FFFFFF");
                                $('#txtsurname').focus();
                        }            
                    }
                }
            });

            $('#txtreceiptno').bind('keyup', function(e)
            {
                if($('#txtreceiptno')[0].value!=""){
                   if($('#txtreceiptno')[0].value.length  >=1 )
                   {
                        fngetReceiptNo($('#txtreceiptno'));
                   }    
                }
            });            
        });
         function fngetReceiptNo(control) 
         {
            $.ajax
            ({
                type: "POST",
                url: "../MasterPage/Default.aspx/Getstudentforreceiptdetails",
                data: "{isCondition:4,surname:'"+$(control)[0].value+"'}",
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

                            $(control)[0].value = LTrim(RTrim(loc_array[0]));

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
        function validateDate(FromDate, FieldName) {
            if (FromDate != "") {
                var filter = new RegExp("(0[123456789]|10|11|12|13|14|15|16|17|18|19|20|21|22|23|24|25|26|27|28|29|30|31)([/])(0[123456789]|10|11|12)([/])([1-2][0-9][0-9][0-9])");
                if (filter.test(FromDate)) {
                }
                else {
                    jAlert('Please Enter valid date', 'Enter Valid Date', function(r) {
                        $(FieldName)[0].value = "";
                        $(FieldName).focus();
                    });
                }
            }
        }
       function fngetdataOnStudentCodeEnter() 
       {
            $.ajax({
                type: "POST",
                data: "{student:'" + $('#txtapplicant')[0].value + "'}",
                url: "MissExpEntry.aspx/GetdetailsOnStudentEnter",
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
                                $('#hiddenClass')[0].value= msg.d[0].Class;
                                $('#txtbatchno')[0].value=msg.d[0].BatchCode;
                                $('#hiddenBatchID')[0].value=msg.d[0].BatchID;
                                fnGetClass($('#hiddenClass')[0].value);
                                $('#txtdivision')[0].value=msg.d[0].Division;
                                $('#txtbatchfor')[0].innerHTML=msg.d[0].BatchFor;
                                $('#txtrollnumber')[0].value=msg.d[0].RollNumber;                               
                                fnAdditionalFeeType(0);
                            }
                        }
                    }
                 },
                 error:function(msg)
                 {
                 }
              });
         }
        function fngetStudentCode(control) {
        
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetStudentCode_Newwithstudencode",
                data: "{isCondition:10,surname:'"+$(control)[0].value+"'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    $(control).autocomplete
                    ({
                        source: msg.d,
                        select: function(event, ui) {
                            var loc_array = ui.item.value.split('|');

                            $(control)[0].value = LTrim(RTrim(loc_array[5]));

                            fngetdataOnStudentCodeEnter();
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

        function fnGetExistingReceiptDetails() {
            var loc_array =$('#txtreceiptno')[0].value.split('|');
             $('#txtreceiptno')[0].value=loc_array[0];
            $.ajax({
                type: "POST",
                url: "MissExpEntry.aspx/GetExistingFeeEntryDetails",
                data: "{ReceiptNumber:'" + $('#txtreceiptno')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg.d.length > 0) {
                        $('#hiddenBatchID')[0].value = msg.d[0].ID;
                        AssignvalueTextBoxesReceiptDetails(msg.d[0]);
                    }
                    else {
                        jAlert('Record not found', 'Information Message', function(r) {
                            $('#txtreceiptno').focus();
                        });
                    }
                },
                error: function(msg) {
                    jAlert('Loading Error' + msg.d, 'Error Message', function(r) {
                        $('#txtreceiptno').focus();
                    });
                    return;
                }
            });
        }

        function AssignvalueTextBoxesReceiptDetails(item) {
            $('#txtdate')[0].innerHTML = item.CreatedDate;
            $('#txtbatchno')[0].innerHTML = item.BatchCode;

            $('#txtbatchfor')[0].innerHTML = item.BatchFor;
            $('#txtrollnumber')[0].innerHTML = item.RollNumber;
            $('#txtapplicant')[0].value = item.Applicant;
            $('#txtsurname')[0].value = item.SurName;
            $('#txtname')[0].value = item.Name;
            $('#txtfathername')[0].value = item.FatherName;
            $('#hiddenBatchID')[0].value = item.ID;
            $('#txtgrnumber')[0].innerHTML = item.GRNumber;
            $('#txtfeepaid')[0].value = item.PaidFee;
            $('#hiddenAmount')[0].value = item.PaidFee;
            $('#txtchequeno')[0].value = item.ChequeNo;
            $('#txtchequedate')[0].value = item.ChequeDate;
            $('#txtbankname')[0].value = item.BankName;
            $('#txtbranch')[0].value = item.BranchName;
            $('#txtparticulars')[0].value = item.Particulars;
            $('#hiddenDate')[0].value = item.Date;
            $('#hiddenClass')[0].value= msg.d[0].Class;
            fnGetClass($('#hiddenClass')[0].value);
            $('#txtdivision')[0].value=msg.d[0].Division;
            fnAdditionalFeeType(msg.d[0].NO);
            $('#ddlclass').attr('disabled','disabled');
            $('#txtdivision').attr('disabled','disabled');
            if($('#txtapplicant')[0].value.toLowerCase() == "new"){
                    $('#tdnewdetails').show();
                    $('#trbatch').hide(); 
                    $('#trgr').hide(); 
                    $('#trrn').hide();
                    $('#txtbatchcode')[0].value = item.BatchCode;
                    $('#tdbatchfor')[0].innerHTML = item.BatchFor;
                    $('#txtsurname').prop("disabled", null);
                    $('#txtfathername').prop("disabled", null);
                    $('#txtname').prop("disabled", null);
                    $('#txtsurname').addClass('inputText');
                    $('#txtfathername').addClass('inputText');
                    $('#txtname').addClass('inputText');
                    $('#txtsurname').css("background-color", "#FFFFFF");
                    $('#txtfathername').css("background-color", "#FFFFFF");
                    $('#txtname').css("background-color", "#FFFFFF");
                    $('#ddlclass').prop('disabled',null);
                    $('#txtdivision').prop('disabled',null);
            } 
            $('#txtfeepaid').focus();           
        }

        function OnRadioClick(ratio) {
            $('#table1 input:text,textarea').each(function(index) {
                var textbox = $(this)[0];

                textbox.value = "";

            });

            $('#txtbatchno')[0].innerHTML = "";
            $('#txtgrnumber')[0].innerHTML = "";
            $('#txtbatchfor')[0].innerHTML = "";
            $('#txtrollnumber')[0].innerHTML = "";
            $('#hiddenAmount')[0].value = "";
            $('#hiddenDate')[0].value = "";
            $('#hiddenBatchID')[0].value="";
            $('#btnsubmit').prop('disabled', null);
            $('#btnview').attr('disabled','disabled');
            $('#ddlclass').val("0");
            $('#tdnewdetails').hide();
            $('#trbatch').hide(); 
            $('#trgr').hide(); 
            $('#trrn').hide();
            $('#ddlclass').attr('disabled','disabled');
            $('#txtdivision').attr('disabled','disabled');
            $('#txtsurname').addClass('inputText');
            $('#txtfathername').addClass('inputText');
            $('#txtname').addClass('inputText');
            $('#txtsurname').css("background-color", "#FFFFCC");
            $('#txtfathername').css("background-color", "#FFFFCC");
            $('#txtname').css("background-color", "#FFFFCC");
            $('#txtsurname').prop("disabled", "disabled");
            $('#txtfathername').prop("disabled", "disabled");
            $('#txtname').prop("disabled", "disabled");
                        
            if (ratio.value == "2") {
                $('#txtreceiptno').prop('readonly', null);
                $('#rbtexisting').attr('checked', 'checked');
                $('#rbtnew').prop('checked', null);

                $('#btnsubmit')[0].value = "Update";
                $('#txtreceiptno').focus();
            }
            else {
                $('#btnsubmit')[0].value = "Submit";
                $('#txtreceiptno')[0].value = '000';
                $('#txtreceiptno').attr('readonly', 'readonly');
                $('#rbtnew').attr('checked', 'checked');
                $('#rbtexisting').prop('checked', null);

                $('#txtdate')[0].innerHTML = fngetTodaysDate();
                $('#txtapplicant').focus();
            }
        }
        function onBlurvalidation(obj) {
         obj.className = 'normalfld';
          if(obj.value==""){
              if(obj.id=="txtfeepaid"){
                  jAlert('Please enter paid fee.', 'Information Message', function(r) {
                        $('#txtfeepaid').focus();
                  });
                  return
              }   
          }
        }
        function fninsertFormFEE() {
            if ($('#txtapplicant')[0].value == "") {
                jAlert('Please enter student code or new', 'Information Message', function(r) {
                    $('#txtapplicant').focus();
                });
                return;
            }
            if ($('#txtapplicant')[0].value.toLowerCase() == "new") {
                if ($('#txtbatchcode')[0].value == "") {
                    jAlert('Please enter batchcode', 'Information Message', function(r) {
                        $('#txtbatchcode').focus();
                    });
                    return;
                }    
            }
            if ($('#txtfeepaid')[0].value == "" && $('#txtfeepaid')[0].value == "0.00") {
                jAlert('Please enter paid fee.', 'Information Message', function(r) {
                    $('#txtfeepaid').focus();
                });
                return;
            }
            if($('#txtparticulars')[0].value==""){
                jAlert('Please enter particulars.', 'Information Message', function(r) {
                    $('#txtparticulars').focus();
                });
                return;
            }
            $('#btnsubmit').attr('disabled', 'disabled');
            var ListDetails = [
               $('#txtapplicant')[0].value,
               $('#txtapplicant')[0].value=="new"?"":$('#txtgrnumber')[0].innerHTML,
               $('#hiddenBatchID')[0].value,
               $('#txtapplicant')[0].value=="new"?0:$('#txtrollnumber')[0].innerHTML,
               $('#txtfeepaid')[0].value,
               $('#txtparticulars')[0].value,
               4,
               $('#txtchequedate')[0].value,
               $('#txtchequeno')[0].value,
               $('#txtbankname')[0].value,
               $('#txtbranch')[0].value,
               $('#txtreceiptno')[0].value,
               $('input[name=name="Chknewupdate"]:checked').val(),
               $('#hiddenAmount')[0].value,
               $('#hiddenDate')[0].value,
               $('#txtsurname')[0].value,
               $('#txtname')[0].value,
               $('#txtfathername')[0].value,
               $('#ddlclass option:selected').val(),
               $('#txtdivision')[0].value,
               $('#ddladditional option:selected').val()
               
               ];

            var jsonText = JSON.stringify({ ilist: ListDetails });

            //call ajax methode tom update
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "MissExpEntry.aspx/InsertupdateExamFee",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg.d != "") {
                        if (msg.d != "Error") {
                            if (msg.d != "null" && msg.d != null) {
                                if (msg.d == "-2") {
                                    jAlert('Form number already exists.', 'Information Message', function(r) {
                                        $('#btnsubmit').prop('disabled', null);
                                        $('#txtformnumber').focus();
                                    });
                                }
                                else {
                                    switch ($('input[name=Chknewupdate]:checked').val()) {
                                        case "1":
                                            jAlert('Miscellaneous fee inserted. Receipt Number:' + msg.d, 'Information Message', function(r) {
                                                //ClearForm();
                                                $('#txtreceiptno')[0].value = msg.d;
                                                 $('#btnview').prop('disabled',null);
                                            });
                                            break;
                                        case "2":
                                            jAlert('Miscellaneous fee updated.', 'Information Message', function(r) {
                                                 $('#btnview').prop('disabled',null);
                                            });
                                            break;
                                        default:
                                            jAlert('Miscellaneous fee  not updated.', 'Information Message', function(r) {

                                            });
                                            break;
                                    }
                                }
                            }
                            else {

                                jAlert('Error occured, please restart the application.', 'Error Message', function(r) {
                                    $('#txtapplicant').focus();
                                });
                                return;

                            }
                        }
                        else {
                            jAlert('Error occured while inserting Admission fee  details', 'Error Message', function(r) {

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
        function ShowmodaldialogueBox() {
          //window.open('../Entry/ReceiptViewer.aspx?FileName=misfeereceipt.txt', null, 'status:no;dialogWidth:450px;dialogHeight:380px;dialogHide:true;help:no;scroll:no');
          $.ajax({
                type: "POST",
                url: "MissExpEntry.aspx/ViewFile",
                data:"{ReceiptNo:'"+$('#txtreceiptno')[0].value+"'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function() {
                    window.open('../Entry/ReceiptViewer.aspx?FileName=misfeereceipt.txt', null, 'status:no;dialogWidth:470px;dialogHeight:500px;dialogHide:true;help:no;scroll:no');
                },
                error: function() {
                   // alert(msg.d);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }  
 
        function fngetBatchCode(control) {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetBatchCodeOnKeyEnter",
                data: "{BatchCode:'"+$(control)[0].value+"'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    $(control).autocomplete({ source: msg.d,
                        select: function(event, ui) {
                            var loc_array = ui.item.value.split('|');
                           // alert(loc_array[7]);
                            $(control)[0].value = LTrim(RTrim(loc_array[0]));
                            $('#tdbatchfor')[0].innerHTML = LTrim(RTrim(loc_array[1]));
                            $('#hiddenBatchID')[0].value = LTrim(RTrim(loc_array[7]));
                            fnGetClass();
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
        
        function fnGetClass(selectedval) {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetClass",
                data: "{BatchID:'" +$('#hiddenBatchID')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg.d.length > 0) {
                        $('#ddlclass').get(0).options.length=0
                        $('#ddlclass').get(0).options[0] = new Option("Select", "0");
                        $.each(msg.d, function(index, item) {
                            $('#ddlclass').get(0).options[$('#ddlclass').get(0).options.length] = new Option(item.strClass, item.Class);
                        });
                        
                        $('#ddlclass').val(parseInt(selectedval));
                                
                        //$('#txtdivision').focus();
                    }
                    else {
                        jAlert('Please create class master', 'Information Message', function(r) {
                            $('#ddlclass').focus();
                        });
                    }
                },
                error: function(msg) {
                    jAlert('Loading Error' + msg.d, 'Error Message', function(r) {
                        $('#ddlclass').focus();
                    });
                    return;
                }
            });
        }    
        function fnAdditionalFeeType(selectedval) {
            $.ajax({
                type: "POST",
                url: "MissExpEntry.aspx/GetAdditionalFeesType",
                data:"{BatchID:'"+$('#hiddenBatchID')[0].value+"',Class_ID:'"+$('#hiddenClass')[0].value+"'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg.d.length > 0) {
                        $('#ddladditional').get(0).options.length=0
                        $('#ddladditional').get(0).options[0] = new Option("Select", "0");
                        $.each(msg.d, function(index, item) {
                            $('#ddladditional').get(0).options[$('#ddladditional').get(0).options.length] = new Option(item.Remark1, item.ID);
                        });
                        $('#ddladditional').bind("change",function(){
                            fnGetAdditionalFees($(this).val());
                        });
                        $('#ddladditional').val(parseInt(selectedval));
                    }
                    else {
                        jAlert('Please create class master', 'Information Message', function(r) {
                            $('#ddladditional').focus();
                        });
                    }
                },
                error: function(msg) {
                    jAlert('Loading Error' + msg.d, 'Error Message', function(r) {
                        $('#ddladditional').focus();
                    });
                    return;
                }
            });
        }  
        
        function fnGetAdditionalFees(Id){
            $.ajax({
                type: "POST",
                url: "MissExpEntry.aspx/GetAdditionalFeesType",
                data:"{ID:'"+Id+"'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                async:false,
                success: function(msg) {
                    $('#txtfeepaid')[0].value=msd.d;
                },
                error:function(){
                }
             });    
        }                      
    </script>

    <input type="hidden" id="hiddenClass" enableviewstate="true" />
    <input type="hidden" id="hiddenDate" enableviewstate="true" />
    <input type="hidden" id="hiddenAmount" enableviewstate="true" />
    <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: small;" id="SpanTitle">
      Entry >> Miscellaneous Receipt Entry</span>
    <div class="header">
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
            name="Chknewupdate" />&nbsp;&nbsp;ADDITION<input type="radio" value="2" id="rbtexisting"
                class="inputRadio" onclick="OnRadioClick(this);" name="Chknewupdate" />&nbsp;&nbsp;UPDATION
    </div>
    <div class="form">
        <table width="100%" id="table1">
            <tr>
                <td class="Label" align="right">
                    Date&nbsp;&nbsp;
                </td>
                <td class="Label" id="txtdate" style="height: 25px;">
                </td>
                <td align="left" colspan="3" rowspan="2">
                    <table>
                        <tr>
                            <td class="summary-sky-color">
                                Enter student code for existing student details applicant textbox.
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td align="right" class="Label">
                    Receipt No&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtreceiptno" onfocus="DoFocus(this);" onblur="onBlurvalidation(this);"
                        class="inputText" readonly="readonly" value="000" />
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Student Code&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtapplicant" onfocus="DoFocus(this);" onblur="onBlurvalidation(this);"
                        class="inputText" />
                </td>
                <td>
                    <input id="txtsurname" onfocus="DoFocus(this);" onblur="DoBlur(this);" disabled="disabled"
                        style="width: 200px; background-color: #FFFFCC;" />
                </td>
                <td>
                    <input id="txtname" onfocus="DoFocus(this);" onblur="DoBlur(this);" disabled="disabled"
                        style="width: 200px; background-color: #FFFFCC;" />
                </td>
                <td>
                    <input id="txtfathername" onfocus="DoFocus(this);" onblur="DoBlur(this);" disabled="disabled"
                        style="width: 200px; background-color: #FFFFCC;" />
                </td>
            </tr>
            <tr>
                <td>
                </td>
                <td>
                </td>
                <td align="center">
                    SurName&nbsp;&nbsp;
                </td>
                <td align="center">
                    Student Name&nbsp;&nbsp;
                </td>
                <td align="center">
                    Father Name&nbsp;&nbsp;
                </td>
            </tr>
            <tr id="trbatch" style="display: none;">
                <td class="Label" align="right">
                    Section Code&nbsp;&nbsp;
                </td>
                <td id="txtbatchno" class="Label">
                </td>
                <td class="Label" id="txtbatchfor">
                </td>
            </tr>
            <tr style="display: none;" id="tdnewdetails">
                <td class="Label" align="right">
                    Section Code&nbsp;&nbsp;
                </td>
                <td class="Label">
                    <input id="txtbatchcode" onfocus="DoFocus(this);" class="inputText" />
                </td>
                <td class="Label" id="tdbatchfor">
                </td>
            </tr>
            <tr id="trstd" style="display: none;">
                <td class="Label" align="right">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                    <select id="ddlclass" style="width: 130px;" disabled="disabled">
                        <option>Select</option>
                    </select>
                </td>
            </tr>
            <tr id="trdivision" style="display: none;">
                <td class="Label" align="right">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                    <input id="txtdivision" onfocus="DoFocus(this);" class="inputText" maxlength="1"
                        disabled="disabled" />
                </td>
            </tr>
            <tr id="trgr" style="display: none;">
                <td class="Label" align="right">
                    GR No&nbsp;&nbsp;
                </td>
                <td id="txtgrnumber" class="Label">
                </td>
            </tr>
            <tr id="trrn" style="display: none;">
                <td class="Label" align="right">
                    Roll No&nbsp;&nbsp;
                </td>
                <td id="txtrollnumber" class="Label">
                </td>
            </tr>
            <tr>
                <td colspan="5" style="height: 20px;">
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Particulars&nbsp;&nbsp;
                </td>
                <td colspan="3">
                    <select id="ddladditional" style="width: 150px;">
                        <option value="1">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Amount Received&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtfeepaid" onfocus="DoFocus(this);" class="inputText" onkeydown="fnNumericvalidation(this);"
                        disabled="disabled" />
                </td>
            </tr>
            <tr>
                <td colspan="5" style="height: 20px;">
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Cheque / DD No&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtchequeno" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        onkeydown="fnNumericvalidation(this);" maxlength="6" />
                </td>
                <td class="Label" align="right">
                    <table>
                        <tr>
                            <td class="Label" align="right">
                                Date&nbsp;&nbsp;
                            </td>
                            <td>
                                <input id="txtchequedate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" />
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Bank Name&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtbankname" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" />
                </td>
                <td class="Label" align="right">
                    <table>
                        <tr>
                            <td class="Label" align="right">
                                Branch&nbsp;&nbsp;
                            </td>
                            <td>
                                <input id="txtbranch" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" />
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td colspan="5" style="height: 30px;">
                </td>
            </tr>
            <tr>
                <td>
                </td>
                <td colspan="4" align="left">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fninsertFormFEE();" />
                    <input class="button" id="btnview" value="Display & Print" type="button" onclick="ShowmodaldialogueBox();"
                        disabled="disabled" style="width: 130px;" />
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="OnRadioClick(rbtnew);" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='entrymenu.aspx'" />
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
