<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="BillEntry.aspx.cs" Inherits="Account_BillEntry" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {

            FnGetSection();
            $('#CodeTable').hide();
            $("#txtbillinvoiceno").focus();

            $('.form-control input-sm').change(function () {
                $(this).val(parseFloat($(this).val()).toFixed(2))
            });

            $('#txtbillamt').change(function () {
                $(this).val(parseFloat($(this).val()).toFixed(2))
            });


            $('#txtamounttopay').change(function () {
                $(this).val(parseFloat($(this).val()).toFixed(2))
                $('#txtexpendituretype').keyup(function (ev) {

                });
            });



            $('#ddlsection').change(function () {
                $('#plus').prop('disabled', null);
                $('#minus').prop('disabled', null); ;
            });




            debugger;
            BindAcadmicyear();
            //-GetRAte();
            //            $("#txtbillamt").mask("99.99", { placeholder: '__.__' });
            //            $("#txtcgstamt").mask("99.99", { placeholder: '__.__' });
            //            $("#txtsgstamt").mask("99.99", { placeholder: '__.__' });


            $("#txtdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $('#txtdate')[0].value = fngetDate();

            // fngetBatchCode($('#txtbatchcode'));
            $('#txtbillinvoiceno').bind('keyup', function (e) {

                if ($('#txtbillinvoiceno')[0].value != "") {
                    if ($('#txtbillinvoiceno')[0].value.length >= 1) {
                        if ($('input[name=radiobutton]:checked').val() == "2" || $('input[name=radiobutton]:checked').val() == "3") {
                            fngetBill_Invoice_NoOnKeyPress1($('#txtbillinvoiceno'));
                        }
                        //                        else {
                        //                            fngetBill_Invoice_NoOnKeyPress1($('#txtbillinvoiceno'));
                        //                        }
                    }
                }
                // alert("aaa");
            });

            $('#txtbillno').bind('keyup', function (e) {
                if ($('#txtbillno')[0].value != "") {
                    if ($('#txtbillno')[0].value.length >= 1) {
                        if ($('input[name=radiobutton]:checked').val() == "2" || $('input[name=radiobutton]:checked').val() == "3") {
                            fngetBill_Invoice_NoOnKeyPress2($('#txtbillno'));
                        }
                    }
                }
            });



            // $("#txtcompanyname").focus();
            // fngetBatchCode($('#txtbatchcode'));
            $('#txtcompanyname').bind('keyup', function (e) {
                if ($('#txtcompanyname')[0].value != "") {
                    if ($('#txtcompanyname')[0].value.length >= 1) {
                        //                        if ($('input[name=radiobutton]:checked').val() == "1") {
                        fngetCompany_NameOnKeyPress2($('#txtcompanyname'));
                        //                        }
                    }
                }
            });
            $("#txtexpendituretype").focus();
            // fngetBatchCode($('#txtbatchcode'));

            $('#txtexpendituretype').bind('keyup', function (e) {
                if ($('#txtexpendituretype')[0].value != "") {
                    if ($('#txtexpendituretype')[0].value.length >= 1) {
                        fngetExpenditureTypeOnKeyPress1($('#txtexpendituretype'));
                    }
                }
            });
            $('#txtbillinvoiceno').bind('keydown', function (e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtbillinvoiceno')[0].value != "") {
                        var loc_array = $('#txtbillinvoiceno')[0].value.split('|');
                        $('#txtbillinvoiceno')[0].value = LTrim(RTrim(loc_array[0]));
                        if ($('input[name=radiobutton]:checked').val() == "2") {
                            fnGetExistingBillEntryDetails();
                        }
                    }
                }
            });
            $('#txtbillinvoiceno').bind('keydown', function (e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtbillinvoiceno')[0].value != "") {
                        var loc_array = $('#txtbillinvoiceno')[0].value.split('|');
                        $('#txtbillinvoiceno')[0].value = LTrim(RTrim(loc_array[0]));
                        if ($('input[name=radiobutton]:checked').val() == "3") {
                            fnGetExistingBillEntryDetails();
                        }
                    }
                }
            });
            document.getElementById("rbtnew").checked = true;

        })

        //        function DoBlur() {

        //            debugger;
        //            var gst = $("#txtbillamt").val();
        //            //                    var price = $("#price").val();
        //            //                    var qty = $("#qty").val();
        //            var reeta = $("#price").val();
        //            var tot_price = (reeta * gst / 100) + reeta;
        //            var divobj = document.getElementById('tot_amount');
        //            divobj.value = tot_price;
        //        
        //        
        //        
        //        }




        function fngetBill_NoOnKeyPress(control) {
            if ($('#txtbillno')[0].value == "") {
                jAlert('Please enter value', 'Warning Message', function (r) {
                    $('#txtbillno').focus();
                });
                return;
            }
            if (control[0].value != "") {
                $.ajax({
                    type: "POST",
                    url: "BillEntry.aspx/GetExistingBillNoDetails",
                    data: "{Bill_No:'" + control[0].value + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        $(control).autocomplete({ source: msg.d, selectFirst: true,
                            select: function (event, ui) {
                                var loc_array = ui.item.value.split('|');
                                //alert("ab"+loc_array[1]);
                                control[0].value = loc_array[0];
                                $("#hiddenBillId")[0].value = loc_array[0];
                                $("#txtbillno")[0].value = LTrim(RTrim(loc_array[0]));
                                $("#txtbillinvoiceno")[0].value = LTrim(RTrim(loc_array[1]));
                                $("#hiddenCompanyExpenseCode")[0].value = loc_array[2];
                                $("#txtcompanyname")[0].value = loc_array[3];
                                $("#txtdate")[0].value = LTrim(RTrim(loc_array[4]));
                                $("#ddlforcollegeschool")[0].value = LTrim(RTrim(loc_array[5]));
                                $("#txtparticulars")[0].value = LTrim(RTrim(loc_array[6]));
                                $("#txtamounttopay")[0].value = LTrim(RTrim(loc_array[7]));
                                $("#txtexpendituretype")[0].value = LTrim(RTrim(loc_array[10]));


                                if (LTrim(RTrim(loc_array[9])) == "1") {
                                    $("#lblpaidunpaid").text("Bill Paid");
                                    $('#txtbillinvoiceno').prop('disabled', 'disabled');
                                    $('#txtcompanyname').prop('disabled', 'disabled');
                                    $('#txtdate').prop('disabled', 'disabled');
                                    $('#ddlforcollegeschool').prop('disabled', 'disabled');
                                    $('#txtparticulars').prop('disabled', 'disabled');
                                    $('#txtamounttopay').prop('disabled', 'disabled');
                                    $('#txtexpendituretype').prop('disabled', 'disabled');
                                    $('#lblpaidunpaid').prop('disabled', 'disabled');
                                    $('#btnsubmit').prop('disabled', 'disabled');
                                    jAlert("Bill Paid you cannot change the record.", "Error Message");
                                }
                                else {
                                    $('#lblpaidunpaid').text("Bill UnPaid");
                                    //$('#chkisselected')[0].checked = false;
                                    $('#txtdate').prop('disabled', null);
                                    $('#ddlforcollegeschool').prop('disabled', null);
                                    $('#txtparticulars').prop('disabled', null);
                                    $('#txtamounttopay').prop('disabled', null);
                                    $('#txtexpendituretype').prop('disabled', null);
                                    $('#lblpaidunpaid').prop('disabled', null);
                                    $('#btnsubmit').prop('disabled', null);
                                    //fngetCompany_NameOnKeyPress1();
                                }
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

        }
        function fngetBill_Invoice_NoOnKeyPress1(control) {
            //$('#txtdate')[0].value = fngetDate();
            if ($('#txtbillinvoiceno')[0].value == "") {
                jAlert('Please enter value', 'Warning Message', function (r) {
                    $('#txtbillinvoiceno').focus();
                });
                return;
            }
            if (control[0].value != "") {
                debugger;
                $.ajax({
                    type: "POST",
                    url: "BillEntry.aspx/GetExistingBillInvoiceDetails",
                    data: "{Bill_Invoice_No:'" + control[0].value + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        $(control).autocomplete({ source: msg.d, selectFirst: true,
                            select: function (event, ui) {
                                var loc_array = ui.item.value.split('|');
                                //alert("ab"+loc_array[1]);
                                control[0].value = loc_array[0];
                                $("#txtbillinvoiceno")[0].value = LTrim(RTrim(loc_array[0]));
                                $("#hiddenCompanyExpenseCode")[0].value = loc_array[1];
                                $("#txtcompanyname")[0].value = loc_array[2];
                                $("#hiddenBillId")[0].value = loc_array[9];
                                $("#txtbillno")[0].value = LTrim(RTrim(loc_array[9]));
                                $("#txtbillinvoiceno")[0].value = LTrim(RTrim(loc_array[0]));
                                $("#txtdate")[0].value = LTrim(RTrim(loc_array[3]));
                                $("#ddlforcollegeschool")[0].value = LTrim(RTrim(loc_array[4]));
                                $("#txtparticulars")[0].value = LTrim(RTrim(loc_array[5]));
                                $("#txtamounttopay")[0].value = LTrim(RTrim(loc_array[6]));
                                $("#txtexpendituretype")[0].value = LTrim(RTrim(loc_array[11]));




                                if (LTrim(RTrim(loc_array[8])) == "1") {
                                    $("#lblpaidunpaid").text("Bill Paid");

                                  $('#txtbillinvoiceno').prop('disabled', 'disabled');

                                    $('#txtdate').prop('disabled', 'disabled');
                                    $('#ddlforcollegeschool').prop('disabled', 'disabled');
                                    $('#txtparticulars').prop('disabled', 'disabled');
                                    $('#txtamounttopay').prop('disabled', 'disabled');
                                    $('#txtexpendituretype').prop('disabled', 'disabled');
                                    $('#lblpaidunpaid').prop('disabled', 'disabled');
                                    $('#btnsubmit').prop('disabled', 'disabled');

                                    jAlert("Bill Paid you cannot change the record.", "Error Message");
                                }
                                else {
                                    $('#lblpaidunpaid').text("Bill UnPaid");
                                    //$('#chkisselected')[0].checked = false;
                                    $('#txtdate').prop('disabled', null);
                                    $('#ddlforcollegeschool').prop('disabled', null);
                                    $('#txtparticulars').prop('disabled', null);
                                    $('#txtamounttopay').prop('disabled', null);
                                    $('#txtexpendituretype').prop('disabled', null);
                                    $('#lblpaidunpaid').prop('disabled', null);
                                    $('#btnsubmit').prop('disabled', null);
                                    //fngetCompany_NameOnKeyPress1();
                                }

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
        }


        function fngetBill_Invoice_NoOnKeyPress2(control) {
            //deleteRow('CodeTable');
           // deleteRow('tblchkPayment');
            debugger;
            if (control[0].value != "") {
                $.ajax({
                    type: "POST",
                    url: "BillEntry.aspx/GetExistingBillIdDetails",
                    data: "{Bill_Id:'" + control[0].value + "',Year:'" + $("#ddlyear option:selected").val() + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        $(control).autocomplete({ source: msg.d, selectFirst: true,
                            select: function (event, ui) {
                                var loc_array = ui.item.value.split('|');
                                debugger;
                                //alert("ab"+loc_array[1]);
                                control[0].value = loc_array[0];
                                $("#txtbillinvoiceno")[0].value = LTrim(RTrim(loc_array[8]));
                                $("#hiddenCompanyExpenseCode")[0].value = loc_array[1];
                                $("#txtcompanyname")[0].value = loc_array[2];
                                $("#hiddenBillId")[0].value = loc_array[9];
                                $("#txtbillno")[0].value = LTrim(RTrim(loc_array[0]));
                                $("#txtbillinvoiceno")[0].value = LTrim(RTrim(loc_array[8]));
                                $("#txtdate")[0].value = LTrim(RTrim(loc_array[3]));

                              //  $("#ddlsection").text() = (loc_array[22]);

                                $("#ddlsection").empty();
                                $("#ddlsection").append("<option value=" + loc_array[23] + ">" + loc_array[22] + "</option>");


                                $("#txtparticulars")[0].value = LTrim(RTrim(loc_array[4]));
                                debugger;
                                $("#txtamounttopay")[0].value = LTrim(RTrim(loc_array[10]));
                                $("#txtexpendituretype")[0].value = LTrim(RTrim(loc_array[11]));
                                $("#txtbillamt")[0].value = LTrim(RTrim(loc_array[10]));
                                $("#txtcgstamt")[0].value = LTrim(RTrim(loc_array[12]));
                                $("#txtsgstamt")[0].value = LTrim(RTrim(loc_array[11]));
                                $("#txtamtrate")[0].value = LTrim(RTrim(loc_array[13]));
                                $("#ddlStates")[0].value = LTrim(RTrim(loc_array[20]));
                                // $("#txtrate")[0].value = LTrim(RTrim(loc_array[16]));



                                if(LTrim(RTrim(loc_array[20])) !="MAHARASHTRA"){

                                              $("#CGST").hide();
                                               $("#SGST").hide();
                                               $("#IGST").show();
                                }  
                                else{
                                                   $("#CGST").show();
                                                   $("#SGST").show();
                                                   $("#IGST").hide();
                                }        


                                if (LTrim(RTrim(loc_array[7])) == "1") {
                                    $("#lblpaidunpaid").text("Bill Paid");
                                    //                                    $('#txtbillinvoiceno').prop('disabled', 'disabled');
                                    $('#txtdate').prop('disabled', 'disabled');
                                    $('#ddlforcollegeschool').prop('disabled', 'disabled');
                                    $('#txtparticulars').prop('disabled', 'disabled');
                                    $('#txtamounttopay').prop('disabled', 'disabled');
                                    $('#txtexpendituretype').prop('disabled', 'disabled');
                                    $('#lblpaidunpaid').prop('disabled', 'disabled');
                                    $('#btnsubmit').prop('disabled', 'disabled');
                                    $('#txtcompanyname').prop('disabled', 'disabled');

                                    //alert("Bill Paid you cannot change the record.")GetCompany_NamewithDetails2;
                                }
                                else {
                                    $('#lblpaidunpaid').text("Bill UnPaid");
                                    //$('#chkisselected')[0].checked = false;
                                    $('#txtdate').prop('disabled', null);
                                    $('#ddlforcollegeschool').prop('disabled', null);
                                    $('#txtparticulars').prop('disabled', null);
                                    $('#txtamounttopay').prop('disabled', 'disabled');
                                    $('#txtexpendituretype').prop('disabled', null);
                                    $('#lblpaidunpaid').prop('disabled', null);
                                    $('#btnsubmit').prop('disabled', null);
                                    //fngetCompany_NameOnKeyPress1();
                                }

                                var a = loc_array[6].split(',');
                                var b = loc_array[18].split(',');
                                var c = loc_array[15].split(',');
                                var d = loc_array[14].split(',');
                                var e = loc_array[16].split(',');
                                var f = loc_array[17].split(',');
                                var g = loc_array[19].split(',');
                                var h = loc_array[21].split(',');
                                var rowCount = a.length;
                                deleteRow('CodeTable');
                                for (var i = 1; i < rowCount; i++) {
                                    if (a[i] != "") {

                                       addTableRow('#CodeTable', 1);       
                                        $("#txtExpenseType_" + i + "")[0].value = a[i];
                                        
                                    }
                                }

                                  var rowCount1 = b.length;
                                for (var i = 1; i < rowCount1; i++) {
                                    if (b[i] != "") {

                                        //addTableRow('#CodeTable', 1);
                                        $("#txtGrossAmount_" + i + "")[0].value = b[i];
                                        $("#hedden_" + i + "")[0].value = b[i];
                                        
                                    }
                                }

                                if(LTrim(RTrim(loc_array[20])) !="MAHARASHTRA"){

                                var rowCount2 = h.length;
                                for (var i = 1; i < rowCount2; i++) {
                                    if (h[i] != "") {

                                       // addTableRow('#CodeTable', 1);
                                       $("#txtCGSTAmount_" + i + "")[0].value = h[i];
                                        
                                    }
                                }
                                
                                } 
                                else{

                                    var rowCount2 = c.length;
                                for (var i = 1; i < rowCount2; i++) {
                                    if (c[i] != "") {

                                       // addTableRow('#CodeTable', 1);
                                       $("#txtCGSTAmount_" + i + "")[0].value = c[i];
                                        
                                    }
                                }
                             
                                
                                }         


                                var rowCount3 = d.length;
                                for (var i = 1; i < rowCount3; i++) {
                                    if (c[i] != "") {

                                       // addTableRow('#CodeTable', 1);
                                       $("#txtSGSTAmount_" + i + "")[0].value = d[i];
                                        
                                    }
                                }
                                var rowCount4 = e.length;
                                for (var i = 1; i < rowCount4; i++) {
                                    if (c[i] != "") {

                                        //addTableRow('#CodeTable', 1);
                                       $("#txtRateofTDS_" + i + "")[0].value = e[i];
                                        
                                    }
                                }
                                 var rowCount5 = f.length;
                                for (var i = 1; i < rowCount5; i++) {
                                    if (c[i] != "") {

                                       // addTableRow('#CodeTable', 1);
                                       $("#txtTDSamount_" + i + "")[0].value = f[i];
                                        
                                    }
                                }

                                  var rowCount6 = g.length;
                                for (var i = 1; i < rowCount6; i++) {
                                    if (c[i] != "") {

                                       // addTableRow('#CodeTable', 1);
                                       $("#txtAmountToPay_" + i + "")[0].value = g[i];
                                        
                                    }
                                }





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
        }
        function fngetCompany_NameOnKeyPress2(control) {
            if ($(control)[0].value != "") {
                $.ajax({
                    type: "POST",
                    url: "BillEntry.aspx/GetCompany_NamewithDetails2",
                    data: "{CompanyExpense_Name:'" + $(control)[0].value + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        $(control).autocomplete({ source: msg.d, selectFirst: true,
                            select: function (event, ui) {
                                debugger;
                                var loc_array = ui.item.value.split('|');
                                $(control)[0].value = loc_array[1];
                                $("#hiddenCompanyExpenseCode")[0].value = loc_array[0];
                                $("#txtcompanyexpensecode")[0].value = LTrim(RTrim(loc_array[0]));
                                $("#ddlStates")[0].value = LTrim(RTrim(loc_array[2]));

                                GetRAte();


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
        }


        function OnRadioClick_Add() {
            document.getElementById("rbtnew").checked = true;
        }


        function deleteRow(tableID, isCheck) {
            try {
                debugger;
                var table = document.getElementById(tableID);
                var rowCount = table.rows.length;

                for (var i = 1; i < rowCount; i++) {
                    var row = table.rows[i];
                    if (isCheck == 1) {
                        var chkbox = row.cells[0].childNodes[0];
                        if (null != chkbox && true == chkbox.checked) {
                            table.deleteRow(i);
                            rowCount--;
                            i--;
                        }
                    } else {
                        table.deleteRow(i);
                        rowCount--;
                        i--;
                    }
                }

                //replace text
                CheckCellValue(tableID);

            } catch (e) {
                alert(e);
            }
        }







        function CheckCellValue(tableID) {
            var table = document.getElementById(tableID);
            var rowCount = table.rows.length;
            var rowNumber = 0;
            for (var i = 0; i < rowCount; i++) {
                var row = table.rows[i];
                var srno = row.childNodes[1];
                if (null != srno) {
                    if (RTrim(LTrim(srno.innerText)) != RTrim(LTrim("Sr No")) && RTrim(LTrim(srno.innerText)) != "") {
                        srno.innerText = parseInt(rowNumber) + 1;
                        rowNumber++;
                    }
                }
            }
        } 







        function fngetExpenditureTypeOnKeyPress1(control) {
            debugger;
            if ($(control)[0].value != "") {
                $.ajax({
                    type: "POST",
                    url: "BillEntry.aspx/GetExistingExpenditureDetails",
                    data: "{Expenditure_Name:'" + $(control)[0].value + "',AccountHolderName: '" + $('#ddlsection option:selected').val() + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        $(control).autocomplete({ source: msg.d, selectFirst: true,
                            select: function (event, ui) {
                                debugger;
                                var loc_array = ui.item.value.split('|');
                                $(control)[0].value = LTrim(RTrim(loc_array[1]));
                                //$('#hiddenExpenditureCode2')[0].value = LTrim(RTrim(loc_array[3]));
                                //$(control)[0].value = LTrim(RTrim(loc_array[3]));

                                var Billamt = parseFloat($("#txtbillamt")[0].value);

                                if ($('input[name=radiobutton]:checked').val()=="2"){

                                    $("#txtcgstamt")[0].value = "";

                                $("#txtsgstamt")[0].value="";
                                $("#txtamtrate")[0].value = "";
                                $("#txtamounttopay")[0].value = "";

                                }
                                var Percentage = LTrim(RTrim(loc_array[3]));
                                $('#hiddenExpenditureCode')[0].value = LTrim(RTrim(loc_array[1]));
                                $('#hiddenExpenditureCode')[0].value = LTrim(RTrim(loc_array[0]));
                                $('#hiddenExpenditureCode1')[0].value = LTrim(RTrim(loc_array[0]));
                                //$('#' + control.id).focusNextInputField();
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
        }





//       //  var ranjeet = 1
 //      // var ran = window.value;




//        var TotalGstAmount = 0;
//        var TotalGrosstAmount = 0;
//        var TotalTDSAmount = 0;
//        var TotalAmountToPay = 0;
//        function fngetAmount(controler) {
//            debugger;
//            if ($(controler)[0].value != "") {
//                $.ajax({
//                    type: "POST",
//                    url: "BillEntry.aspx/GetActualAmount",
//                    data: "{Amount:'" + $(controler)[0].value + "',Expenditure_Name:'" + $("#txtExpenseType_" + window.value + "")[0].value + "'}",
//                    contentType: "application/json; charset=utf-8",
//                    dataType: "json",
//                    success: function (msg) {
//                        debugger;
//                        // $(controler).autocomplete({ source: msg.d, selectFirst: true,
//                        //    select: function (event, ui) {
//                        debugger;
//                        var ff = msg.d;
//                        var loc_array = ff[0].split('|');
//                        //$(controler)[0].value = LTrim(RTrim(loc_array[1]));
//                        //                                $('#hiddenExpenditureCode2')[0].value = LTrim(RTrim(loc_array[3]));
//                        //  $(controler)[0].value = LTrim(RTrim(loc_array[3]));


//                        var Billamt = parseFloat($(controler)[0].value);

//                        var Percentage = LTrim(RTrim(loc_array[3]));
//                        var GstAmount = parseFloat((Billamt * Percentage / 100));

//                        TotalGstAmount = TotalGstAmount + parseFloat(GstAmount);
//                        debugger;
//                        if ($('#hiddenpp')[0].value == "") {
//                            $('#hiddenpp')[0].value = $(controler)[0].id;
//                        }

//                        if ($('#hiddenpp')[0].value = $(controler)[0].id) {
//                            TotalGrosstAmount = parseFloat(Billamt);
//                        }
//                        else {
//                            GrosstAmount = parseFloat(TotalGrosstAmount) + parseFloat(Billamt);
//                        }


//                        $('#hiddenpp')[0].value == "";


//                        var TOTALGST = parseFloat(GstAmount).toFixed(2);
//                        var cgstandsgst = parseFloat((GstAmount / 2));

//                        $("#txtCGSTAmount_" + window.value + "")[0].value = parseFloat(cgstandsgst).toFixed(2);

//                        $("#txtSGSTAmount_" + window.value + "")[0].value = parseFloat(cgstandsgst).toFixed(2);
//                        var Rate_of_TDS = LTrim(RTrim(loc_array[2]));

//                        $("#txtRateofTDS_" + window.value + "")[0].value = parseFloat(Rate_of_TDS).toFixed(2);
//                        var AmtofTDS = parseFloat((Billamt * Rate_of_TDS) / 100);
//                        $("#txtTDSamount_" + window.value + "")[0].value = parseFloat(AmtofTDS).toFixed(2);

//                        TotalTDSAmount = TotalTDSAmount + parseFloat(AmtofTDS);

//                        var ranjeetshah = parseFloat(AmtofTDS).toFixed(2);
//                        var AmountToPay = parseFloat(((Billamt + cgstandsgst + cgstandsgst) - AmtofTDS));

//                        $("#txtAmountToPay_" + window.value + "")[0].value = parseFloat(AmountToPay).toFixed(2);


//                        TotalAmountToPay = TotalAmountToPay + AmountToPay;


//                        $("#txtsgstamt")[0].value = parseFloat(TotalGstAmount).toFixed(2);
//                        $("#txtcgstamt")[0].value = parseFloat(TotalGrosstAmount).toFixed(2);

//                        $("#txtamtrate")[0].value = parseFloat(TotalTDSAmount).toFixed(2);
//                        $("#txtamounttopay")[0].value = parseFloat(TotalAmountToPay).toFixed(2);


//                        $('#hiddenExpenditureCode')[0].value = LTrim(RTrim(loc_array[1]));
//                        $('#hiddenExpenditureCode')[0].value = LTrim(RTrim(loc_array[0]));
//                        $('#hiddenExpenditureCode1')[0].value = LTrim(RTrim(loc_array[0]));



//                        //  ranjeet += 1;
//                        //$('#' + control.id).focusNextInputField();
//                        return false;
//                        //                            }
//                        //                        });

//                    },
//                    error: function (msg) {
//                        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
//                            control.focus();
//                        });
//                        return;
//                    }
//                });
//            }
//        }



        function fnkeydown(control) {
            debugger;
            $(control).bind('keydown', function (e) {
                var key = e.which;
                if (key == 13) {
                    var splitValue = control.id.split('_');
                    //alert(splitValue[0]+','+splitValue[1]+','+splitValue[2]+','+splitValue[3]);
                    if (control.value != "") {
                        debugger;
                        if (splitValue[0] != "txtExpenseType") {
                            fninsertmarks(splitValue[1], control.value);
                            //$('#' + control.id).focusNextInputField();
                            //return false;
                        }
                    }
                }
            });
        }


        //==========================================

               var TotalGstAmount = 0;
       var TotalGrosstAmount = 0;
       var TotalTDSAmount = 0;
       var TotalAmountToPay = 0;
        function fninsertmarks(Applicant, control) {

            debugger;
            $.ajax({
                type: "POST",
                data: "{Amount:'" + control + "',Expenditure_Name:'" + $("#txtExpenseType_" + Applicant + "")[0].value + "'}",
                url: "BillEntry.aspx/GetActualAmount",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;

                    var ff = msg.d;
                    var loc_array = ff[0].split('|');
                    //$(controler)[0].value = LTrim(RTrim(loc_array[1]));
                    //  $('#hiddenExpenditureCode2')[0].value = LTrim(RTrim(loc_array[3]));
                    //                        //  $(controler)[0].value = LTrim(RTrim(loc_array[3]));

                    //   debugger;
                    //var raaa=$(control)[0].id;
                    //  var loc_array = raaa.split('_');

                    var Billamt = parseFloat(control);

                    var Percentage = LTrim(RTrim(loc_array[3]));
                    var GstAmount = parseFloat((Billamt * Percentage / 100));
                    debugger;
                    TotalGstAmount = TotalGstAmount + parseFloat(GstAmount);
                    TotalGrosstAmount = TotalGrosstAmount + parseFloat(Billamt);
                    //TotalGrosstAmount = TotalGrosstAmount - ($("#hedden_" + Applicant + "")[0].value);
                    var TOTALGST = parseFloat(GstAmount).toFixed(2);


                    if ($("#ddlStates")[0].value != "MAHARASHTRA") {
                        $("#txtCGSTAmount_" + Applicant + "")[0].value = parseFloat(GstAmount).toFixed(2);
                    }
                    else {
                        var cgstandsgst = parseFloat((GstAmount / 2));
                        $("#txtCGSTAmount_" + Applicant + "")[0].value = parseFloat(cgstandsgst).toFixed(2);
                        $("#txtSGSTAmount_" + Applicant + "")[0].value = parseFloat(cgstandsgst).toFixed(2);
                    }




                    var Rate_of_TDS = LTrim(RTrim(loc_array[2]));

                    $("#txtRateofTDS_" + Applicant + "")[0].value = parseFloat(Rate_of_TDS).toFixed(2);
                    var AmtofTDS = parseFloat((Billamt * Rate_of_TDS) / 100);
                    $("#txtTDSamount_" + Applicant + "")[0].value = parseFloat(AmtofTDS).toFixed(2);

                    TotalTDSAmount = TotalTDSAmount + parseFloat(AmtofTDS);

                    var ranjeetshah = parseFloat(AmtofTDS).toFixed(2);
                    if ($("#ddlStates")[0].value != "MAHARASHTRA") {
                        var AmountToPay = parseFloat(((Billamt + GstAmount) - AmtofTDS));
                    }
                    else {
                        var AmountToPay = parseFloat(((Billamt + cgstandsgst + cgstandsgst) - AmtofTDS));
                    }


                    $("#txtAmountToPay_" + Applicant + "")[0].value = parseFloat(AmountToPay).toFixed(2);


                    TotalAmountToPay = TotalAmountToPay + AmountToPay;


                    $("#txtsgstamt")[0].value = parseFloat(TotalGstAmount).toFixed(2);
                    $("#txtcgstamt")[0].value = parseFloat(TotalGrosstAmount).toFixed(2);

                    $("#txtamtrate")[0].value = parseFloat(TotalTDSAmount).toFixed(2);
                    $("#txtamounttopay")[0].value = parseFloat(TotalAmountToPay).toFixed(2);
                    $("#txtbillamt")[0].value = parseFloat(TotalAmountToPay).toFixed(2);


                    //                        $('#hiddenExpenditureCode')[0].value = LTrim(RTrim(loc_array[1]));
                    //                        $('#hiddenExpenditureCode')[0].value = LTrim(RTrim(loc_array[0]));
                    //                        $('#hiddenExpenditureCode1')[0].value = LTrim(RTrim(loc_array[0]));



                    //New add
                    var TotalAmount = 0, GSTAmount = 0, TDSAmount = 0, Rate_of_TDS_Amount=0;
                    var count = 0;
                    $("#CodeTable tr").each(function () {
                        debugger;
                        if (count != 0) {
                            var Amountinputs = $(this).find("td").eq(3).find("input");
                            if (Amountinputs.eq(0).val() != '') {
                                TotalAmount += parseFloat(Amountinputs.eq(0).val());

                                var GSTinputs = $(this).find("td").eq(4).find("input");
                                GSTAmount += parseFloat(GSTinputs.eq(0).val());

                                var TDSinputs = $(this).find("td").eq(6).find("input");
                                TDSAmount += parseFloat(TDSinputs.eq(0).val());

                                var Rate_of_TDS_inputs = $(this).find("td").eq(7).find("input");
                                Rate_of_TDS_Amount += parseFloat(Rate_of_TDS_inputs.eq(0).val());
                            }
                           

                        }
                        count++;

                    });
                    debugger;
                    $("#txtsgstamt")[0].value = parseFloat(GSTAmount).toFixed(2);
                    $("#txtcgstamt")[0].value = parseFloat(TotalAmount).toFixed(2);

                    $("#txtamtrate")[0].value = parseFloat(Rate_of_TDS_Amount).toFixed(2);
                    $("#txtamounttopay")[0].value = parseFloat(parseFloat(TotalAmount) + parseFloat(GSTAmount) - parseFloat(Rate_of_TDS_Amount)).toFixed(2);
                    $("#txtbillamt")[0].value = parseFloat(parseFloat(TotalAmount) + parseFloat(GSTAmount) - parseFloat(Rate_of_TDS_Amount)).toFixed(2);

                    control = "";
                    //New End
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                        //ClearForm();
                    });
                    return;
                }
            });
        }









        function fnValidateRadioButton(control) {
            debugger;
            if (document.getElementById("rbtnew").checked == true) {
                //fninsertbillentrydetails();
                ValidateDate();
            }
            else if (document.getElementById("rbtexisting").checked == true) {
                //fninsertbillentrydetails();
                ValidateDate();
            }
            else {
                if (document.getElementById("rbtdelete").checked == true) {
                    jConfirm("Make sure that you want to delete the record,after clicking on Ok the record will get deleted." + "\n" + "\n" + "Are you sure you want to delete the record?" + "\n", 'Prompt For Delete', function (u) {
                        if (u)
                            fninsertbillentrydetails();
                        else {
                            jAlert('Record not deleted', 'Error Message', function (r) {
                            });
                            return;
                        }
                    });

                }
            }
        }




        //add /del col in table
        function addTableRow(jQtable, count) {
            debugger;
          if ($("#ddlStates")[0].value != "MAHARASHTRA") {
               $("#CGST").hide();
               $("#SGST").hide();
               $("#IGST").show();
          }
          else      {
              $("#CGST").show();
               $("#SGST").show();
               $("#IGST").hide();
          
          }


            $('#CodeTable').show();

            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            var count = table.rows.length;
             window.value=count;
             jQtable.each(function () {
                 var $table = $(this);
                 // Number of td's in the last table row         
                 var n = $('tr:last td', this).length + 2;
                 var tds;
                 if (((count) % 2) === 0)
                     tds = "<tr class='odd'>";
                 else
                     tds = "<tr class='even'>";
                 for (var i = 0; i < n; i++) {
                     switch (i) {
                         case 0:
                             tds += "<td style='width:5%;'align='center'>";
                             tds += createcheckBox(count, "_" + count);
                             tds += "</td>";
                             break;
                         case 1:
                             tds += "<td style='width:5%;'align='center'>";
                             tds += count;
                             tds += "</td>";
                             break;
                         case 2:
                             tds += "<td  style='width:5%;'align='center'>";
                             tds += "<input type='text'  name='ExpenseType' class='form-control input-sm' id='txtExpenseType_" + count + "'    onkeyup='fngetExpenditureTypeOnKeyPress1($(txtExpenseType_" + count + "))'  style='width:100%;' autocomplete='off'/> ";
                             tds += "</td>";
                             break;

                         case 3:
                             tds += "<td  style='width:5%;'align='right'>";
                             tds += "<input type='text'  name='GrossAmount'class='form-control input-sm'   id='txtGrossAmount_" + count + "'   style='width:100%;text-align: right;'  autocomplete='off' /> ";
                             tds += "<input type='hidden'  name='GrossAmount'class='form-control input-sm'   id='hedden_" + count + "'   style='width:100%;text-align: right;'   /> ";
                             tds += "</td>"; 
                             break;

                         case 4:
                             if ($("#ddlStates")[0].value == "MAHARASHTRA") {

                                 tds += "<td style='width:5%;'align='center'>";
                                 tds += "<input class='form-control input-sm' name='CGSTAmount' type='text' id='txtCGSTAmount_" + count + "' style='width:100%;text-align: right;'  disabled /> ";
                                 tds += "</td>";
                                 break;
                             }
                             else {
                                 tds += "<td style='width:5%;'align='center'>";
                                 tds += "<input class='form-control input-sm' name='CGSTAmount' type='text' id='txtCGSTAmount_" + count + "' style='width:100%;text-align: right;'  disabled /> ";
                                 tds += "</td>";
                                 break;

                             }

                         case 5:
                             if ($("#ddlStates")[0].value == "MAHARASHTRA") {
                                 tds += "<td  style='width:5%;'align='center'>";
                                 tds += "<input type='text'  name='SGSTAmount'    class='form-control input-sm'   id='txtSGSTAmount_" + count + "'  style='width:100%;text-align: right;'   disabled /> ";
                                 tds += "</td>";
                                 break;
                             }
                             else {
                                 tds += "<td style='width:5%;display:none;'align='center'>";
                                 tds += "<input class='form-control input-sm' name='CGSTAmount' type='text' id='txtCGSTAmount_" + count + "' style='width:100%;text-align: right;'  disabled /> ";
                                 tds += "</td>";
                                 break;
                             }

                         case 6:
                             tds += "<td  style='width:5%;'align='center'>";
                             tds += "<input type='text'  name='RateofTDS' class='form-control input-sm'    id='txtRateofTDS_" + count + "'  style='width:100%;text-align: right;'  disabled  /> ";
                             tds += "</td>";
                             break;

                         case 7:
                             tds += "<td style='width:5%;'align='center'>";
                             tds += "<input class='form-control input-sm' name='TDSamount' type='text' id='txtTDSamount_" + count + "' style='width:100%;text-align: right;'  disabled /> ";
                             tds += "</td>";
                             break;

                         case 8:
                             tds += "<td style='width:5%;'align='center'>";
                             tds += "<input class='form-control input-sm' name='AmountToPay' type='text' id='txtAmountToPay_" + count + "' style='width:100%;text-align: right;'  disabled /> ";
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

            $('#CodeTable input:text').each(function (index) {
                var textbox = $(this)[0];
                fnkeydown(textbox);
            });



        }

        //Validate Date
        function ValidateDate() {
            debugger;
            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                data: "{Date:'" + $("#txtdate")[0].value + "',Year:'" + $("#ddlyear option:selected").val() + "'}",
                url: "BillEntry.aspx/GetDayName",
                success: function (msg) {
                    if (msg.d == "-100") {
                        jAlert("Please Select Proper Financial Year", "Warning Message", function (r) {
                            //window.location.reload();
                            $("#txtdate").focus();
                        });
                    }
                    else {
                        fninsertbillentrydetails();
                    }
                },
                error: function (msg) {
                }
            });
        }

        function fninsertbillentrydetails() {
            debugger;
            var chk = 0;
            if ($('input[name=radiobutton]:checked').val() == "1") {
                if ($('#lblpaidunpaid')[0].value == true) {
                    chk = 1;
                }
                else {
                    chk = 0;
                }
            }
            if ($('input[name=radiobutton]:checked').val() == "2") {
                if ($('#lblpaidunpaid').text() == "Bill Paid") {
                    chk = 1;
                }
                else {
                    chk = 0;
                }
            }
            if ($('#txtbillinvoiceno')[0].value == "") {
                jAlert('Please enter bill invoice number', 'Warning Message', function (r) {
                    $('#txtbillinvoiceno').focus();
                });
                return;
            }


            var ListDetails = [
               $('#txtcompanyexpensecode')[0].value,    //0
               $('#txtbillno')[0].value,
               $('#txtcompanyname')[0].value,
               $('#txtbillinvoiceno')[0].value,
               $('#txtdate')[0].value,
               $('#ddlforcollegeschool option:selected').val(),     //5
               $('#txtparticulars')[0].value,
               $('#txtamounttopay')[0].value,
               $('#txtexpendituretype')[0].value,
               chk,
               $('input[name=radiobutton]:checked').val(),      //10
               $('#hiddenCompanyExpenseCode')[0].value,
               $('#hiddenExpenditureCode')[0].value,
               $('#hiddenBillId')[0].value,
               $('#hiddenExpenditureCode1')[0].value,
               $('#txtBalanceAmount')[0].value,      //15
               $("#ddlyear option:selected").val(),
               $('#txtbillamt')[0].value, //17
               $('#txtcgstamt')[0].value,  //18
               $('#txtsgstamt')[0].value,
               $('#txtrate')[0].value,   //20
               $('#txtamtrate')[0].value
               ];
            var jsonText = JSON.stringify({ ilist: ListDetails });
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "BillEntry.aspx/InsertupdateBillEntryDetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "") {
                        if (msg.d != "Error") {
                            if (msg.d != "null" || msg.d != null || msg.d != "-1" || msg.d != "NULL") {
                                if (msg.d == "-2") {
                                    jAlert('Bill Entry details already exists.', 'Information Message', function (r) {
                                        $('#btnsubmit').attr('disabled', 'disabled');
                                    });
                                }
                                else if (msg.d == "-0") {
                                    jAlert('THE BILL IS ENTERED AND UNPAID', 'Information Message', function (r) {
                                    });
                                }
                                else if (msg.d == "-10") {
                                    jAlert('THE BILL IS ENTERED AND PAID', 'Information Message', function (r) {
                                    });
                                }
                                else if (msg.d == "-4") {
                                    jAlert('Bill Entry details not updated.', 'Information Message', function (r) {
                                    });
                                }
                                else if (msg.d == "-5") {
                                    jAlert('Bill Entry details not deleted.', 'Information Message', function (r) {
                                    });
                                }

                                else {
                                    switch ($('input[name=radiobutton]:checked').val()) {
                                        case "1":
                                            jAlert('Bill Entry details inserted with Bill No:' + msg.d, 'Information Message', function (r) {
                                                $('#txtbillno')[0].value = msg.d;

                                                $('#btnsubmit').prop('disabled', 'disabled');
                                            });
                                            break;
                                        case "2":
                                            jAlert('Bill Entry details updated.', 'Information Message', function (r) {

                                         window.location.reload();
                                            });
                                            break;
                                        case "3":
                                            jAlert('Bill Entry details deleted.', 'Information Message', function (r) {
                                            });
                                            break;
                                        default:
                                            jAlert('Bill Entry details not updated.', 'Information Message', function (r) {
                                            });
                                            break;
                                    }
                                }
                            }
                            else {
                                jAlert('Error occured while inserting Bill Entry details', 'Error Message', function (r) {
                                });
                                return;
                            }
                        }
                        else {
                            jAlert('Operation not executed, contact to administrator..', 'Error Message', function (r) {
                            });
                            return;
                        }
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

        function fngetCompanyName(control) {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetCompany_NamewithDetails",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $(control).autocomplete({ source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            $(control)[0].value = LTrim(RTrim(loc_array[1]));
                            $("#txtcompanyexpensecode")[0].value = LTrim(RTrim(loc_array[0]));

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
        function fngetExpenditureName(control) {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetExpenditure_NamewithDetails",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $(control).autocomplete({ source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            $(control)[0].value = LTrim(RTrim(loc_array[1]));
                            $("#txtexpenditurecode")[0].value = LTrim(RTrim(loc_array[0]));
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

        function OnRadioClick(ratio) {
            debugger;
            if (ratio.value == "1")
                $('#txtdate')[0].value = fngetDate(); 
            FnGetSection();

            $('#txtbillinvoiceno').value = 0;
            $('#txtcompanyname').value = 0;
            $('#txtparticulars')[0].value = "";
            $('#ddlsection').value = 0;
            $('#ddlStates')[0].value = "";
            $('#txtdate').prop('disabled', null);
            $('#ddlforcollegeschool').prop('disabled', null);
            $('#txtparticulars').prop('disabled', null);
            $('#txtamounttopay').prop('disabled', null);
            $('#txtexpendituretype').prop('disabled', null);
           $('#txtamounttopay').prop('disabled', 'disabled');
            $('#btnsubmit').prop('disabled', null);
            if (ratio.value == "2") {
                $('#txtbillno').focus();
                //fngetBatchCode($('#txtbatchno'));
                if ($('#txtcompanyname')[0].value != "") {
                    if ($('#txtcompanyname')[0].value.length > 1) {
                        //fngetCompany_NameOnKeyPress1($('#txtcompanyname'));
                    }
                }
            }
            if (ratio.value == "3") {
                //fngetBatchCode($('#txtbatchno'));
                if ($('#txtcompanyname')[0].value != "") {
                    if ($('#txtcompanyname')[0].value.length > 1) {
                        //fngetCompany_NameOnKeyPress1($('#txtcompanyname'));
                    }
                }
            }
            $('#hiddenCompanyExpenseCode')[0].value = "";
            $('#btnsubmit').prop('disabled', null);
            $('#btnsubmit').prop('disabled', null);

            if (ratio.value == "2") {
                $('#txtbillno').attr("disabled", false); 
                $('#txtbillno').focus();
                $('#btnsubmit')[0].value = "UPDATE";
                $('#lblmassage').hide();
            }
            else {
                $('#btnsubmit')[0].value = "SUBMIT";
                $('#txtbillno').attr("disabled", true);
                $('#rbtnew').attr('checked', 'checked');
                $('#rbtexisting').prop('checked', null);
                $('#rbtdelete').prop('checked', null);
                location.reload();
            }
            if (ratio.value == "3") {
                $('#rbtdelete').attr('checked', 'checked');
                $('#rbtnew').prop('checked', null);
                $('#rbtexisting').prop('checked', null);
                //$('#txtbillno').prop('readonly',true);
                $('#txtbillno').attr("disabled", false);
                $('#btnsubmit')[0].value = "DELETE";
            }
            else if (ratio.value == "2") {
                $('#txtbillno').focus();
                $('#btnsubmit')[0].value = "UPDATE";
            }
            else
                $('#btnsubmit')[0].value = "SUBMIT";
            $('#txtbillno')[0].value = "",
               $('#txtcompanyname')[0].value = "",
                  $('#txtbillinvoiceno')[0].value = "",
            //                   $('#txtdate')[0].value = "",
            //   $('#ddlforcollegeschool')[0].value = "",
                     mysel = document.getElementById('ddlforcollegeschool');
            mysel.selectedIndex = 0;
            $('#txtparticulars')[0].value = "",
                     $('#txtamounttopay')[0].value = "",
                     $('#txtcompanyname')[0].value = "",
                     $('#txtexpendituretype')[0].value = "",
                     $('#lblpaidunpaid').text('');
            //$('#chkisselected')[0].value = "";
            $('#txtbillno').focus();
           
        }
        function fnGetExistingBillEntryDetails() {
            if ($('#txtbillinvoiceno')[0].value == "") {
                jAlert('Please enter bill invoice number', 'Warning Message', function (r) {
                    $('#txtbillinvoiceno').focus();
                });
                return;
            }

            $.ajax({
                type: "POST",
                url: "BillEntry.aspx/GetExistingBillEntryDetails",
                data: "{Bill_Invoice_No:'" + $('#txtbillinvoiceno')[0].value + "',CompanyExpense_Name:'" + $('#txtcompanyname')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {

                        $('#txtbillinvoiceno').autocomplete(
                        {
                            source: msg.d,
                            select: function (event, ui) {
                                var loc_array = ui.item.value.split('|');
                                $("#txtexpenditurecode")[0].value = LTrim(RTrim(loc_array[0]));
                                $('#hiddenExpenditureCode')[0].value = LTrim(RTrim(loc_array[0]));
                                $('#txtbillinvoiceno')[0].value = LTrim(RTrim(loc_array[1]));
                                $('#txtcompanyname')[0].value = LTrim(RTrim(loc_array[2]));
                                $('#txtdate')[0].value = LTrim(RTrim(loc_array[3]));
                                $('#ddlforcollegeschool option:selected').val = LTrim(RTrim(loc_array[4]));
                                $('#txtparticulars')[0].value = LTrim(RTrim(loc_array[5]));
                                $('#txtamounttopay')[0].value = LTrim(RTrim(loc_array[6]));
                                $('#txtexpendituretype')[0].value = LTrim(RTrim(loc_array[7]));
                                $('#lblpaidunpaid')[0].value = LTrim(RTrim(loc_array[8]));

                                return false;
                            }
                        });


                    }
                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) { $('#txtcompanyname').focus(); });
                }
            });
        }

        function BindAcadmicyear() {
            debugger;
            $.ajax({
                type: "POST",
                url: "BillEntry.aspx/GetAcadmicYear",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != null) {
                        if (msg.d != null) {
                            if (msg.d.length > 0) {
                                $('#ddlyear').get(0).options.length = 0;
                                var selectedyear = "";
                                $.each(msg.d, function (index, item) {
                                    if (item.Isselected) {
                                        selectedyear = item.ID;
                                    }
                                    $('#ddlyear').get(0).options[$('#ddlyear').get(0).options.length] = new Option(item.Acadmicyear, item.ID);

                                });

                                $("#ddlyear")[0].value = selectedyear;
                            }
                        }
                    }
                },
                error: function (msg) {
                    jAlert('Error Discription:' + msg.d, 'Error Message', function (r) {
                        $('#ddlyear').focus();
                    });
                    return;
                }
            });
        }

        function GetDayName() {
            debugger;
            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                data: "{Date:'" + $("#txtdate")[0].value + "',Year:'" + $("#ddlyear option:selected").val() + "'}",
                url: "BillEntry.aspx/GetDayName",
                success: function (msg) {
                    debugger;
                    if (msg.d == "-100") {
                        jAlert("Please Select Proper Financial Year", "Warning Message", function (r) {
                            //window.location.reload();
                            $("#txtdate").focus();
                        });
                    }
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                        //ClearForm();
                    });
                    $("#wait").hide();
                    return;
                }
            });
        }
        //Neeraj
        function GetRAte() {
            debugger;
            /*var Rate = $('#txtcompanyname')[0].value;*/
            var Rate = $('#hiddenCompanyExpenseCode')[0].value;
            
            $.ajax({
                type: "POST",
                url: "BillEntry.aspx/getrate",
                data: "{rate:'" + Rate + "' }",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d == "") {
                        jAlert("Please Enter Rate Of TDS Amount", "Warning Message", function (r) {
                        });
                    }
                    else {
                        $('#txtrate').val(JSON.parse(msg.d)[0].rate);
                    }
                }
            });
        }


        function fninsertcourse() {
            debugger;
            var table = document.getElementById('CodeTable');
            var count = table.rows.length
            var result;
            var rows = $('#CodeTable tr:gt(0)');
           var ExpenseType = "", GrossAmount = "", CGSTAmount = "", SGSTAmount = "", RateofTDS = "", TDSamount = "", AmountToPay = "";
            var category = "", countforID = "", ID = "";
            rows.each(function (index) {
                $(this).children("td").each(function () {
                    if (this.childNodes.length > 0) {
                        debugger;
                        if (this.childNodes[0].name == "ExpenseType") {
                            debugger;
                            ExpenseType +=',' + this.childNodes[0].value ;
                            if (ExpenseType == "") {
                                jAlert('Please enter Expenditure Type', 'Warning Message', function (r) {
                                    this.childNodes[0].focus();
                                });
                                return;
                            }
                        }
                        else if (this.childNodes[0].name == "GrossAmount") {
                            GrossAmount +=',' + this.childNodes[0].value;
                            if (GrossAmount == "") {
                                jAlert('Please enter Amount', 'Warning Message', function (r) {
                                    this.childNodes[0].focus();
                                });
                                return;
                            }
                        }


                        else if (this.childNodes[0].name == "CGSTAmount") {
                        if(this.childNodes[0].value!="")   {   
                            CGSTAmount += ',' + this.childNodes[0].value ;
                            }
                            if (CGSTAmount == "") {
                                jAlert('Please enter Amount', 'Warning Message', function (r) {
                                    this.childNodes[0].focus();
                                });
                                return;
                            }
                        }

                        else if (this.childNodes[0].name == "SGSTAmount") {
                            SGSTAmount +=',' +this.childNodes[0].value ;
                            if (SGSTAmount == "") {
                                jAlert('Please enter Amount', 'Warning Message', function (r) {
                                    this.childNodes[0].focus();
                                });
                                return;
                            }
                        }

                        else if (this.childNodes[0].name == "RateofTDS") {
                            RateofTDS += ',' + this.childNodes[0].value ;
                            if (RateofTDS == "") {
                                jAlert('Please enter Amount', 'Warning Message', function (r) {
                                    this.childNodes[0].focus();
                                });
                                return;
                            }
                        }


                        else if (this.childNodes[0].name == "TDSamount") {
                            TDSamount += ',' + this.childNodes[0].value ;
                            if (TDSamount == "") {
                                jAlert('Please enter Amount', 'Warning Message', function (r) {
                                    this.childNodes[0].focus();
                                });
                                return;
                            }
                        }


                        else if (this.childNodes[0].name == "AmountToPay") {
                            AmountToPay +=',' + this.childNodes[0].value ;
                            if (AmountToPay == "") {
                                jAlert('Please enter Amount', 'Warning Message', function (r) {
                                    this.childNodes[0].focus();
                                });
                                return;
                            }
                        }

                    }

                });
            });

            var chk = 0;
            if ($('input[name=radiobutton]:checked').val() == "1") {
                if ($('#lblpaidunpaid')[0].value == true) {
                    chk = 1;
                }
                else {
                    chk = 0;
                }
            }
            if ($('input[name=radiobutton]:checked').val() == "2") {
                if ($('#lblpaidunpaid').text() == "Bill Paid") {
                    chk = 1;
                }
                else {
                    chk = 0;
                }
            }
            if ($('#txtbillinvoiceno')[0].value == "") {
                jAlert('Please enter bill invoice number', 'Warning Message', function (r) {
                    $('#txtbillinvoiceno').focus();
                });
                return;
            }
                        if (ExpenseType != "" && GrossAmount != "" && CGSTAmount != ""  && RateofTDS != "" && TDSamount != "" && AmountToPay != "") {
                            debugger;
                            var ListDetails = [
                                  $('#ddlyear option:selected').text(),  //0
                                   $('#txtbillno')[0].value,  //1
                                   $('#txtbillinvoiceno')[0].value,  //2
                                   $('#txtdate')[0].value, //3
                                   $('#txtcompanyname')[0].value,  //4
                                   $('#txtparticulars')[0].value,  //5
                                   $('#txtbillamt')[0].value,  //6
                                   ExpenseType,  //7
                                   GrossAmount,  //8
                                   CGSTAmount,  //9
                                   SGSTAmount,  //10
                                   RateofTDS,  //11
                                   TDSamount,  //12
                                   AmountToPay,  //13
                                   $('#txtcgstamt')[0].value,                   //14
                                   $('#txtsgstamt')[0].value,                  //15
                                   $('#txtamtrate')[0].value,                 //16
                                   $('#txtamounttopay')[0].value,            //17
                                   $('#hiddenCompanyExpenseCode')[0].value, //18
                                   $('input[name=radiobutton]:checked').val(),      //19
                                   chk, //20
                                   $('#txtBalanceAmount')[0].value,      //21
                                  $('#ddlStates')[0].value,      //22
                                  $('#ddlsection option:selected').val()     //23

                                    ];

                            var jsonText = JSON.stringify({ ilist: ListDetails });
                            $.ajax({
                                type: "POST",
                                data: jsonText,
                                url: "BillEntry.aspx/InsertupdateBillEntryDetails",
                                contentType: "application/json; charset=utf-8",
                                dataType: "json",
                                async: false,
                                success: function (msg) {
                                    result = msg.d;
                                },
                                error: function (msg) {
                                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                                    });
                                    return;
                                }
                            });
                        }
            //message
                        if (result != "") {
                if (result != "Error") {
                    if (result != "null" && result != null) {
                        if (result == "-2") {
                            jAlert('Subject already exists.', 'Information Message', function (r) {
                                $('#btnsubmit').prop('disabled', null);
                                $('#txtcode').focus();
                            });
                        }
                        else {
                            switch ($('input[name=radiobutton]:checked').val()) {
                                case "1":
                                    jAlert('Bill Entry details inserted with Bill No:' + result, 'Information Message', function (r) {
                                        $('#txtbillno')[0].value = result;
                                        $('#btnsubmit').prop('disabled', 'disabled');
                                    });
                                    break;
                                case "2":
                                    jAlert('Bill Entry details updated.', 'Information Message', function (r) {
                                    window.location.reload();
                                    });
                                    break;
                                case "3":
                                    jAlert('Bill Entry details deleted.', 'Information Message', function (r) {
                                    });
                                    break;
                                default:
                                    jAlert('Bill Entry details not updated.', 'Information Message', function (r) {
                                    });
                                    break;
                            }
                        }
                    }
                }
            }
        }




        function FnGetSection() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "BillEntry.aspx/Getsection",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $("#ddlsection").empty();
                    $("#ddlsection").append("<option value='0'>--SELECT--</option>");
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        debugger;
                        $("#ddlsection").append("<option value='" + obj.ID + "'>" + obj.PettyCashType + "</option>");

                    });
                },
                error: function (msg) {
                    jAlert('Section cannot be added. Try again.', 'Error Message', function (r) {
                    });
                }
            });
        }






        //Neeraj
        function CalculateFee() {
            debugger;

            var Billamt = parseFloat($("#txtbillamt")[0].value);

            var gstamount = parseFloat($('#hiddenExpenditureCode2')[0].value);

            var cgst = parseFloat($("#txtcgstamt")[0].value);
            var sgst = parseFloat($("#txtsgstamt")[0].value);
            var rate = parseFloat($("#txtrate")[0].value);
            var AmtofTDS = parseFloat($("#txtamtrate")[0].value);
            var AmttoPay = parseFloat($("#txtamounttopay")[0].value);

            $("#txtamtrate")[0].value = (Billamt * rate) / 100;

            $("#txtamounttopay")[0].value = ((Billamt + cgst + sgst) - AmtofTDS);
        }


    </script>
<%--======================================================================================HTML==================================================================--%>
    <input id="txtcompanyexpensecode" type="hidden" />
    <input id="txtBalanceAmount" type="hidden" />
    <input type="hidden" id="hiddenExpenditureCode2" enableviewstate="true" />
    <input type="hidden" id="hiddenExpenditureCode1" enableviewstate="true" />
    <input type="hidden" id="hiddenCompanyExpenseCode" enableviewstate="true" />
    <input type="hidden" id="hiddenExpenditureCode" enableviewstate="true" />
    <input type="hidden" id="hiddenBillId" enableviewstate="true" />
      <input type="hidden" id="hiddenpp" enableviewstate="true" />


    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Purchase >> Bill Entry </span>
    <div class="LeftColumn">
    </div>
    <div class="RightColumn">
        <table class="data-table"  style="display:none">
            <tr>
                <td align="center" class="pageheader" colspan="3" valign="middle">
                    <input type="radio" value="3" id="Radio1" checked="checked" class="inputRadio1" name="radiobutton1"
                        onclick="window.location='../Account/BillEntry.aspx'" />&nbsp;&nbsp;<span style="font-family: Book Antiqua;
                            text-transform: capitalize;">Bill Entry</span>&nbsp&nbsp<input type="radio" value="4"
                                id="Radio2" class="inputRadio1" name="radiobutton1" onclick="window.location='../Account/SalesEntry.aspx'" />&nbsp;&nbsp;<span
                                    style="font-family: Book Antiqua; text-transform: capitalize;">Sales Entry</span>
                </td>
            </tr>
        </table>
        <table class="data-table">
            <tr>
                <td style="color: black;background-color:#e7c6c6;" align="center" class="pageheader" colspan="5" valign="middle" >
                    <input type="radio" value="1" id="rbtnew" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" />&nbsp;&nbsp;ADD&nbsp&nbsp<input
                        type="radio" value="2" id="rbtexisting" class="inputRadio" name="radiobutton"
                        onclick="OnRadioClick(this);" />&nbsp;&nbsp;UPDATE
                    <input type="radio" value="3" id="rbtdelete" class="inputRadio" name="radiobutton"
                        onclick="OnRadioClick(this);" style="display: none;" /><%--&nbsp;&nbsp;DELETION--%>
                </td>
            </tr>
        </table>
        <table class="data-table" id="table1">
           
            <tr>
                <td class="Label" align="right">
                    Acadmic Year&nbsp;&nbsp;
                </td>
                <td>
                    <select class="inputText" id="ddlyear">
                        <option>Select</option>
                    </select>
                </td>
                <td class="Label" align="right" style="width: 20%;">
                    Bill Serial No&nbsp;&nbsp;
                </td>
                <td style="width: 40%;">
                    <input id="txtbillno" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        disabled="disabled" style="width: 20%;" value="00" />
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 20%;">
                    Bill/Invoice No&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtbillinvoiceno" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        style="width: 50%; text-transform: uppercase;" autocomplete="off"/>
                    <label id="Label1" style="color: Red">
                        *</label>
                </td>
                <td class="Label" align="right" style="width: 20%;">
                    Date&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtdate" onfocus="DoFocus(this);"  placeholder="DD/MM/YYYY" onblur="GetDayName();" class="inputText nalinee dateInput"
                        style="width: 50%;" />
                    <label id="Label2" style="color: Red">
                        *</label>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 20%;">
                    Vendor Name&nbsp;&nbsp;
                </td>
                <td style="width: 27%;">
                    <input id="txtcompanyname" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        style="width: 90%; text-transform: capitalize;" autocomplete="off"/>
                    <label id="lblstar" style="color: Red">
                        *</label>
                </td>
                <td class="Label" align="right" style="width: 20%;">
                    States&nbsp;&nbsp;
                </td>
                <td>
                    <input id="ddlStates" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        style="width: 70%; text-transform: capitalize; "disabled="disabled" />
                </td>


            </tr>

            <tr>
               <td class="Label" align="right" style="width: 20%;">
                    Particulars&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtparticulars" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        style="width: 100%; text-transform: capitalize;" autocomplete="off"/>
                </td>
            <td class="Label" style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform:capitalize; font-family:Book Antiqua;">
                Account Holder
            </td>
            <td>
                <select class="inputText" id="ddlsection" style="width: 150px; text-transform:capitalize; font-family:Book Antiqua;">
                    <option value="0">--SELECT--</option>
                </select>
            </td>
            </tr>
            
            <tr>

                <td class="Label" align="right" style="width: 20%;">
                    Expenditure Type &nbsp;&nbsp;
                </td>
                <td colspan="1" align="left" id="plusminus" >
                    <input type="text" class="input-sm form-control inputText" style="width: 452px; display: inline;
                        display: none;" id="txtexpendituretype" />&nbsp;&nbsp;
                    <input id="plus" class="btn btn-info"  type="button" value="+&nbsp;" onclick="addTableRow('#CodeTable',1)"
                        style="height: 30px; width: 30px; text-align: center;"disabled="disabled" title='Add subject details'
                        onmouseover='this.tiltle' />
                    <input id="minus" class="btn btn-info" type="button" value="&nbsp;-&nbsp;" onclick="deleteRow('CodeTable',1)"
                        style="height: 30px; width: 30px; text-align: center;"disabled="disabled" title='Remove checked enter subject details'
                        onmouseover='this.tiltle' />
                </td>
                <%--                    <input id="txtexpendituretype" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        style="width: 50%; text-transform: capitalize;" />--%>
                <%--                    <label id="Label5" style="color: Red" ">
                        *</label>--%>
<%--                </td>--%>
                <td class="col-sm-2" style="width: 20%;" align="right">
                    Bill Amount&nbsp;&nbsp;
                </td>
                <td colspan="1">
                    <input id="txtbillamt" style="width: 100px;" class="form-control input-sm" onkeydown="fnNumericvalidation1(this);"
                        value="0.00" onblur="CalculateFee()" disabled="disabled" />
                </td>
            </tr>
            </table>
                <%--=================================================================================================================--%>
                <table class="data-table" id="CodeTable">
                    <tr>
                        <td style="width: 1%;" align="center">
                        </td>
                        <td style="width: 5%; font-weight: bold; color: red;" align="center">
                            Sr No
                        </td>
                        <td style="width: 10%; padding-left: -2px; font-weight: bold; color: red;" align="center">
                            Expenditure Type
                        </td>
                        <td style="width: 10%; padding-left: -2px; font-weight: bold; color: red;" align="center">
                            Gross Amount
                        </td>
                       
                        <td id="CGST" style="width: 10%; padding-left: -2px; font-weight: bold; color: red;" align="center">
                            CGST Amount
                        </td>
                        <td  id="SGST" style="width: 10%; padding-left: -2px; font-weight: bold; color: red;" align="center">
                            SGST Amount
                        </td>

                         <td  id="IGST" style="width: 10%; padding-left: -2px; font-weight: bold; color: red;" align="center">
                            IGST Amount
                        </td>
                        <td style="width: 10%; padding-left: -2px; font-weight: bold; color: red;" align="center">
                            Rate of TDS%
                        </td>
                        <td style="width: 10%; padding-left: -2px; font-weight: bold; color: red;" align="center">
                            TDS Amount
                        </td>
                        <td style="width: 10%; font-weight: bold; font-weight: bold; color: red;" align="center">
                            Amount To Pay
                        </td>
                    </tr>
                </table>
                <%--======================================================================================================================--%>
                <table class="data-table" id="table2">
                    <tr>
                        <td class="col-sm-2" style="width: 20%;" align="right">
                            Gross Amount&nbsp;&nbsp;
                        </td>
                        <td colspan="1">
                            <input id="txtcgstamt" style="width: 195px;" onkeydown="fnNumericvalidation1(this);"
                                class="form-control input-sm" value="00.00" disabled="disabled"/>
                        </td>
                        <td class="col-sm-2" style="width: 20%;" align="right">
                            GST Amount&nbsp;&nbsp;
                        </td>
                        <td colspan="1">
                            <input id="txtsgstamt" style="width: 241px;" onkeydown="fnNumericvalidation1(this);"
                                class="form-control input-sm" value="00.00" onblur="CalculateFee()" disabled="disabled" />
                        </td>
                    </tr>
                    <tr>
                        <%-- <td class="col-sm-2" style="width:35%;" align="right">
                    RATE OF TDS&nbsp;&nbsp;
                </td>
                <td colspan="4">
                    <input id="txtrate" style="width:300px;" onkeydown="fnNumericvalidation1(this);" class="form-control input-sm" value="00.00"  />
                </td>--%>
                        <td class="col-sm-2" style="width: 20%;" align="right">
                            TDS Amount&nbsp;&nbsp;
                        </td>
                        <td colspan="1">
                            <input id="txtamtrate" style="width: 195px;" class="form-control input-sm" onkeydown="fnNumericvalidation1(this);"
                                value="00.00" disabled="disabled" />
                        </td>
                        <td class="Label" align="right" style="width: 20%;">
                            Amount To Pay &nbsp;&nbsp;
                        </td>
                        <td>
                            <input id="txtamounttopay" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                                disabled="disabled" style="width: 50%;" />
                           <%-- <label id="Label4" style="color: Red">
                                *</label>--%>
                        </td>
                    </tr>
                    <tr>
                        <td class="Label" align="right">
                            BillPaid/UnPaid &nbsp;&nbsp;
                        </td>
                        <td align="left">
                            <label id="lblpaidunpaid" style="color: Red">
                            </label>
                        </td>
                        <td colspan="2" id="lblmassage">
                         <span  style="color:red; font-weight:bold; text-align:center;">NOTE : Insert AMOUNT In Textbox And Then PRESS ENTER KEY.</span>
                        </td>
                    </tr>
                </table>
                <table class="data-table">
                    <tr>
                        <td align="center">
                            <input class="button" id="btnsubmit" value="SUBMIT" type="button" onclick="fninsertcourse(this);" />
                            <input class="button" id="btnclear" value="CLEAR" type="button" onclick="window.location.reload();" />
                            <input class="button" id="btnexit" value="EXIT" type="button" onclick="window.location='../Home/HomeDashboard'" />
                        </td>
                    </tr>
                </table>
    </div>
</asp:Content>
