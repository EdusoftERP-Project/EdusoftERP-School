<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="LeavingCertificate.aspx.cs" Inherits="Document_LeavingCertificate"
     %>
<%--
<%@ Register assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" namespace="CrystalDecisions.Web" tagprefix="CR" %>--%>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <style>
        a
        {
            color: #E8FAFA;
        }
        a:hover
        {
            color: #ABD5DA;
            text-decoration: none;
        }
    </style>
    <script type="text/javascript" language="javascript">
                   

        $(document).ready(function () {
            debugger;
            $('#wait').hide();
            var moticode1 = $("#moti_my")[0].value;
            var sona = $("#jaanu_my")[0].value;
            if (moticode1 != "")
            {
                fngetbatchcode("1");
                $('#rbtexisting').attr('checked', 'checked');                
                $('#moti_di').hide();
                fngetStudentmoti1(moticode1);
                $('#txtstudent').attr('disabled', 'disabled');
                $('#rbtnew').attr('disabled', 'disabled');
                $('#txtstudent')[0].value = moticode1;
                
                
            }                       
            else if (sona != "") {
                fngetbatchcode("1");
                $('#rbtnew').attr('checked', 'checked');
                $('#moti_di').hide();
                Funmoti(sona);
                $('#txtstudent').attr('disabled', 'disabled');
                $('#rbtexisting').attr('disabled', 'disabled');
                $('#txtstudent')[0].value = sona;

            }
            else {
                $('#moti_di').show();
                fngetbatchcode("1");
            /*    jConfirm('Put student code, then press enter key', 'Warning', function (r) { });*/
            }
            //            $(function () {
            //                $('#txtstudent').on('click', function () {
            //                    jAlert("klsnf");
            //                });
            //            });
            //            $(document).on('onload', function () {

            //                jAlert('Put student code, then press enter key', 'Warning', function (r) { });
            //            });

           // jAlert('Put student code, then press enter key', 'Warning', function (r) { });
           
          //  jPrompt('Put student code, then press enter key','1', 'Warning', function (r) { });

             $('#txtstudent').focus();
            
           

//            $("#txtstudent").mousedown(function () {
//                alert("Plz Write Student Code Then Click Enter Button");
//            });

            $('#ddlclass').bind("change", function () {
                if ($(this).val() != "0") {
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                }
            });
            
            $("#txtlastdateattended").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtLCdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });

            $('#txtLCdate')[0].value = fngetDate();

            BindAcadmicYear();
            $('#ddlbatch').val("0");
            $('#ddlbatch').bind('change', function () {
                deleteRow('autocompleteTable');
                if ($(this).val() != "0") {
                    fngetStandard($('#ddlbatch option:selected').text());
                }
            });



            //            $('#txtstudent').bind('keyup', function(e) {
            //                if($('#txtstudent')[0].value!="" && $('#txtstudent')[0].value.toLowerCase()!="yyy"){
            //                   if($('#ddlbatch option:selected').val()!="0"){
            //                       if($('#txtstudent')[0].value.length  >=1 ){
            //                            fngetStudentCode($('#txtstudent'));
            //                       }
            //                   }    
            //                }
            //            });

            //$('#txtstudent').bind('keyup', function (e) {
            //    debugger;
            //    if ($('#txtstudent')[0].value != "" && $('#txtstudent')[0].value.toLowerCase() != "yyy") {
            //        debugger;
            //        if ($('#ddlbatch option:selected').val() != "0") {
            //            debugger;
            //            //                        if ($('#txtstudent')[0].value.length >= 1) {
            //            //                            //fngetstudentcode($('#txtstudent'));
            //            //                            fngetStudentCode($('#txtstudent'));
            //            //                        }

            //            var key12 = e.which;
            //            debugger;
            //            if (key12 == 13) {
            //                fngetStudentCode($('#txtstudent'));
            //            }
            //        }
            //    }
            //});



            $('#txtstudent').bind('keydown', function (e) {
                debugger;
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtstudent')[0].value != "" && $('#txtstudent')[0].value.toLowerCase() != "yyy") {
                        fngetStudentCode($('#txtstudent'));
                    }
                }
            });


            //            var User = '<%=Session["UserName"]%>';
            //            if (User !== "Shiwani" && User !== "Irisschool") {
            //                debugger;

            $('#Td1').hide();
            $('#Td11').hide();
            //            } else {
            //                $('#Td1').show();
            //                $('#Td11').show();
            //            }

            $('#txtstudent').bind('keydown', function (e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtstudent')[0].value != "" && $('#txtstudent')[0].value.toLowerCase() != "yyy") {
                        fngetStudentCodeOnEnter($('#txtstudent'));
                    }
                }
            });
            $("#txtstartdate").blur(function () {
                return validateDate($("#txtstartdate")[0].value, $("#txtstartdate"));
            });
            $('#ddlbatch').focus();
        });
        function validateDate(FromDate, FieldName) {
            if (FromDate != "") {
                var filter = new RegExp("(0[123456789]|10|11|12|13|14|15|16|17|18|19|20|21|22|23|24|25|26|27|28|29|30|31)([/])(0[123456789]|10|11|12)([/])([1-2][0-9][0-9][0-9])");
                if (filter.test(FromDate)) {
                }
                else {
                    jAlert('Please enter valid date', 'Enter Valid Date', function(r) 
                    {
                       // $(FieldName)[0].value = "";
                        $(FieldName).focus();
                    });
                }
            }
        }
        function fngetStudentCodeOnEnter(control) {
      
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetstudentCodeByClassOnEnter",
                data: "{surname:'" + $(control)[0].value + "',Class:'" + $('#ddlclass option:selected').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                   if(msg!=null)
                        if(msg.d!="" && msg.d!=null){
                            if(msg.d.length>0){
                                $(control)[0].value = msg.d[0].StudentCode;
                                $('#txtname')[0].innerHTML=msg.d[0].Name+' '+msg.d[0].FatherName+' '+msg.d[0].SurName;
                                $('#ddlbatch')[0].value = msg.d[0].BatchCode;                            
                                $('#hiddenBatchID')[0].value = msg.d[0].BatchID;
                                $('#txtbatchfor')[0].innerHTML =msg.d[0].BatchFor;
//                                fnGetClass(msg.d[0].Class);
//                                $('#txtdivision')[0].value=msg.d[0].Division;
                                
                            }
                    }
                },
                error: function(msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
                    });
                    return;
                }
            });
         }
