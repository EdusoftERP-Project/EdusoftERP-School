<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="AdmissionRegister.aspx.cs" Inherits="Reports_AdmissionRegister" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../fancyapps/lib/jquery.mousewheel-3.0.6.pack.js" type="text/javascript"></script>
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5"
        media="screen" />
    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <style type="text/css">
        .fancybox-custom .fancybox-skin
        {
            -box-shadow: 0 0 50px #222;
        }
    </style>
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {

            $('#wait').hide();
            $('#chkselectall').bind('change', function (e) {
                var User = '<%=Session["UserName"]%>';
         
                var a;

                var cnt = $('input[class="checkbox1"]:checked').length;
                if ($("#chkselectall").is(':checked')) {
                    $('input[class="checkbox1"]').attr("checked", "checked");

                }
                else {
                    $('input[class="checkbox1"]').attr("checked", false);
                }
            });
            $("#txtstartdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtenddate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $('#btnaddemail').hide();
            $('#btnaddmobile').hide();

            $('#ddlclass').bind("change", function () {
                if ($(this).val() != "0") {
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                }
            });
            $('#ddlbatch').val("0");
            fngetbatchcode("3");
            $('#ddlbatch').bind('change', function () {
                deleteRow('autocompleteTableCancel');
                if ($(this).val() != "0") {
                    fngetStandard($('#ddlbatch option:selected').text());
                }
            });
            $('#txtstudent').bind('keyup', function (e) {
                if ($('#txtstudent')[0].value != "") {
                    if ($('#txtstudent')[0].value.length >= 1) {
                        fngetStudentCode($('#txtstudent'));
                    }
                }
            });
            $("#txtstartdate")[0].value = fngetDate();
            $("#txtenddate")[0].value = fngetDate();
            $('#txtstudent').bind('keydown', function (e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtstudent')[0].value != "" && $('#txtstudent')[0].value != "YYY") {
                        if ($('#txtstudent')[0].value.length < 4) {
                            fngetdataOnStudentCodeEnter();
                            $('#btnsubmit').focus();
                        }
                    }
                }
            });
