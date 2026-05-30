<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="BookLostDamage.aspx.cs" Inherits="Library_BookLostDamage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
   <%-- <link href="../Content/css/JAlertUI.css" rel="stylesheet" type="text/css" />--%>
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        .style1
        {
            width: 18%;
        }
        .style2
        {
            text-transform: uppercase;
            width: 10%;
        }
        .style3
        {
            position: relative;
            min-height: 1px;
            float: left;
            text-transform: uppercase;
            width: 18%;
            padding-left: 15px;
            padding-right: 15px;
            margin-left: 20px;
        }
        
        .ui-menu
        {
            list-style: none;
            padding: 2px;
            margin: 0;
            display: block;
            float: left;
        }
        .ui-menu .ui-menu
        {
            margin-top: -3px;
        }
        .ui-menu .ui-menu-item
        {
            margin: 0;
            padding: 0;
            zoom: 1;
            float: left;
            clear: left;
            width: 100%;
        }
        .ui-menu .ui-menu-item a
        {
            text-decoration: none;
            display: block;
            padding: .2em .4em;
            line-height: 1.5;
            zoom: 1;
        }
        .ui-menu .ui-menu-item a.ui-state-hover, .ui-menu .ui-menu-item a.ui-state-active
        {
            font-weight: normal;
            margin: -1px;
        }
         .even{background-color:#E5E4E2}
    </style>
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <%--===========================================================JavaCsript=========================================================--%>
    <script type="text/javascript">

        $(document).ready(function () {
            $("#txtname").attr('disabled', 'disabled');
            $("#Aru").show();
            $("#Aru1").hide();
            $("#txtid").bind("keyup", function (e) {
                debugger;
                var key = e.which;
                if (e.which == 13 || e.keyCode == 13) {
                    e.preventDefault();
                    AruEnterKeyStudent();
                }
                else {
                    //GetStudent();
                }
            });            
             $("#txtname").bind("keyup", function () {
                 GetStaffName();
             });
             $('#CheckSelectAll').bind('change', function (e) {
                 debugger;
                 var cnt = $('input[class="checkbox1"]:checked').length;
                 if ($("#CheckSelectAll").is(':checked')) {
                     $('input[class="checkbox1"]').attr("checked", "checked");
                 }
                 else {
                     $('input[class="checkbox1"]').attr("checked", false);
                 }
             });



        });


        function fnRedirect() {
            if ($("#rbtAddition").is(':checked')) {
                window.location = '../Library/LibraryManagementNew.aspx';
            }
            else if ($("#rbtUpdation").is(':checked')) {
                window.location = '../Library/BookLostDamage.aspx'
            }
        }


        function fnStaffCheck() {
            debugger;
            if ($("#rbtStudent").is(":checked") == true) {
                $("#txtname").attr('disabled', 'disabled');
               // $("#Aru")[0].value = "Staff ID";
                $("#Aru").show();
                $("#Aru1").hide();
                $("#txtid").attr('disabled', false);
            }
            else if ($("#rbtStaff").is(":checked") == true) {
                $("#txtname").attr('disabled', false);
                $("#txtid").attr('disabled', 'disabled');
                //$("#Aru")[0].value = "Staff ID";
                $("#Aru1").show();
                $("#Aru").hide();
                $('#btnsubmit')[0].value = "Update";
            }
        }      
        function AruEnterKeyStudent() {
            var currentValue = $("#txtid").val();
            if (currentValue.trim() !== "") {
                $.ajax({
                    type: "POST",
                    url: "BookLostDamage.aspx/GetDetailsOnStudentCodeAru",
                    data: "{studentCode:'" + currentValue + "'}",                    
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d && msg.d.length > 0) {
                            var loc_array = msg.d[0].split('|');
                            $('#txtid')[0].value = LTrim(RTrim(loc_array[0]));
                            $('#txtname')[0].value = LTrim(RTrim(loc_array[1]));
                            $('#HiddenBatchID')[0].value = LTrim(RTrim(loc_array[3]));
                            GetBookDetails();
                        }
                        else {
                            jAlert('Please enter the Valid Student Code', 'Alert!', function () {
                                $("#txtid").focus();
                            });
                        }
                    },
                    error: function (msg) {
                        /*jAlert('Error Occurred', 'Error Message');*/
                        jAlert('Please enter the Valid Student Code', 'Alert!', function () {
                            $("#txtid").focus();
                        });
                    }
                });
            }
            else {
                jAlert('Please enter the Student Code', 'Alert!', function () {
                    $("#txtid").focus();
                });
            }
        }
        function GetStudent() {
            $.ajax({
                type: "POST",
                url: "BookLostDamage.aspx/GetDetailsOnStudentCode",
                data: "{studentCode:'" + $("#txtid")[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $("#txtid").autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            debugger;
                            $('#txtid')[0].value = LTrim(RTrim(loc_array[0]));
                            $('#txtname')[0].value = LTrim(RTrim(loc_array[1]));
                            $('#HiddenBatchID')[0].value = LTrim(RTrim(loc_array[3]));
                            GetBookDetails();
                            return false;
                        }
                    });
                },
                error: function (msg) {
                }
            });

        }


        function GetStaffName() {
            $.ajax({
                type: "POST",
                url: "LibraryManagementNew.aspx/GetStaffName",
                data: "{StaffName:'" + $("#txtname")[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $("#txtname").autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            debugger;
                            $('#txtid')[0].value = LTrim(RTrim(loc_array[1]));
                            $('#txtname')[0].value = LTrim(RTrim(loc_array[0]));
                            GetBookDetails();
                            return false;
                        }
                    });
                },
                error: function (msg) {
                    jAlert('Error Occured', 'Error MEssage', function () {
                    });
                }
            });
        }

        function GetBookDetails() {
            deleteRow('autotable');            
            $.ajax({
                type: "POST",
                url: "BookLostDamage.aspx/GetBookAutotable",
                data: "{ID:'" + $("#txtid")[0].value + "',RadioVal:'" + $("input[name=CheckStudentStaff]:checked").val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {                 
                    debugger;
                    if (msg.d.length > 0) {
                        
                        addTableRow('#autotable', msg);
                        
                        if ($("#rbtStaff").is(":checked") == true) {
                            $("#fineAmt").attr('disabled', 'disabled');
                        }
                    }
                    else {
                        jAlert('Books not issued', 'Information Message', function (r) {
                            location.reload();
                        });
                        return;
                    }
                },
                error: function (msg) {
                    jAlert('something went wrong please try again', 'Alert', function () {
                    });
                }
            });

        }


        function deleteRow(tableID) {
            debugger;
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

        function addTableRow(jQtable, msg) {
            deleteRow('autotable'); 
            debugger;
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    var $table = $(this);
                    var n = $('tr:last td', this).length + 1;
                    var tds = '';                    
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";
                    for (var i = 0; i < n; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += "<input type='checkbox' id='Book_" + msg.d[z].Applicant + "' value='" + msg.d[z].Applicant + "' class='checkbox1' />";
                                tds += "<input type='hidden' id='hiddenAccNo_" + msg.d[z].Applicant + "' value='" + msg.d[z].Applicant + "' enableviewstate='true' />"
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;'align='left'>";
                                tds += msg.d[z].Applicant;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='left'>";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:10%;'align='left'>";
                                tds += msg.d[z].Name1;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:10%;'align='left'>";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:10%;'align='left'>";
                                tds += msg.d[z].FatherName;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:8%;'align='center'>";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:8%;'align='center'>";
                                tds += msg.d[z].DueDate;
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
                var $table = $(this);
                var tds = '';
                var n = $('tr:last td', this).length + 1;                
                tds += "<tr>";                
                tds += "<td style='font-weight:bold;' colspan='3' align='right'>TOTAL AMOUNT&emsp;&nbsp;" + msg.d[msg.d.length - 1].StudentCode + "</td>";
                tds += "<td style='font-weight:bold;' colspan='2' align='center'>FINE AMOUNT &nbsp;&nbsp;";
                tds += "<input type='text' id='fineAmt' class='form-control input-sm' style='width:200px;display:inline;' value='0' onchange='calculateTotal()' />";
                tds += "</td>";
                tds += "<td style='font-weight:bold;color:red;' colspan='2' align='left'>TOTAL&emsp;";
                tds += "<input type='text' id='fineAmtCal' class='form-control input-sm' style='width:150px;display:inline;red;' disabled='disabled' value='" + (msg.d[msg.d.length - 1].StudentCode) + "' />";
                tds += "</td>";
                tds += "</tr>";
                if ($('tbody', this).length > 0) {
                    $('tbody', this).append(tds);
                }
                else {
                    $(this).append(tds);
                }
            });           
            window.calculateTotal = function () {
                debugger;
                var fineAmt = parseFloat($("#fineAmt").val()) || 0; 
                var studentCode = parseFloat(msg.d[msg.d.length - 1].StudentCode) || parseFloat(0);                
                var totalAmount = parseFloat(fineAmt) + parseFloat(studentCode);
                $("#fineAmtCal").val(totalAmount.toFixed(2));
            };
        }

        
        function ReturnBooks() {
            debugger;
            var strcheck = "";
            $('#autotable input:checkbox').each(function (index) {
                debugger;
                var checkbox = $(this)[0];
                if (checkbox.checked) {
                    $('#' + checkbox.value).show();
                    if (strcheck == "")
                        strcheck = checkbox.value;
                    else
                        strcheck += "," + checkbox.value;
                }
                else {
                    $('#' + checkbox.value).hide();
                }
                   
            });
            debugger;
            var table = document.getElementById('autotable');
            var rowCount = table.rows.length;
            var spflt = table.rows[1];
            var chkbox = spflt.cells[0].childNodes[0];
            var chal_be = chkbox.id.split("_");
            var oohoo = "#hiddenchat_" + chal_be[1];
            var bookarr = oohoo.split('_'); 
            var aru = bookarr[1];
            if (strcheck != "") {
                strcheck = aru;
            }
            //alert(strcheck);
            $.ajax({
                type: "POST",
                url: "BookLostDamage.aspx/ReturnBooks",
                data: "{ID:'" + $("#txtid")[0].value + "',RadioVal:'" + $("input[name=CheckStudentStaff]:checked").val() + "',Fine:'" + $("#fineAmt")[0].value + "',Books:'" + strcheck + "',BatchID:'" + $('#HiddenBatchID')[0].value + "',TotalAmount:'" + $("#fineAmtCal")[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $("#btnsubmit").attr('disabled', true);
                    if (msg.d == "-200") {
                        jAlert("something went wrong please try again", "Alert", function (r) {
                        });
                    }
                    //else if (msg.d == "200") {
                    //    jAlert("Added Successfully", "Information Message", function (r) {
                    //        location.reload();
                    //    });
                    //}
                    else //if (msg.d == "200") 
                    {
                        jAlert("Added Successfully", "Information Message", function (r) {
                            // location.reload();
                            $("#fineAmt").prop("disabled", true);
                            $('#TakenBooksValue')[0].value = msg.d;
                            $('#btnview').prop('disabled', null);
                        });
                    }
                },
                error: function (msg) {
                }
            });
           
        }
        function ShowmodaldialogueBox() {
            if ($("#fineAmt").val() != "0" && $("#fineAmt").val() != "" && $("#fineAmt").val() != null) {
                $.ajax({
                    type: "POST",
                    url: "BookLostDamage.aspx/ViewFile",
                    data: "{ReceiptNo:'" + $('#TakenBooksValue')[0].value + "'}",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function () {
                        window.open('../Entry/ReceiptViewer.aspx?FileName=LibraryBookDestroyedReceipt.html', null, 'status:no;dialogWidth:470px;dialogHeight:500px;dialogHide:true;help:no;scroll:no');
                        $('#btnview').prop('disabled', null);
                        $('#btnview').focus();
                    },
                    error: function () {
                        $('#btndownload').attr('disabled', 'disabled');
                        $('#btnview').attr('disabled', 'disabled');

                    }
                });

            }
            else {
                jAlert("Receipt cannot be generated as the fine amount is zero.", "Alert!", function (r) {
                    location.reload();
                });
            }
        }


    </script>

