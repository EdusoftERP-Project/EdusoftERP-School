<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="BatchMaster.aspx.cs" Inherits="Master_BatchMaster"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script src="../Javascript/json2.js" type="text/javascript"></script>

    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>

    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>

    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>

    <script type="text/javascript" src="../Javascript/dateInputmask.js"></script>

    <script src="../Javascript/jquery.inputmask.js" type="text/javascript"></script>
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
  transform: translateX(30px);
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
        .style1
        {
            position: relative;
            min-height: 1px;
            float: left;
            width: 31%;
            height: 30px;
            padding-left: 15px;
            padding-right: 15px;
        }
        .style2
        {
            height: 30px;
        }
        .style3
        {
            position: relative;
            min-height: 1px;
            float: left;
            width: 290px;
            height: 30px;
            padding-left: 15px;
            padding-right: 15px;
        }
    </style>
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            //$('#table2').hide();
            $('#table1').hide();
            $('#btnsubmit').hide();
            $('#table2').show();
            $('#btnsubmit')[0].value = "Update";
            fngetbatchcode($('input[name=radiobutton]:checked').val());
            var CheckSection = '<%= Session["AssignedSectionStatus"] %>';
            debugger;
            if (CheckSection == "0" || CheckSection == null || $('#ddlbatchcode').val() == "undefined")
            {
                fnGetExistingDetails("0");
            }
            
            //        GetMenuSubmDetails("32");
            $('#ddlbatch').val("0");
            
            $('#ddlbatch').focus();
            var Controlarr = new Array("#btnsubmit", "#rbtexisting", "#rbtdeletion", "", "");
            fnAccessApply(Controlarr);
            $('#txtadmissionfee').attr('alt', 'integer').setMask();
            $('#Textforrenew').attr('alt', 'integer').setMask();
            $('#lblcomputer')[0].value = 0.00;
            $('#txtcalenderfee').attr('alt', 'integer').setMask();
            $('#txtaudiovisualcomputerfee').attr('alt', 'integer').setMask();
            $('#txttermfeei').attr('alt', 'integer').setMask();
            $('#txtmonthfee').attr('alt', 'integer').setMask();
            $('#txtidcardfee').attr('alt', 'integer').setMask();
            $('#txtformfee').attr('alt', 'integer').setMask();
            $('#txttermfeeii').attr('alt', 'integer').setMask();
            $('#txtdeposit').attr('alt', 'integer').setMask();
            $('#txtotherfee').attr('alt', 'integer').setMask();
            $('#lblcomputer').attr('alt', 'integer').setMask();
            $('#lblmonth').attr('alt', 'integer').setMask();
            $('#lblexam').attr('alt', 'integer').setMask();
            $('#txtbookfees').attr('alt', 'integer').setMask();
            $('#txtdevelopment').attr('alt', 'integer').setMask();
            $('#txtsports').attr('alt', 'integer').setMask();
            $('#txtactivities').attr('alt', 'integer').setMask();
            $('#ddlcompmonth').bind("change", function () {
                if ($('#ddlcompmonth option:selected').val() == "1")
                $('#lblcomputer')[0].value = parseFloat($('#txtaudiovisualcomputerfee')[0].value) * 12;
                else if ($('#ddlcompmonth option:selected').val() == "2")
                 $('#lblcomputer')[0].value = parseFloat($('#txtaudiovisualcomputerfee')[0].value) * 4;
                else if ($('#ddlcompmonth option:selected').val() == "3")
                 $('#lblcomputer')[0].value = parseFloat($('#txtaudiovisualcomputerfee')[0].value) * 2;
                else if ($('#ddlcompmonth option:selected').val() == "4")
                    $('#lblcomputer')[0].value = parseFloat($('#txtaudiovisualcomputerfee')[0].value);
                onblurCalculation($('#lblcomputer')[0].value);
            });
            $('#txtaudiovisualcomputerfee').blur(function () {
                if (parseFloat($('#txtaudiovisualcomputerfee')[0].value) != "0" && parseFloat($('#txtaudiovisualcomputerfee')[0].value) != "" && parseFloat($('#txtaudiovisualcomputerfee')[0].value) > 0) {
                    if (parseInt($('#ddlcompmonth option:selected').val()) == 0 || $('#ddlcompmonth option:selected').val() == "SELECT") {
                        jAlert('Please select month for computer fee', 'Information Message', function (r) {
                            $('#ddlcompmonth').focus();
                        });
                        return;
                    }
                }
            });
            $('#ddlcompmonth').blur(function () {
                if ($('#txtaudiovisualcomputerfee')[0].value > 0 && parseInt($('#ddlcompmonth option:selected').val()) == "0") {
                    jAlert('Please select month for computer fee\n&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;or remove computer fee.', 'Information Message', function (r) {
                        $('#txtaudiovisualcomputerfee').focus();
                    });
                    return;
                }
            });
            $('#ddlbatch').bind('change', function () {
                //                deleteRow('autocompleteTable');
                if ($(this).val() != "0") {
                    fngetStandard($('#ddlbatch option:selected').text());
                }
            });
            $('#ddlbatchcode').bind('change', function () {
                //                deleteRow('autocompleteTable');
                if ($(this).val() != "0" && $(this).val() != "-1" && $(this).val() != "undefined") {
                    fnGetExistingDetails("0");
                }                

            });


            $('#ddlbatch').focus();
        });


        function onblurCalculation11(fld) {
            debugger;
            //            $('#lblcomputer')[0].value=0.00;
            $('#lblmonth')[0].value = 0.00;
            $('#lblexam')[0].value = 0.00;
            //            var comp=parseFloat($('#txtaudiovisualcomputerfee')[0].value)*parseFloat($('#txtcompmonth')[0].value);
            //            var month=parseFloat($('#txtmonthfee')[0].value)*parseFloat($('#txttotalmonth')[0].value);
            $('#lblmonth')[0].value = parseFloat($('#txtmonthfee')[0].value) * 12;
            $('#lblexam')[0].value = parseFloat($('#txtbookfees')[0].value) * 2;

            //            fld.className = 'normalfld';
            var totalamount;
            var totaminus;
            totaminus = parseFloat($('#txtformfee')[0].value) + parseFloat($('#txtadmissionfee')[0].value) + parseFloat($('#txtdevelopment')[0].value);

            totalamount = parseFloat($('#txtcalenderfee')[0].value) +
                           parseFloat($('#lblmonth')[0].value) + parseFloat($('#lblcomputer')[0].value) +
                            parseFloat($('#txttermfeei')[0].value) + parseFloat($('#txtidcardfee')[0].value) +
                           parseFloat($('#txttermfeeii')[0].value) 
            //                           + parseInt($('#txttuitionfee')[0].value) 
                           + parseFloat($('#txtotherfee')[0].value) +
                           parseFloat($('#lblexam')[0].value) + parseFloat($('#txtsports')[0].value) +
                           parseFloat($('#txtactivities')[0].value) + parseFloat($('#txtdeposit')[0].value) + parseFloat($('#txtformfee')[0].value) + parseFloat($('#txtadmissionfee')[0].value) + parseFloat($('#txtdevelopment')[0].value);

            var finaltotal = parseFloat(totalamount - totaminus) + parseFloat($('#Textforrenew')[0].value);


//            if ($('#txtClass')[0].value == "FIRST" || $('#txtClass')[0].value == "NINTH" || $('#ddlbatch')[0].value == "JR.COLLEGE") {
//                $('#txttotalfee1')[0].innerHTML = parseFloat(finaltotal + totaminus);


//                if ($('#txttotalfee1')[0].innerHTML.indexOf('.') == -1) {
//                    $('#txttotalfee1')[0].innerHTML = parseFloat(finaltotal + totaminus) + ".00";
//                }

//            } else {
                $('#txttotalfee1')[0].innerHTML = parseFloat(finaltotal);


                if ($('#txttotalfee1')[0].innerHTML.indexOf('.') == -1) {
                    $('#txttotalfee1')[0].innerHTML = finaltotal + ".00";
                }
          //  }

        }

      

        function onblurCalculation(fld) {
            debugger;
//            $('#lblcomputer')[0].value=0.00;
            $('#lblmonth')[0].value=0.00;
            $('#lblexam')[0].value=0.00;
//            var comp=parseFloat($('#txtaudiovisualcomputerfee')[0].value)*parseFloat($('#txtcompmonth')[0].value);
//            var month=parseFloat($('#txtmonthfee')[0].value)*parseFloat($('#txttotalmonth')[0].value);
            $('#lblmonth')[0].value=parseFloat($('#txtmonthfee')[0].value) * 12;
            $('#lblexam')[0].value=parseFloat($('#txtbookfees')[0].value) * 2;
            
//            fld.className = 'normalfld';
            var totalamount;
       
            totalamount = parseFloat($('#txtadmissionfee')[0].value) + parseFloat($('#txtcalenderfee')[0].value) +
                           parseFloat($('#lblmonth')[0].value) +parseFloat($('#lblcomputer')[0].value) +
                            parseFloat($('#txttermfeei')[0].value) +parseFloat($('#txtidcardfee')[0].value) +
                           parseFloat($('#txttermfeeii')[0].value)  + parseFloat($('#txtformfee')[0].value) 
//                           + parseInt($('#txttuitionfee')[0].value) 
                           + parseFloat($('#txtotherfee')[0].value) +
                           parseFloat($('#lblexam')[0].value) + parseFloat($('#txtsports')[0].value) +
                           parseFloat($('#txtactivities')[0].value) + parseFloat($('#txtdevelopment')[0].value) + parseFloat($('#txtdeposit')[0].value);

            $('#txttotalfee')[0].innerHTML = parseFloat(totalamount);


            if ($('#txttotalfee')[0].innerHTML.indexOf('.') == -1) 
            {
                $('#txttotalfee')[0].innerHTML = totalamount + ".00";
            }
            onblurCalculation11(fld);
        }
        
        function fnclear()
        {
            $('#btnsubmit')[0].value="Submit";
            $('#rbtnew').attr('checked','checked');
            $('#rbtexisting').prop('checked',null);  
            $('#ddlcompmonth').val("0");  
//            $('#ddltuition').val("0");
            $('#table1').show();
            $('#table2').hide();
            $('#autocompleteTable').hide();
        }
        function OnRadioClick(ratio)
        {
                 deleteRow('autocompleteTable');
                 var Access = '<%= Session["Access"] %>';
                 if(Access.toLowerCase()=="f" || Access.toLowerCase()=="m")
                    $('#btnsubmit').prop('disabled',null);                    
                $('#txttotalfee')[0].innerHTML="";
                $('#ddlbatch').val("0");
                $('#table1 input:text').each(function(index)
                {$('#txtcurrentstrength')[0].innerHTML="";
                    var textbox = $(this)[0];
                    if (textbox.alt == "")
                        textbox.value = "";
                       
                        
                    else
                        textbox.value = "0.00";
                });
                $('#btnsubmit').show();
                 $('#lblcomputer')[0].value=0.00;
                $('#lblmonth')[0].value=0.00;
                $('#lblexam')[0].value=0.00;
                $('#ddlcompmonth').val("0");
//                $('#ddltuition').val("0");
            if (ratio.value == "2")
            {
                $('#table1').hide();
                $('#table2').show();
                $('#btnsubmit').hide();
                $('#ddlbatchcode').val("0");
                $('#ddlbatchcode').focus();
                fngetbatchcode($('input[name=radiobutton]:checked').val());
//                $('#txtbatchcode')[0].value="";
//                $('#autocompleteTable').show();
                 $('#lblcomputer')[0].value=0.00;
                $('#lblmonth')[0].value=0.00;
                $('#lblexam')[0].value=0.00;
//                $('#ddlcompmonth').val("0");
                $('#rbtexisting').attr('checked','checked');
                $('#rbtnew').prop('checked',null);         
                $('#btnsubmit')[0].value="Update";           
//                fnGetExistingDetails("0");
            }
            else
            {
                fngetbatchcode($('input[name=radiobutton]:checked').val());
                $('#btnsubmit')[0].value="Submit";
                $('#rbtnew').attr('checked','checked');
                $('#rbtexisting').prop('checked',null);  
                $('#ddlcompmonth').val("0");  
                 $('#lblcomputer')[0].value=0.00;
                $('#lblmonth')[0].value=0.00;
                $('#lblexam')[0].value = 0.00;
                $('#ddlbatch').val("0");
//                $('#ddltuition').val("0");
                $('#table1').show();
                $('#btnsubmit').show();
                $('#table2').hide();
                $('#autocompleteTable').hide();
                $('#btnsubmit').prop('disabled',null);
//                $('#ddlbatch').focus();
              }  
               
               
                
        }
        function fngetBatchCode(control) {
            debugger;
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetBatchCodewithDetails",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) 
                {                    
                    $(control).autocomplete
                    ({ source: msg.d,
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
                    jAlert('Error Description:'+msg.d, 'Error Message', function(r) {control.focus();
                    });
                    return;
                }
            });
        }

        function fnkeypress(control)
        {
            if (event.keyCode == 13) 
            {
                if($('input[name=radiobutton]:checked').val()=="2")
                {
                    if ($('#ddlbatch option:selected').val() == "0")
                   {
                       jAlert('Please select Section', 'Information Message', function (r)
                        {
                            control.focus();
                        });
                        return;
                   }
                   else
                   {
                        fnGetExistingDetails();
                   }
                }
                else
                {
                   keypress(control); 
                }
            }
        }var batchcode="";
        function fninsertBatch() {
            debugger;
            if ($('#ddlbatch option:selected').val() == "0")
            {
                jAlert('Please enter Section', 'Information Message', function (r) 
                {
                    $('#ddlbatch').focus();
                });
                return;
            }
            if($('#txtClass')[0].value=="")
            {
                jAlert('Please enter Section for', 'Information Message', function (r)
                {
                    $('#txtClass').focus();
                });
                return;
            }
            if($('#txtadmissionfee')[0].value=="")
            {
                jAlert('Please enter admission fee', 'Information Message', function(r) 
                {
                    $('#txtadmissionfee').focus();
                });
                return;
            }
            if($('#txtmonthfee')[0].value=="")
            {
                jAlert('Please enter tution fee', 'Information Message', function(r) 
                {
                    $('#txtmonthfee').focus();
                });
                return;
            } 
            if($('#txtaudiovisualcomputerfee')[0].value=="" || parseFloat($('#txtaudiovisualcomputerfee')[0].value) == "0.00")
            {
                $('#ddlcompmonth').val("0");
            }
            if(parseFloat($('#txtaudiovisualcomputerfee')[0].value) !="0" && parseFloat($('#txtaudiovisualcomputerfee')[0].value) !="" && parseFloat($('#txtaudiovisualcomputerfee')[0].value) > 0)
            {
                if(parseInt($('#ddlcompmonth option:selected').val()) == 0 || $('#ddlcompmonth option:selected').val() == "SELECT")
                {
                    jAlert('Please select month for computer fee', 'Information Message', function(r) 
                    {
                        $('#ddlcompmonth').focus();
                    });
                    return;
                }
            }
//            if($('#txttuitionfee')[0].value=="" || parseFloat($('#txttuitionfee')[0].value) == "0.00")
//            {
//                $('#ddlnooftuitionmonth').val("0");
//            }
            var ListDetails = [
               LTrim(RTrim($('#ddlbatch option:selected').val())), LTrim(RTrim($('#txtClass')[0].value)), 0, //2
               $('#txtmaxstudent')[0].value, $('#txtadmissionfee')[0].value, $('#txtmonthfee')[0].value, //5
               $('#txttermfeei')[0].value, $('#txtaudiovisualcomputerfee')[0].value, $('#txtcalenderfee')[0].value, //8
               $('#txtidcardfee')[0].value, $('#txttotalfee')[0].innerHTML, $('input[name=radiobutton]:checked').val(), //11
               $('#hiddenBatchID')[0].value,
               0,       //$('#txttuitionfee')[0].value,  
               $('#txttermfeeii')[0].value,
               $('#txtotherfee')[0].value, //15
               $('#hiddenmaxstudent')[0].value,
               $('#txtbookfees')[0].value, //17
                $('#txtsports')[0].value,
                $('#txtactivities')[0].value,
                $('#ddlcompmonth option:selected').val(), //20
                0,
                $('#hiddenBatchID')[0].value,
                $('#txtformfee')[0].value, //23
                $('#txtdevelopment')[0].value,
                batchcode,
                $('#txtdeposit')[0].value,
                $('#Textforrenew')[0].value
            //$('#ddltuition option:selected').val()
               ];
            $('#btnsubmit').prop('disabled','disabled');  
            var jsonText = JSON.stringify({ ilist: ListDetails });

            //call ajax methode tom update
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "BatchMaster.aspx/InsertupdateBatchDetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "") {
                        if (msg.d != "Error") {
                            switch (msg.d) {
                                case "150":
                                    jAlert('Class details already exists.', 'Information Message', function (r) {
                                        $('#btnsubmit').prop('disabled', null);
                                        $('#ddlbatch').focus();
                                        window.location.reload();
                                    });
                                    break;
                                case "100":
                                    jAlert('Class details inserted.', 'Information Message', function (r) {
                                        $('#btnsubmit').prop('disabled', 'disabled');
                                        $('#ddlbatch').focus();
                                        window.location.reload();
                                    });
                                    $('#table1').show();
                                    break;
                                case "456":
                                    jAlert('&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Class cannot be updated.\n&nbsp;It is Used in Division Master', 'Information Message', function (r) {
                                        $('#btnsubmit').prop('disabled', 'disabled');
                                        window.location.reload();
                                    });
                                    break;
                                case "50":
                                    jAlert('Class details updated.', 'Information Message', function (r) {
                                        $('#btnsubmit').prop('disabled', 'disabled');
                                        window.location.reload();
                                    });
                                    break;
                                default:
                                    jAlert('Class details not updated.', 'Information Message', function (r) {
                                        window.location.reload();
                                    });
                                    break;
                            }
                        }
                        else {
                            jAlert('Error occured while inserting Class Details ', 'Error Message', function (r) {
                                window.location.reload();
                            });
                            return;
                        }
                    }
                    else {
                        jAlert('Operation not executed, contact to administrator..', 'Error Message', function (r) {
                            window.location.reload();
                        });
                        return;
                    }
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                        window.location.reload();
                    });
                    return;
                }
            });
            
        }
        var batchid=0;
        function fnGetExistingDetails(ID)
      
        {
            debugger;
            var selectedValue = $('#ddlbatchcode').val();
            var gvdlgdlk = $('#ddlbatchcode option:selected').val();
            if (selectedValue == "-1" || selectedValue == "undefined") {
                jAlert('Please select Section', 'Information Message', function () {
                    $('#ddlbatchcode').focus();
                });
                return;
            }
            $.ajax({
                type: "POST",
                url: "BatchMaster.aspx/GetExistingBatchDetails",
                data: "{ID:'" + ID + "',batchcode:'" + $('#ddlbatchcode option:selected').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        if (ID == "0") {
                            deleteRow('autocompleteTable');
                            $('#autocompleteTable').show();
                            addTableRow('#autocompleteTable', msg);
                            $('#btnsubmit').hide();
                        }
                        else {
                            deleteRow('autocompleteTable');
                            $('#autocompleteTable').hide();
                            AssignvalueTextBoxes(msg.d[0]);

                        }
                    }
                    else {
                        jAlert('Record not found', 'Information Message', function (r) { $('#ddlbatch').focus(); });
                    }
                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) { $('#ddlbatch').focus(); });
                }
            });
        }
        function myFunction() 
        {
            var x = document.getElementById("ddlcompmonth");
            x.remove(0);
        }
        function AssignvalueTextBoxes(item) 
        {
            debugger;
            $('#hiddenBatchID')[0].value = item.ID;       
            $('#ddlbatch').children('option').remove();
            $("#ddlbatch").append("<option value='" + item.BatchCode + "'>" + (item.BatchCode) + "</option>");
               //$('#ddlbatch')[0].value = item.BatchCode;
//               myFunction() ;
               $('#txtClass')[0].value = item.BatchFor;
               $('#txtdeposit')[0].value = item.April;
               $('#txtrollnumber')[0].value=item.LastRollNumber;
               $('#txtmaxstudent')[0].value=item.MaxstudentClass;
               $('#txtadmissionfee')[0].value=item.AdmissionFee;
//               $('#txttuitionfee')[0].value=item.TutionFee;
               $('#txtmonthfee')[0].value=item.monthfee;
               $('#txtcalenderfee')[0].value=item.calenderfee;
               $('#txttermfeei')[0].value=item.TermFee;
               $('#txttermfeeii')[0].value=item.TermFee2;
               $('#txtaudiovisualcomputerfee')[0].value=item.audiovisualfee;
//               document.getElementById("ddlcompmonth").value=item.Source;
                $('#ddlcompmonth')[0].value=item.Source;
//                $('#ddltuition')[0].value=item.Destination;
               $('#ddlcompmonth option:selected').val(item.Source);
             batchcode=item.BatchFor;
               $('#txtotherfee')[0].value=item.OtherFee;
               
                if($('#ddlcompmonth option:selected').val() == "1")
                    $('#lblcomputer')[0].value=parseFloat(item.audiovisualfee) * 12;
                else if($('#ddlcompmonth option:selected').val() == "2")
                    $('#lblcomputer')[0].value=parseFloat(item.audiovisualfee) * 4;
                else if($('#ddlcompmonth option:selected').val() == "3")
                    $('#lblcomputer')[0].value=parseFloat(item.audiovisualfee) * 2;
                else if($('#ddlcompmonth option:selected').val() == "4")
                    $('#lblcomputer')[0].value=parseFloat(item.audiovisualfee);
               $('#lblmonth')[0].value=parseFloat(item.monthfee) * 12;
               $('#lblexam')[0].value = parseFloat(item.PaidFee) * 2;
               $('#txtidcardfee')[0].value=item.IDCardFee;
               $('#txtformfee')[0].value = item.PaidFeeNEW;
               $('#Textforrenew')[0].value = item.balanceamount;
               $('#txttotalfee')[0].innerHTML = item.TotalFee + ".00";
               $('#txttotalfee1')[0].innerHTML = (item.TotalFee - item.AdmissionFee - item.GrandBalance + item.balanceamount) + ".00";          
               $('#txtcurrentstrength')[0].innerHTML  =item.AccountId;
               $('#hiddenmaxstudent')[0].value=item.AccountId;  
               $('#txtbookfees')[0].value=item.PaidFee ;
               $('#txtdevelopment')[0].value=item.GrandBalance;
               $('#txtsports')[0].value=item.TotalNoofMonth;
               $('#txtactivities')[0].value=item.ComputerMonth;      
               $('#txtadmissionfee').focus();
               $('#btnsubmit').show();
            
        }
        function fngetdatafordelete(ID) 
        {
            $('#autocompleteTable').show();
            deleteRow('autocompleteTable');            
//            var loc_array =$('#txtbatchcode')[0].value.split('|');
//            $('#txtbatchcode')[0].value = loc_array[0];
            $.ajax({
                type: "POST",
                url: "BatchMaster.aspx/GetExistingBatchDetails",
                data: "{ID:'" +ID + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg)
                {
                    if (msg != "null" && msg != null) 
                    {
                        if (msg.d != "null" && msg.d != null)
                        {
                            if (msg.d.length > 0) 
                            {
                                addTableRow('#autocompleteTable',msg);                            
                            } 
                            else 
                            {
                                jAlert('Record not found to delete Section.', 'Information Message', function (r) 
                                {
                                    $('#ddlbatchcode').focus();
                                });
                            }
                         }
                    }
                },
                error: function(msg) {
                    alert(msg.d);
                    $('#autocompleteTable').hide();
                    $('#ddlbatchcode').focus();    
                }
            });
        }   
        
        
        //on batchcode enter
        function fngetdataOnBatchCodeEnter() 
        {
            $('#autocompleteTable').show();
            deleteRow('autocompleteTable');
            
//            var loc_array =$('#txtbatchcode')[0].value.split('|');
//            $('#txtbatchcode')[0].value = loc_array[0];
            $.ajax({
                type: "POST",
                url: "BatchMaster.aspx/GetExistingBatchDetailsOnEnter",
                data: "{BatchCode:'" + $('#ddlbatchcode option:selected').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg != "null" && msg != null)
                    {
                        if (msg.d != "null" && msg.d != null)
                        {
                            if (msg.d.length > 0) 
                            {
                                addTableRow('#autocompleteTable',msg);                            
                            } 
                            else 
                            {
                                jAlert('Record not found please select Section code and then press enter button.', 'Information Message', function (r) {
                                $('#ddlbatchcode').focus();
                                });
                            }
                         }
                    }
                },
                error: function(msg) 
                {
                    alert(msg.d);
                    $('#autocompleteTable').hide();
                    $('#ddlbatchcode').focus();    
                }
            });
        }     
        function addTableRow(jQtable, msg)
        {
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

         for(var z=0;z< msg.d.length;z++)
         {   
            var count = table.rows.length;
            jQtable.each(function() {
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
                            tds += "<td style='width:5%;'align='center'>";
                            tds += count;
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:5%;'align='left' >";
                            tds += msg.d[z].BatchCode;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:18%;'align='left' >";
                            tds += msg.d[z].BatchFor;
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:10%;'align='center' >";
                            var username = '<%= Session["Name"] %>';
                            if (username.toString().toLowerCase().trim() == "admin" || username.toString().toLowerCase().trim() == "superadmin") {
                                if (msg.d[z].Mother_Email_Address == "1") {
                                    tds += "<label align='center' class='switch'><input type='checkbox' id='" + msg.d[z].ID + "' onclick='Toggeladmission(this);' checked='checked' ><div align='center' style='    height: 30px;width: 65px;' class='slider round'></div></label> ";
                                } else {
                                    tds += "<label align='center' class='switch'><input type='checkbox' id='" + msg.d[z].ID + "' onclick='Toggeladmission(this);'><div align='center' style='    height: 30px;width: 65px;' class='slider round'></div></label>";
                                }
                            }
                            else {
                                tds += "-";
                            }
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='width:10%;'align='center' >";
                            var username = '<%= Session["Name"] %>';
                            if (username.toString().toLowerCase().trim() == "admin" || username.toString().toLowerCase().trim() == "superadmin") {
                                if (msg.d[z].Father_Email_Address == "1") {
                                    tds += "<label align='center' class='switch'><input type='checkbox' id='" + msg.d[z].ID + "' onclick='ToggelReadmission(this);' checked='checked' ><div align='center' style='    height: 30px;width: 65px;' class='slider round'></div></label>";
                                } else {
                                    tds += "<label align='center' class='switch'><input type='checkbox' id='" + msg.d[z].ID + "' onclick='ToggelReadmission(this);'><div align='center' style='    height: 30px;width: 65px;' class='slider round'></div></label>";
                                }
                            }
                            else {
                                tds += "-";
                            }
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='width:5%;'align='center' >";
                            var Access = '<%= Session["Access"] %>';
                            if (Access.toLowerCase() == "f")
                                tds += "<a href='#' onclick='Update(" + msg.d[z].ID + ")' class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='width:5%;'align='center' >";
                            var Access = '<%= Session["Access"] %>';
                            if (Access.toLowerCase() == "f")
                                tds += "<a href='#' onclick='Print(" + msg.d[z].ID + ")' class='btn btn-success btn-xs'><b>Print</b>&emsp;<span class='glyphicon glyphicon-print'></span></a>"
                            tds += "</td>";
                            break;
                        case 7:
                            //                            tds += "<td style='width:5%;'align='center' >";
                            //                           var Access = '<%= Session["Access"] %>';
                            //                            if (Access.toLowerCase() == "f")
                            //                                tds += "<a href='#' onclick='PromptAlert(" + msg.d[z].BatchFor + ")' class='table-delete'></a>"
                            //                            tds += "</td>";
                            break;
                        default:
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
        function Toggeladmission(control) {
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
                url: "BatchMaster.aspx/UpdateVisibilityAdmission",
                success: function (msg) {

                },
                error: function (msg) {
                    jAlert("Error Occured Load", "Error Message", function (r) {
                        $("#wait").hide();
                    });
                }
            });
        }



        function ToggelReadmission(control) {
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
                url: "BatchMaster.aspx/UpdateVisibilityReadmission",
                success: function (msg) {

                },
                error: function (msg) {
                    jAlert("Error Occured Load", "Error Message", function (r) {
                        $("#wait").hide();
                    });
                }
            });
        }
         function Update(ID) 
         {
            $.ajax({
                type: "POST",
                url: "BatchMaster.aspx/GetExistingBatchDetails",
                data: "{ID:'" + ID + "',batchcode:'" + $('#ddlbatchcode option:selected').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) 
                {
                    if (msg.d.length > 0) {
                        $('#table1').show();
                        $('#table2').hide();
                        $('#autocompleteTable').hide();
//                        fnGetExistingDetails(DanceType);
                        AssignvalueTextBoxes(msg.d[0]);
                    
                    }
                    else
                        jAlert('Record not found', 'Information Message', function(r) {
//                            $ ('#txtdancetype').focus();
                        });
                },
                error: function() {
                jAlert('Loading Error', 'Error Message', function(r) { $('#ddlbatchcode').focus(); });
                }
            });
        }
        function Print(ID) {
            $.ajax({
                type: "POST",
                url: "BatchMaster.aspx/ViewFile",
                data: "{ID1:'" + ID + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function () {                    
                    window.open('../Master/ReceiptViewer.aspx?FileName=FeeStructure.html', null, 'status:no;dialogWidth:470px;dialogHeight:500px;dialogHide:true;help:no;scroll:no');
                },
                error: function () {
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
            catch (e) {
                alert(e);
            }
        }   
         function ValidateAlpha(evt)
        {
            var keyCode = (evt.which) ? evt.which : evt.keyCode
            if ((keyCode < 65 || keyCode > 90) && (keyCode < 97 || keyCode > 123) && keyCode != 32)
             
            return false;
                return true;
        }
        function PromptAlert(strBatchID)
        {
            jConfirm('Are you sure, you want to delete this Section', 'Prompt for deletion', function (r)
            {
                if(r)
                {
                    fndeletebatch(strBatchID);
                }
            });  
        }
       function fndeletebatch(strBatchID)
       {
           $.ajax(
               {
                    type:"POST",
                    url:"BatchMaster.aspx/Deletebatch",
                    data:"{Batch_ID:'"+strBatchID+"'}",
                    contentType:"application/json; charset=utf-8",
                    dataType:"json",
                    success:function(msg){
                        switch(msg.d)
                        {
                            case "100":
                                jAlert('Section deleted successfully', 'Record Deleted', function (r) 
                                {
                                fnGetExistingDetails("0");
                                });
                            break;
                            case "50":
                                jAlert('Section not deleted, Section have students.', 'Record not Deleted', function (r) 
                                {
                                });
                                break;
                            case "0":
                            case "-1":
                                jAlert('Section not Deleted .', 'Record not Deleted', function (r) 
                                {
                                }); 
                            break;
                        }
                    },
                    error: function()
                    {
                         jAlert('Error occured while deleting record.', 'Error occured', function(r) {}); 
                    }
            });
      } 
      function Dovalidation() {
          debugger;
      var batch="";
//      var loc_array =$('#txtbatchno')[0].value.split('|');
//            batch = loc_array[0];
        if ($('#txtbatchno')[0].value != "") {
                $.ajax
                ({
                    type: "POST",
                    url: "BatchMaster.aspx/GetBatchCode",
                    data: "{BatchCode:'" + batch + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function(msg) 
                    {
                        if(msg.d == "0")
                        {
                            $('#txtClass').focus();
                        }
                        else if(msg.d == "-2")
                        {
                            jAlert('Please Select proper Section.', 'Information Message', function (r) 
                            {
                                $('#ddlbatch').focus();
                                $('#ddlbatch')[0].value = "";
//                                $('#txtClass').prop('disabled','disabled');
                            });
                            return;
                        }
                    },
                    error: function(msg) 
                    {
                        jAlert('Please Select proper Section:' + msg.d, 'Information Message', function (r) {
                            control.focus();
                    });
                        return;
                    }
                });
            }
      }              
    </script>

    <input type="hidden" id="hiddenmaxstudent" enableviewstate="true" />
    <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
    <input type="hidden" id="hiddenCode" enableviewstate="true" />
  <%--  <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
         Masters >> Standard Master </span>--%>
    <div class="header" style="padding-left:0%;background-color:LIGHTSEAGREEN">
            <table align="center" style="font-size: 16px; font-family:Book Antiqua">
        <tr>
            <td id="g32" <%--style="display:none;"--%>>
            <a href="BatchCodeMaster.aspx" > <input type="radio" value="9" id="rbtmonth" class="inputRadio"
                name="menu" onclick="window.open('BatchCodeMaster.aspx','_self');" />&nbsp;&nbsp;SECTION&nbsp;&nbsp;</a>&nbsp;&nbsp;
            </td>
            <td id="g33" <%--style="display:none;"--%>>
            <a href="BatchMaster.aspx"><input type="radio" checked="checked" value="3"  id="rbtcomputer" class="inputRadio" 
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
    <div class="header" style="background-color:#D6E5F5;color:#050D14; font-family:Book Antiqua;padding-left:0px;">
    <center>
        <input type="radio" value="1" id="rbtnew"  class="inputRadio" name="radiobutton"
            onclick="OnRadioClick(this);" />&nbsp;&nbsp;CREATE&nbsp;&nbsp;<input type="radio" value="2"
                id="rbtexisting" checked="checked" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" style="display:none;"/><%--&nbsp;&nbsp;UPDATE--%>
                </center>
    </div>
    <div class="form">
        <table class="data-table" width="100%" id="table1" style="font-family:Book Antiqua;">
           <%-- <tr>
                <td colspan="5" style="height: 5px;">
                </td>
            </tr>--%>
            <tr>
                <td class="col-sm-2" align="right" style="width: 31%;">
                    Section&nbsp;&nbsp;
                </td>
                <td style="width: 147px">
                    <select id="ddlbatch" style="width:200px; height:40px;text-align:left;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="col-sm-2" align="right" style="width: 290px">
                    Current Strength&nbsp;&nbsp;
                </td>
                <td id="txtcurrentstrength" colspan="2">
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 31%">
                    Standard&nbsp;&nbsp;
                </td>
                <td style="width: 147px">
                    <input id="txtClass"   class="form-control input-sm" style="text-align:right;width:200px; height:40px;"/><%--onKeyPress="return ValidateAlpha(event);"--%>
                </td>
                <td class="col-sm-2" align="right" style="width: 290px">
                    Start Roll Number&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtrollnumber"   class="form-control input-sm"
                        onkeydown="return Numericvalidation();" value="0" disabled="disabled" maxlength="3" style="text-align:right;width:200px; height:40px;" placeholder="0"/>
                </td>
            </tr>
          <tr>
                <%--<td class="Label" align="right" style="width: 31%">
                    Start Roll Number&nbsp;&nbsp;
                </td>
                <td style="width: 147px">
                    <input id="txtrollnumber"   class="form-control input-sm"
                        onkeydown="return Numericvalidation();" value="0" disabled="disabled" maxlength="3" style="text-align:right;" placeholder="0"/>
                </td>--%>
                <td class="col-sm-2" align="right" style="width: 31%">
                    Max Student's in Standard&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtmaxstudent"   class="form-control input-sm"
                        onkeydown="return Numericvalidation();" maxlength="3" style="text-align:right;width:200px; height: 40px;"/>
                   
                </td>
                <td class="col-sm-2" align="right" style="width: 290px; display:none;">
                <b style="color:  red;font: 100;font-weight:  500;">For New Admission</b>
                 Registration Fee
                </td>
                <td style="display:none;">
                    <input id="txtformfee"  onblur="onblurCalculation(this);" class="form-control input-sm"
                        onkeydown="return Numericvalidation();" maxlength="3" style="text-align:right;width:150px;"/>
                </td>

                <td class="col-sm-2" align="right" style="width: 290px; ">
                <b style="color:  Blue;font: 100;font-weight:  500;">Re-Admission Fee</b>
                 
                </td>
                <td >
                    <input id="Textforrenew"  onblur="onblurCalculation(this);" class="form-control input-sm"
                        onkeydown="return Numericvalidation();" maxlength="5" style="text-align:right;width:200px; height: 40px;"/>
                </td>
                
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 31%;">
                  <b style=" color: RED; font: 100; font-weight:  500;">Admission Fee</b> 
                </td>
                <td>
                    <input id="txtadmissionfee"  onblur="onblurCalculation(this);"
                        class="form-control input-sm" style="width:200px; height:40px;" />
                </td>
                <td class="col-sm-2" align="right" style="width: 290px">
                     Tuition Fee
                </td>
                <td>
                    <%--<div class="form-group input-group" style="width:250px;">
                        <input id="txtmonthfee"  onblur="onblurCalculation(this);" class="form-control input-sm" style="width:150px;" />
                         <span class="input-group-addon">* 12 =</span>
                        <input class="Label" id="lblmonth" style="width: 80px" class="form-control input-sm" disabled="disabled" >
  		                </div>--%>
                        <div class="form-group input-group" style="width:300px; margin-bottom: 0;">
          <input id="txtmonthfee" onblur="onblurCalculation(this);" type="text" class="form-control" style="width:200px; height: 40px; text-align: right;" />
          <span class="input-group-addon"  style="height: 40px; ">* 12 =</span>
          <input id="lblmonth" type="text" class="form-control"  style="width:80px; height: 40px; text-align: right;" disabled="disabled" />
  		</div>
                </td>
                
               
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 31%;">
                    I-Term Fee
                </td>
                <td>
                    <input id="txttermfeei"  onblur="onblurCalculation(this);"
                        class="form-control input-sm" style="width:200px; height:40px;"/>
                </td>
                <td class="col-sm-2" align="right" style="width: 290px">
                    II-Term Fee
                </td>
                <td>
                    <input id="txttermfeeii"  style="width:200px; height:40px;" onblur="onblurCalculation(this);"
                        class="form-control input-sm" />
                </td>
            </tr>
            <tr>
            <td class="col-sm-2" align="right" style="width: 31%">
                   Computer&nbsp;
                </td>
                <td>
                    <input id="txtaudiovisualcomputerfee"  onblur="onblurCalculation(this);"
                        class="form-control input-sm" style="width:200px; height:40px;"/>
                </td>
                <td class="col-sm-2" align="right" style="width: 290px">
                    Select Month For Computer&nbsp;
                    </td>
                    <td>
                        <%--<select style="width: 150px;" id="ddlcompmonth" class="form-control input-sm">
                            <option value="0">SELECT</option>
                            <option value="1">MONTHLY</option>
                            <option value="2">QUARTERLY</option>
                            <option value="3">HALF YEARLY</option>
                            <option value="4">YEARLY</option>
                        </select>
                        &nbsp;&nbsp;&nbsp; =&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; 
                            <input class="Label" id="lblcomputer" style="width: 52px" disabled="disabled" />--%>
                             <div class="form-group input-group" style="width:300px; margin-bottom: 0;">

                          <select style="width: 200px; height:40px;" id="ddlcompmonth" class="form-control input-sm">
                            <option value="0">SELECT</option>
                            <option value="1">MONTHLY</option>
                            <option value="2">QUARTERLY</option>
                            <option value="3">HALF YEARLY</option>
                            <option value="4">YEARLY</option>
                        </select>
                          <span class="input-group-addon" style="height: 40px; line-height: 26px;">&emsp;=&emsp;</span>
                          <input class="form-control input-sm" id="lblcomputer" style="width: 80px; height:40px; text-align: right;" disabled="disabled" />
                    </td>
                
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 31%">
                    Lab Fee &nbsp;&nbsp;                 </td>
                <td>
                    <input id="txtcalenderfee"  onblur="onblurCalculation(this);"
                        class="form-control input-sm" style="width:200px; height:40px;"/>
                </td>
                <td class="col-sm-2" align="right" style="width: 290px">
                    I.D.Card & Class Photo&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtidcardfee" style="width:200px; height:40px;"  onblur="onblurCalculation(this);"
                        class="form-control input-sm" />
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 31%">
                     School Activities &nbsp;                 </td>
                <td>
                    <input id="txtactivities"  onblur="onblurCalculation(this);"
                        class="form-control input-sm" style="width:200px; height:40px;"/>
                </td>
                <td class="col-sm-2" align="right" style="width: 290px">
                    Smart Class Fees&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtsports"  onblur="onblurCalculation(this);" style="width:200px; height:40px;"
                        class="form-control input-sm" />
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 31%">
                    I.T Fee&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtotherfee"  onblur="onblurCalculation(this);"
                        class="form-control input-sm" style="width:200px; height:40px;"/>
                </td>
                <td class="col-sm-2" align="right" style="width: 290px">
                    Exam Fee Term (I & II)&nbsp;&nbsp;
                </td>
                <td>
                    <%--<input id="txtbookfees"  onblur="onblurCalculation(this);" style="width:150px;"
                        class="form-control input-sm" /> &nbsp; *&nbsp; 2 =&nbsp;
                    <input id="lblexam" class="Label" disabled="disabled" style="width: 52px" /></td>--%>

                    <div class="form-group input-group" style="width:300px; margin-bottom: 0;">
                          <input id="txtbookfees" onblur="onblurCalculation(this);" type="text" class="form-control" style="width:200px; height:40px;"  />
                          <span class="input-group-addon" style="height: 40px; line-height: 26px;">&nbsp;* 2 =&nbsp;</span>
                          <input id="lblexam" type="text" class="form-control" style="width:80px; height:40px;" disabled="disabled" />
  		            </div>
            </tr>
            <tr>
            <td  class="col-sm-2" align="right" style="width:31%">
                    <b style=" color:  red; font: 100; font-weight:  500;">Student Welfare Fund/School Development Fund</b>   &nbsp;&nbsp;
                </td>
               <td>
                    <input id="txtdevelopment"  onblur="onblurCalculation(this);"
                        class="form-control input-sm" style="width:200px; height:40px;"/>
                </td
                

                <td class="style3" align="right">
                <%--Security Deposit--%>
                </td>
                <td class="style2">
                <input id="txtdeposit" onblur="onblurCalculation(this);" maxlength="5" class="form-control input-sm" onkeydown="return Numericvalidation();" style="text-align:right;width:150px; display:none">
                </td>

            </tr>
             <tr>
             <td align="right" style="font-size:large;color:  red;"> Admission Total </td><td id="txttotalfee" class="Label" style="color:Black;font-size:large;width: 178px;"></td>
    <td  style="font-size:large; color:  blue; text-align:end;"> Re-Admission Total </td><td colspan="" id="txttotalfee1" class="Label" style="color:Black;font-size:large;width: 178px;"></td>
             </tr>
            <%--<tr>
            <td class="Label" align="right">
                    TOTAL FEE AMOUNT&nbsp;&nbsp;
                </td>
                <td id="txttotalfee" class="Label" style="width: 220px">
                    0.00
                </td>
            </tr>--%>
           </table>
           <table class="data-table" style="width: 100%; display: none;" id="table2">
            <tr>
                <td class="Label" align="right" style="width: 45%;">
                    Section&nbsp;&nbsp;
                </td>
                <td>
                    <select id="ddlbatchcode" style="width: 134px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
        </table>
           <table style="width: 100%; font-family:Book Antiqua" id="tblbutton">
            <tr>
                <td colspan="4" align="center">
                    <input class="btn btn-primary" id="btnsubmit" value="Submit" type="button" onclick="fninsertBatch();" />
                    <input class="btn btn-danger" id="btnclear" value="Refresh" type="button" <%--onclick="OnRadioClick(rbtnew),fnclear();"--%>
                        onclick="location.reload();" />
                    <input class="btn btn-primary" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
                
            </tr>
        </table>
        <table id="autocompleteTable" class="data-table" align="center" style="width:80%;display: none; font-family:Book Antiqua;">
            <tr style="color:Blue">
                <td style="width: 5%;" align="center">
                    <b>Sr No</b>
                </td>
                <td style="width: 10%;" align="center">
                    <b>Section </b>
                </td>
                <td style="width: 20%;" align="center">
                    <b>Standard</b>
                </td>
                <td style="width: 5%;" align="center">
                    <b>Admission</b>
                </td>

                  <td style="width: 5%;" align="center">
                    <b>Re-Admission</b>
                </td>
                <td style="width: 5%;" align="center">
                    <b>Update</b>
                </td>
                <td style="width: 5%;"align="center">
                   <b>Print</b> 
                </td>
                <%--<td style="width: 10%;">
                    Division
                </td>
                <td style="width: 5%;">
                </td>--%>
            </tr>
        </table>
    </div>
</asp:Content>