<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="ApplicantList.aspx.cs" Inherits="OnlineAdmission_ApplicantList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

 <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../fancyapps/lib/jquery.mousewheel-3.0.6.pack.js" type="text/javascript"></script>
<link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5" media="screen" />
<script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>
<%--==================================================================JavaScript======================================================================--%>

<script type="text/javascript">
    $(document).ready(function () {
        $('#wait').show();
        getsqldate();
    });

    function getsqldate() {
        debugger;
        $.ajax({
            type: "POST",
            url: "ApplicantList.aspx/getsystemdate",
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

    function GetStudent() {
        debugger;
        $('#wait').show();
        deleteRow('autocompleteTable');
        $.ajax
            ({
                type: "POST",
                url: "ApplicantList.aspx/GetStudents",
                data: "{Type:'" + $("input[name='Chknewupdate']:checked").val() + "',Class:'" + $("#ddlClass option:selected").val() + "', startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "'}",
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
        debugger;
        $('#btnaddmobile').css('display', 'inline');
        $('#btnaddemail').css('display', 'inline');
        var table = document.getElementById(jQtable.replace('#', ''));
        jQtable = $(jQtable);

        for (var z = 0; z < msg.d.length; z++) {
            debugger;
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
                    debugger;
                    switch (i) {
                        case 0:
                            tds += "<td style='width:5%;'align='center'>";
                            tds += "<input type='checkbox'  class='checkbox1' name=checkbox" + count + " id='chk_" + count + "' value='' /> ";
                                                        tds += "<input type='hidden' id='hiddeemail_" + count + "' value='" + msg.d[z].FatherMail + "' enableviewstate='true' />"
                                                        tds += "<input type='hidden' id='hiddencode_" + count + "' value='" + msg.d[z].StudentCode + "' enableviewstate='true' />"
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:14%;' align='center'>OA";
                            tds += msg.d[z].StudentCode;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:14%;' >";
                            tds += msg.d[z].Name;
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:14%;' >";
                            tds += msg.d[z].FatherMail;
//                            tds += "<input type='hidden' id='hiddeemail_" + count + "' value='" + msg.d[z].FatherMail + "' enableviewstate='true' />"
//                            tds += "<input type='hidden' id='hiddencode_" + count + "' value='" + msg.d[z].StudentCode + "' enableviewstate='true' />"
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='width:10%;' align='center' >";
                            tds += "<a href='#' class='btn btn-primary' onclick='PrintApplication(" + msg.d[z].StudentCode + ")' >Print</a>";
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
        }
        catch (e) {
            alert(e);
        }
    }

    function CheckAll() {
        if ($("#checkAll").is(":checked") == true) {
            $(".checkbox1").attr("checked", true);
        }
        else {
            $(".checkbox1").attr("checked", false);
        }
    }


    function addemail(tableID, isCheck) {
        debugger;
        $('#wait').show();
        try {
            var table = document.getElementById(tableID);
            var rowCount = table.rows.length;
            var email = "";
            var scode = "";
            for (var i = 1; i < rowCount; i++) {
                var row = table.rows[i];
                if (isCheck == 1) {
                    var chkbox = row.cells[0].childNodes[0];
                    if (null != chkbox && true == chkbox.checked) {
                        var array = chkbox.id.split("_");
                        var eid = "#hiddeemail_" + array[1];
                        var codeid = "#hiddencode_" + array[1];
                        
                        var eno = $(eid)[0].value;
                        var code = $(codeid)[0].value;
                        if (eno.length > 5) {
                            if (email == "") {
                                email = eno;
                                scode = code;
                            }
                            else {
                                email = email + "," + eno;
                                scode = scode + "," + code;
                            }
                        }
                    }
                }
            }
            email = email.trim();
            if (email == "" || email == "0") {
                jAlert('PLEASE SELECT STUDENT', 'ERROR MESSAGE', function (r) {
                });
            }
            else {
                $.ajax({
                    type: "POST",
                    url: "ApplicantList.aspx/addTOSession",
                    data: "{data:'" + email + "',code:'" + scode + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d[0] == "100") {
                            jAlert('PLEASE SELECT VALID EMAIL', 'ERROR MESSAGE', function (r) {
                            });
                        }
                        else {
                            $('#wait').hide();
                            jAlert('Email Send.', 'Information Message', function (r) {
                                window.location.reload();
                            }); 
                        }
                        //fnGetMailPage();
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


    function PrintApplication(ID) {
        debugger;
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            data: "{ID:'" + ID + "'}",
            url: "ApplicantList.aspx/GetApplicationForm",
            success: function (msg) {
                getExcelFile(0, ID);
            },
            error: function (msg) {
                jAlert("Error Occred. Contact Administartor", "Error Message", function (r) {
                });
            }
        });
    }

    function getExcelFile(FileId, ID) {
        var frmWindow = getIFrameWindow(ID);
        var fileName = frmWindow.document.getElementById("fileId");
        fileName.value = 0; //encodeURI(FileId);
        var frm = frmWindow.document.getElementById("frmFile");
        frm.submit();
    }
    function getExcelFile(FileId, DocName, ID) {
        var frmWindow = getIFrameWindow(ID);
        var fileName = frmWindow.document.getElementById("fileId");
        var docName = frmWindow.document.getElementById("docName");
        var sanketID = frmWindow.document.getElementById("ID");
        debugger; fileName.value = encodeURI(FileId);
        docName.value = encodeURI(DocName);

        var frm = frmWindow.document.getElementById("frmFile");
        frm.submit();
    }
    function getIFrameWindow(ID) {
        var ifr = document.getElementById("fileFrame");
        if (!ifr) {
            createFrame(ID);
        }
        var wnd = window.frames["fileFrame"];
        return wnd;
    }
    function createFrame(ID) {
        var frame = document.createElement("iframe");
        frame.name = "fileFrame";
        frame.id = "fileFrame";

        document.body.appendChild(frame);
        generateIFrameContent(ID);
        frame.style.width = "0px";
        frame.style.height = "0px";
        frame.style.border = "0px";
    }
    function generateIFrameContent(ID) {
        var frameWindow = window.frames["fileFrame"];
        var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=Application99.html'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
        frameWindow.document.open();
        frameWindow.document.write(content);
        frameWindow.document.close();
    }

    function OnRadioClick(ratio) {

        if (ratio.value == "1") {
            window.location = '../OnlineAdmission/InterviewReport.aspx';
        }

    }

</script>

<%--==================================================================HTML============================================================================--%>
   
   <a data-fancybox-type="iframe" id="myfancymail" class="fancybox" style="display: none;" href="../EMAIL/SingleMailWithData.aspx"></a>
   
   <br />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Admin >> Admission Interview Entry</span>
    <div class="header" style="background-color: #060613; color: FloralWhite;">
        <input type="radio" value="0" checked="checked" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
            name="Chknewupdate" />&nbsp;&nbsp;Verification Entry&nbsp;&nbsp;<input type="radio" value="1"
                id="rbtexisting" class="inputRadio" onclick="OnRadioClick(this);" name="Chknewupdate" />&nbsp;&nbsp;Verification Report
    </div>
    
    <div class="form">
        <table id="table1" style="width: 60%;" class="data-table">
        <tr>
                <td class="Label" align="right" style="width: 30%;">
                    Start Date&nbsp;&nbsp;
                </td>
                <td style="width: 10%;">
                    <input id="txtstartdate" style="width: 170px;" class="form-control input-sm" placeholder="dd/mm/yyyy" onblur="DoBlur(this);" onkeyup=" var v = this.value; if (v.match(/^\d{2}$/) !== null) { this.value = v + '/';  } else if (v.match(/^\d{2}\/\d{2}$/) !== null) {  this.value = v + '/'; }" maxlength="10" />
                </td>
                <td class="Label" align="right" style="width: 20%;">
                    To Date&nbsp;&nbsp;
                </td>
                <td align="left">
                    <input id="txtenddate" style="width: 170px;" class="form-control input-sm" placeholder="dd/mm/yyyy" onblur="DoBlur(this);" onkeyup=" var v = this.value; if (v.match(/^\d{2}$/) !== null) { this.value = v + '/';  } else if (v.match(/^\d{2}\/\d{2}$/) !== null) {  this.value = v + '/'; }" maxlength="10" onblur="DoBlur(this);" />
                </td>
                
               </tr>
        <tr>
        <td style="text-align:right;">Select Class</td>
            <td>
                <select class="form-control input-sm" id='ddlClass'">
                    <option value="0">YYY</option>
                    <option value="11">11</option>
                    <option value="12">12</option>
                    <option value="13">13</option>
                    <option value="14">14</option>
                    <option value="15">15</option>
                    <option value="M.COM. PART I">M.COM. PART I</option>
                    <option value="M.COM. PART II">M.COM. PART II</option>
                </select>
            </td>
        </tr>

        <tr>
                <td colspan="4" style="text-align: center;">
                <input type="button" class="btn btn-success btn-sm" id="btnSubmit" value="Submit" onclick="GetStudent();" />
                <input type="button" class="button btn-danger" id="btnClear" value="Clear" onclick="location.reload();"/>
                <input type="button"class="button" id="btnExit" value="Exit" onclick="window.location='../Home/HomeDashboard'" /> 
                </td>
        </tr>

        </table>

     

        <table id="autocompleteTable" style="width: 80%;" class="data-table">
        <tr style="font-weight:bold;color:Blue;text-align:center;">
        <td><input id="checkAll" type="checkbox" onchange="CheckAll();" /></td>
        <td>Applicant No.</td>
        <td>Student Name</td>
        <td>Email</td>
        <td>Print</td>
        </tr>
        </table>


           <br/><br/>
           <div id="spcbutton" style="float: left; margin-top: -5px; margin-left: 30px; width: 100%;z-index: 9;">
            <table style="width: 100%;">
                <tr align="center">
                    <td class="Label" align="right" style="display:none;" style="width: 40%;">
                        <input class="button" id="btnaddmobile" value="SEND SMS" type="button"
                            onclick="addmobile('autocompleteTable',1);" /> &nbsp;&nbsp;&nbsp;&nbsp;
                    </td>
                    <td>
                        <input class="button" id="btnaddemail" value="SEND E-MAIL"
                            type="button" onclick="addemail('autocompleteTable',1);" />
                    </td>
                </tr>
            </table>
        </div>



    </div>
    
    <div align="center" id="wait" style="display: none;">
        <div style="text-align: center; width: 2px; vertical-align: middle; height: 5px;font-family: Verdana; color: #000000; position: absolute; top: 45%; left: 40%;
            right: 40%; margin-left: -88px; font-size: small; background-color: #3C8DBC"
            id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif" width="400" height="200" alt="Processing" />
        </div>
    </div>


</asp:Content>