<%--=========================================================HTML==========================================--%>

 <input type='hidden' id='TakenBooksValue'/>
 <input type='hidden' id='HiddenBatchID'/>

<%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Library >> Books Return</span>--%>
       
       <div class="header"style="padding-left:0px;color:White;display:none;">
       <center><table>
           <tr>
            <td colspan="5" >
                <input type="radio" value="1" id="rbtAddition" class="inputRadio" name="Chknewupdate" onclick='fnRedirect();' />BOOK ISSUE&nbsp;&nbsp;&nbsp;
                <input type="radio" value="2" id="rbtUpdation" class="inputRadio" name="Chknewupdate" onclick='fnRedirect();' checked="checked"/>BOOK RETURN
            </td>
        </tr>

       </table></center>
              </div>


       <div class="header" style="background-color:#D6E5F5;color:#050D14;padding-left:0px;">
       <center>
       <table>
       <tr>
            <td colspan="5" >
                <input type="radio" value="1" id="rbtStudent" checked="checked" class="inputRadio"
                    name="CheckStudentStaff" onclick="fnStaffCheck();" />Student &nbsp;&nbsp;&nbsp;
                <input type="radio" value="2" id="rbtStaff" class="inputRadio" name="CheckStudentStaff" onclick="fnStaffCheck();" />Staff
            </td>
        </tr>  
       </table></center>
       </div>
       
       <table style="width: auto;" class="table table-bordered" id="table1" align="center" border="0" >
       
       
          <tr id='batchcodeRow'>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                <span id="Aru">Student Code</span>
                <span id="Aru1">Staff ID</span>
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 170px;" autocomplete="off"  id="txtid"/>
            </td>
            
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                 Name
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td>
                <input type="text" class="form-control input-ms" style="width: 270px;" id="txtname" />
            </td>          
        </tr>

        </table>
  
  <table style="width: 90%;" class="table table-bordered" id="autotable" align="center" border="0" >
        <tr style="color:Blue;">
      <td align='center'><input type="checkbox" id='CheckSelectAll' value='-10' /></td>
      <td >ACCESSION NO</td>
      <td style="width:8%">BOOK AMOUNT</td>
      <td>CATEGORY NAME</td>
      <td>BOOK TITLE</td>
      <td>AUTHOR NAME</td>
      <td>ISSUE DATE</td>
      <td>RETURNDATE</td>
      </tr>
  </table>

  <table style="width: 90%;margin-top:-20px;" class="table table-bordered" id="table2" align="center" border="0" >
             <tr>
                    <td colspan="5" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="ReturnBooks();" />
                        <input class="button" id="btnview" value="Print" type="button" onclick="ShowmodaldialogueBox();"
                        disabled="disabled" style="width: 130px;" />
                    <input class="button" id="btnclear" value="Clear" type="button" onclick="window.location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
   </table>
</asp:Content>

