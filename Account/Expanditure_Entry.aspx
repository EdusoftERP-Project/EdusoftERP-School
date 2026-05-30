<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="Expanditure_Entry.aspx.cs" Inherits="Account_Expanditure_Entry" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-1.7.1.min.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script src="../Javascript/jquery.ajax_upload.0.6.min.js" type="text/javascript"></script>
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />   
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
    <script src="../Javascript/jquery.inputmask.js" type="text/javascript"></script>
        <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.9.1/jquery.min.js"></script>  
<script type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/jquery.maskedinput/1.4.1/jquery.maskedinput.js"></script>  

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
            debugger;
            FnGetSection();

            $('#tableupdate').hide();
            $("#CodeTable").hide();
            $("#plusminus").hide()
            $('#Description').hide();
            $('#ddlAccountNumberupdate').on('change', function () {
                // $('#tblshow').show();
                fnGetExistingExpenditureDetails("0");
            });
            $('#txtAmount').change(function () {
                $(this).val(parseFloat($(this).val()).toFixed(2))
            });

            // GetExpanditureType();

            GetBankList();
            //GetBankList1();


            $("#ddlBranch").on("change", function () {
                debugger;
                if ($("#ddlBranch").val() != "0") {
                    $.ajax({
                        type: "POST",
                        data: "{BankName: '" + $("#ddlbankname").val() + "', Branch: '" + $("#ddlBranch").val() + "', accountholder: '" + $('#ddlsection option:selected').text() + "'}",
                        url: "Expanditure_Entry.aspx/GetAccountNumbers",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            $("#ddlAccountNumber").empty();
                            $("#ddlAccountNumber").append("<option value='0'>--SELECT--</option>");
                            var branch = JSON.parse(msg.d);
                            $.each(branch, function (index, obj) {
                                $("#ddlAccountNumber").append("<option value='" + obj.Id + "'>" + obj.AccountNo + "</option>");
                            });
                        },
                        error: function (msg) {
                            console.log(msg);
                        }
                    });
                }
            });


            $("#ddlbankname").on("change", function () {
                debugger;
                if ($("#ddlbankname").val() != "0") {

                    $.ajax({
                        type: "POST",
                        data: "{BankId: '" + $('#ddlbankname option:selected').text() + "' , Accountholder: '" + $('#ddlsection option:selected').text() + "'}",
                        url: "Expanditure_Entry.aspx/GetBranchList1",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {

                            $("#ddlBranch").empty();
                            $("#ddlBranch").append("<option value='0'>--SELECT--</option>");
                            var branch = JSON.parse(msg.d);
                            $.each(branch, function (index, obj) {
                                $("#ddlBranch").append("<option value='" + obj.Branch + "'>" + obj.Branch + "</option>");
                            });
                        },
                        error: function (msg) {
                            console.log(msg);
                        }
                    });
                }
            });



            //$("#ddlBranchupdate").on("change", function () {
            //    debugger;
            //    if ($("#ddlBranchupdate").val() != "0") {
            //        $.ajax({
            //            type: "POST",
            //            data: "{Bankid: '" + $("#ddlbanknameupdate").val() + "', Branchid: '" + $("#ddlBranchupdate").val() + "'}",
            //            url: "Expanditure_Entry.aspx/GetAccountNumbers1",
            //            contentType: "application/json;charset=utf-8",
            //            dataType: "json",
            //            success: function (msg) {
            //                $("#ddlAccountNumberupdate").find("option").empty();
            //                $("#ddlAccountNumberupdate").find("option").append("<option value='0'>--SELECT--</option>");
            //                var branch = JSON.parse(msg.d);
            //                $.each(branch, function (index, obj) {
            //                    $("#ddlAccountNumberupdate").append("<option value='" + obj.Id + "'>" + obj.AccountNo + "</option>");
            //                });
            //            },
            //            error: function (msg) {
            //                console.log(msg);
            //            }
            //        });
            //    }
            //});

            $("#ddlsection").on("change", function () {
                debugger;
                Getexpens();
                if ($("#ddlsection").val() != "0") {
                    // Getexpens();
                    $.ajax({
                        type: "POST",
                        data: "{AccountHolderName: '" + $('#ddlsection option:selected').text() + "'}",
                        url: "Expanditure_Entry.aspx/GetBranchList",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {

                            $("#ddlbankname").empty();
                            $("#ddlbankname").append("<option value='0'>--SELECT--</option>");
                            var branch = JSON.parse(msg.d);
                            $.each(branch, function (index, obj) {
                                $("#ddlbankname").append("<option value='" + obj.BankId + "'>" + obj.Bankname + "</option>");
                            });
                        },
                        error: function (msg) {
                            console.log(msg);
                        }
                    });
                }
            });



            $("#ddlbanknameupdate").on("change", function () {
                debugger;
                if ($("#ddlbanknameupdate").val() != "0") {
                    $.ajax({
                        type: "POST",
                        data: "{BankName: '" + $("#ddlbanknameupdate").val() + "'}",
                        url: "Expanditure_Entry.aspx/GetBranchList2",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                           $("#ddlBranchupdate").find("option").empty();
                            $("#ddlBranchupdate").find("option").append("<option value='0'>--SELECT--</option>");
                            var branch = JSON.parse(msg.d);
                            $.each(branch, function (index, obj) {
                                $("#ddlBranchupdate").append("<option value='" + obj.id + "'>" + obj.Branch + "</option>");
                            });
                        },
                        error: function (msg) {
                            console.log(msg);
                        }
                    });
                }
            });

            $("#ddlAccountNumber").on("change", function () {
                debugger;
                if ($("#ddlAccountNumber").val() != "0") {
                    $.ajax({
                        type: "POST",
                        data: "{acountnumber: '" + $("#ddlbanknameupdate").val() + "'}",
                        url: "Expanditure_Entry.aspx/GetBranchList2",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            $("#ddlBranchupdate").find("option").empty();
                            $("#ddlBranchupdate").find("option").append("<option value='0'>--SELECT--</option>");
                            var branch = JSON.parse(msg.d);
                            $.each(branch, function (index, obj) {
                                $("#ddlBranchupdate").append("<option value='" + obj.id + "'>" + obj.Branch + "</option>");
                            });
                        },
                        error: function (msg) {
                            console.log(msg);
                        }
                    });
                }
            });







            $(".rowChequeInfo").hide();
            $("#rbtAddition").attr("selected", true);
            $("#rbtUpdation").attr("selected", false);
            $(".rowRegular").hide();
            $(".rowChequeInfo").hide();
            $("#txtChequeDate").click(function () {
                return validateDate($("#txtdate")[0].value, "#txtdate");
            });
            fnGetExistingReceiptDetails();
            // $('#txtexpenditurecode')[0].value = "0";
            $("#txtChequeDate").blur(function () {
                if ($("#txtChequeDate")[0].value != "")
                    return validateDate($("#txtdate")[0].value, "#txtdate");
                else
                    $("#txtChequeDate").focus();
            });
            $('#txtdate')[0].value = fngetDate();
            $('#txtdate').mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

            // $("#txtChequeDate")[0].value = fngetDate();
            // $("#txtChequeDate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

            $("#txtdate").click(function () {
                return validateDate($("#txtdate")[0].value, "#txtdate");
            });
            $("#txtdate").blur(function () {
                if ($("#txtdate")[0].value != "")
                    return validateDate($("#txtdate")[0].value, "#txtdate");
                else
                    $("#txtdate").focus();
            });



            $('#txtexpenditurename').focus();
            $('#txtexpenditurecode').bind('keydown', function (e) {
                if ($('input[name=radiobutton]:checked').val() == "2") {
                    if ($('#txtexpenditurecode')[0].value != "") {

                        fnGetExistingReceiptDetails();

                    }
                }
            });

        });

