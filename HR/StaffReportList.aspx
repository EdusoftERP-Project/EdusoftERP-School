<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="StaffReportList.aspx.cs" Inherits="HR_StaffReportList" %>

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

        debugger;
     //   $("#ddlPost").append("<option value='0'>YYY</option>");
      //  GetPostList();

    });

//    function GetPostList() {
//        $.ajax({
//            type: "POST",
//            data: "{}",
//            url: "StaffReportList.aspx/GetPostList",
//            contentType: "application/json;charset=utf-8",
//            dataType: "json",
//            success: function (msg) {

//                $("#ddlPost").empty();
//                $("#ddlPost").append("<option value='0'>YYY</option>");
//                $.each(JSON.parse(msg.d), function (index, obj) {
//                    $("#ddlPost").append("<option value='" + obj.Id + "'>" + obj.Post + "</option>");
//                });
//            },
//            error: function (msg) {
//                jAlert('Post cannot be added. Try again.', 'Error Message', function (r) {
//                });
//            }
//        });
//    }

    function getstaffdetails() {
        debugger;
        $.ajax({
            type: "POST",
            data: "{post:'" + $("#ddlPost option:selected").text() + "'}",
            url: "StaffReportList.aspx/GetStaffDetailsDeatils",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                if (msg.d.length > 0) {
                    addTableRow('#StaffDataTable', msg);
                }
                else {
                    jAlert('Record Not Found', 'Error Message', function (r) {
                    });
                }
            },
            error: function (msg) {
                jAlert('Something went wrong. Try again.', 'Error Message', function (r) {
                });
            }
        });
    }


    function addTableRow(jQtable, msg) {
        debugger;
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
                            tds += "<td style='width:5%;' align='left'>";
                            tds += msg.d[z].StudentCode;
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:10%;' align='left'>";
                            tds += msg.d[z].Name;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:10%;' align='left'>";
                            tds += msg.d[z].FatherName;
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:20%;' align='left'>";
                            tds += msg.d[z].SurName;
                            tds += "</td>";
                            break;

                        case 4:
                            tds += "<td style='width:20%;' align='left'>";
                            tds += msg.d[z].Subject;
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


    function fndisplay() {
        debugger;
        $.ajax({
            type: "post",
            url: "StaffReportList.aspx/viewfile",

            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                window.open('../Reports/ReportViewer.aspx?filename=StaffReport.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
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


</script>

<input type="hidden" value="Staff" class="pageHead" />
<%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
       HR >> Staff Report List </span>--%>
  <div class="form">
        <table id="table1" class="data-table" style="width: 100%; margin: 0px auto" align="center">


             <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;
                width: 25%;">
                Nature Of Appointment
                <label style="color: Red; font-size: small; vertical-align: middle;">
                    *</label>
            </td>
            <td style="width: 200px;">
                <select id="ddlPost" class="form-control input-sm" style="width: 200px;" ">
                 <option value="0" selected>YYY</option>
                   <option value="1">VISITING FACULTY</option>
                    <option value="2">ADMIN</option>
                    <option value="3">PART TIME FACULTY</option>
                    <option value="4">FULL TIME FACULTY</option>
                </select>
             
            </td>
            <td colspan="2">
            </td>
        </tr>
                    <tr>
                    <td colspan="4" align="center">
                 <input class="btn btn-primary btn-sm" id="btnsubmit" value="SUBMIT" type="button" onclick="getstaffdetails();"/>
                   <input class="btn btn-primary btn-sm" id="btnprint" value="CLEAR" type="button" onclick="window.location='../Visitor/VisitorReport.aspx'" />
             <%--   <input class="btn btn-primary btn-sm" id="btnclear" value="DOWNLOAD" type="button" onclick="fndisplay();"/>--%>

                  <%-- <input class="btn btn-github" id="btndownload" value="DownLoad File" type="button" disabled="disabled" onclick="fnCreateMarksheet();" />--%>
                <asp:Button ID="Button1" class="btn btn-github" runat="server" Text="Download (EXCEL)"  OnClick="Button1_Click" Enabled="true"/>
                   <input class="btn btn-primary btn-sm" id="btnexit" value="EXIT" type="button" onclick="window.location='../Home/HomeDashboard'" />
                   </td>
                   </tr>


                    </table>
                    </div>
                    <br />
                    <div>
                    <table id="StaffDataTable"class="table table-condensed" style="width: 100%;">
    <tr>
        <td style="width:5%">
         Staff Id
        </td>
        <td style="width:10%">
        Name Of Staff
        </td>

        <td style="width:20%">
        Post
        </td>
       <td style="width:20%">
        Nature Of Appointment
        </td>

        <td style="width:20%">
       Biometric Id
        </td>
        
       
     
     </tr>
        </table>
</div>



</asp:Content>

