<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="StudentBatchTransfer.aspx.cs" Inherits="Entry_StudentBatchTransfer" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">


<%--=======================================================================JavaScript====================================================================================--%>

    <script type="text/javascript" language="javascript">

        $(document).ready(function () {
            fngetbatchcode(1);
            
            $('#ddlbatch').bind('change', function () {
                if ($(this).val() != "0") {
                    debugger;
                    getBatches1();
                    
                }
            });
            $('#txtdate')[0].value = fngetDate();
            $("#txtdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtdate").click(function () {
                return validateDate($("#txtdate")[0].value, "#txtdate");
            });
            $("#txtdate").blur(function () {
                if ($("#txtdate")[0].value != "")
                    return validateDate($("#txtdate")[0].value, "#txtdate");
                else
                    $("#txtdate").focus();
            });
       
//            $('#txtapplicant').bind('keydown', function (e) {
//                if ($('#txtapplicant')[0].value != "") {

//                    fngetStudentCode($('#txtapplicant'));
//                }
//            });

  $('#txtapplicant').bind('keyup', function (e) {
  debugger;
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
            $('#txtapplicant').bind('keydown', function (e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtapplicant')[0].value == "") {
                        jAlert('Please student code', 'Information Message', function (r) {
                            $('#txtapplicant').focus();
                        });
                        return;
                    }
                    else
                        fngetdataOnStudentCodeEnter();                    
                }
            });
                function fnGetStudentRef() {
                    debugger;
               
                    $.ajax({
                        type: "POST",
                        url: "StudentBatchTransfer.aspx/GetStudentCodeFromRef",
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


            $('#txtapplicant').focus();
        });


       
        function fngetStudentCode(control) {
        debugger;
            $.ajax({
                type: "POST",
                url: "StudentBatchTransfer.aspx/GetStudentCode_Newwithstudencode",
                data: "{isCondition:24,surname:'" + $(control)[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $(control).autocomplete
				({
				    source: msg.d,
				    select: function (event, ui) {
				        var loc_array = ui.item.value.split('|');
				        $(control)[0].value = LTrim(RTrim(loc_array[5]));
				        fngetdataOnStudentCodeEnter();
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
      
        
        function fngetdataOnStudentCodeEnter() {
            $.ajax({
                type: "POST",
                data: "{Applicant:'" + $('#txtapplicant')[0].value + "',Radio:'" + $('input[name="Chknewupdate"]:checked').val() + "'}",
                url: "StudentBatchTransfer.aspx/GetdetailsOnStudentEnter",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                $('#txtsurname')[0].value = msg.d[0].SurName;
                                $('#txtname')[0].value = msg.d[0].Name;
                                $('#txtfathername')[0].value = msg.d[0].FatherName;
                                $('#txtbatchcode')[0].value = msg.d[0].strClass;
                                $('#txtbatchno')[0].value = msg.d[0].BatchCode;
                                $('#ddldivision1').children('option').remove();
                                $("#ddldivision1").append("<option>" + (msg.d[0].Division) + "</option>");
                                $("#ddldivision1").attr('disabled', 'disabled');
                                $('#txtrollnumber')[0].value = msg.d[0].RollNumber;

                                $('#oldtotal')[0].value = msg.d[0].Father_Email_Address;
                                $('#oldnetfee')[0].value = msg.d[0].Education;
                                $('#oldpaid')[0].value = msg.d[0].Mother_Email_Address;
                                $('#oldbal')[0].value = msg.d[0].Email;
                                $('#txtexistingrefund')[0].value = msg.d[0].RefundFee;

                                getBatches1();
                            }
                        }
                    }
                },
                error: function (msg) {
                }
            });
        }

        function getBatches(){
        debugger;
           $.ajax({
                type: "POST",
                data: "{Section:'" + $('#txtbatchno')[0].value + "'}",
                url: "StudentBatchTransfer.aspx/GetBatches",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if(msg.d.length > 0)
                    {
                    for (var i = 0; i < msg.d.length; i++)
                        {
                         $("#ddlclassnew").append("<option value='" + (msg.d[i].SurName) + "'>" + (msg.d[i].SurName) + "</option>");
                        }
                    }
                },
                error:function(msg){
                 jAlert('Error Occured', 'Error Message', function (r) {
                    });
                   
                }
                });
        }
        function getBatches1() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{Section:'" + $('#ddlbatch option:selected').text() + "'}",
                url: "StudentBatchTransfer.aspx/GetBatches",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        for (var i = 0; i < msg.d.length; i++) {
                            //$('#ddlclassnew').children('option').empty();
                            $("#ddlclassnew").append("<option value='" + (msg.d[i].SurName) + "'>" + (msg.d[i].SurName) + "</option>");
                        }
                    }
                },
                error: function (msg) {
                    jAlert('Error Occured', 'Error Message', function (r) {
                    });

                }
            });
        }
        
        function fngetClassDetails()
        {
         debugger;
           $.ajax({
                type: "POST",
                data: "{Batch:'" + $('#ddlclassnew option:selected').text() + "'}",
                url: "StudentBatchTransfer.aspx/GetDivision",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if(msg.d.length > 0)
                    {
                    $("#txtdivnew").empty();
                     $("#txtdivnew").append("<option value='SELECT'>SELECT</option>");
                    for (var i = 0; i < msg.d.length; i++)
                        {
                        $("#txtdivnew").append("<option value='" + (msg.d[i].SurName) + "'>" + (msg.d[i].SurName) + "</option>");
                        Getmoti();
                        }
                    }
                },
                error:function(msg){
                 jAlert('Error Occured', 'Error Message', function (r) {
                    });
                   
                }
                });
        }
        function Getmoti() {
            $.ajax(
                {
                    type: "POST",
                    url: "StudentBatchTransfer.aspx/GetStudentFee",
                    data: "{Applicant:'" + $('#txtapplicant')[0].value + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        var abc = msg.d;
                        if (abc == "" || abc == null || abc == "0") {
                            //jAlert('Batch not Transfer, Fee already taken have students.', 'Information Message', function (r) {
                            //    $('#txtbatchcode').focus()
                            //});
                        }
                        else {
                            jAlert('Standard not Transfer, Fee already taken have students.', 'Information Message', function (r) {
                                $('#btnsubmit').attr('disabled', 'disabled');
                            });
                        }
                    },
                    error: function () {
                        jAlert('Error occured while deleting record.' + msg, 'Error occured', function (r) { window.location.replace('../Master/HandicapMaster.aspx'); });
                    }
                });
        }

        function fninsertFormadmission() {
          //  $('#btnsubmit').attr('disabled', 'disabled');

            if ( $("#txtrefundpaid")[0].value !=  $("#txtrefund")[0].value) {
                jAlert('Please Enter Proper Refund Amount', 'Information Message', function (r) {
                    $('#txtrefundpaid').focus();
                });
                return;
            }

            var ListDetails = [$('#txtapplicant')[0].value,
					 $('#txtbatchno')[0].value,

                     $('#txtbatchcode')[0].value,
                     $('#ddldivision1 option:selected').text(),
					 $('#txtrollnumber')[0].value,          //4
					 
                     $('#ddlclassnew option:selected').text(),
                     $('#txtdivnew option:selected').text(),
					 $('#txtrollnew')[0].value,            //7
					 
                     $('#txtnetfeenew')[0].value,
                     $('#txtrefund')[0].value,

                     $('#txtreceiptno')[0].value,         //10
                     $('input[name="Chknewupdate"]:checked').val(), 
                     $('#txttotalfeenew')[0].value,
                     $('#txtbalpayblenew')[0].value,
                     $('#txttransferfee')[0].value,     //14
                     
					 ];
            var jsonText = JSON.stringify({ ilist: ListDetails });
           
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "StudentBatchTransfer.aspx/InsertupdateBatch",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "") {
                        if (msg.d != "Error") {
                            if (msg.d != "null" && msg.d != null) {
                                if (msg.d == "-2") {
                                    jAlert('Error Occcured', 'Information Message', function (r) {
                                        $('#btnsubmit').attr('disabled', null);
                                        $('#txtformnumber').focus();
                                    });
                                }
                                else if (msg.d == "-4") {
                                    jAlert('Max number of student admitted into selected Section.', 'Information Message', function (r) {
                                        $('#btnsubmit').attr('disabled', null);
                                        $('#txtbatchno').focus();
                                    });
                                }
                                else {
                                    switch ($('input[name=Chknewupdate]:checked').val()) {
                                        case "1":
                                            jAlert('Student transfer details Inserted', 'Information Message', function (r) {
                                                $('#txtreceiptno')[0].value = msg.d;
                                                $('#btnview').attr('disabled', null);
                                                $('#btnview').focus();
                                                $('#btnsubmit').attr('disabled', 'disabled');
                                            });
                                            break;
                                        case "2":
                                            jAlert('Student transfer details updated.', 'Information Message', function (r) {
                                                $('#btnview').attr('disabled', null);
                                                $('#btnview').focus();
                                            });
                                            break;
                                        default:
                                            jAlert('Student transfer details  not updated.', 'Information Message', function (r) {
                                            });
                                            break;
                                    }
                                }
                            }
                            else {
                                jAlert('Error occured, please restart the application.', 'Error Message', function (r) {
                                    $('#txtreceiptno').focus();
                                });
                                return;
                            }
                        }
                        else {
                            jAlert('Error occured while inserting student transfer details', 'Error Message', function (r) {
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
        
        
        function validateDate(FromDate, FieldName) {
            if (FromDate != "") {
                var filter = new RegExp("(0[123456789]|10|11|12|13|14|15|16|17|18|19|20|21|22|23|24|25|26|27|28|29|30|31)([/])(0[123456789]|10|11|12)([/])([1-2][0-9][0-9][0-9])");
                if (filter.test(FromDate)) {

                }
                else {
                    jAlert('Please Enter valid date', 'Enter Valid Date', function (r) {
                        $(FieldName)[0].value = "";
                        $(FieldName).focus();
                    });
                }
            }
        }
        
        
        function OnRadioClick(ratio) {
            $('#table2 input:text').each(function (index) {
                var textbox = $(this)[0];
                if (textbox.alt == "")
                    textbox.value = "";
                else
                    textbox.value = "0.00";
            });
            var Access = '<%= Session["Access"] %>';
            if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                $('#btnsubmit').prop('disabled', null);
            $('#btnview').attr('disabled', 'disabled');
            $('#txtreceiptno')[0].value = '000';
            $('#ddldivision').val("0");
            $('#ddldivision1').get(0).options[0] = new Option("Select", "0");
            $('#ddlclass').val("0");
            $('#ddlclass').get(0).options[0] = new Option("Select", "0");
            $('#txtdate')[0].value = fngetDate();
            if (ratio.value == "2") {
                $('#txtreceiptno').prop('readonly', null);
                $('#rbtexisting').attr('checked', 'checked');
                $('#rbtnew').prop('checked', null);
                $('#btnsubmit')[0].value = "Update";
                $('#txtreceiptno').focus();
            }
            else {
                $('#btnsubmit')[0].value = "Submit";
                //			$('#txtreceiptno').attr('readonly', 'readonly');
                $('#rbtnew').attr('checked', 'checked');
                $('#rbtexisting').prop('checked', null);
                $('#txtreceiptno').focus();
            }
        }


    function fnGetNewBatch()
    {
     debugger;
           $.ajax({
                type: "POST",
                data: "{Section:'" + $('#txtbatchno')[0].value + "',Batch:'" + $('#ddlclassnew option:selected').text() + "',Applicant:'" + $('#txtapplicant')[0].value + "',Division:'"+$('#txtdivnew option:selected').text()+"'}",
                url: "StudentBatchTransfer.aspx/GetNewBatchFee",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
               success: function (msg) {
                   debugger;
                   if (msg.d.length > 0) {
                       $("#txttotalfeenew")[0].value = msg.d[0].TotalFee;
                       $("#txtnetfeenew")[0].value = msg.d[0].NetFee;
                       $("#txtrollnew")[0].value = msg.d[0].RollNumber;


                       CalcBalance();

                       //Calac Refund 
                       if (parseFloat($("#txtnetfeenew")[0].value) < parseFloat($("#oldnetfee")[0].value)) {
                           $("#txtrefund")[0].value = parseFloat($("#oldpaid")[0].value) - (parseFloat($("#txtnetfeenew")[0].value) + parseFloat($("#txtexistingrefund")[0].value));
                           if ($("#txtrefund")[0].value < 0) {
                               $("#txtrefund")[0].value = "0";
                               $("#txtrefundpaid").prop("disabled", true);
                           }
                       }
                       else {
                           $("#txtrefund")[0].value = "0";
                           $("#txtrefundpaid").prop("disabled", true);
                       }

                   }                                          
                    else
                    {
                        jAlert('Error Occured','Error Message', function (r) {
                        });
                        return;
                    }
                },
                error:function(msg){
                  jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;
                }
        });
    }
     
     function CalcBalance(){
     debugger;
      //$("#txtbalpayblenew")[0].value=parseFloat($("#txtnetfeenew")[0].value)+parseFloat($("#txttransferfee")[0].value)-(parseFloat($("#oldpaid")[0].value)-parseFloat($("#txtrefundpaid")[0].value));
      $("#txtbalpayblenew")[0].value=parseFloat($("#txtnetfeenew")[0].value)-(parseFloat($("#oldpaid")[0].value)-parseFloat($("#txtrefundpaid")[0].value));
     }

     
     function fnPrintReceipt(){
        $.ajax({
                type: "POST",
                data: "{ReceiptNo:'"+$("#txtreceiptno")[0].value+"'}",
                url: "StudentBatchTransfer.aspx/GetReceipt",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                 window.open('../Entry/ReceiptViewer.aspx?FileName=TransferFeeReceipt.html', null, 'status:no;dialogWidth:470px;dialogHeight:500px;dialogHide:true;help:no;scroll:no');
                },
                error:function(msg){
                  jAlert('Error Occured Please try Again', 'Error Message', function (r) {
                    });
                    return;
                }
            });
     }

<%--=======================================================================HTML====================================================================================--%>

    </script>
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
    
        Entries >> Student’s Standard Transfer </span>
    <div class="header" style="background-color: #060613; color: FloralWhite;display:none;">
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
            name="Chknewupdate" />&nbsp;&nbsp;ADDITION
        <input type="radio" value="2" id="rbtexisting" class="inputRadio" onclick="OnRadioClick(this);"
            name="Chknewupdate" />&nbsp;&nbsp;UPDATION
    </div>
    <div>
        <table id="table2" class="data-table">
            <tr>
                <td colspan="5" style="height: 5px;">
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 15%;">
                    Date&nbsp;
                </td>
                <td style="height: 5px; width: 15%;">
                    <input id="txtdate" class="form-control input-sm" style="width: 145px;" />
                </td>

                <td align="right" class="col-sm-2" style="width: 15%;">
                    Receipt No&nbsp;
                </td>
                <td style="width: 15%;">
                    <input id="txtreceiptno" style="width: 145px;" disabled="disabled" class="form-control input-sm"
                        value="000" />
                </td>

                  <td align="center" colspan="1" >
                    <div style="font-weight: bold; width:80%; font-size: 12px; text-align: center;">
                     <span style="font-size:medium;color:Green;"> Enter</span> <span style="color:Green; font-size:medium;"> Student Code </span>   <%--<span style="font-size:medium;"> for </span><span style="color:blue; font-size:medium;"> Existing Student Details </span>--%> <span style="color:Red; font-size:medium;"> in Applicant Textbox </span></div>
              
                </td>
            </tr>

            <tr align="left">
                <td class="col-sm-2" align="right" style="width: 15%;">
                    Applicant&nbsp;
                </td>
                <td style="width: 138px">
                    <input id="txtapplicant" style="width: 145px;" class="form-control input-sm" />
                </td>
                <td style="width: 262px" align="right">
                    <input id="txtsurname" style="width: 160px;" disabled="disabled"
                        class="form-control input-sm" />
                </td>
                <td style="width: 262px" align="left">
                    <input id="txtname" style="width: 160px; " disabled="disabled"
                        class="form-control input-sm" />
                </td>
                <td align="right" style="width: 262px">
                    <input id="txtfathername" class="form-control input-sm" style="width: 160px;
                       " disabled="disabled" />
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 15%; ">
                   Current Section&nbsp;
                </td>
                <td>
                    <input id="txtbatchno" style="width: 145px;" class="form-control input-sm" disabled="disabled" />
                </td>
                <td style="width: 262px;color:#48b6e6;font-weight:bold;" align="right">
                    Surname
                </td>
                <td style="width: 262px;color:#48b6e6;font-weight:bold;" align="center">
                    Student Name
                </td>
                <td style="width: 262px;color:#48b6e6;font-weight:bold;" align="right">
                    Father Name
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 15%">
                    Current Standard&nbsp;
                </td>
                <td>
                    <input id="txtbatchcode" style="width: 145px;" class="form-control input-sm" disabled="disabled" />
                </td>
                <td class="col-sm-2" align="right" style="width: 15%;">
                    Current Division&nbsp;
                </td>
                <td>
                    <select id="ddldivision1" style="width: 145px;" class="form-control input-sm" disabled="disabled">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td style="width: 262px" align="right">
                    <span>Current Roll No&nbsp;&nbsp;<span style="display: inline-block;">
                        <input id="txtrollnumber" style="width: 145px;" class="form-control input-sm" disabled="disabled" />
                    </span></span>
                </td>
            </tr>
           

            <tr>
                <td class="col-sm-2" align="right" style="width: 15%">
                    Current Total Fee&nbsp;
                </td>
                <td>
                    <input id="oldtotal" style="width: 145px;" class="form-control input-sm" disabled="disabled" />
                </td>
                <td class="col-sm-2" align="right" style="width: 15%;">
                    Net Fee Paid&nbsp;
                </td>
                <td>
                    <input id="oldnetfee" style="width: 145px;" class="form-control input-sm" disabled="disabled" />
                </td>
                <td style="width: 262px" align="right">
                    <span>Fee Paid&nbsp;&nbsp;<span style="display: inline-block;">
                       <input id="oldpaid" style="width: 145px;" class="form-control input-sm" disabled="disabled" />
                    </span></span>
                </td>
           </tr>
           <tr>
            <%--<td colspan='2'></td>--%>
                <td class="col-sm-2" align="right" style="width: 15%;">
                    Refended Amount&nbsp;
            </td>
            <td>
                    <input id="txtexistingrefund" style="width: 145px;" class="form-control input-sm" disabled="disabled" value='0'/>
            </td>
            <td class="col-sm-2" align="right" style="width: 15%;">
                    Balance Fee&nbsp;
            </td>
            <td>
                      <input id="oldbal" style="width: 145px;" class="form-control input-sm" disabled="disabled" />
            </td>
            <td style="width: 262px;color:Red;font-weight:bold;" align="right">
                    <span>New Section&nbsp;&nbsp;<span style="display: inline-block;">
                      <select id="ddlbatch" style="width: 145px;" class="form-control input-sm">
                            <option value="0">Select</option>
                        </select>
                    </span></span>
                </td>

            </tr>
            
            
            <tr>
            <td class="col-sm-2" align="right" style="width: 15%; color:Red;font-weight:bold;">
                    New Standard&nbsp;
                </td>
                <td>
                  <%--  <select id="ddlclassnew" style="width: 145px;" onchange="fngetClassDetails();" class="form-control input-sm">
                            <option value="0">Select</option>
                    </select>--%>
                    <select id="ddlclassnew" style="width: 145px;" onchange="fngetClassDetails();" class="form-control input-sm">
                            <option value="0">Select</option>
                        </select>
                </td>
                <td class="col-sm-2" align="right" style="width: 15%;color:Red;font-weight:bold;">
                    New Division&nbsp;
                </td>
                <td>
                    <select id="txtdivnew" style="width: 145px;" class="form-control input-sm" onchange="fnGetNewBatch();">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td style="width: 262px;color:Red;font-weight:bold;" align="right">
                    <span>New Roll No&nbsp;&nbsp;<span style="display: inline-block;">
                        <input id="txtrollnew" style="width: 145px;" class="form-control input-sm" disabled="disabled" />
                    </span></span>
                </td>
            </tr>
            <tr>
            <td class="col-sm-2" align="right" style="width: 15%;color:Red;font-weight:bold;">
                    New Total Fee&nbsp;
                </td>
                <td>
                    <input id="txttotalfeenew" style="width: 145px;" class="form-control input-sm" disabled="disabled" />
                </td>
                <td class="col-sm-2" align="right" style="width: 15%;color:Red;font-weight:bold;">
                    Net Fee Payable&nbsp;
                </td>
                <td>
                    <input id="txtnetfeenew" style="width: 145px;" class="form-control input-sm" disabled="disabled" />
                </td>
                <td style="width: 262px" align="right">
                    <span style="text-align:left;color:Red;font-weight:bold;">Transfer Amount?&nbsp;&nbsp;</span><span style="display: inline-block;">
                        <input id="txttransferfee" style="width: 145px;" class="form-control input-sm" value='0' onblur='CalcBalance();'/>
                    </span>
                </td>
            </tr>
            <tr>
            <td class="col-sm-2" align="right" style="width: 15%;color:Red;font-weight:bold;">
                    Refund Amount&nbsp;
                </td>
                <td>
                    <input id="txtrefund" style="width: 145px;" class="form-control input-sm" disabled="disabled" />
                </td>
                <td class="col-sm-2" align="right" style="width: 15%;color:Red;font-weight:bold;">
                    Refund Paid?&nbsp;
                </td>
                <td>
                    <input id="txtrefundpaid" style="width: 145px;" class="form-control input-sm" value='0' onkeypress='CalcBalance();' onblur='CalcBalance();' />
                </td>
                <td style="width: 35%" align="right">
                    <span style="text-align:left;color:Red;font-weight:bold;">Balance Payable Amount&nbsp;&nbsp;</span><span style="display: inline-block;">
                        <input id="txtbalpayblenew" style="width: 145px;" class="form-control input-sm" disabled="disabled" />
                    </span>
                </td>
            </tr>


            <tr>
                <td colspan="5" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fninsertFormadmission();" />
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <input class="button" id="btnPrint" value="Print" type="button"
                        onclick="fnPrintReceipt();"  />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
    </div>
</asp:Content>

