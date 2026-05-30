<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="Visitor_Report_Mail.aspx.cs" Inherits="Visitor_Visitor_Report_Mail" %>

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
    </style>
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
<script type="text/javascript">
    $(document).ready(function () {
        //        var elementName = $('.pageHead').val();
        //        $('#pageHead').text(elementName).attr("href", "../MENUS/VisitorMenu.aspx");
        //        $('#subHead').text('VISITOR REPORT');

        //        $("#txtdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
        //        $("#txtdateto").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
        //              $('#txtdate')[0].value = fngetDate();
        //        $("#txtdate").click(function () {
        //            return validateDate($("#txtdate")[0].value, "#txtdate");
        //        });
        //        $("#txtdate").blur(function () {

        //            if ($("#txtdate")[0].value != "")
        //                return validateDate($("#txtdate")[0].value, "#txtdate");
        //            else
        //                $("#txtdate").focus();
        //        });
        //        fnImagesave();


        $('#chkselectall3').bind('change', function (e) {
            debugger;
            var cnt = $('input[class="checkbox1"]:checked').length;
            if ($("#chkselectall3").is(':checked')) {
                $('input[class="checkbox1"]').attr("checked", "checked");
            }
            else {
                $('input[class="checkbox1"]').attr("checked", false);
            }
        });

    });


    function fnGetExistingdetails() {
        debugger;
        $.ajax({
            type: "post",
            url: "Visitor_Report_Mail.aspx/GetExistingDetails",
            data: "{group:'" + $('#txtGroup option:selected').text() + "',desiganation:'" + $('#txtDesiganation option:selected').text() + "'}",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                if (msg != "null" && msg != null) {
                    if (msg.d != "null" && msg.d != null) {
                        if (msg.d.length > 0) {
                            deleteRow('table2');
                            addTableRow('#table2', msg);
                            $('#table2').show();
                        } else {
                            jAlert('Record not found.', 'Information Message', function (r) {

                            });
                        }
                    }
                }

            },
            error: function (msg) {
                alert(msg.d);
                $('#table2').hide();
                $('#txtdate').focus();

            }

        });
    }
    function fnChnageCheckbox() {

        $('#countries option').prop('selected', true);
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
        debugger;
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
                    tds = "<tr class='odd' style=background-color:#E5E4E2;>";
                else
                    tds = "<tr class='even' style=backgruond-color:#FFFFFF;>";
                for (var i = 0; i < n; i++) {
                    switch (i) {
                        case 0:
                            tds += "<td style='width:5%;'align='center'>";
                            tds += "<input type='checkbox'  class='checkbox1' name=checkbox" + count + " id='chk_" + count + "' value=''/>";
                            // tds += createcheckBox(count, "_" + count);
                            tds += "</td>";
                            tds += "<td style='width:5%;'align='center'>";
                            tds += count;
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:10%;' align='left'>";
                            tds += msg.d[z].Name;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:10%;' align='left'>";
                            tds += msg.d[z].StartTime;
                            tds += "</td>";
                            break;
//                        case 3:  
//                             tds += "<td style='width:20%;' align='left'>";
//                             tds += msg.d[z].EndTime;  
//                             tds += "</td>";  
                        //                             break;   

                        case 3:
                            tds += "<td style='width:5%;'align='center' >";
                            tds += msg.d[z].SelfMail;
                            // tds += "<input type='hidden' id='hiddenphn_" + count + "' value='" + msg.d[z].FatherMobile + "' enableviewstate='true' />"
                            tds += "<input type='hidden' id='hiddeemail_" + count + "' value='" + msg.d[z].SelfMail + "' enableviewstate='true' />"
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
    function fnclear() {
        $('#txtdate')[0].value = "";
        $('#txtdateto')[0].value = "";
        $('#table2').hide(); ;


    }
    function fndisplay() {
        debugger;
        $.ajax({
            type: "post",
            url: "Visitor_Report_Mail.aspx/viewfile",

            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                window.open('../Reports/ReportViewer.aspx?filename=visitorreport.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
            },
            error: function (msg) {

            }

        });

    }






    function getExcelFile(FileId) {
        var frmWindow = getIFrameWindow();
        var fileName = frmWindow.document.getElementById("fileId");

        fileName.value = 0; //encodeURI(FileId);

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
        var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=studentlist.doc'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
        frameWindow.document.open();
        frameWindow.document.write(content);
        frameWindow.document.close();
    }

    //Group
    function GetGroupName() {
        debugger;
        $.ajax({
            type: "POST",
            data: "{}",
            url: "Visitor_Report_Mail.aspx/GetExistingGroupDetails",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                $('#txtGroup').empty();
                $('#txtGroup').append("<option value='0'>YYY</option>")
                $.each(JSON.parse(msg.d), function (index, obj) {
                    $('#txtGroup').append("<option value='" + obj.VisitorCode + "'> " + obj.GroupName + "</option>");
                });
            },
            error: function (msg) {
                jAlert('Group Cannot Be Added', 'Error Message', function (r) {

                });
            }
        });
    }



    //Group
    function GetDesiganationName() {
        debugger;
        $.ajax({
            type: "POST",
            data: "{}",
            url: "Visitor_Report_Mail.aspx/GetExistingDesiganationDetails",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                $('#txtDesiganation').empty();
                $('#txtDesiganation').append("<option value='0'>YYY</option>")
                $.each(JSON.parse(msg.d), function (index, obj) {
                    $('#txtDesiganation').append("<option value='" + obj.DCode + "'> " + obj.Desiganation + "</option>");
                });
            },
            error: function (msg) {
                jAlert('Group Cannot Be Added', 'Error Message', function (r) {

                });
            }
        });
    }
    GetGroupName();
    GetDesiganationName();
    function fnGetMailPage() {
        debugger;
        myfunction($("#myfancymail"));
    }
    function myfunction(me) {
        debugger;
        $(me).fancybox({
            'autoScale': false,
            'width': '800',
            'height': '800',
            'transitionIn': 'elastic',
            'transitionOut': 'elastic',
            'speedIn': 500,
            'speedOut': 300,
            'autoDimensions': true,
            'centerOnScroll': true // remove the trailing comma!!
        }).click();
    }
    function addemail(tableID, isCheck) {
        debugger;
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
                    }
                }

            }
            email = LTrim(RTrim(email));
            //  if (email != "" || email != "0")
            if (email == "" || email == "0") {
                jAlert('NO VALID EMAIL FOUND !!', 'ERROR MESSAGE', function (r) {
                });
            }
            else {
                $.ajax({
                    type: "POST",
                    url: "Visitor_Report_Mail.aspx/addTOSession",
                    data: "{data:'" + email + "'}", //"{batchid:'" + $('#hiddenBatchID')[0].value + "',semester:'" + $('#ddlsemester option:selected').val() + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        if (msg.d[0] == "100") {
                            jAlert('PLEASE SELECT VALID EMAIL', 'ERROR MESSAGE', function (r) {
                            });
                        }
                        else
                        // fnGetMailPage()
                            window.open("../EMAIL/Send_MAIL.aspx");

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

 <a data-fancybox-type="iframe" id="myfancymail" class="fancybox" style="display: none;"
        href="../SMS/SMS_EMAIL/Single_MAIL.aspx"></a><a data-fancybox-type="iframe" id="myfancy"
            class="fancybox" style="display: none;" href="../SMS/SMS_EMAIL/Single_SMS.aspx">
    </a>
<input type="hidden" value="VISITOR" class="pageHead" />
<%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Visitor >> Visitor Reports</span>--%>
  <div class="form">
        <table id="table1" class="data-table" style="width: 100%; margin: 0px auto" align="center">
<%--           <tr>
<td class="" align="right" style="width: 40%;">
 Date
</td>
<td align="left" style="width: 354px">
<input id="txtdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm inputText" placeholder="dd/mm/yyyy" 
                        style="width: 133px" />
</td>
</tr>
<tr>

<td class="" align="right" style="width: 32%;">
TO
</td>
<td align="left">
<input id="txtdateto" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm inputText"  placeholder="dd/mm/yyyy" 
                        style="width: 133px" />
</td>
</tr>--%>

                <tr>
                <td class="" align="right" style="width: 32%;">Group
                </td>
                   <td align="left">
                    <select class="form-control input-sm" id="txtGroup" style="width: 133px" >
                    <option value="0" selected>YYY</option>
                </select>
                </td>
                </tr>
                    <tr>
                    <td class="" align="right" style="width: 32%;">Desiganation
                </td>
                   <td align="left">
                    <select class="form-control input-sm" id="txtDesiganation" style="width: 133px">
                    <option value="0" selected>YYY</option>
                </select>
                </td>
                </tr>
                    <tr>
                    <td colspan="4" align="center">
                   <input class="btn btn-primary btn-sm" id="btnsubmit" value="SUBMIT" type="button" onclick="fnGetExistingdetails();"/>
                   <input class="btn btn-primary btn-sm" id="btnprint" value="CLEAR" type="button" onclick="window.location='../Visitor/VisitorReport.aspx'" />
                <%--<input class="btn btn-primary btn-sm" id="btnclear" value="DOWNLOAD" type="button" onclick="fndisplay();"/>--%>

                  <%-- <input class="btn btn-github" id="btndownload" value="DownLoad File" type="button" disabled="disabled" onclick="fnCreateMarksheet();" />--%>
                <asp:Button ID="Button1" class="btn btn-github" runat="server" Text="Download (EXCEL)"  OnClick="Button1_Click" Enabled="true"/>
                   <input class="btn btn-primary btn-sm" id="btnexit" value="EXIT" type="button" onclick="window.location='../Home/HomeDashboard'" />
                   </td>
                   </tr>


                    </table>
                    </div>
                    <br />
                    <div>
                    <table id="table2" class="data-table" style="width: 100%; display: none;">
    <tr>
     
       <td style="width: 5%;">
        <input id="chkselectall3" type="checkbox" />
      </td>
        <td style="width:5%">
           Sr.No.
        </td>
        <td style="width:10%">
        Name
        </td>
        <td style="width:20%">
         Mobile No.
        </td>
       <td style="width:20%">
        Email
        </td>
       
     
     </tr>
        </table>
</div>
 <div>
        <table style="width: 100%;">
            <tr>
              <%--  <td align="right" style="width: 40%;">
                    <input class="btn btn-github" style="display: none;" id="btnaddmobile" value="SEND SMS"
                        type="button" onclick="addmobile('autocompleteTable',1);" />&nbsp;
                </td>--%>
                <td>
                    <input class="btn btn-github" style="display: none;" id="btnaddemail" value="SEND E-MAIL"
                        type="button" onclick="addemail('table2',1);" />
                </td>
            </tr>
        </table>
    </div>




</asp:Content>