//         function fngetStudentCode(control) 

//         {
//            $.ajax({
//                type: "POST",
//                url: "../MasterPage/Default.aspx/GetstudentCodeByBatch",
//                data: "{surname:'"+$(control)[0].value+"',Batch:'"+$('#hiddenBatchID')[0].value+"'}",
//                contentType: "application/json; charset=utf-8",
//                dataType: "json",
//                success: function(msg) {
//                    $(control).autocomplete
//                    ({
//                        source: msg.d,
//                        select: function(event, ui) {
//                            var loc_array = ui.item.value.split('|');
//                            $(control)[0].value = LTrim(RTrim(loc_array[0]));
//                            $('#txtname')[0].innerHTML=LTrim(RTrim(loc_array[2]))+' '+LTrim(RTrim(loc_array[3]))+' '+LTrim(RTrim(loc_array[1]));
//                            $('#ddlbatch')[0].value = LTrim(RTrim(loc_array[4]));                            
//                            $('#hiddenBatchID')[0].value = LTrim(RTrim(loc_array[5]));
//                            $('#txtbatchfor')[0].innerHTML = LTrim(RTrim(loc_array[6]));
////                            fnGetClass(LTrim(RTrim(loc_array[7])));
////                            $('#txtdivision')[0].value=LTrim(RTrim(loc_array[8]));
////                            fngetSubjectCode($('#txtsubjectCode'));
//                            return false;
//                        }
//                    });
//                },
//                error: function(msg) {
//                    jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
//                    });
//                    return;
//                }
//            });
         //        }       


        ///motistart
        function fngetStudentmoti1(moticode1) {
            debugger;
            $.ajax({
                type: "POST",
                url: "LeavingCertificate.aspx/Getstudentmoti",
                data: "{moticode:'" + moticode1 + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {                            
                    debugger;                   

                    
                    var name =msg.d[0].Name;
                    $('#txtname').html(name);                   

                    $('#ddlbatch').children('option').remove();
                    $('#ddlbatch').append("<option>" + (msg.d[0].BatchCode) + "</option>");

                    $('#ddlclass').children('option').remove();
                    $('#ddlclass').append("<option>" + (msg.d[0].Caste) + "</option>");
                   
                    $('#ddldivision').children('option').remove();
                    $('#ddldivision').append("<option>" + (msg.d[0].Division) + "</option>");
                    


                },
                //error: function (msg) {
                //    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                //    });
                //    return;
                //}
            });
        }
        function Funmoti(sona) {           
            $.ajax({
                type: "POST",
                url: "LeavingCertificate.aspx/Getstudentmoti1",
                data: "{moti:'" + sona + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {                   
                    debugger;
                    var name = JSON.parse(msg.d)[0].SurName + ' ' + JSON.parse(msg.d)[0].Name + ' ' + JSON.parse(msg.d)[0].Father_Name;
                    $('#txtname').html(name);
                    $('#ddldivision').empty();
                    $('#ddldivision').append("<option value='" + JSON.parse(msg.d)[0].Division + "'>" + JSON.parse(msg.d)[0].Division + "</option>");

                    $('#ddlclass').empty();
                    $('#ddlclass').append("<option value='" + JSON.parse(msg.d)[0].class_name + "'>" + JSON.parse(msg.d)[0].class_name + "</option>");

                    $('#ddlbatch').empty();
                    $('#ddlbatch').append("<option value='" + JSON.parse(msg.d)[0].moti + "'>" + JSON.parse(msg.d)[0].moti + "</option>");


                },
                //error: function (msg) {
                //    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                //    });
                //    return;
                //}
            });
        }

       ////////motiend 

         function fngetStudentCode(control) {
             debugger;



             if ($('#txtstudent')[0].value.toLowerCase() == "yyy" || $('#txtstudent')[0].value.toLowerCase() == "") {
                 //             jAlert('Please enter valid date', 'Enter Valid Date', function (r) {

                 //             });
                 return;
             }


             $.ajax({
                 type: "POST",
                 url: "LeavingCertificate.aspx/GetstudentCodeByBatch",
                 data: "{surname:'" + $(control)[0].value + "',Batch:'" + $('#hiddenBatchID')[0].value + "'}",
                 contentType: "application/json; charset=utf-8",
                 dataType: "json",
                 success: function (msg) {
                     debugger;

                     //                     $($('#txtstudent')).autocomplete
                     //                    ({
                     //                        source: msg.d,
                     //                        select: function (event, ui) {
                     //                            debugger;
                     //                            var loc_array = ui.item.value.split('|');
                     //                            $('#txtname')[0].innerHTML = LTrim(RTrim(loc_array[0])) + ' ' + LTrim(RTrim(loc_array[1]));
                     //                            $('#txtstudent')[0].value = LTrim(RTrim(loc_array[5]));
                     //                            $('#ddlbatch').children('option').remove();
                     //                            $("#ddlbatch").append("<option>" + (LTrim(RTrim(loc_array[7]))).toUpperCase() + "</option>");

                     //                            $('#ddlclass').children('option').remove();
                     //                            $("#ddlclass").append("<option>" + (LTrim(RTrim(loc_array[6]))).toUpperCase() + "</option>");

                     //                            $('#ddldivision').children('option').remove();
                     //                            $("#ddldivision").append("<option>" + (LTrim(RTrim(loc_array[8]))).toUpperCase() + "</option>");
                     //                            return false;
                     //                        }
                     //          });
                     if (msg.d.length != null && msg.d.length != 0 && msg.d != "[]") {
                         debugger;
                         var name = JSON.parse(msg.d)[0].SurName + ' ' + JSON.parse(msg.d)[0].Name + ' ' + JSON.parse(msg.d)[0].Father_Name;
                         $('#txtname').html(name);
                         $('#ddldivision').empty();
                         $('#ddldivision').append("<option value='" + JSON.parse(msg.d)[0].Division + "'>" + JSON.parse(msg.d)[0].Division + "</option>");

                         $('#ddlclass').empty();
                         $('#ddlclass').append("<option value='" + JSON.parse(msg.d)[0].class_name + "'>" + JSON.parse(msg.d)[0].class_name + "</option>");

                         $('#ddlbatch').empty();
                         $('#ddlbatch').append("<option value='" + JSON.parse(msg.d)[0].batchCode + "'>" + JSON.parse(msg.d)[0].batchCode + "</option>");
                     }
                     else {
                         $('#wait').hide();
                         jAlert('Please enter a valid student code.', 'Alert!!', function (r) {
                             $('#txtstudent').focus();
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


 
        function fngetBatchCode(control) {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetBatchCodeOnkeyupwithyear",
                data: "{BatchCode:'"+$(control)[0].value+"',year:'"+$('#ddlyear option:selected').val()+"'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    $(control).autocomplete({ source: msg.d,
                        select: function(event, ui) {
                            var loc_array = ui.item.value.split('|');
                            if (loc_array.length > 0) {
                                $(control)[0].value = LTrim(RTrim(loc_array[0]));
                                $('#txtbatchfor')[0].innerHTML = LTrim(RTrim(loc_array[1]));
                                $('#hiddenBatchID')[0].value = LTrim(RTrim(loc_array[5]));
                               // fnGetClass(0);
                               $('#ddlclass').focus();
                             }
                            return false;
                        }
                    });
                },
                error: function(msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
                        control.focus();
                        //$('#trstd').hide();
                    });
                    return;
                }
            });
        }


        function fnegnrateLC99() {
            debugger;
            if ($('input[name=radiobutton]:checked').val() == "1") {
                debugger;
                fnGreesheet();
            }
            fnGetLeavingRequests();
        }


        function fnGreesheet() {
            debugger;
            if ($('#txtstudent')[0].value == "YYY" || $('#txtstudent')[0].value == "") {
                jAlert('Please Enter Student Code,then press enter key', 'Information Message', function (r) {
                    $('#txtstudent').focus();
                });
                return;
            }
            $('#wait').show();
           

            $.ajax({
                type: "POST",
                url: "../Document/LeavingRequestForm.aspx/CreateBonafiedRequestForm",
                //                data: "{BatchCode:'" + $('#ddlbatch option:selected').text() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "',student:'" + $('#txtstudent')[0].value + "',year:'" + $('#ddlyear option:selected').val() + "'}",
                data: "{studentcode:'" + $('#txtstudent')[0].value + "',year:'" + $('#ddlyear option:selected').val() + "',IsType:" + 2 + "}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != null) {
                        if (msg.d != null) {
                            if (msg.d.length > 0) {
                                //addTableRow('#autocompleteTable', msg);
                                //enable download button
                                $('#btndownload').prop('disabled', null);
                                $('#wait').hide();
                            }
                            else {
                                $('#wait').hide();
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    //disabled download button
                                    $('#btndownload').attr('disabled', 'disabled');

                                }); return;
                            }
                        }
                        else {
                            $('#wait').hide();
                            jAlert('Record not found.', 'Information Message', function (r) {
                                //disabled download button
                                $('#btndownload').attr('disabled', 'disabled');

                            }); return;
                        }
                    }
                    else {
                        jAlert('Record not found.', 'Information Message', function (r) {
                            //disabled download button
                            $('#btndownload').attr('disabled', 'disabled');
                            $('#wait').hide();
                        }); return;
                    }
                },
                error: function (msg) {
                    $('#wait').hide();
                    jAlert('Error while generating result.', 'Error generation', 'Error Message', function (r) {
                        //disabled download button
                        $('#btndownload').attr('disabled', 'disabled');

                    });
                    return;
                }
            });
        }


        function fnGetLeavingRequests() {

            if ($('#txtstudent')[0].value == "YYY" || $('#txtstudent')[0].value == "") {
                jAlert('Please Enter Student Code,then press enter key', 'Information Message', function (r) {
                    $('#txtstudent').focus();                    
                });
                return;
            }
            $('#wait').show();
            debugger;
            if ($('#ddlbatch option:selected').val() == "0") {
                jAlert('Please select batch', 'Information Message', function(r) {
                    
                    $('#ddlbatch').focus();
                    $('#btnsubmit').prop('disabled',null);
                });
                return;
            }
           
           if ($('#ddlclass option:selected').val() == "0") {
                jAlert('Please select class', 'Information Message', function(r) {
                    
                    $('#ddlclass').focus();
                    $('#btnsubmit').prop('disabled',null);
                });
                return;
            }
            deleteRow('autocompleteTable');
            $.ajax({
                type: "POST",
                url: "LeavingCertificate.aspx/GetstudentDetails",
                data: "{BatchCode:'" + $('#ddlbatch option:selected').text() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "',student:'" + $('#txtstudent')[0].value + "',Isupdate:'" + $('input[name=radiobutton]:checked').val() + "',year:'" + $('#ddlyear option:selected').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg != null) {
                        if (msg.d != null) {
                            if (msg.d.length > 0) {
                                if (msg.d[0].AC == "-2") {
                                    jAlert(msg.d[0].Amount + ' Fees is pending', 'Information Message', function (r) {
                                        $('#wait').hide();
                                    });
                                    return;
                                }

                                else {
                                    $('#autocompleteTable').show();
                                    addTableRow('#autocompleteTable', msg);
                                    //enable download button
                                    $('#btndownload').prop('disabled', null);
                                    $('#wait').hide();
                                }

                            }

                            else {
                                if ($('input[name=radiobutton]:checked').val() == "1") {
                                    jAlert('Student Code  Already Exists  .', 'Information Message', function (r) {
                                        $('#btndownload').prop('disabled', null);
                                        $('#wait').hide();
                                    }); return;
                                }
                                else {
                                    $('#wait').hide();
                                    jAlert('Record not found.', 'Information Message', function (r) {
                                        //disabled download button
                                        $('#btndownload').attr('disabled', 'disabled');

                                    }); return;
                                }
                            }
                        }
                        else {
                            $('#wait').hide();
                            jAlert('Record not found.', 'Information Message', function (r) {
                                //disabled download button
                                $('#btndownload').attr('disabled', 'disabled');

                            }); return;
                        }
                    }
                    else {
                        $('#wait').hide();
                        jAlert('Record not found.', 'Information Message', function (r) {
                            //disabled download button
                            $('#btndownload').attr('disabled', 'disabled');

                        }); return;
                    }
                },
                error: function (msg) {
                    $('#wait').hide();
                    jAlert('Error occured while generating result.', 'Error generation', 'Error Message', function (r) {
                        //disabled download button
                        $('#btndownload').attr('disabled', 'disabled');

                    });
                    return;
                }
            });   
        }
        //add /del col in table
        function addTableRow(jQtable, msg) {
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

         for(var z=0;z< msg.d.length;z++){   
            var count = table.rows.length;
            jQtable.each(function() {
                var $table = $(this);
                // Number of td's in the last table row         
                var n = $('tr:last td', this).length + 1;
                var tds;
                if (((count) % 2) === 0)
                    tds = "<tr class='odd'>";
                else
                    tds = "<tr class='even'>";
                 
                    for (var i = 0; i < n+1; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:2%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:3%;'align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                          case 4:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;'align='center' >";
                               tds += "<a href='#' onclick='fngetdataOnStudentcode("+msg.d[z].StudentCode+");' class='table-edits' title='Select Record'></a>"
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
                $('#'+tableID).hide();
            } 
            catch (e) {
                alert(e);
            }
        }        
     
       
        function getExcelFile(FileId) {
            var frmWindow = getIFrameWindow();
            var fileName = frmWindow.document.getElementById("fileId");

            fileName.value = 0;//encodeURI(FileId);

            var frm = frmWindow.document.getElementById("frmFile");
            frm.submit();
        }
        function getExcelFile(FileId, DocName) {
            var frmWindow = getIFrameWindow();
            var fileName = frmWindow.document.getElementById("fileId");
            var docName = frmWindow.document.getElementById("docName");
            fileName.value = encodeURI(FileId);
            docName.value = encodeURI(DocName);
            
            var frm = frmWindow.document.getElementById("frmFile");
            frm.submit();
        }
        function getIFrameWindow() {
            var ifr = document.getElementById("fileFrame");
            if (!ifr) {
                createFrame();
            }
            var wnd = window.frames["fileFrame"];
            return wnd;
        }
        function createFrame() {
            var frame = document.createElement("iframe");
            frame.name = "fileFrame";
            frame.id = "fileFrame";

            document.body.appendChild(frame);
            generateIFrameContent();
            frame.style.width = "0px";
            frame.style.height = "0px";
            frame.style.border = "0px";
        }
        function generateIFrameContent() {
            var frameWindow = window.frames["fileFrame"];
            var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=LeavingCertificate.doc'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
            frameWindow.document.open();
            frameWindow.document.write(content);
            frameWindow.document.close();
        }
        function OnChangecheckbox(checkbox){
            if(checkbox.value == "3") {
                $('#rbtprimary').attr('checked', 'checked');
                $('#rbtsecondary').prop('checked', null);
                fngetBatchCode($('#ddlbatch'),"3,4,5,6",$('#ddlyear option:selected').val());
            }
            else{
                $('#rbtsecondary').attr('checked', 'checked');
                $('#rbtprimary').prop('checked', null);

                fngetBatchCode($('#ddlbatch'),"7,8,9,10,11,12",$('#ddlyear option:selected').val());
            }
            $('#ddlclass').focus();
        }
        
        function OnRadioClick(radio){
            //$('#autocompleteTable').hide();
            $('#trremarks').hide();
             $('#ddlbatch').val("0");
            $('#ddlclass').val("0");   
            $('#ddldivision').val("0");
            $('#tdheader').hide();
            deleteRow('autocompleteTable');           
          
          
          
          
          
          
          
            if (radio.value == "2") {
                $('#rbtexisting').attr('checked', 'checked');
                $('#rbtnew').prop('checked', null);
                //$('#btnsubmit')[0].value = "Update";
            }
            else {
                //$('#btnsubmit')[0].value = "Generate";
                $('#rbtnew').attr('checked', 'checked');
                $('#rbtexisting').prop('checked', null);
            }
             $('#btnsubmit').prop('disabled',null);

        }   
        //bind year
        function BindAcadmicYear(){
            $.ajax({
                type: "POST",
               url: "../MasterPage/Default.aspx/GetAcadmicYear",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                $('#ddlyear').get(0).options.length = 0;
                                 $('#ddlyear').get(0).options[0] = new Option("Select", "0");
                                 $.each(msg.d, function(index, item) {
                                     $('#ddlyear').get(0).options[$('#ddlyear').get(0).options.length] = new Option(item.Acadmicyear, item.ID);
                                 });
                                 $('#ddlyear').bind("change", function() {
                                     $('#txtstudent')[0].value="";
                                     $('#autocompleteTable').hide();
                                     deleteRow('autocompleteTable');
                                  
                                     $('#ddlbatch').focus();
                                 })
                                 
                                 for(var i=0;i<msg.d.length;i++){
                                    if(msg.d[i].Isselected){
                                        $('#ddlyear').val(msg.d[i].ID);   
                                    }    
                                 }
                            }
                        }
                    }
                },
                error: function(msg) {
                    alert(msg.d);
                    document.body.style.cursor = "default";
                }
            });                                    
        }     
        function fngetdataOnStudentcode(studencode) 
        {
            deleteRow('autocompleteTable');
            $.ajax({
                type: "POST",
                data: "{student:'" + studencode + "',Year:" + $('#ddlyear option:selected').val() + ",Isupdate:" + $('input[name=radiobutton]:checked').val() + "}",
                url: "LeavingCertificate.aspx/GetstudentDetailsOnstudentcode",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                $('#trremarks').show();
                                $('#tdheader').show();
                                $('#txtstudentcode')[0].innerHTML = msg.d[0].StudentCode;
                                $('#txtname1')[0].innerHTML = msg.d[0].Name;
                                $('#txtclass')[0].innerHTML = msg.d[0].Division;
                                $('#txtgrnumber')[0].innerHTML = msg.d[0].GRNumber;
                                $('#hiddenBatchID')[0].value = msg.d[0].ID;
                                if ($('input[name=radiobutton]:checked').val() == "2") {
                                    $('#txtlastdateattended')[0].value = msg.d[0].Date;
                                    $('#txtprogress')[0].value = msg.d[0].Remark1;
                                    $('#txtconduct')[0].value = msg.d[0].Remark2;
                                    $('#txtreason')[0].value = msg.d[0].Remark3;
                                    $('#txtremarks')[0].value = msg.d[0].Rate;
                                }
                                $('#txtlastdateattended').focus();
                                $('#btnsubmit').prop('disabled', null);
                            }
                            else {
                                $('#btndownload').attr('disabled', 'disabled');
                                $('#trremarks();').hide();
                                $('#tdheader').hide();
                                fnGetLeavingRequests();
                            }
                        }
                    }
                },
                error: function (msg) {
                    alert(msg.d);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#trremarks').hide()
                    $('#tdheader').hide();
                    fnGetLeavingRequests();
                    ;
                }
            });
        } 
        function fnGenerateLaving()
        { 
            document.body.style.cursor = "wait"; 
             var ListDetails = [
                $('#txtstudentcode')[0].innerHTML,
                $('#ddlbatch option:selected').text(),
                $('#ddlyear option:selected').val(),
                $('#txtlastdateattended')[0].value,
                $('#txtprogress')[0].value,
                $('#txtconduct')[0].value,
                $('#txtreason')[0].value,
                $('input[name=radiobutton]:checked').val(),
                 $('#txtremarks')[0].value,
                        $('#txtLCdate')[0].value,
                        0
                ];

     
            var jsonText = JSON.stringify({ ilist: ListDetails });
            
            $.ajax({
                type: "POST",
                url: "LeavingCertificate.aspx/CreateLeaving",  
                data:jsonText,
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function(msg) {
                     document.body.style.cursor = "default";
                     if(msg!=null){
                        if(msg.d!=null && msg.d!="")
                        {
                            if(msg.d =="Success")
                            {
                                 jAlert('  File Created.', 'Information Message', function(r) {
                                     //                                    window.open("LC_CrystalReportViewer.aspx");
                                     window.open('../reports/ReportViewer.aspx?FileName=LeavingCertificate.html', null, 'status:no;dialogWidth:720px;dialogHeight:840px;dialogHide:true;help:no;scroll:yes');
                                 });
                            }
                            else
                            {
                                jAlert('Error while creating file.', 'Information Message', function(r) {
                                      $('#btnsubmit').prop('disabled', null);    
                                      $('#btnsubmit').focus();
                                 });
                            }
                        }
                     }
                },
                error: function(msg) {
                     jAlert('Error while creating file.', 'Error Message', function(r) {
                         $('#btnsubmit').prop('disabled', null);    
                         $('#btnsubmit').focus();
                     });
                     document.body.style.cursor = "default";
                }
            });
         }
         function fnGenerateLaving1() {
             document.body.style.cursor = "wait";
             var ListDetails = [
                $('#txtstudentcode')[0].innerHTML,
                $('#ddlbatch option:selected').text(),
                $('#ddlyear option:selected').val(),
                $('#txtlastdateattended')[0].value,
                $('#txtprogress')[0].value,
                $('#txtconduct')[0].value,
                $('#txtreason')[0].value,
                $('input[name=radiobutton]:checked').val(),
                 $('#txtremarks')[0].value,
                 $('#txtLCdate')[0].value,
                 1
                ];


             var jsonText = JSON.stringify({ ilist: ListDetails });

             $.ajax({
                 type: "POST",
                 url: "LeavingCertificate.aspx/CreateLeaving1",
                 data: jsonText,
                 contentType: "application/json;charset=utf-8",
                 dataType: "json",
                 success: function (msg) {
                     document.body.style.cursor = "default";
                     if (msg != null) {
                         if (msg.d != null && msg.d != "") {
                             if (msg.d == "Success") {
                                 window.location = 'LeavingCertificate.aspx?Heading=LEAVING CERTIFICATE1&Name=LeavingCertificate1';
                             }
                             else {
                                 jAlert('Error while creating file.', 'Information Message', function (r) {
                                     $('#btnsubmit').prop('disabled', null);
                                     $('#btnsubmit').focus();
                                 });
                             }
                         }
                     }
                 },
                 error: function (msg) {
                     jAlert('Error while creating file.', 'Error Message', function (r) {
                         $('#btnsubmit').prop('disabled', null);
                         $('#btnsubmit').focus();
                     });
                     document.body.style.cursor = "default";
                 }
             });
         }
        
        function ClearForm() 
        {          
            deleteRow('autocompleteTable');          
            $('#txtstudent')[0].value = "YYY";
           fngetbatchcode("1");
           $('#ddlbatch').val("0");
            $('#ddlclass').val("0");   
            $('#ddldivision').val("0");
            $('#trremarks').hide();
            $('#tdheader').hide();
            
            $('#ddlbatch').val();
            $('#ddlbatch').focus();
        }                  
    </script>
     <input type="hidden" id="moti_my" value="<%= Session["moticode"]%>" />
    <input type="hidden" id="jaanu_my" value="<%= Session["jaanu"]%>" />
    <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
  <%--  <span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
             Certificates >> Leaving Certificate</span>--%>
        <div class="header" style="padding-left: 38%;" id="moti_di">
        <table style="font-size: 16px;">
            <tr>
               <%-- <td id="g43">
                    <a href="LeavingRequestForm.aspx">
                        <input type="radio" value="9" id="rbtmonth" class="inputRadio" name="menu" onclick="window.open('LeavingRequestForm.aspx','_self');" />&nbsp;&nbsp;Leaving Request Form
                        &nbsp;&nbsp;</a>
                </td>--%>
                <td id="g44" <%--style="display: none;"--%>>
                    <a href="LeavingCertificate.aspx">
                        <input type="radio" checked="checked" value="3" id="rbtcomputer" class="inputRadio"
                            name="menu" onclick="window.open('LeavingCertificate.aspx','_self');" />&nbsp;&nbsp;Leaving Certificate
                       &nbsp;&nbsp;</a>
                </td>
                <td id="g45">
                <a href="LcReport.aspx">
                <input type="radio" value="10" id="rbtlcreport" class="inputRadio" name="menu" onclick="window.open('LcReport.aspx','_self');" />&nbsp;&nbsp;LC Report
                </a>
                </td>
            </tr>
        </table>
    </div>

    <div class="header" style="background-color:#D6E5F5;padding-left: 34%;">
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
            onclick="OnRadioClick(this);" />&nbsp;&nbsp;NEW CERTIFICATE&nbsp;&nbsp;<input type="radio" value="2"
                id="rbtexisting" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" />&nbsp;&nbsp;DUPLICATE
        CERTIFICATE
    </div>
    <div class="form">
        <table class="data-table" width="90%" id="table1">
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                    Acadmic Year&nbsp;&nbsp;
                </td>
                <td>
                    <select id="ddlyear" style="width: 140px;" class="form-control input-sm">
                    </select>
                </td>
                 <td class="Label" id="Td2" colspan="2" style="color:Red">
                Note: Enter the student code and press Enter. After the record is generated successfully, print the certificate on A4 size paper with margins set to None.
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Section &nbsp;&nbsp;
                </td>
                <td class="Label" style="width: 130px;">
                    <select id="ddlbatch" style="width: 140px;" disabled   name="D1" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="Label" id="txtbatchfor" colspan="2">
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="width: 10%;">
                    <select id="ddlclass" style="width: 140px;" disabled class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                </tr>
                <tr>
                <td class="Label" align="right">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                    <select id="ddldivision" style="width: 140px;"  disabled class="form-control input-sm">
                        <option>Select</option>
                    </select>
                </td>
               
            </tr>
            <tr>
                <td class="Label" align="right">
                    Student Code&nbsp;&nbsp;
                </td>
                <td class="Label" style="width: 25%;">
                    <input id="txtstudent" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                     style="width:140px" value="YYY" placeholder="Plz Enter Student Code" />
                </td>
                <td class="Label" id="txtname" colspan="2">
                </td>
            </tr>
            <tr>
                <td colspan="4" align="center">
                    <input class="button" id="btngetdata" value="Get Leaving Requests" type="button"
                        onclick="fnegnrateLC99();" />
                    <input class="button" id="btnclear" value="Clear" type="button" onclick="ClearForm();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
            <tr>
                <td id="tdheader" style="display: none;" class="header" colspan="4">
                    Enter Student Leaving Details
                </td>
            </tr>
            <tr id="trremarks" style="display: none;">
                <td colspan="4" align="center">
                    <table border="0" style="width: 100%;">
                        <tr>
                            <td class="Label" align="right">
                                Student Code&nbsp;&nbsp;
                            </td>
                            <td id="txtstudentcode" class="Label" align="left" style="width: 10%;">
                            </td>
                            <td class="Label" align="right">
                                Name&nbsp;&nbsp;
                            </td>
                            <td id="txtname1" class="Label" align="left">
                            </td>
                        </tr>
                        <tr>
                            <td class="Label" align="right">
                                Standard&nbsp;&nbsp;
                            </td>
                            <td id="txtclass" class="Label" align="left">
                            </td>
                            <td class="Label" align="right">
                                GR Number&nbsp;&nbsp;
                            </td>
                            <td id="txtgrnumber" class="Label" align="left">
                            </td>
                        </tr>
                        <tr>
                            <td class="Label" style="width: 30%;" align="right">
                                Last School attended&nbsp;
                            </td>
                            <td align="left">
                                <input type="text" id="txtlastdateattended" onblur="DoBlur(this);" style="width:140px" onfocus="DoFocus(this);"
                                   class="form-control input-sm" enableviewstate="true" />
                            </td>
                            <td class="Label" align="right">
                                Progress&nbsp;
                            </td>
                            <td align="left">
                                <input type="text" id="txtprogress"  style="width:140px" onblur="DoBlur(this);" onfocus="DoFocus(this);" />
                            </td>
                        </tr>
                        <tr>
                            <td class="Label" align="right">
                                Conduct&nbsp;
                            </td>
                            <td align="left">
                                <input type="text" id="txtconduct"  style="width:140px" onblur="DoBlur(this);" onfocus="DoFocus(this);" />
                            </td>
                            <td class="Label" align="right">
                                Reason&nbsp;
                            </td>
                            <td align="left">
                                <input type="text" id="txtreason"  onblur="DoBlur(this);" value="Sent Up For SSC Board Exam Feb/Mar 2020" onfocus="DoFocus(this);"
                                    style="width: 300px;" />
                            </td>
                        </tr>
                         <tr>
                            <td class="Label" align="right">
                                Remarks&nbsp;
                            </td>
                            <td align="left">
                                <input type="text" id="txtremarks"  style="width:248px" value="Pass SSC Board Exam Feb/Mar 2020" onblur="DoBlur(this);" 
                                    onfocus="DoFocus(this);" />
                            </td>
                             <td class="Label" style="width: 30%;" align="right">
                                LC Date&nbsp;
                            </td>
                            <td align="left">
                                <input type="text" id="txtLCdate" onblur="DoBlur(this);" style="width:140px" onfocus="DoFocus(this);"
                                   class="form-control input-sm" enableviewstate="true" />
                            </td>
                            </tr>
                        <tr>
                            <td align="center" colspan="3">
                                <input type="button" class="button" id="btnsubmit" value="Generate" onclick="fnGenerateLaving();" />
                                <br />
                                
                            </td>
                              <td class="Label" id="Td1">
                                <input class="button" id="Td11" value="Get LC in Doc File(Dostni)" type="button" onclick="fnGenerateLaving1();" />
                           </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="data-table" align="center" style="width: 80%; display: none;">
            <tr>
                <td class="Label" style="width: 20px;color:#2A11CB ;">
                    Sr No
                </td>
                <td class="Label" style="width: 70px;color:#2A11CB ;">
                    Roll No
                </td>
                <td class="Label" style="width: 100px;color:#2A11CB ;">
                    Student Code
                </td>
                <td class="Label" align="center" style="width: 100px;color:#2A11CB ;">
                    Student Name
                </td>
                <td class="Label" align="center" style="width: 200px;color:#2A11CB ;">
                    Standard/Division
                </td>
                <td class="Label" style="width: 10px;color:#2A11CB ;">
                Download
                </td>
            </tr>
        </table>
    </div>

        <div align="center" id="wait" style="display: none;"> 
           <div id="ChaleKy" style="width: 100vw;height: 100vh;position: fixed;top: 0px;left: 0px;z-index: 1000;display: flex;justify-content: center;align-items: center;background-color: rgba(0, 0, 0, 0.5);">
        <img src="../img/loader.gif" style="width: 80px; height: 80px;"></div>  
        </div>

</asp:Content>
