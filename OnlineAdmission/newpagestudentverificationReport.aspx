<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="newpagestudentverificationReport.aspx.cs" Inherits="OnlineAdmission_newpagestudentverificationReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">


 <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../fancyapps/lib/jquery.mousewheel-3.0.6.pack.js" type="text/javascript"></script>
<link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5" media="screen" />
<script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>

<script type="text/javascript">
    $(document).ready(function () {
        $('#wait').show();
        getsqldate();
        GetStudent1();
    });

    function getsqldate() {
        debugger;
        $.ajax({
            type: "POST",
            url: "newpagestudentverificationReport.aspx/getsystemdate",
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
                url: "newpagestudentverificationReport.aspx/GetStudents",
                data: "{Type:'" + $("input[name='Chknewupdate']:checked").val() + "',Class:'" + $("#ddlClass option:selected").val() + "', startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "', Stream:'" + $('#Select1')[0].value + "'}",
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
            deleteRow('autocompleteTable');
            $.ajax
            ({
                type: "POST",
                url: "newpagestudentverificationReport.aspx/GetStudents1",
                data: "{Type:'" + $("input[name='Chknewupdate']:checked").val() + "',Class:'" + $("#ddlClass option:selected").val() + "', Stream:'" + $('#Select1')[0].value + "'}",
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
                            tds += "<td style='width:5%;' align='center'>";
                            tds += (z + 1);
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:8%;' align='center'>";
                            tds += msg.d[z].MotherMail;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:9%;' align='center'>";
                            tds += "OA" + msg.d[z].StudentCode;
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:8%;' align='left'>";
                            tds += msg.d[z].SelfMail;
                            tds += "</td>";
                            break;
//                        case 4:
//                            tds += "<td style='width:8%;' align='left'>";
//                            tds += msg.d[z].N;
//                            tds += "</td>";
//                            break;
//                        case 5:
//                            tds += "<td style='width:8%;' >";
//                            tds += msg.d[z].M;
//                            tds += "</td>";
//                            break;
                        case 4:
                            tds += "<td style='width:18%;' >";
                            tds += msg.d[z].Name;
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='width:6%;' >";
                            tds += msg.d[z].K;
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='width:10%;' align='center' >";
                            
                            tds += "<a name='btnsubmit' href='#' id='Coursetxt' value='AddStream' class='btn btn-success' onclick='fnclick(" + msg.d[z].StudentCode + ")'>VIEW</a>";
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


    function fnclick(val) {
        debugger;


        window.location = '../OnlineAdmission/StudentVerificationInDetailsReport.aspx?stcode=' + val;
        $('#wait').show();
        //                jAlert("Please click on update button", "Information Message", function () {
        //                  //  $('#rbtexisting').prop("checked", "true");
        //                    $('wait').hide();

        //                });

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
                jAlert('PLEASE SELECT STUDENT', 'Information MESSAGE', function (r) {
                });
            }
            else {
                $.ajax({
                    type: "POST",
                    url: "newpagestudentverificationReport.aspx/addTOSession",
                    data: "{data:'" + email + "',code:'" + scode + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d[0] == "100") {
                            jAlert('PLEASE SELECT VALID EMAIL', 'Information MESSAGE', function (r) {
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


//    function PrintApplication(ID) {
//        debugger;
//        $.ajax({
//            type: "POST",
//            contentType: "application/json; charset=utf-8",
//            data: "{ID:'" + ID + "'}",
//            url: "DownloadApplicationForm.aspx/GetApplicationForm",
//            success: function (msg) {
//                getExcelFile(0, ID);
//            },
//            error: function (msg) {
//                jAlert("Error Occred. Contact Administartor", "Error Message", function (r) {
//                });
//            }
//        });
//    }

//    function getExcelFile(FileId, ID) {
//        var frmWindow = getIFrameWindow(ID);
//        var fileName = frmWindow.document.getElementById("fileId");
//        fileName.value = 0; //encodeURI(FileId);
//        var frm = frmWindow.document.getElementById("frmFile");
//        frm.submit();
//    }
//    function getExcelFile(FileId, DocName, ID) {
//        var frmWindow = getIFrameWindow(ID);
//        var fileName = frmWindow.document.getElementById("fileId");
//        var docName = frmWindow.document.getElementById("docName");
//        var sanketID = frmWindow.document.getElementById("ID");
//        debugger; fileName.value = encodeURI(FileId);
//        docName.value = encodeURI(DocName);

//        var frm = frmWindow.document.getElementById("frmFile");
//        frm.submit();
//    }
//    function getIFrameWindow(ID) {
//        var ifr = document.getElementById("fileFrame");
//        if (!ifr) {
//            createFrame(ID);
//        }
//        var wnd = window.frames["fileFrame"];
//        return wnd;
//    }
//    function createFrame(ID) {
//        var frame = document.createElement("iframe");
//        frame.name = "fileFrame";
//        frame.id = "fileFrame";

//        document.body.appendChild(frame);
//        generateIFrameContent(ID);
//        frame.style.width = "0px";
//        frame.style.height = "0px";
//        frame.style.border = "0px";
//    }
//    function generateIFrameContent(ID) {
//        var frameWindow = window.frames["fileFrame"];
//        var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=OnlineApplicationForm.html'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
//        frameWindow.document.open();
//        frameWindow.document.write(content);
//        frameWindow.document.close();
//    }

</script>

<%--==================================================================HTML============================================================================--%>
   
   <a data-fancybox-type="iframe" id="myfancymail" class="fancybox" style="display: none;" href="../EMAIL/SingleMailWithData.aspx"></a>
   
   <br />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
<%--        Admission Process >> Verification Report</span>--%>
    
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
                  <%-- <option value="0">YYY</option>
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
                    <option value="12">XII</option>--%>
                     <option value="0">YYY</option>
                            <%-- <option value="13">PG</option>--%>
                           <option value="14">NURSERY</option>
                            <option value="15">JR.KG</option>
                            <option value="16">SR.KG </option>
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
                           <%-- <option value="11">XI- SCIENCE</option>
                            <option value="12">XII-SCIENCE</option>
                            <option value="17">XI- COMMERCE</option>
                            <option value="18">XII-COMMERCE</option>--%>
                </select>
            </td>

            <td style="text-align:right; display:none;">Select Stream</td>
            <td style="display:none;">
                <select class="form-control input-sm" id='Select1'">
                    <option value="0">YYY</option>
                    <option value="ARTS">ARTS</option>
                    <option value="COMMERCE">COMMERCE</option>
                    <option value="SCIENCE">SCIENCE</option>
                </select>
            </td>
        </tr>

        <tr>
                <td colspan="4" style="text-align: center;">
                <input type="button" class="btn btn-success btn-sm" id="btnSubmit" value="Submit" onclick="GetStudent();" />
                <input class="btn btn-github" id="btnclear" value="Clear" type="button" onclick="window.location='../OnlineAdmission/DownloadApplicationForm.aspx'" />
                <input class="btn btn-github" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
        </tr>

        </table>

        <table id="autocompleteTable" style="width: 100%;" class="data-table">
        <tr style="font-weight:bold;color:Blue;text-align:center;">
        <td><input style="display:none;" id="checkAll" type="checkbox" onchange="CheckAll();" />Sr. No.</td>
        <td>Date</td>
        <td>Admission No.</td>
        <td>Class</td>
       <%-- <td>Stream</td>
        <td>Course</td>--%>
        <td>Student Name</td>
        <td>Contact No.</td>
        <td>Print</td>
        </tr>
        </table>

           <br/><br/>
           <div id="spcbutton" style="float: left; margin-top: -5px; margin-left: 30px; width: 100%;z-index: 9; display:none;">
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