//        function OnRadioClick(ratio) {
//            debugger;
//            if (ratio.value == "2") {
//                // rowRegularnewname
//                $(".rowRegular").hide();
//                $("#newname").hide();
//                $("#idd").hide();
//            }
//            else {
//                // $(".rowRegular").show();
//                $("#idd").hide();
//                $("#newname").hide();
//                $(".rowRegular").hide();
//            }
        //        }

        function ShowmodaldialogueBox() {
            $('#btndisplay').attr('disabled', 'disabled');
            $('#btnsubmit').attr('disabled', 'disabled');
            debugger;
            $.ajax({
                type: "POST",
                url: "Expanditure_Entry.aspx/ViewFile",
                data: "{ReceiptNo:'" + $('#txtexpenditurecode')[0].value + "'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    window.open('../Reports/ReportViewer.aspx?FileName=ExpanditureEntryRecord.html', null, 'status:no;dialogWidth:470px;dialogHeight:500px;dialogHide:true;help:no;scroll:no');
                },
                error: function () {
                    jAlert('Please 5555', 'Warning Message', function (r) {
                        $('#txtAmount').focus();
                    });
                    return;
                    // alert(msg.d);
                    $('#btndisplay').attr('disabled', 'disabled')
                    $('#btnsubmit').attr('disabled', 'disabled');
                }
            });
        }

        function fnGetExistingReceiptAtferSubmit() {
            debugger;
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "Expanditure_Entry.aspx/fnGetExistingReceiptAtferSubmit",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    $("#txtexpenditurecode").find("option").empty();
                    //  $("#txtexpenditurecode").find("option").append("<option value='0'>--SELECT--</option>");
                    var branch = JSON.parse(msg.d);
                    $.each(branch, function (index, obj) {
                        $("#txtexpenditurecode").append("<option value='" + obj.ID + "'>" + obj.ID + "</option>");
                    });
                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        }


        function fnGetExistingReceiptDetails() {
            debugger;
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "Expanditure_Entry.aspx/fnGetExistingReceiptDetails",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    $("#txtexpenditurecode").find("option").empty();
                  //  $("#txtexpenditurecode").find("option").append("<option value='0'>--SELECT--</option>");
                    var branch = JSON.parse(msg.d);
                    $.each(branch, function (index, obj) {
                       // $("#txtexpenditurecode").append("<option value='" + obj.ID + "'>" + obj.ID + "</option>");
                        $("#txtexpenditurecode")[0].value = obj.ID;
                        // $('#txtexpenditurecode')[0].value = "0";
                    });
                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        }