//            $('#txtnewonly').bind('keydown', function (e) {
//                var key = e.which;
//                if (key == 13) {
//                    if ($('#txtnewonly')[0].value == "y") {
//                        $('#Admissiontype').attr('disabled', 'disabled');
//                        $('#Admissiontype')[0].value = "1";
//                    }
//                    else {
//                        $('#Admissiontype').attr('disabled', null);
//                    }
//                }
//            });
            $("#txtstartdate").blur(function () {
                return validateDate($("#txtstartdate")[0].value, $("#txtstartdate"));
            });
            $("#txtenddate").blur(function () {
                if ($("#txtenddate")[0].value != "") {
                    if ($("#txtstartdate")[0].value == "") {
                        jAlert('Please Enter start date', 'Enter Start Date', function (r) {
                            $("#txtstartdate").focus();
                        });
                    }
                    else {
                        return validateDate($("#txtenddate")[0].value, $("#txtenddate"));
                    }
                }
            });
            $("#txtstartdate").focus();
        });
        function validateDate(FromDate, FieldName) {
            if (FromDate != "") {
                var filter = new RegExp("(0[123456789]|10|11|12|13|14|15|16|17|18|19|20|21|22|23|24|25|26|27|28|29|30|31)([/])(0[123456789]|10|11|12)([/])([1-2][0-9][0-9][0-9])");
                if (filter.test(FromDate)) {
                }
                else {
                    jAlert('Please Enter valid date', 'Enter Valid Date', function (r) {
                        $(FieldName).focus();
                    });
                }
            }
        }
        function fngetStudentCode(control) {
            $.ajax
		({
		    type: "POST",
		    url: "../MasterPage/Default.aspx/GetStudentCode_Newwithstudencode",
		    data: "{isCondition:16,surname:'" + $(control)[0].value + "',fee_type:'" + '' + "'}",
		    contentType: "application/json; charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        $(control).autocomplete
				({
				    source: msg.d,
				    select: function (event, ui) {
				        var loc_array = ui.item.value.split('|');
				        $(control)[0].value = LTrim(RTrim(loc_array[5]));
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
        function ClearForm() {
            $('#chkselectall').prop('checked', false);
            $('#btnaddmobile').css('display', 'none');
            $('#btnaddemail').css('display', 'none');
            $('#txtstartdate')[0].value = fngetDate();
            $('#txtenddate')[0].value = fngetDate();
            $('#txtstudent')[0].value = "YYY";
          //  $('#txtnewonly')[0].value = "N";
            $('#ddldivision ').get(0).options.length = 0
            $('#ddldivision').get(0).options[0] = new Option("Select", "0");
            $('#ddlclass').get(0).options.length = 0
            $('#ddlclass').get(0).options[0] = new Option("Select", "0");
            deleteRow('autocompleteTable');
            $('#btndownload').attr('disabled', 'disabled');
            $('#btnview').attr('disabled', 'disabled');
            $('#txtstartdate').focus();
        }
        function ShowmodaldialogueBox() {
            $('#wait').show();
            $.ajax({
                type: "POST",
                data: "{radio:'" + $('input[name=Chknewupdate]:checked').val() + "'}",
                url: "AdmissionRegister.aspx/ViewFile",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    if ($('input[name=Chknewupdate]:checked').val() == "1")
                    {
                        window.open('../reports/ReportViewer.aspx?FileName=AdmissionRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                        $('#wait').hide();
                        }
                    else
                    {
                        window.open('../reports/ReportViewer.aspx?FileName=AdmissionCancellationRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                        $('#wait').hide();
                        }
                },
                error: function () {
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                    $('#wait').hide();
                }
            });
        }
        function fngetdata() {
            debugger;
            $('#wait').show();
            var data = "", urldata;
            if ($('input[name=Chknewupdate]:checked').val() == "1") {
                data = "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',student:'" + $('#txtstudent')[0].value + "',batchcode:'" + $('#ddlbatch option:selected').text() + "',onlynew:'" + $('#Admissiontype')[0].value + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "',AdminType:'" + $('#Admissiontype option:selected').val() + "',BonafiedType:'" + $('#Bonafiedtype option:selected').val() + "'}";
                urldata = "AdmissionRegister.aspx/GetAdmissionReceipt";
            }
            else if ($('input[name=Chknewupdate]:checked').val() == "2") {
                data = "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',student:'" + $('#txtstudent')[0].value + "',batchcode:'" + $('#ddlbatch option:selected').text() + "',onlynew:'" + $('#Admissiontype')[0].value + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "'}";
                urldata = "AdmissionRegister.aspx/GetAdmissionReceiptcancel";
            }
            deleteRow('autocompleteTable');
            $.ajax({
                type: "POST",
                data: data,
                url: urldata,
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                if ($('input[name=Chknewupdate]:checked').val() == "1") {
                                    addTableRow('#autocompleteTable', msg);
                                    $('#wait').hide();
                                }
                                else if ($('input[name=Chknewupdate]:checked').val() == "2") {
                                    addTableRowcancel('#autocompleteTableCancel', msg)
                                }
                                $('#btndownload').attr('disabled', null);
                                $('#btnsubmit').attr('disabled', true);
                                $('#btnview').attr('disabled', null);
                                $('#wait').hide();
                            }
                            else {
                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                                $('#wait').hide();
                                jAlert('Record is not there.', 'Information Message', function (r) {
                                    $('#txtstartdate').focus();
                                
                                });
                            }
                        }
                    }
                },
                error: function (msg) {
                    alert(msg.d);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                    $('#wait').hide();
                }
            });
        }
        function fngetdataOnStudentCodeEnter() {
            deleteRow('autocompleteTable');
            $.ajax({
                type: "POST",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',student:'" + $('#txtstudent')[0].value + "',batchcode:'" + $('#ddlbatch option:selected').text() + "',onlynew:'" + $('#txtnewonly')[0].value + "'}",
                url: "AdmissionRegister.aspx/GetAdmissionReceiptOnStudentEnter",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {

                            if (msg.d.length > 0) {
                                addTableRow('#autocompleteTable', msg);
                                $('#btndownload').attr('disabled', null);
                                $('#btnview').attr('disabled', null);
                            }
                            else {
                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                                jAlert('Record is not there.', 'Information Message', function (r) {
                                    $('#txtstartdate').focus();
                                });
                            }
                        }
                    }
                },
                error: function (msg) {
                    alert(msg.d);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }
        function addTableRow(jQtable, msg) {
            debugger;
            $('#btnaddmobile').css('display', 'inline');
            $('#btnaddemail').css('display', 'inline');
            $('#btnaddemail').show();
            $('#btnaddmobile').show();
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
                            //                            case 0:  
                            //                                tds += "<td style='width:5%;'align='center'>";  
                            //                                tds += "<input type='checkbox'  class='checkbox1' name=checkbox" + count + " id='chk_" + count + "' value='' /> ";  
                            //                                tds += "<input type='hidden' id='hiddenphn_" + count + "' value='" + msg.d[z].FatherMobile + "' enableviewstate='true' />"  
                            //                                tds += "<input type='hidden' id='hiddeemail_" + count + "' value='" + msg.d[z].SelfMail + "' enableviewstate='true' />"  
                            //                                tds += "</td>";  
                            //                                tds += "<td style='width:5%;'align='center'>";  
                            //                                tds += count;  
                            //                                tds += "</td>";  
                            //                                break;  
                            //                            //						case 1:      
                            //                            //							tds += "<td style='width:2%;'align='center' >";      
                            //                            //							tds += msg.d[z].ReceiptNo;      
                            //                            //							tds += "</td>";      
                            //                            //							break;      
                            //                            case 1:  
                            //                                tds += "<td style='width:23%;'align='left' >";  
                            //                                tds += msg.d[z].Date;  
                            //                                tds += "</td>";  
                            //                                break;  


                            //                            case 2:  
                            //                                tds += "<td style='width:3%;'align='left' >";  
                            //                                tds += msg.d[z].Name;  
                            //                                tds += "</td>";  
                            //                                break;  

                            //                            case 3:  
                            //                                tds += "<td style='width:5%;'align='left' >";  
                            //                                tds += msg.d[z].strClass; //+ "/" + msg.d[z].Division;  
                            //                                tds += "</td>";  
                            //                                break;  

                            //                            case 4:  
                            //                                tds += "<td style='width:3%;'align='center' >";  
                            //                                tds += msg.d[z].ReceiptNo;  
                            //                                tds += "</td>";  
                            //                                break;  
                            //                            case 5:  
                            //                                tds += "<td style='width:2%;'align='right' >";  
                            //                                tds += msg.d[z].AdmissionFee + ".00";  
                            //                                tds += "</td>";  
                            //                                break;  
                            //                            case 6:  
                            //                                tds += "<td style='width:2%;'align='right' >";  
                            //                                tds += msg.d[z].monthfee + ".00";  
                            //                                tds += "</td>";  
                            //                                break;  
                            //                            case 7:  
                            //                                tds += "<td style='width:2%;'align='right' >";  
                            //                                tds += msg.d[z].TutionFee + ".00";  
                            //                                tds += "</td>";  
                            //                                break;  
                            //                            case 8:  
                            //                                tds += "<td style='width:2%;'align='right' >";  
                            //                                tds += msg.d[z].TermFee + ".00";  
                            //                                tds += "</td>";  
                            //                                break;  
                            //                            case 9:  
                            //                                tds += "<td style='width:2%;'align='right' >";  
                            //                                tds += msg.d[z].TermFee2 + ".00";  
                            //                                tds += "</td>";  
                            //                                break;  
                            //                            case 10:  
                            //                                tds += "<td style='width:2%;'align='right' >";  
                            //                                tds += msg.d[z].ComputerFee + ".00";  
                            //                                tds += "</td>";  
                            //                                break;  
                            //                            case 11:  
                            //                                tds += "<td style='width:2%;'align='right' >";  
                            //                                tds += msg.d[z].bookfees + ".00";  
                            //                                tds += "</td>";  
                            //                                break;  
                            //                            case 12:  
                            //                                tds += "<td style='width:2%;'align='right' >";  
                            //                                tds += msg.d[z].calenderfee + ".00";  
                            //                                tds += "</td>";  
                            //                                break;  
                            //                            case 13:  
                            //                                tds += "<td style='width:2%;'align='right' >";  
                            //                                tds += msg.d[z].IDCardFee + ".00";  
                            //                                tds += "</td>";  
                            //                                break;  
                            //                            case 14:  
                            //                                tds += "<td style='width:2%;'align='right' >";  
                            //                                tds += msg.d[z].OtherFee + ".00";  
                            //                                tds += "</td>";  
                            //                                break;  

                            //                            case 15:  
                            //                                tds += "<td style='width:2%;'align='right' >";  
                            //                                tds += msg.d[z].sports + ".00";  
                            //                                tds += "</td>";  
                            //                                break;  
                            //                            case 16:  
                            //                                tds += "<td style='width:2%;'align='right' >";  
                            //                                tds += msg.d[z].schoolactivity + ".00";  
                            //                                tds += "</td>";  
                            //                                break;  
                            //                            case 17:  
                            //                                tds += "<td style='width:2%;'align='right' >";  
                            //                                tds += msg.d[z].Schoolfund + ".00";  
                            //                                tds += "</td>";  
                            //                                break;  
                            ////                                                        case 18:     
                            //                            //                                tds += "<td style='width:2%;'align='right' >";     
                            //                            //                                tds += msg.d[z].UniformFee + ".00";     
                            //                            //                                tds += "</td>";     
                            //                            //                                break;     
                            //                            //                            case 19:     
                            //                            //                                tds += "<td style='width:2%;'align='right' >";     
                            //                            //                                tds += msg.d[z].Busfee + ".00";     
                            //                            //                                tds += "</td>";     
                            //                            //                                break;      
                            ////                            case 18:  
                            ////                                tds += "<td style='width:2%;'align='right' >";  
                            ////                                tds += msg.d[z].SceinceFee + ".00";  
                            ////                                tds += "</td>";  
                            ////                                break;  
                            ////                            case 19:  
                            ////                                tds += "<td style='width:2%;'align='right' >";  
                            ////                                tds += msg.d[z].Charitablefee + ".00";  
                            ////                                tds += "</td>";  
                            ////                                break;  
                            //                            case 18:  
                            //                                tds += "<td style='width:2%;'align='right' >";  
                            //                                tds += msg.d[z].NetFee + ".00";  
                            //                                tds += "</td>";  
                            //                                break;  
                            //                            case 19:  
                            //                                tds += "<td style='width:2%;'align='right' >";  
                            //                                tds += msg.d[z].Month + ".00";  
                            //                                tds += "</td>";  
                            //                                break;  
                            //                            case 20:  
                            //                                tds += "<td style='width:2%;'align='right' >";  
                            //                                tds += msg.d[z].PaidFee + ".00";  
                            //                                tds += "</td>";  
                            //                                break;  
                            //                            case 21:  
                            //                                tds += "<td style='width:2%;'align='right' >";  
                            //                                tds += msg.d[z].BalanceFee + ".00";  
                            //                                tds += "</td>";  
                            //                                break;   

                            case 0:
                                //tds += "<td style='width:3%;'align='center'>";
                                //tds += "<input type='checkbox'  class='checkbox1' name=checkbox" + count + " id='chk_" + count + "' value='' /> ";
                                //tds += "<input type='hidden' id='hiddenphn_" + count + "' value='" + msg.d[z].FatherMobile + "' enableviewstate='true' />"
                                //tds += "<input type='hidden' id='hiddeemail_" + count + "' value='" + msg.d[z].SelfMail + "' enableviewstate='true' />"
                                //tds += "</td>";
                                tds += "<td style='width:8%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;

                            case 1:
                                tds += "<td style='width:9%;'align='center' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;


                            case 2:
                                tds += "<td style='width:7%;'align='center' >";
                                tds += msg.d[z].BatchCode;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:9%;'align='center' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Division;
                                tds += "</td>";
                                break;

                            case 5:
                                tds += "<td style='width:16%;'align='center' >";
                                tds += msg.d[z].ChequeDate; //admisssion type
                                tds += "</td>";
                                                            break; 


////                            case 5:
////                                if (msg.d[z].Caste != "False") {
////                                    tds += "<td style='width:16%;'align='center' color:red' >";
////                              tds += msg.d[z].ChequeDate + '(Cancelled)'; //admisssion type
////                                tds += "</td>";}
////                            else{
////                                tds += "<td style='width:16%;'align='center' >";
////                                tds += msg.d[z].ChequeDate; //admisssion type
////                                tds += "</td>";
////                               }
////                                break;


                            case 6:
                                if (msg.d[z].Total_Month_Fee == 0) {
                                    tds += "<td style='width:25%;'align='left' >";
                                    tds += msg.d[z].Name;
                                    tds += "</td>";
                                    break;
                                } else {
                                    tds += "<td style='width:25%;color: red;'align='left' >";
                                    tds += msg.d[z].Name + " (Cancelled)";
                                    tds += "</td>";
                                    break;
                                }
                            case 7:
                                tds += "<td style='width:11%;'align='center' >";
                                tds += msg.d[z].ReceiptNo;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:25%;'align='right' >";
                                tds += msg.d[z].LibraryFee + ".00"; //total fees
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td style='width:25%;'align='right' >";
                                tds += msg.d[z].NetFee + ".00";
                                tds += "</td>";
                                break;
                            case 10:
                                tds += "<td style='width:7%;'align='right' >";
                                tds += msg.d[z].Month + ".00"; //consession
                                tds += "</td>";
                                break;
                            case 11:
                                tds += "<td style='width:7%;'align='right' >";
                                tds += msg.d[z].PaidFee + ".00";
                                tds += "</td>";
                                break;
                            case 12:
                                tds += "<td style='width:7%;'align='right' >";
                                tds += msg.d[z].BalanceFee + ".00";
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
            jQtable.each(function () {
                debugger;
                var User = '<%=Session["UserName"]%>';
                var $table = $(this);
                var n = $('tr:last td', this).length + 1;
                var tds;
                if (((count) % 2) === 0)
                    tds = "<tr class='odd'>";
                else
                    tds = "<tr class='even'>";
                for (var i = 0; i < n; i++) {
                    switch (i) {
                        case 5:

                            tds += "<td colspan='7' align='center'><b>TOTAL</b>";
                            tds += "</td>";

                            break;

                        case 6:
                            tds += "<td style='width:7%;'align='center' >";
                            // tds += "<b>" + msg.d[msg.d.length - 1].SrNo + "</b>";
                            tds += "</td>";
                            break;
                        case 7:
                            tds += "<td style='width:25%;'align='right' >";
                            if (User.toLowerCase() == "admin" || User.toLowerCase() == "superadmin") {
                                tds += "<b>" + msg.d[msg.d.length - 1].RefundFee + ".00</b>"; //total}
                            }
                            tds += "</td>";
                            break;

                        case 8:
                            tds += "<td style='width:25%;' align='right' >";
                            if (User.toLowerCase() == "admin" || User.toLowerCase() == "superadmin") {
                                tds += "<b>" + (msg.d[msg.d.length - 1].OtherFee) + ".00</b>"; //netfees
                            }
                            tds += "</td>";
                            break;
                        case 9:
                            tds += "<td style='width:7%;'align='right' >";
                            if (User.toLowerCase() == "admin" || User.toLowerCase() == "superadmin") {
                                tds += "<b>" + msg.d[msg.d.length - 1].GrandTotal + ".00</b>"; //concession
                            }
                            tds += "</td>";
                            break;
                        case 10:
                            tds += "<td style='width:7%;' align='right' >";
                            if (User.toLowerCase() == "admin" || User.toLowerCase() == "superadmin") {
                                tds += "<b>" + msg.d[msg.d.length - 1].GrandTotalPaidFee + ".00</b>";
                            }
                            tds += "</td>";
                            break;
                        case 11:
                            tds += "<td style='width:7%;' align='right' >";
                            if (User.toLowerCase() == "admin" || User.toLowerCase() == "superadmin") {
                                tds += "<b>" + msg.d[msg.d.length - 1].GrandBalance + ".00</b>";
                            }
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
        function addTableRowcancel(jQtable, msg) {
            debugger;
            $('#btnaddemail').show();
            $('#btnaddmobile').show();
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    debugger;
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
                                tds += msg.d[z].ReceiptNo;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:8%;'align='center' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 3:
                                if (msg.d[z].Total_Month_Fee == 0) {
                                    tds += "<td style='width:20%;'align='center' >";
                                    tds += msg.d[z].Name;
                                    tds += "</td>";
                                    break;
                                } else {
                                    tds += "<td style='width:20%;color: red;'align='center' >";
                                    tds += msg.d[z].Name + " (Cancelled)";
                                    tds += "</td>";
                                    break;
                                }
//                                tds += "<td style='width:20%;'align='left' >";
//                                tds += msg.d[z].Name;
//                                //							tds += msg.d[z].Name + " (Cancelled)";
//                                tds += "</td>";
//                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].PaidFee;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].AdditionalFee;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Date;
                                tds += "<input type='hidden' id='hiddenphn_" + count + "' value='" + msg.d[z].FatherMobile + "' enableviewstate='true' />"
                                tds += "<input type='hidden' id='hiddeemail_" + count + "' value='" + msg.d[z].SelfMail + "' enableviewstate='true' />"
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td style='width:5%' align='left'>";
                                tds += msg.d[z].LeaveReason;
                                tds += "</td>";
                                break;
                        }
                    }
                    tds += '</tr>';
                    //total
                    if ($('tbody', this).length > 0) {
                        $('tbody', this).append(tds);
                    }
                    else {
                        $(this).append(tds);
                    }
                });
            }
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
                        case 4:

                            tds += "<td colspan='6' align='center'>TOTAL";
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='width:5%;' align='center' >";
                            tds += msg.d[msg.d.length - 1].RefundFee;
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='width:5%;'align='center' >";
                            tds += msg.d[msg.d.length - 1].GrandTotalBalanceFee;
                            tds += "</td>";
                            break;
                        case 7:
                            tds += "<td style='width:5%;'align='center' >";
                            tds += "</td>";
                            break;
                        case 8:
                            tds += "<td style='width:5%' align='center'>";
                            tds += "</td>";
                    }
                }
                tds += '</tr>';
                //total
                if ($('tbody', this).length > 0) {
                    $('tbody', this).append(tds);
                }
                else {
                    $(this).append(tds);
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
        function OnRadioClick(ratio) {
            debugger;
            $('#chkselectall').prop('checked', false);
            $('#table1 input:text').each(function (index) {
                var textbox = $(this)[0];
                if (textbox.alt == "")
                    textbox.value = "";
                else
                    textbox.value = "0.00";
            });
            $('#txtstartdate')[0].value = fngetDate();
            $('#txtenddate')[0].value = fngetDate();
            $('#txtstudent')[0].value = "YYY";
            //$('#txtnewonly')[0].value = "N";
            $('#autocompleteTableCancel').hide();
            deleteRow('autocompleteTable');
            $('#ddldivision').val("0");
            $('#ddlbatch').val("0");
            $('#ddlclass').val("0");
            $('#btnaddemail').hide();
            $('#btnaddmobile').hide();
            $('#btnsubmit').attr('disabled', false);
            if (ratio.value == 1) {
                $('#txtstartdate').focus();
                $('#tradmissiontype').show();
                deleteRow('autocompleteTable');
                $('#autocompleteTableCancel').hide();
                $('#autocompleteTable').show();
            }
            else if (ratio.value == 2) {
                $('#txtstartdate').focus();
                $('#tradmissiontype').hide();
                deleteRow('autocompleteTableCancel');
                $('#autocompleteTableCancel').show();
                $('#autocompleteTable').hide();
                $("#txtstartdate")[0].value = fngetDate();
                $("#txtenddate")[0].value = fngetDate();
                $('#txtstudent')[0].value = "YYY";
                $('#ddldivision').val("0");
            }
        }

        function fndownload() {
            $('#wait').show();
            debugger;
            window.location = 'AdmissionRegister.aspx?Heading=Admission Report&Name=AdmissionReport';
            $('#wait').hide();
        }

//        function fndownload() {
//            debugger;
//        $('#wait').show();
//        if ($('input[name=Chknewupdate]:checked').val() == "1") {
//            window.location = 'AdmissionRegister.aspx?Heading=Admission Register';
//            $('#wait').hide();
//        }
//        else
//         {
//            window.location = 'Downloadfile.aspx?Heading=Admission Cancellation Register&Name=Admission Cancellation Register';
//            $('#wait').hide();
//        }

//        }

        function fnGetPage() {
            myfunction($("#myfancy"));
        }
        function fnGetMailPage() {
            myfunction($("#myfancymail"));
        }
        function myfunction(me) {
            // $(me)[0].click();
            $(me).fancybox({
                'autoScale': false,
                'width': '1000',
                'transitionIn': 'elastic',
                'transitionOut': 'elastic',
                'speedIn': 500,
                'speedOut': 300,
                'autoDimensions': true,
                'centerOnScroll': true // remove the trailing comma!!
            }).click();
        }

        function addmobile(tableID, isCheck) {
            try {
                debugger;
                var table = document.getElementById(tableID);
                var rowCount = table.rows.length;
                var phn = "";
                for (var i = 1; i < rowCount; i++) {
                    var row = table.rows[i];
                    if (isCheck == 1) {
                        var chkbox = row.cells[0].childNodes[0];
                        if (null != chkbox && true == chkbox.checked) {
                            var array = chkbox.id.split("_");
                            var phnid = "#hiddenphn_" + array[1];
                            var phoneno = $(phnid)[0].value;
                            if (phn == "")
                                phn = phoneno;
                            else {
                                if (phoneno != "0")
                                    phn = phn + "," + phoneno;
                            }
                            //  phn=phn+"|"+
                            //  table.addmobile(i);
                            // rowCount--;
                            // i--;
                        }
                    }
                    //else {
                    //    table.addmobile(i);
                    //rowCount--;
                    //  i--;
                    // }
                }
                if (phn == "" || phn == "0") {
                    jAlert('PLEASE SELECT STUDENT', 'ERROR MESSAGE', function (r) {
                    });
                }
                else {
                    debugger;
                    $.ajax({
                        type: "POST",
                        url: "AdmissionRegister.aspx/addTOSessionMobile",
                        data: "{data:'" + phn + "'}", //"{batchid:'" + $('#hiddenBatchID')[0].value + "',semester:'" + $('#ddlsemester option:selected').val() + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            if (msg.d[0] == "100")
                                jAlert('PLEASE SELECT VALID Phone', 'ERROR MESSAGE', function (r) {
                                });
                            else
                                fnGetPage();

                            //window.open("../SMS/Send_SMS.aspx");
                        },
                        error: function () {
                            debugger;
                            jAlert('Loading Error', 'Error Message', function (r) {
                            });
                        }
                    });
                    //replace text
                    // CheckCellValue(tableID);
                }

            } catch (e) {
                alert(e);
            }
        }
        function addemail(tableID, isCheck) {
            try {
                var table = document.getElementById(tableID);
                var rowCount = table.rows.length;
                var email = "";
                for (var i = 1; i < rowCount; i++) {
                    var row = table.rows[i];
                    if (isCheck == 1) {
                        var chkbox = row.cells[0].childNodes[0];
                        if (null != chkbox && true == chkbox.checked) {
                            var array = chkbox.id.split("_");
                            var eid = "#hiddeemail_" + array[1];
                            var eno = $(eid)[0].value;
                            if (eno.length > 5) {
                                if (email == "")
                                    email = eno;
                                else {

                                    email = email + "," + eno;
                                }
                            }
                            //  phn=phn+"|"+
                            //  table.addmobile(i);
                            // rowCount--;
                            // i--;
                        }
                    }
                    //else {
                    //    table.addmobile(i);
                    //rowCount--;
                    //  i--;
                    // }
                }
                email = LTrim(RTrim(email));
                if (email == "" || email == "0") {
                    jAlert('PLEASE SELECT STUDENT', 'ERROR MESSAGE', function (r) {
                    });
                }
                else {
                    $.ajax({
                        type: "POST",
                        url: "AdmissionRegister.aspx/addTOSession",
                        data: "{data:'" + email + "'}", //"{batchid:'" + $('#hiddenBatchID')[0].value + "',semester:'" + $('#ddlsemester option:selected').val() + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            if (msg.d[0] == "100") {
                                jAlert('PLEASE SELECT VALID EMAIL', 'ERROR MESSAGE', function (r) {
                                });
                            }
                            else
                                fnGetMailPage();
                            //window.open("../EMAIL/Send_MAIL.aspx");

                        },
                        error: function () {
                            jAlert('Loading Error', 'Error Message', function (r) {
                            });
                        }
                    });
                    //replace text
                    // CheckCellValue(tableID);
                }

            } catch (e) {
                alert(e);
            }
        }  
    </script>
    <a data-fancybox-type="iframe" id="myfancy" class="fancybox" style="display: none;"
        href="../SMS/Single_SMS.aspx"></a><a id="myfancymail" style="display: none;" href="../Email/Single_MAIL.aspx">
        </a>
    <input type="hidden" id="hiddenbatchid" enableviewstate="true" />
<%--    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Reports >> Admission Report </span>--%>
    <div class="header" style="background-color: #060613; color: FloralWhite; display: none;">
       <div class="header" style="background-color: #060613; color: FloralWhite;display: none;">
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
            name="Chknewupdate" />&nbsp;&nbsp;ADMISSION&nbsp;&nbsp;<input type="radio" value="2"
                id="rbtexisting" class="inputRadio" onclick="OnRadioClick(this);" name="Chknewupdate" disabled />&nbsp;&nbsp;CANCELLATION
    </div>
    </div>
    <div class="form">
        <table width="100%" id="table1" class="data-table">
            <tr>
                <td class="Label" align="right" >
                    Start Date&nbsp;&nbsp;
                </td>
                <td style="width: 10%;">
                    <input id="txtstartdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        style="width: 140px" />
                </td>
                <td class="Label" align="right" style="width: 20%;">
                    End Date&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtenddate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        style="width: 130px" />
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Section&nbsp;&nbsp;
                </td>
                <td>
                    <select id="ddlbatch" style="width: 140px;" name="D1">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td align="left" colspan="2" style="color:Red;" class="notes">
                    SELECT &nbsp;&nbsp;YYY&nbsp;&nbsp; FOR&nbsp;&nbsp;ALL&nbsp;&nbsp;SECTION'S
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                    <select id="ddlclass" style="width: 140px;">
                        <option value="0">YYY</option>
                    </select>
                </td>
                <td class="Label" align="right">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                    <select id="ddldivision" style="width: 130px;">
                        <option value="0">YYY</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="height: 33px">
                    For Student&nbsp;&nbsp;
                </td>
                <td style="height: 33px">
                    <input id="txtstudent" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        value="YYY" style="width: 140px" />
                </td>
                <td align="left" colspan="2" style="height: 33px; color:Red;" class="notes">
                    ENTER &nbsp;&nbsp;YYY&nbsp;&nbsp; FOR&nbsp;&nbsp;ALL&nbsp;&nbsp;STUDENT'S
                </td>
            </tr>
            <tr id="tradmissiontype">
              <%--  <td class="Label" align="right">
                    Only New&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtnewonly" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        style="width: 25px;" value="N" maxlength="1" />
                </td>--%>
                <td class="Label" align="right">
                    Admission Type&nbsp;&nbsp;
                </td>
                <td>
                    <select style="width: 70px;" id="Admissiontype">
                        <option value="0">YYY</option>
                        <option value="1">New</option>
                        <option value="2">Renew</option>
                    </select>
                </td>
                <td class="Label" align="right">
                    Only Bonafied Student&nbsp;&nbsp;
                </td>
                <td>
                    <select style="width: 60px;" id="Bonafiedtype">
                    <%--    <option value="0">हाँ</option>
                        <option value="1">ना</option>--%>
                           <option value="0">YES</option>
                        <option value="1">NO</option>
                    </select>
                </td>
           
            </tr>

            <tr>
                
                <td colspan="4" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
                    <input class="button" id="btnview" value="Display" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />
                    <input class="button" id="btndownload" value="Excel" type="button" onclick="fndownload();"
                        disabled="disabled" />
                    <input class="button btn-danger" id="btnclear" value="Refresh" type="button" onclick="location.reload();" />
                     <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
            <tr>
                <td colspan="4">
                </td>
            </tr>
        </table>
        <div style="font-size: small; width: auto; height: auto; overflow: scroll;">
            <table id="autocompleteTable" class="data-table" style="width: 100%;">
                <tr>
<%--                    <td style="width: 3%;">
                        <input id="chkselectall" type="checkbox" />
                    </td>--%>
                    <td style="width:8%;color: #2A11CB;">
                        <b>Sr No</b>
                    </td>
                    <%--<td style="width: 3%;">
                    Receipt
                </td>--%>
                    <td style="width: 9%;color: #2A11CB;"  align="center">
                        <b>Date</b>
                    </td>
                     <td style="width: 7%;color: #2A11CB;" align="center">
                        <b>Section</b>
                    </td>
                    <td style="width: 9%;color: #2A11CB;" align="center">
                        <b>Standard</b>
                    </td>
                    <td style="width: 5%;color: #2A11CB;" align="center">
                        <b>Division</b>
                    </td>
                     <td style="width: 16%;color: #2A11CB;" align="center">
                        <b>Admission Type</b>
                    </td>
                    <td style="width: 25%;color: #2A11CB;" align="left">
                        <b>Student Name</b>
                    </td>
                    <td style="width: 11%;color: #2A11CB;" align="center">
                        <b>Receipt No</b>
                    </td>
                    <td style="width: 25%;color: #2A11CB;" align="right">
                        <b>Yearly Fees</b>
                    </td>
                    <td style="width: 25%;color: #2A11CB;" align="right">
                        <b>Starting Amount</b>
                    </td>
                    <td style="width: 7%;color: #2A11CB;" align="right">
                        <b>Concession</b>
                    </td>
                    <td style="width: 7%;color: #2A11CB;" align="right">
                        <b>Paid</b>
                    </td>
                    <td style="width: 7%;color: #2A11CB;" align="right">
                        <b>Balance</b>
                    </td>
                  <%--  <td style="width: 3%;" align="right">
                        <b>IT</b>
                    </td>--%>
                    <%--<td style="width: 3%" align="right">
                        <b>Material</b>
                    </td>
                    <td style="width: 4%;" align="right">
                        <b>IDCard</b>
                    </td>
                    <td style="width: 3%;" align="right">
                        <b>Schhol Activity
                    </td>
                    <td style="width: 3%;" align="right">
                        <b>Audio Visual</b>
                    </td>--%>
                    <%--<td style="width: 3%;">
                    Single Month Fee
                </td>--%>
                   <%-- <td style="width: 3%;">
                        <b>Miscellaneous</b>
                    </td>
                    <td style="width: 3%">
                        <b>Exam</b>
                    </td>
                    <td style="width: 3%">
                        <b>School<br />
                            Development</b>
                    </td>--%>
                    <%--<td style="width: 3%">
                        <b>Uniform </b>
                    </td>
                    <td style="width: 3%">
                        <b>Book</b>
                    </td>
                   <%-- <td style="width: 3%">
                        <b>Security<br />
                            Deposit</b>
                    </td>
                    <td style="width: 3%">
                        <b>Charity</b>
                    </td>--%>
                 <%--   <td style="width: 3%" align="right">
                        <b>Total</b>
                    </td>
                    <td style="width: 3%;" align="right">
                        <b>Concession</b>
                    </td>
                    <td style="width: 3%;" align="right">
                        <b>Paid</b>
                    </td>
                     <td style="width: 3%;" align="right">
                        <b>Balance</b>
                    </td>--%>
                </tr>
            </table>
            <table id="autocompleteTableCancel" class="data-table" style="width: 100%; display: none;">
                <tr>
                    <%--<td style="width: 5%;">
                    <input id="chkselectall" type="checkbox" />
                </td>--%>
                    <td style="width: 5%;color: #2A11CB;">
                        <b>Sr No</b>
                    </td>
                    <td style="width: 5%;color: #2A11CB;">
                        <b>Receipt No</b>
                    </td>
                    <td style="width: 8%;color: #2A11CB;">
                        <b>Student Code</b>
                    </td>
                    <td style="width: 25%;color: #2A11CB;">
                        <b>Name</b>
                    </td>
                    <td style="width: 5%;color: #2A11CB;">
                        <b>RN</b>
                    </td>
                    <td style="width: 5%;color: #2A11CB;">
                        <b>STD</b>
                    </td>
                    <td style="width: 8%;color: #2A11CB;">
                        <b>Paid Amount</b>
                    </td>
                    <td style="width: 8%;color: #2A11CB;">
                        <b>Refunded Amount</b>
                    </td>
                    <td style="width: 5%;color: #2A11CB;">
                        <b>Date</b>
                    </td>
                    <td style="width: 5%;color: #2A11CB;">
                        <b>Reason</b>
                    </td>
                </tr>
            </table>
        </div>
    </div>
    <div style="float: left; margin-top: -5px; margin-left: 30px; width: 100%; z-index: 9; display:none;">
        <table style="width: 100%;">
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                    <input class="button" style="display: none;" id="btnaddmobile" value="SEND SMS" type="button"
                        onclick="addmobile('autocompleteTable',1);" />
                </td>
                <td>
                    &nbsp;&nbsp;
                    <input class="button" style="display: none;" id="btnaddemail" value="SEND E-MAIL"
                        type="button" onclick="addemail('autocompleteTable',1);" />
                </td>
            </tr>
        </table>
    </div>
   
    <div align="center" id="wait" style="display: none;"> 
           <div id="ChaleKy" style="width: 100vw;height: 100vh;position: fixed;top: 0px;left: 0px;z-index: 1000;display: flex;justify-content: center;align-items: center;background-color: rgba(0, 0, 0, 0.5);">
        <img src="../img/loader.gif" style="width: 80px; height: 80px;"></div>  
        </div>
</asp:Content>
