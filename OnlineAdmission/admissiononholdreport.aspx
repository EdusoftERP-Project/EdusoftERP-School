<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="admissiononholdreport.aspx.cs" Inherits="OnlineAdmission_admissiononholdreport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script type="text/javascript" src="../Javascript/dateInputmask.js"></script>
    <script type="text/javascript" src="../Javascript/jquery.alerts.js"></script>
 <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../fancyapps/lib/jquery.mousewheel-3.0.6.pack.js" type="text/javascript"></script>
<link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5" media="screen" />
<script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>
<script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
<%--==================================================================JavaScript======================================================================--%>

<script type="text/javascript">

    $(document).ready(function () {
        $('#wait').show();
        $("#txtstartdate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });
        $("#txtenddate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });
        getsqldate();

        $("#txtstartdate").blur(function () {
            if ($("#txtstartdate")[0].value == "") {
                jAlert('Please Enter start date', 'Enter Start Date', function (r) {
                    $("#txtstartdate").focus();
                });
            }
            else {
                return validateDate($("#txtstartdate")[0].value, $("#txtstartdate"));
            }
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

        GetCategory();
        GetReligion();
        GetStudent1();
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

    function GetCategory() {
        $.ajax
            ({
                type: "POST",
                url: "admissiononholdreport.aspx/GetCategory",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    var data = JSON.parse(msg.d);
                    $.each(data, function (index, obj) {
                        $("#ddlCategory").append("<option>" + obj.Category + "</option>");
                    });
                },
                error: function (msg) {
                }
            });
    }



    function GetReligion() {
        $.ajax
            ({
                type: "POST",
                url: "admissiononholdreport.aspx/GetReligion",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    var data = JSON.parse(msg.d);
                    $.each(data, function (index, obj) {
                        $("#Select2").append("<option>" + obj.Religion + "</option>");
                    });
                },
                error: function (msg) {
                }
            });
    }


    function GetStudent() {
        debugger;
        $('#wait').show();
        $("#btndownload").attr("disabled", false);
        deleteRow('autocompleteTable');
        $.ajax
            ({
                type: "POST",
                url: "admissiononholdreport.aspx/GetStudents",
                data: "{Type:'" + $("input[name='Chknewupdate']:checked").val() + "',startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',Class:'" + $("#ddlClass option:selected").val() + "',Gender:'" + $("#Select1 option:selected").text() + "',Religion:'" + $("#Select2 option:selected").val() + "',Category:'" + $("#ddlCategory option:selected").val() + "',Area:'" + $('#txtArea')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        addTableRow('#autocompleteTable', msg);
                        $('#wait').hide();
                    }
                    else {
                        jAlert('Record Not Found', 'Information Message', function (r) {
                            $('#wait').hide();
                        });
                    }
                },
                error: function (msg) {
                    jAlert('Error Occured Load', 'Information Message', function (r) {
                        $('#wait').hide();
                    });
                }
            });
    }

    function GetStudent1() {
        debugger;
        $('#wait').show();
        $("#btndownload").attr("disabled", false);
        deleteRow('autocompleteTable');
        $.ajax
            ({
                type: "POST",
                url: "admissiononholdreport.aspx/GetStudents1",
                data: "{Type:'" + $("input[name='Chknewupdate']:checked").val() + "',Class:'" + $("#ddlClass option:selected").val() + "',Gender:'" + $("#Select1 option:selected").text() + "',Religion:'" + $("#Select2 option:selected").val() + "',Category:'" + $("#ddlCategory option:selected").val() + "',Area:'" + $('#txtArea')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        addTableRow('#autocompleteTable', msg);
                        $('#wait').hide();
                    }
                    else {
                        jAlert('Record Not Found', 'Information Message', function (r) {
                            $('#wait').hide();
                        });
                    }
                },
                error: function (msg) {
                    jAlert('Error Occured Load', 'Information Message', function (r) {
                        $('#wait').hide();
                    });
                }
            });
    }

    function addTableRow(jQtable, msg) {
        $('#btnaddmobile').css('display', 'inline');
        $('#btnaddemail').css('display', 'inline');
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
                            debugger;
                            tds += "<td style='width:5%;'align='center'>";
                            tds += (z + 1);
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:9%;' >";
                            tds += msg.d[z].Date;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:15%;' align='center' >OA";
                            tds += msg.d[z].ID;
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:10%;' align='center' >";
                            tds += msg.d[z].ClassFor;
                            tds += "</td>";
                            break;
//                        case 4:
//                            tds += "<td style='width:12%;' align='center' >";
//                            tds += msg.d[z].FatherMail;
//                            tds += "</td>";
//                            break;
//                        case 5:
//                            tds += "<td style='width:12%;' align='center' >";
//                            tds += msg.d[z].SelfMail;
//                            tds += "</td>";
//                            break;
                        case 4:
                            tds += "<td style='width:10%;' align='left' >";
                            tds += msg.d[z].Name;
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='width:10%;' align='left' >";
                            tds += msg.d[z].SurName;
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='width:10%;' align='center' >";
                            tds += msg.d[z].Gender;
                            tds += "</td>";
                            break;
                        case 7:
                            tds += "<td style='width:10%;' align='center' >";
                            tds += msg.d[z].StuDob;
                            tds += "</td>";
                            break;
                        case 8:
                            tds += "<td style='width:10%;' align='left' >";
                            tds += msg.d[z].FatherName;
                            tds += "</td>";
                            break;
//                        case 9:
//                            tds += "<td style='width:10%;' align='center' >";
//                            tds += msg.d[z].MotherName;
//                            tds += "</td>";
//                            break;
                        case 9:
                            tds += "<td style='width:10%;' align='center' >";
                            tds += msg.d[z].MotherMail;
                            tds += "</td>";
                            break;
                        case 10:
                            tds += "<td style='width:10%;' align='center' >";
                            tds += msg.d[z].Category;
                            tds += "</td>";
                            break;
                        case 11:
                            tds += "<td style='width:10%; text-transform:uppercase;' align='left' >";
                            tds += msg.d[z].Address;
                            tds += "</td>";
                            break;
                        case 12:
                            tds += "<td style='width:10%; display:none;' align='center' >";
                            tds += msg.d[z].Amount;
                            tds += "</td>";
                            break;
                        case 13:
                            tds += "<td style='width:10%;' align='center' >";
                            tds += msg.d[z].K;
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
                        tds += " <td align='right' style='display:none;' colspan='12'>Total Received</td><td style='font-weight:bold; color:red; display:none;' align='center'>&emsp;&nbsp;" + ((msg.d[msg.d.length - 1].BankName)); //(msg.d[msg.d.length - 1].NewAmount)  //BankName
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

    function getsqldate() {
        debugger;
        $.ajax({
            type: "POST",
            url: "admissiononholdreport.aspx/getsystemdate",
            data: "{}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                if (msg.d.length > 0) {
                    debugger;
                    $('#txtstartdate')[0].value = msg.d;
                    $('#txtenddate')[0].value = msg.d;
                    $('#wait').hide();
                } else {

                }
            },
            error: function () {
                jAlert('Loading Error', 'Error Message', function (r) { }); return;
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


    function fngetexcel() {
        debugger;
        window.location = 'admissiononholdreport.aspx?Heading=Admission on Hold Report&Name=AdmissionForm&Type=' + $("input[name='Chknewupdate']:checked").val() + '&Category=' + $("#ddlCategory option:selected").val() + '&Class=' + $("#ddlClass option:selected").val() + '';
    }
   

</script>

<%--==================================================================HTML============================================================================--%>
   
   <a data-fancybox-type="iframe" id="myfancymail" class="fancybox" style="display: none;" href="../EMAIL/SingleMailWithData.aspx"></a>
   
   <br />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
      <%--  Admission Process >> Hold Report</span>--%>
    
      <div class="header" style=" display:none; background-color: #060613; color: FloralWhite;">
        <input type="radio" value="0" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
            name="Chknewupdate" />&nbsp;&nbsp;APPLICANT'S&nbsp;&nbsp;<input type="radio" value="1"
                id="rbtexisting" class="inputRadio" onclick="OnRadioClick(this);" name="Chknewupdate" />&nbsp;&nbsp;ADMISSION CONFIRMED
    </div>

    <div class="form">
        <table id="table1" style="width: 80%;" class="data-table">

        
           <tr>
                <td class="Label" align="right" style="width: 30%;">
                    Start Date&nbsp;&nbsp;
                </td>
                <td style="width: 10%;">
                    <input id="txtstartdate" style="width: 170px;" onblur="DoBlur(this);" />
                </td>
                <td class="Label" align="right" style="width: 20%;">
                    To Date&nbsp;&nbsp;
                </td>
                <td align="left">
                    <input id="txtenddate" style="width: 170px;" onblur="DoBlur(this);" />
                </td>
                
               </tr>



               <tr style=" display:none;">
               <td  align="right">Class</td>
            <td>
                <select class="form-control input-sm" style="width: 170px;" id='ddlClass'>
                    <option value="YYY">YYY</option>
                     <option value="13">PG</option>
                    <option value="14">NR</option>
                    <option value="15">JR</option>
                    <option value="16">SR</option>
                    <option value="1">I</option>
                    <option value="2">II</option>
                    <option value="3">III</option>
                    <option value="4">IV</option>
                    <option value="5">V</option>
                    <option value="6">VI</option>
                    <option value="7">VII</option>
                    <option value="8">VIII</option>
                    <option value="9">IX</option>
                    <option value="10">X</option>
                    <option value="11">XI</option>
                    <option value="12">XII</option>
                </select>
            </td>
            <td  align="right">Gender</td>
            <td>
                <select class="form-control input-sm" style="width: 170px;" id='Select1'>
                   <option value="YYY">YYY</option>
                   <option value="1">MALE</option>
                    <option value="2">FEMALE</option>
                </select>
            </td>
               
               </tr>





        <tr style=" display:none;">
             <td  align="right">Religion</td>
            <td>
                <select class="form-control input-sm" style="width: 170px;" id='Select2'>
                    <option value="YYY">YYY</option>
                </select>
            </td>
        <td  align="right">Category</td>
            <td>
                <select class="form-control input-sm" style="width: 170px;" id='ddlCategory'>
                    <option value="YYY">YYY</option>
                </select>
            </td>
        </tr>
        

        <tr style=" display:none;">
        <td  align="right">Area</td>
        <td> 
        <input id="txtArea" class="form-control input-sm" style="width: 170px;" />
        </td>
          <td colspan="2"></td>
        </tr>
        <tr>
        <td colspan="4" style="text-align: center;">
                <input type="button" class="btn btn-primary btn-sm" id="btnSubmit" value="Submit" onclick="GetStudent();" />
                <input class="btn btn-primary" id="btndownload" value="Excel" type="button" onclick="fngetexcel();" disabled="disabled" />
                <input type="button" class="button btn-danger" id="btnClear" value="Clear" onclick="location.reload();"/>
                <input type="button"class="button" id="btnExit" value="Exit" onclick="window.location='../Home/HomeDashboard'" /> 
            </td>
        </tr>
        </table>

     

        <table id="autocompleteTable" style="width: 100%;" class="data-table">
        <tr style="font-weight:bold;color:Blue;text-align:center;">
        <td>Sr No</td>
        <td>Application Date</td>
        <td>Admission No.</td>
        <td>Class</td>
    <%--    <td>Stream</td>
        <td>Course</td>--%>
        <td>Student Name</td>

         <td>SurName</td>
          <td>Gender</td>
           <td>Date Of Birth</td>
            <td>Father Name</td>
             <%--<td>Mother Name</td>--%>
              <td>Religion</td>
               <td>Category</td>
                <td>Area</td>
                <td>Contact No.</td>
                 <td style="display:none;">Amount Receive</td>
        </tr>
        </table>

    </div>
    
    <div align="center" id="wait" style="display: none;">
        <div style="text-align: center; width: 2px; vertical-align: middle; height: 5px;font-family: Verdana; color: #000000; position: absolute; top: 45%; left: 40%;
            right: 40%; margin-left: -88px; font-size: small; background-color: #3C8DBC"
            id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif" width="400" height="200" alt="Processing" />
        </div>
    </div>

</asp:Content>