//============================================GetExpanditureType();
        function Getexpens() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{AccountHolderName: '" + $('#ddlsection option:selected').text() + "'}",
                url: "Expanditure_Entry.aspx/Getexpens",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $("#ddlBank").empty();
                    $("#ddlBank").append("<option value='0'>--SELECT--</option>");

                    var banks = JSON.parse(msg.d);
                    $.each(banks, function (index, obj) {
                        // $("#ddlbankname").append("<option >" + obj.BankName + "</option>");
                        $("#ddlBank").append("<option value='" + obj.Expenditure_Code + "'>" + obj.Expenditure_Name + "</option>");

                    });
                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        };


        function GetBankList() {
            $.ajax({
                type: "POST",
                data: "{}",
                url: "Expanditure_Entry.aspx/GetBankList",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $("#ddlbankname").find("option").empty();
                    $("#ddlbankname").find("option").append("<option value='0'>--SELECT--</option>");

                    var banks = JSON.parse(msg.d);
                    $.each(banks, function (index, obj) {
                        // $("#ddlbankname").append("<option >" + obj.BankName + "</option>");
                        $("#ddlbankname").append("<option value='" + obj.Id + "'>" + obj.BankName + "</option>");
                  
                    });
                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        };



        function GetBankList1() {
            $.ajax({
                type: "POST",
                data: "{}",
                url: "Expanditure_Entry.aspx/GetBankList1",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $("#ddlbanknameupdate").find("option").empty();
                    $("#ddlbanknameupdate").find("option").append("<option value='0'>--SELECT--</option>");
                    var banks = JSON.parse(msg.d);
                    $.each(banks, function (index, obj) {
                        // $("#ddlbankname").append("<option >" + obj.BankName + "</option>");
                        $("#ddlbanknameupdate").append("<option value='" + obj.Id + "'>" + obj.BankName + "</option>");
                    });
                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        };



        function OnRadioClick1(ratio) {
            debugger;
            if (ratio.value == "11") {
//                // rowRegularnewname
                $(".rowRegular").hide();
                  $(".rowChequeInfo").hide();
                  $('#Radio11').attr('checked', 'checked');
                  $('#Radio21').prop('checked', null);
                  $('#Radio1').prop('checked', null);
//                $(".rowChequeInfo").show();
//                $(".rowRegular").hide();
//                $("#idd").show();
              }
             else if (ratio.value == "31") {
           // rowRegularnewname
            
                  $(".rowRegular").hide();
                  $(".rowChequeInfo").show();
                  $("#tdcheque").hide();
                  $("#tdref").hide();
                  $("#newcheque").hide();
                  $('#Radio1').attr('checked', 'checked');
                  $('#Radio21').prop('checked', null);
                  $('#Radio11').prop('checked', null);
                  //                $(".rowChequeInfo").show();
                  //                $(".rowRegular").hide();
                  //                $("#idd").show();
                  $("#plusminus").show()
              }
            else if (ratio.value == "21") {
                // $(".rowRegular").show();
//                $("#idd").show();
//                $("#newname").hide();
                $(".rowRegular").hide();
                $(".rowChequeInfo").show();
                $("#tdcheque").hide();
                $("#tdref").hide();
                $('#Radio21').attr('checked', 'checked');
                $('#Radio11').prop('checked', null);
                $('#Radio1').prop('checked', null);
                $('#txtChequeNo').attr('maxlength', '6');
                //$("#CodeTable").show();
                // $(".rowRegular").show();
                //$(".rowChequeInfo").hide();
                $("#plusminus").show()
                $("#newcheque").hide();

            }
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
        function addTableRow1(jQtable, msg) {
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
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += msg.d[z].FatherName;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += msg.d[z].CollgCode;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += msg.d[z].AccountType;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += msg.d[z].ChequeDate;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%;'align='right' >";
                                tds += msg.d[z].SurName;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:5%; 'align='center' >";
                                var Access = '<%= Session["Access"] %>';
                                tds += "<a href='#' onclick='Update(" + msg.d[z].CollgCode + "," + msg.d[z].ID + ")' class='btn btn-info btn-xs'><b>Update</b>&emsp;<span class='glyphicon glyphicon-Update'></span></a>"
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
        function fnGetExistingExpenditureDetails() {
            debugger;
            $('#autocompleteTable').show();
            //deleteRow('autocompleteTable');
            $.ajax({
                type: "POST",
                url: "Expanditure_Entry.aspx/GetExistingExpenditureDetailsforAddtable",

                data: "{BankName: '" + $("#ddlbanknameupdate").val() + "', Branch: '" + $("#ddlBranchupdate").val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                     // $('#div1').hide();
                        $('#autocompleteTable').show();
                       // assignmentvalue(msg.d[0]);
                        deleteRow('autocompleteTable');
                        addTableRow1('#autocompleteTable', msg);
                       
                    }
                    else
                        jAlert('Record not found', 'Information Message', function (r) { $('#txtname').focus(); });
                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) { });
                }
            });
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
        function assignmentvalue(item) {
            debugger;
            $('#txtexpenditurecode')[0].value = item.CollgCode;
            $('#ddlBank')[0].value = item.ID;                               //0 type
            $('#txtdate')[0].value = item.FatherName;                           //4 date
            $('#ddlBranch')[0].value = item.BranchName;
            $('#ddlAccountNumber')[0].value = item.FatherMail;
            $('#txtAmount')[0].value = item.SurName;            //5
            $('#txtDescription')[0].value = item.GRNumber;              //6
            $('#txtwho')[0].value = item.CreatedDate;
            $('#txtChequeNo')[0].value = item.ChequeDate;
            // $('#ddlbankname')[0].value = item.BankName;
            $("#ddlBank").empty();
            $("#ddlBank").append("<option value="+ (item.ID) +">" + (item.Name) + "</option>").attr("selected", "selected");

            $("#ddlsection").empty();    
            $("#ddlsection").append("<option value='" + (item.AgencyName) + "'>" + (item.AccountType) + "</option>").attr("selected", "selected");


            $("#ddlbankname").empty();
            $("#ddlbankname").append("<option value='" + (item.admissionstd) + "'>" + (item.BankName) + "</option>").attr("selected", "selected");
            debugger;
            $("#ddlBranch").empty();
            /* $("#ddlBranch").append("<option value='" + (item.Author) + "'>" + (item.BranchName) + "</option>").attr("selected", "selected");*/
            $("#ddlBranch").append("<option value='" + (item.BranchName) + "'>" + (item.BranchName) + "</option>").attr("selected", "selected");

            $("#ddlAccountNumber").empty();
            //$("#ddlAccountNumber").append("<option value='" + (item.BatchFor) + "'>" + (item.FatherMail) + "</option>").attr("selected", "selected");
            $("#ddlAccountNumber").append("<option value='" + (item.FatherMail) + "'>" + (item.FatherMail) + "</option>").attr("selected", "selected");

            $('#txtBankVoucher')[0].value = item.MotherMail;

            $('#ddlbankname').attr('disabled', 'disabled');
            $('#ddlBranch').attr('disabled', 'disabled');
            $('#ddlAccountNumber').attr('disabled', 'disabled');
            $('#txtAmount').attr('disabled', null);
            

//            $('#ddlbankname')
//            $('#ddlBranch')
//            $('#ddlAccountNumber')
            
            if (item.FormNumber == 21) {
                $(".rowChequeInfo").show();
                $("#tdcheque").show();
                $("#tdref").hide();
                $('#Radio21')[0].checked = true;
                $('#txtChequeNo')[0].value = item.ChequeDate;
              //  $('#txt_').attr('maxlength', '6');             //7
                //$('#txtChequeDate')[0].value = item.DueDate;                 //8
//                                //9
              // $('#ddlBranch')[0].value = item.BranchName;

//                
//                $('#txtBankVoucher')[0].value = item.MotherMail;
                $('#txtChequeNo')[0].value = item.ChequeDate;
            }
          else if (item.FormNumber == 31) {
                $(".rowChequeInfo").show();
                $("#tdcheque").show();
                $("#tdref").hide();
                $('#Radio1')[0].checked = true;
                $('#txtChequeNo')[0].value = item.ChequeDate;  
               // $('#txt_').attr('maxlength', '16');                                                              //7
                //$('#txtChequeDate')[0].value = item.DueDate;                 //8
               // $('#ddlbankname')[0].value = item.BankName;                    //9
               // $('#ddlBranch')[0].value = item.BranchName;
//                $('#ddlAccountNumber')[0].value = item.FatherMail;
//                
            }
           else if (item.FormNumber == 21) {
            $(".rowChequeInfo").hide();
                $('#Radio11')[0].checked = true;
                }

           }

           function Update(CollgCode, ID) {
               // $('#btnsubmit').attr('disabled', 'disabled');
               $('#tableupdate').hide();
               $('#btndisplay').attr('disabled', 'disabled');
            debugger;
            $.ajax({
                type: "POST",
                url: "Expanditure_Entry.aspx/GetExistingExpenditureDetails",
                data: "{ReceptNo:'" + CollgCode + "',ExpenditureID:'" + ID + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        $('#autocompleteTable').hide();
                        $('#table1').show();
                        assignmentvalue(msg.d[0]);
                        $('#plusminus').hide();
                    }
                    else
                        jAlert('Record not found', 'Information Message', function (r) {
                            $('#txtname').focus();
                        });
                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) { $('#txtname').focus(); });
                }

            });
        }

        function Clear() {
            debugger;
            if ($('input[name=radiobutton1]:checked').val() == '21') {
                jAlert('Please Click On Update Button', 'Information Message', function (r) {
                    $('#btnsubmit').focus();
                });
            }
            else {
                location.reload();
            
            }

        }
        function AssignvalueTextBoxes(item) {
            $('#hiddenExpenditureCode')[0].value = item.ID;
            $('#txtexpenditurecode')[0].value = item.ID;
            $('#txtexpenditurename')[0].value = item.Name; 
            $('#chkisselected')[0].value = item.ISBN;
            $('#txtAmount')[0].value = item.SurName;
            $('#ddlbankname')[0].value = item.BankName;
            $('#ddlBranch')[0].value = item.BranchName;
            $('#ddlAccountNumber')[0].value = item.FatherMail;
            $('#txtBankVoucher')[0].value = item.MotherMail;
            if (item.ISBN == 1) {
                $('#chkisselected')[0].checked = true;
            }
            else {
                $('#chkisselected')[0].checked = false;
            }
        }
        function OnRadioClick(ratio) 
        {
        debugger;
        if (ratio.value == "2") {

            //$("#plusminus").show();

                $('#table1').hide();
                $('#rbtexisting').attr('checked', 'checked');
                $('#rbtnew').prop('checked', null);
                 $('#CodeTable').hide();
            $('#tableupdate').hide();
                $('#Description').show();
                FnGetSection();
               // GetBankList1();
                $('#btnsubmit')[0].value = "UPDATE";
                fnGetExistingExpenditureDetails("0");

                if (ratio.value == "11") {
//                // rowRegularnewname
                $(".rowRegular").hide();
                  $(".rowChequeInfo").hide();
                  $('#Radio11').attr('checked', 'checked');
                  $('#Radio21').prop('checked', null);
                  $('#Radio1').prop('checked', null);
//                $(".rowChequeInfo").show();
//                $(".rowRegular").hide();
//                $("#idd").show();
              }
             else if (ratio.value == "31") {
                 //                // rowRegularnewname
                 $("#plusminus").show();
                  $(".rowRegular").hide();
                  $(".rowChequeInfo").show();
                  $("#tdcheque").hide();
                  $("#tdref").show();
                  $('#Radio1').attr('checked', 'checked');
                  $('#Radio21').prop('checked', null);
                  $('#Radio11').prop('checked', null);
                  //                $(".rowChequeInfo").show();
                  //                $(".rowRegular").hide();
                  //                $("#idd").show();
              }
            else {
                // $(".rowRegular").show();
//                $("#idd").show();
//                $("#newname").hide();
 
                $("#plusminus").show();
                $(".rowRegular").hide();
                $(".rowChequeInfo").show();
                $("#tdcheque").show();
                $("#tdref").hide();
                $('#Radio21').attr('checked', 'checked');
                $('#Radio11').prop('checked', null);
                $('#Radio1').prop('checked', null);
//                $(".rowRegular").show();
//                $(".rowChequeInfo").hide();
            }
        }
        if (ratio.value == "1") 
            {
            $('#Description').hide();
                $('#btnsubmit')[0].value = "SUBMIT";
                $('#rbtnew').attr('checked', 'checked');
                $('#rbtexisting').prop('checked', null);
                window.location = '../Account/Expanditure_Entry.aspx'
            }
            //$('#txtCompanyExpenseCode')[0].value="";
           // $('#hiddenExpenditureCode')[0].value = "";
            $('#txtexpenditurename').focus();
           // $('#txtexpenditurecode')[0].value = "0";

        }



        //add /del col in table
        function addTableRow(jQtable, count) {
            debugger;
            $('#CodeTable').show();
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            var count = table.rows.length;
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
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:5%;'align='center'>";
                            tds += count;
                            tds += "</td>";
                            break;
                        case 2:
                        debugger;
                            tds += "<td  style='width:5%;'align='center'>";
                            if($('input[name=radiobutton1]:checked').val()=="21"){
                                tds += "<input type='text'  name='code'    class='form-control input-sm' maxlength='6' onkeydown='fnNumericvalidation1(this);'  id='txt_" + count + "'  style='width:60%;' /> ";
                            }  
                            else{
                             tds += "<input type='text'  name='code'    class='form-control input-sm' maxlength='16'   id='txt_" + count + "'  style='width:60%;' /> ";
                            }            
                           
                            tds += "</td>";
                            break;

                        case 3:
                            tds += "<td  style='width:5%;'align='center'>";
                            tds += "<input type='text'  name='category'    class='form-control input-sm'   id='txtdis_" + count + "'  style='width:100%;' /> ";
                            //tds += "  <textarea class='form-control input-sm' name='category' style='width: 200px;' rows='3' id='txtdis_" + count + "'></textarea> ";
                            tds += "</td>";
                            break;

                        case 4:
                            tds += "<td style='width:5%;'align='center'>";
                            tds += "<input class='form-control input-sm' name='title' type='text' id='txtamount_" + count + "' style='width:60%;' onkeydown='fnNumericvalidation1(this);'/> ";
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




           function fninsertexpendituredetails() {
            debugger;
                       if ($('#ddlBank')[0].value == "") {
                jAlert('Please enter expenditure Type', 'Warning Message', function (r) {
                    $('#ddlBank').focus();
                });
                return;
            }
            else if ($('#ddlbankname')[0].value == "0") {
                jAlert('Please Select  Bank Name', 'Warning Message', function (r) {
                    $('#ddlbankname').focus();
                });
                return;
            }
              else if ($('#ddlBranch')[0].value == "0") {
                jAlert('Please Select  Branch', 'Warning Message', function (r) {
                    $('#ddlBranch').focus();
                });
                return;
            }

              else if ($('#ddlAccountNumber')[0].value == "0") {
                jAlert('Please Select  Account Number', 'Warning Message', function (r) {
                    $('#ddlAccountNumber').focus();
                });
                return;
            }

            else if ($('#txtAmount')[0].value == "") {
                jAlert('Please Enter Amount ', 'Warning Message', function (r) {
                    $('#txtAmount').focus();
                });
                return;
            }
           else if ($("#txtChequeNo").val() == 21) 
            {
                if (($("#txtChequeNo").val().length >6 || $("#txtChequeNo").val().length < 6)) {
                    jAlert('Cheque number not entered or invalid', 'Error Message', function (r) {
                        $('#txtChequeNo').focus();
                    });
                    return;
                }

            }
//           else if ($('input[name=radiobutton1]:checked').val()!="21" && $('input[name=radiobutton1]:checked').val()!="22") 
//            {
////                    jAlert('Plese Select Payment Type', 'Error Message', function (r) {
////                       // $('#txtChequeNo').focus();
////                    });
//                    return;
//                }

                if ($('input[name=radiobutton]:checked').val()=="2"){
                debugger;

                UpdateRecord();
                }


            var table = document.getElementById('CodeTable');
            var count = table.rows.length

            var result;
            var rows = $('#CodeTable tr:gt(0)');
            debugger;
            rows.each(function (index) {
                var code = "", title = "", firstunitmin = "", firstunitmax = "", firstsemestermin = "", firstsemestermax = "", secondunitmin = "", secondunitmax = "", secondsemestermin = "", secondsemestermax = "", practicalmin = "", practicalmax = "", isrule = "", MinMarks = "".result = "", shorttitle = "";
                var category = "", countforID = "", ID = "";

                $(this).children("td").each(function () {
                    if (this.childNodes.length > 0) {
                        debugger;
                        if (this.childNodes[0].name == "code") {
                            debugger;
                            code = this.childNodes[0].value;

                            if (code == "") {
                                jAlert('Please enter subject code', 'Warning Message', function (r) {
                                    this.childNodes[0].focus();
                                });
                                return;
                            }
                        }
                        else if (this.childNodes[0].name == "title") {
                            title = this.childNodes[0].value;
                            if (title == "") {
                                jAlert('Please enter title', 'Warning Message', function (r) {
                                    this.childNodes[0].focus();
                                });
                                return;
                            }
                        }

                        else if (this.childNodes[0].name == "category") {
                            category = this.childNodes[0].value;
                            if (category == "") {
                                jAlert('Please enter category', 'Warning Message', function (r) {
                                    this.childNodes[0].focus();
                                });
                                return;
                            }
                        }

                        var ppp = 0;
                        //countforID = this.childNodes[0].value;
                        debugger;
                        for (var pp = 1; pp < count; pp++) {
                            var ap = parseFloat($('#txtamount_' + pp)[0].value);
                            ppp = parseFloat(ppp) + parseFloat(ap);
                            //'<%= Session["ppp"] %>'==ppp;
                        }
                        debugger;
                        // ppp = ppp + ".00";
                        ppp = ppp.toFixed(2);

                        if (ppp != $('#txtAmount')[0].value) {
                            jAlert('Enter Proper Amount.', 'Information Message', function (r) { });
                            $('#txtAmount').focus();
                            return;
                        }
                        //   $('#btnsubmit').attr('disabled', 'disabled');
                       //$('#btnview').attr('disabled', 'disabled');
            debugger;

            if (code != "" && title != "" && category != "") {
               
                var ListDetails = [
                
               $('#ddlBank')[0].value,                                  //0 type
               $('input[name=radiobutton]:checked').val(),             //1  addtion/up
              $('input[name=radiobutton1]:checked').val(),          //2 cash/cheque
               $('#txtdate')[0].value,                              //3 date
               $('#txtAmount')[0].value,                           //4
               $('#txtDescription')[0].value,                    //5
               $('#txtChequeNo')[0].value,                       //6
               $('#ddlbankname option:selected').val(),                   //7
               $('#ddlBranch option:selected').val(),                    //8
               $('#ddlAccountNumber option:selected').val(),        //9
               $('#txtBankVoucher')[0].value,              //10
               $('#txtwho')[0].value,  //11
               $('#txtexpenditurecode')[0].value,   //12
               code,  //13
               title,  //14
               category,//15
                    $('#ddlsection option:selected').val(), //16 
                    $('#ddlsection option:selected').text() //17
               ];
            var jsonText = JSON.stringify({ ilist: ListDetails });
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "Expanditure_Entry.aspx/InsertupdateExpenditureDetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "") {
                        if (msg.d != "Error") {
                            switch (msg.d) {
                                case "150":
                                    jAlert('Expenditure details already exists.', 'Information Message', function (r) {
                                        location.reload();
                                    });
                                    break;
                                case "100":
                                    jAlert('Expenditure details inserted.', 'Information Message', function (r) {
                                        $('#btnsubmit').prop('disabled', 'disabled');
                                        location.reload();
                                    });
                                    break;
                                case "50":
                                    jAlert('Expenditure details updated.', 'Information Message', function (r) {
                                        window.location.reload();
                                    });
                                    break;
                                default:
                                    jAlert('Expenditure details not updated.', 'Information Message', function (r) {
                                        location.reload();
                                    });
                                    break;
                            }
                        }
                        else {
                            jAlert('Error occured while inserting expenditure details', 'Error Message', function (r) {
                                location.reload();
                            });
                            return;
                        }
                    }
                    else {
                        jAlert('You do not have enough balance in your Account', 'Information Message', function (r) {
                        });
                        return;
                    }
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;
                    $('#btnsubmit').attr('disabled', 'disabled');
                    $('#btndisplay').attr('disabled', 'disabled');
                }
            }); //  ajax close
           // $('#btnsubmit').prop('disabled', 'disabled');
  }
                    }
                });
            });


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
                                    jAlert('Bank Transaction added successfully.', 'Information Message', function (r) {
                                        // $('#txtbatchcode')[0].value = msg.d;

                                    });
                                    break;

                            }
                        }
                    }
                    else {

                    }
                }
                else {

                }
            }
            else {

            }
        }


         //Validate Date
        function UpdateRecord(CollgCode) {
            debugger;
             var ListDetails = [
               $('#ddlBank')[0].value,                                  //0 type
               $('input[name=radiobutton]:checked').val(),             //1  addtion/up
              $('input[name=radiobutton1]:checked').val(),          //2 cash/cheque
               $('#txtdate')[0].value,                              //3 date
               $('#txtAmount')[0].value,                           //4
               $('#txtDescription')[0].value,                    //5
               $('#txtChequeNo')[0].value,                       //6
               $('#ddlbankname option:selected').val(),                   //7
               $('#ddlBranch option:selected').val(),                    //8
               $('#ddlAccountNumber option:selected').val(),            //9
               $('#txtBankVoucher')[0].value,              //10
            /*   $('#txtwho')[0].value,  //11*/
               $('#txtexpenditurecode')[0].value,   //11
               $('#ddlsection option:selected').val(), //12
                 CollgCode,
               $('#ddlsection option:selected').text() //14
//               code,  //13
//               title,  //14
//               category//15

               ];
             debugger;
            var jsonText = JSON.stringify({ ilist: ListDetails });
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "Expanditure_Entry.aspx/InsertupdateExpenditureDetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "") {
                        if (msg.d != "Error") {
                            switch (msg.d) {
                                case "150":
                                    jAlert('Expenditure details already exists.', 'Information Message', function (r) {
                                    });
                                    break;
                                case "100":
                                    jAlert('Expenditure details inserted.', 'Information Message', function (r) {
                                        $('#btnsubmit').prop('disabled', 'disabled');
                                    });
                                    break;
                                case "50":
                                    jAlert('Expenditure details updated.', 'Information Message', function (r) {
                                        window.location.reload();
                                    });
                                    break;
                                default:
                                    jAlert('Expenditure details not updated.', 'Information Message', function (r) {
                                    });
                                    break;
                            }
                        }
                        else {
                            jAlert('Error occured while inserting expenditure details', 'Error Message', function (r) {
                            });
                            return;
                        }
                    }
                    else {
                        jAlert('You do not have enough balance in your Account', 'Error Message', function (r) {
                        });
                        return;
                    }
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;
                    $('#btnsubmit').attr('disabled', 'disabled');
                    $('#btndisplay').attr('disabled', 'disabled');
                }
            });
        }

        function FnGetSection() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "Expanditure_Entry.aspx/Getsection",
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







    </script>
    <input type="hidden" id="hiddenExpenditureCode" enableviewstate="true" />    
    <input type="hidden" value="Master" class="pageHead" /> 
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Account >>Expense Entry </span>
    <div id="div1">
        <table class="data-table">
            <tr>
                <td align="center" class="pageheader" colspan="5" valign="middle" style=" background-color: darkcyan; color: black;" >
                    <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
                        onclick="OnRadioClick(this);" />&nbsp;&nbsp;<span style=" font-family:Book Antiqua; text-transform:capitalize;">ADD</span>&nbsp&nbsp<input type="radio"
                            value="2" id="rbtexisting" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" />&nbsp;&nbsp;<span style=" font-family:Book Antiqua; text-transform:capitalize;">UPDATE</span>
                </td>
            </tr>
        </table>
        <table class="data-table" id="table1">
            <tr>
                <td colspan="4" class="pagedivheader" align="center" style="text-transform:capitalize;"> 
                    Payment Type Details
                </td>
            </tr>
            <tr>
               <%-- <td  style="width:25%;padding-left: 5%; text-align: right; text-transform:capitalize;">
                      Expenditure ID&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtexpenditurecode" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        class="form-control input-sm" style="width: 10%;" value="0" readonly="readonly" />
                </td>--%>
                <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform:capitalize;" >
                Payment Date
            </td>
            <td colspan="2">
                <input type="text" placeholder="DD/MM/YYYY" class="form-control input-sm dateInput" style="width: 150px;" id="txtdate" />
            </td>
            <td >
                    <input id="txtexpenditurecode" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        class="form-control input-sm" style="width: 10%; display:none;" value="0" readonly="readonly" />
                </td>

            </tr>
            <tr>
              <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;
                text-transform: capitalize; font-family: Book Antiqua;">
                Account Holder
            </td>
            <td >
                <select class="form-control input-sm" id="ddlsection" style="width: 150px; text-transform: capitalize;">
                    <option value="0">--Select--</option>
                </select>
            </td>

                <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;  text-transform:capitalize;">
                     Payment Type&nbsp;&nbsp;
                </td>
                <td >
                <select id="ddlBank" class="form-control input-sm" style="width: 150px;">
                                    <option value="0">--Select--</option>
                </select>
                </td>
                 
            </tr>
            <tr >
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;  text-transform:capitalize;">
                Bank Name
            </td>
            <td>
                <select class="form-control input-sm" id="ddlbankname" style="width: 150px;  text-transform:capitalize;">
                    <option value="0">--SELECT--</option>
                </select>
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;  text-transform:capitalize;">
                Branch
            </td>
            <td>
                <select class="form-control input-sm" id="ddlBranch" style="width: 150px;  text-transform:capitalize;">
                    <option value="0">--SELECT--</option>
                </select>
            </td>
        </tr>
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;  text-transform:capitalize;">
                Account Number
            </td>
            <td>
                <select class="form-control input-sm" id="ddlAccountNumber" style="width: 150px; text-transform:capitalize;">
                    <option value="0">--SELECT--</option>
                </select>
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;  text-transform:capitalize;">
                Voucher No.
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 200px; text-transform: uppercase;"
                    id="txtBankVoucher" />
            </td>
        </tr>

        <tr>
        <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;  text-transform:capitalize;">
                Amount (Rs.)
                 </td>
                <td>
                <input type="text" class="form-control input-sm" style="width: 200px;" id="txtAmount" placeholder="0.00" onkeydown="fnNumericvalidation1(this);" autocomplete="off"/>
            </td>

            <td class="style1" style="vertical-align: middle; display:none; text-align: right; padding-right: 10px;  text-transform:capitalize;">
                 Who Approved
            </td>
            <td colspan="3">
                <input type="text" class="form-control input-sm" style="width: 150px; display:none;" id="txtwho" />
            </td>

        </tr>

            <tr id="Description">
               <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;  text-transform:capitalize;">
                Description
            </td>
            <td colspan="3">
                <textarea class="form-control input-sm" style="width: 350px;" rows="4" id="txtDescription"></textarea>
            </td>
            </tr>
             <tr><td style="text-align: right;  text-transform:capitalize;">Payment Type
                <td  style="text-transform:capitalize;">
                    <input type="radio" value="11" style=" display:none;" id="Radio11" checked="checked" class="inputRadio1" name="radiobutton1" 
                        onclick="OnRadioClick1(this);" /><%--Cash--%>
                        <input type="radio"
                            value="21" id="Radio21"   class="inputRadio2"  name="radiobutton1"  onclick="OnRadioClick1(this);" />Cheque
                           <input type="radio"
                            value="31" id="Radio1" class="inputRadio2" name="radiobutton1"  onclick="OnRadioClick1(this);" />Transfer
                </td></td>

                
            </tr>

           
        <tr class="rowChequeInfo" id="newcheque" style="display:none;">
            <td class="style1" id="tdcheque" style="vertical-align: middle; text-align: right; padding-right: 10px;  text-transform:capitalize;">
                Cheque No.
            </td>
            <td class="style1" id="tdref" style="vertical-align: middle; text-align: right; padding-right: 10px;  text-transform:capitalize;">
                Reference No.
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 200px;" id="txtChequeNo" />
            </td>
            <%--<td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;  text-transform:capitalize;">
                Cheque Date
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 200px;" id="txtChequeDate" />
            </td>
        </tr>
        <tr class="rowChequeInfo">
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;  text-transform:capitalize;">
                Bank Name
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 200px;" id="txtBankName" />
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;  text-transform:capitalize;">
                Branch
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 200px;" id="txtBranchName" />
            </td>--%>
        </tr>



           <%-- </table>
            <table class="data-table">--%>
            <tr>
                <td align="center" colspan="4">
                    <input class="btn btn-primary" id="btnsubmit" value="Submit" type="button" onclick="fninsertexpendituredetails();" />&nbsp&nbsp&nbsp&nbsp&nbsp
                    <input class="btn btn-info" id="btnclear" value="Clear" type="button" onclick="Clear()" />&nbsp&nbsp&nbsp&nbsp&nbsp
                    <input class="btn btn-warning" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                     <input class="btn btn-yellow" id="btndisplay" value="Generate" type="button" onclick="ShowmodaldialogueBox();" style="display:none"; />
                </td>
            </tr>

               <tr>
                <td colspan="4"  align="left" id="plusminus">
                    <input id="plus" class="btn btn-info" type="button" value="+&nbsp;" onclick="addTableRow('#CodeTable',1)"
                        style="height: 30px; width: 30px; text-align: center;" title='Add subject details'
                        onmouseover='this.tiltle' />
                    <input id="minus" class="btn btn-info" type="button" value="&nbsp;-&nbsp;" onclick="deleteRow('CodeTable',1)"
                        style="height: 30px; width: 30px; text-align: center;" title='Remove checked enter subject details'
                        onmouseover='this.tiltle' />
                </td>
            </tr>

        </table>



        <table  id='tableupdate' class="data-table" style=" width:60%;">
        
                    <tr >
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;  text-transform:capitalize;">
                Bank Name
            </td>
            <td>
                <select class="form-control input-sm" id="ddlbanknameupdate" style="width: 150px;  text-transform:capitalize;">
                    <option value="0">--SELECT--</option>
                </select>
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;  text-transform:capitalize;">
                Branch
            </td>
            <td>
                <select class="form-control input-sm" id="ddlBranchupdate" style="width: 150px;  text-transform:capitalize;">
                    <option value="0">--SELECT--</option>
                </select>
            </td>


                    <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;  text-transform:capitalize;">
                Account Number
            </td>
            <td>
                <select class="form-control input-sm" id="ddlsection" style="width: 150px; text-transform:capitalize;">
                    <option value="0">--SELECT--</option>
                </select>
            </td>
        </tr>
        </tr>
        </table>
        <br />
         <br />



        <table id="autocompleteTable" class="data-table" style="width: 90%; display: none;">
            <tr style="width: 70%; color:Blue;">
                <td style="width: 5%;  text-transform:capitalize;" align="center">
                    Sr No
                </td>

               <td style="width: 5%;  text-transform:capitalize;" align="center">
                   Date
                </td>

                <td style="width: 5%;  text-transform:capitalize;" align="center">
                    Receipt no
                </td>

                 <td style="width: 5%;  text-transform:capitalize;" align="center">
                   Account No
                </td>
                 <td style="width: 5%;  text-transform:capitalize;" align="center">
                  Cheque
                </td>

                <%--<td style="width: 5%;  text-transform:capitalize;" align="center">
                    Expenditure ID
                </td>--%>
                 <td style="width: 5%;  text-transform:capitalize;" align="center">
                    Expenditure Name
                </td>
                <td style="width: 5%;  text-transform:capitalize;" align="center">
                    Amount
                </td>
                <td style="width: 5%;  text-transform:capitalize;" align="center">
                    Status
                </td>
            </tr>
        </table>
     </div>

    <table class="data-table" id="CodeTable" style=" width:80%;">
            <tr>
                <td  style="width: 1%;" align="center">
                </td>
                <td  style="width: 5%; font-weight:bold; color:Blue;" align="center">
                    Sr No
                </td>
                <td  style="width: 10%; padding-left:-2px;  font-weight:bold; color:Blue;" align="center">
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Cheque No/Reference No 
                </td>
                 <td  style="width: 10%; padding-left:-2px;  font-weight:bold; color:Blue;" align="center">
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Description 
                </td>

                <td  style="width: 10%; font-weight:bold; color:Blue;"  align="center">
                  Amount
                </td>
               
               
            </tr>
        </table>





</asp:Content>

