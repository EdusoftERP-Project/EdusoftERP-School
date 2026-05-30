<%@ Page Title="" Language="C#" MasterPageFile="~/ParentsLogin/Student.master" AutoEventWireup="true"
    CodeFile="Personaldetailsnew.aspx.cs" Inherits="ParentsLogin_Personaldetailsnew" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    </asp:Content>
    <asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
        <link href="../bower_components/bootstrap/dist/css/bootstrap.min.css" rel="stylesheet" type="text/css" />
        <script src="../bower_components/jquery/jquery.min.js" type="text/javascript"></script>
        <script src="../bower_components/bootstrap/dist/js/bootstrap.min.js" type="text/javascript"></script>
        <script src="../bower_components/bootstrap/dist/js/bootstrap.js" type="text/javascript"></script>
        <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
        <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
        <script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
        <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css" />
        <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
        <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
        <script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
        <script type="text/javascript" language="javascript">
            $(document).ready(function () {
                getPersonalDetail();
                $("#outerDiv").hide();
                $("#outerDiv").click(function () {
                    $("#outerDiv").hide();
                });
                $("#img1").click(function () {
                    debugger;
                    $("#outerDiv").show();
                    $("#InnerImageDiv").css('background-image', 'url("' + $("#img1").attr("src") + '")');
                    $("#InnerImageDiv").css({ "width": "250px", "height": "250px" });
                    $("#InnerImageDiv").css("background-repeat", "no-repeat");
                    $("#InnerImageDiv").show();
                    $("#InnerImageDiv").css("background-size", "100%");
                });
            });
            function getPersonalDetail() {
                $.ajax({
                    type: "POST",
                    url: "Personaldetailsnew.aspx/PersonalDetails",
                    data: "{}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        //                    if (msg != null) {
                        //                        if (msg.d != "null") {
                        //                            if (msg.d.length > 0) {
                        //                                $('#acadmic').hide();
                        //                                $('#hdstudentcode')[0].value = msg.d[0].StudentCode;
                        //                                $('#STD')[0].innerHTML = msg.d[0].strClass;
                        //                                $('#roll')[0].innerHTML = msg.d[0].RollNumber;
                        //                                $('#grno')[0].innerHTML = msg.d[0].GRNumber;
                        //                                $('#form')[0].innerHTML = msg.d[0].FormNumber;
                        //                                $('#name')[0].innerHTML = msg.d[0].Name;
                        //                                $('#tdselfmobile')[0].innerHTML = msg.d[0].SelfMobile;
                        //                                $('#tdfathername')[0].innerHTML = msg.d[0].FatherName;
                        //                                $('#tdfathermobile')[0].innerHTML = msg.d[0].FatherMobile;
                        //                                $('#mother')[0].innerHTML = msg.d[0].MotherName;
                        //                                $('#tdmothermobile')[0].innerHTML = msg.d[0].MotherMobile;
                        //                                //$('#MotherName')[0].innerHTML = msg.d[0].MotherName;
                        //                                $('#ResAddress')[0].innerHTML = msg.d[0].LocalAddress;
                        //                                $('#PerAddress')[0].innerHTML = msg.d[0].Address;
                        //                                $('#gender')[0].innerHTML = msg.d[0].Gender;
                        //                                $('#BD')[0].innerHTML = msg.d[0].BirthDate;
                        //                                $('#BP')[0].innerHTML = msg.d[0].BirthPlace;
                        //                                //$('#Addr')[0].innerHTML = msg.d[0].Address;
                        //                                $('#tdyear')[0].innerHTML = msg.d[0].Acadmicyear;
                        //                                $('#tdcaste')[0].innerHTML = msg.d[0].Caste;
                        //                                $('#tdsubcaste')[0].innerHTML = msg.d[0].SubCaste;
                        //                                $('#height')[0].innerHTML = msg.d[0].Height;
                        //                                $('#weight')[0].innerHTML = msg.d[0].Weight;
                        //                                $('#MT')[0].innerHTML = msg.d[0].MotherTongue;
                        //                                $('#aadhar')[0].innerHTML = msg.d[0].Remark1;

                        //                                $('#Email')[0].innerHTML = msg.d[0].Email;
                        //                                $('#Blood')[0].innerHTML = msg.d[0].BloodGroup;
                        //                                $('#code')[0].innerHTML = msg.d[0].StudentCode;
                        //                                $('#date')[0].innerHTML = msg.d[0].Date;
                        //                                $('#btnDownload').prop('disabled', null);
                        //                                $('#btnDownload').focus();
                        //                                document.body.style.cursor = "default";
                        //                            }
                        //                            else {
                        //                                $('#personal').hide();
                        //                                $('#Message').show();
                        //                                $('#Message')[0].innerHTML = "Record not found.";
                        //                                $('#btnDownload').attr('disabled', 'disabled');
                        //                                $('#btnDownload').hide();
                        //                                document.body.style.cursor = "default";
                        //                            }
                        //                        }
                        //                        else {
                        //                            $('#personal').hide();
                        //                            $('#Message')[0].innerHTML = "Record not found.";
                        //                            $('#Message').show();

                        //                            $('#btnDownload').attr('disabled', 'disabled');
                        //                            $('#btnDownload').hide();
                        //                            document.body.style.cursor = "default";
                        //                        }
                        //                    }
                        //                    else {
                        //                        $('#personal').hide();
                        //                        $('#Message').show();
                        //                        $('#Message')[0].innerHTML = "Record not found.";
                        //                        $('#btnDownload').attr('disabled', 'disabled');
                        //                        $('#btnDownload').hide();
                        //                        document.body.style.cursor = "default";
                        //                    }
                        if (msg != null) {
                            if (msg.d != "null") {
                                if (msg.d.length > 0) {
                                    $('#acadmic').hide();
                                    $('#hdstudentcode')[0].value = msg.d[0].StudentCode;
                                    $('#STD')[0].innerHTML = msg.d[0].strClass;
                                    $('#roll')[0].innerHTML = msg.d[0].RollNumber;
                                    $('#grno')[0].innerHTML = msg.d[0].GRNumber;
                                    $('#form')[0].innerHTML = msg.d[0].FormNumber;
                                    $('#name')[0].innerHTML = msg.d[0].Name;
                                    $('#date')[0].innerHTML = msg.d[0].Date;
                                    $('#tdStudentSurname')[0].innerHTML = msg.d[0].SurName;

                                    $('#tdselfmobile')[0].innerHTML = msg.d[0].SelfMobile;
                                    $('#tdfathername')[0].innerHTML = msg.d[0].FatherName;
                                    $('#tdfathermobile')[0].innerHTML = msg.d[0].FatherMobile;
                                    $('#mother')[0].innerHTML = msg.d[0].MotherName;
                                    $('#tdmothermobile')[0].innerHTML = msg.d[0].MotherMobile;
                                    //$('#MotherName')[0].innerHTML = msg.d[0].MotherName;
                                    $('#ResAddress')[0].innerHTML = msg.d[0].LocalAddress;
                                    $('#PerAddress')[0].innerHTML = msg.d[0].Address;
                                    $('#gender')[0].innerHTML = msg.d[0].Gender;
                                    $('#BD')[0].innerHTML = msg.d[0].BirthDate;
                                    $('#BP')[0].innerHTML = msg.d[0].BirthPlace;
                                    //$('#ResAddress')[0].innerHTML = msg.d[0].Address;
                                    $('#tdyear')[0].innerHTML = msg.d[0].Acadmicyear;
                                    $('#tdcaste')[0].innerHTML = msg.d[0].Caste;
                                    $('#tdsubcaste')[0].innerHTML = msg.d[0].SubCaste;
                                    $('#height')[0].innerHTML = msg.d[0].Height;
                                    $('#weight')[0].innerHTML = msg.d[0].Weight;
                                    $('#MT')[0].innerHTML = msg.d[0].MotherTongue;
                                    $('#aadhar')[0].innerHTML = msg.d[0].Remark1;

                                    $('#Email')[0].innerHTML = msg.d[0].Email;
                                    $('#Blood')[0].innerHTML = msg.d[0].BloodGroup;
                                    $('#code')[0].innerHTML = msg.d[0].StudentCode;
                                    $('#date')[0].innerHTML = msg.d[0].Date;
                                    debugger;
                                    $('#saralid')[0].innerHTML = msg.d[0].Uid;
                                    $('#religion')[0].innerHTML = msg.d[0].HandicapId;
                                    $('#userida')[0].innerHTML = msg.d[0].StudentCode;
                                    $('#passd')[0].innerHTML = msg.d[0].LeaveReason;

                                    $('#btnDownload').prop('disabled', null);
                                    $('#btnDownload').focus();
                                    document.body.style.cursor = "default";

                                    if (msg.d[0].Imagepath !== "" && msg.d[0].Imagepath != null && msg.d[0].Imagepath != "NULL") {
                                        $('#img1')[0].src = msg.d[0].Imagepath;
                                    }

                                    //                                if (msg.d[0].AC != "" && msg.d[0].AC != null && msg.d[0].AC != "NULL") {
                                    //                                    $('#img2')[0].src = msg.d[0].AC;
                                    //                                }

                                    //                                if (msg.d[0].Author != "" && msg.d[0].Author != null && msg.d[0].Author != "NULL") {
                                    //                                    $('#img3')[0].src = msg.d[0].Author;
                                    //                                }

                                    //                                if (msg.d[0].ATD != "" && msg.d[0].ATD != null && msg.d[0].ATD != "NULL") {
                                    //                                    $('#img4')[0].src = msg.d[0].ATD;
                                    //                                }

                                    //                                if (msg.d[0].ISBN !== "" && msg.d[0].ISBN != null && msg.d[0].ISBN != "NULL") {
                                    //                                    $('#img5')[0].src = msg.d[0].ISBN;
                                    //                                }
                                    //                                if (msg.d[0].institute !== "" && msg.d[0].institute != null && msg.d[0].institute != "NULL") {
                                    //                                    $('#img6')[0].src = msg.d[0].institute;
                                    //                                }
                                    //                                if (msg.d[0].institute !== "" && msg.d[0].institute != null && msg.d[0].institute != "NULL") {
                                    //                                    $('#img7')[0].src = msg.d[0].EmailAddress;
                                    //                                }
                                    //                                if (msg.d[0].institute !== "" && msg.d[0].institute != null && msg.d[0].institute != "NULL") {
                                    //                                    $('#img8')[0].src = msg.d[0]._StuAddress;
                                    //                                }

                                }
                                else {
                                    $('#personal').hide();
                                    $('#Message').show();
                                    $('#Message')[0].innerHTML = "Record not found.";
                                    $('#btnDownload').attr('disabled', 'disabled');
                                    $('#btnDownload').hide();
                                    document.body.style.cursor = "default";
                                }
                            }
                            else {
                                $('#personal').hide();
                                $('#Message')[0].innerHTML = "Record not found.";
                                $('#Message').show();

                                $('#btnDownload').attr('disabled', 'disabled');
                                $('#btnDownload').hide();
                                document.body.style.cursor = "default";
                            }
                        }
                        else {
                            $('#personal').hide();
                            $('#Message').show();
                            $('#Message')[0].innerHTML = "Record not found.";
                            $('#btnDownload').attr('disabled', 'disabled');
                            $('#btnDownload').hide();
                            document.body.style.cursor = "default";
                        }
                    },
                    error: function () {
                        $('#personal').hide();
                        $('#Message').show();

                        $('#btnDownload').hide();
                        $('#btnDownload').attr('disabled', 'disabled');

                        document.body.style.cursor = "default";
                    }
                });
            }
            function fnPersonalDetailOfStudent() {
                debugger;
                var id = $(".inactive").attr('href');
                if (id == "#fee") {
                    document.body.style.cursor = "wait";
                    $.ajax
                        ({
                            type: "POST",
                            url: "Personaldetailsnew.aspx/CreateStudentdeatilsinHtml",
                            data: "{}",
                            contentType: "application/json;charset=utf-8",
                            dataType: "json",
                            success: function () {
                                debugger;
                                Type = 1;
                                getExcelFilep(0);
                            },
                            error: function (msg) {
                                jAlert('Error while creating file.', 'Error Message', function (r) {
                                    $('#btnsubmit').focus();
                                });
                                document.body.style.cursor = "default";
                                $('#btndownload').attr('disabled', 'disabled');
                            }
                        });
                    //                window.open("PersonalDetailsCrystalReportViewer.aspx");
                }
                else {
                    $("#btnDownloadServer").click();
                }
            }

            function addTableRow2(jQtable, msg) {
                var table = document.getElementById(jQtable.replace('#', ''));
                jQtable = $(jQtable);

                for (var z = 0; z < msg.d.length; z++) {
                    var count = table.rows.length;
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
                                case 0:
                                    tds += "<td style='width:5%;'align='center' class='Label'>";
                                    tds += count;
                                    tds += "</td>";
                                    break;
                                case 1:
                                    tds += "<td style='width:10%;'align='left' class='Label'>";
                                    tds += msg.d[z].strClass;
                                    tds += "</td>";
                                    break;
                                case 2:
                                    tds += "<td style='width:5%;'align='center' class='Label'>";
                                    tds += msg.d[z].GRNumber;
                                    tds += "</td>";
                                    break;
                                case 3:
                                    tds += "<td style='width:5%;' class='Label'>";
                                    tds += msg.d[z].StudentCode;
                                    tds += "</td>";
                                    break;
                                case 4:
                                    tds += "<td style='width:25%;'align='left' class='Label'>";
                                    tds += msg.d[z].Name;
                                    tds += "</td>";
                                    break;
                                case 5:
                                    tds += "<td style='width:5%;'align='center' class='Label'>";
                                    tds += msg.d[z].PaidFee;
                                    tds += "</td>";
                                    break;
                                case 7:
                                    tds += "<td style='width:5%;'align='left' class='Label'>";
                                    tds += msg.d[z].Date;
                                    tds += "</td>";
                                    break;
                                case 8:
                                    tds += "<td style='width:5%;'align='left' class='Label'>";
                                    tds += msg.d[z].ReceiptNo;
                                    tds += "</td>";
                                    break;
                                case 9:
                                    tds += "<td style='width:5%;'align='center' class='Label'>";
                                    tds += msg.d[z].Remarks;
                                    tds += "</td>";
                                    break;
                                case 10:
                                    tds += "<td style='width:10%;'align='left' style='color:navy;' class='Label'>";
                                    tds += msg.d[z].Remark1;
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
                var count = msg.d.length - 1;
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
                            case 5:
                                tds += "<td colspan='5' style='font-weight:bold; font-family:verdana;font-size:14px; text-align:center;'>TOTAL FEES</td>";
                                break;
                            case 6:
                                tds += "<td style='width:2%; font-family:verdana; font-size:14px;'align='center' ><strong>";
                                tds += msg.d[count].TotalFee;
                                //tds += msg.d[msg.d.length-1].GrandTermI;
                                tds += "</strong></td>";
                                break;
                            //                    case 7:              
                            //                        tds += "<td style='width:2%;'align='center' >";              
                            //                        tds += totpendingbal;              
                            //                        //tds += msg.d[msg.d.length-1].GrandTermI;              
                            //                        tds += "</td>";              
                            //                        break;              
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

            function fnDownloadDetails() {
                debugger;
                document.body.style.cursor = "wait";
                $.ajax
                    ({
                        type: "POST",
                        url: "StudentDetails.aspx/CreateStudentListinHtml",
                        data: "{}",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function () {
                            debugger;
                            Type = 2;
                            getExcelFile(0);
                        },
                        error: function (msg) {
                            jAlert('Error while creating file.', 'Error Message', function (r) {
                                $('#btnsubmit').focus();
                            });
                            document.body.style.cursor = "default";
                            $('#btndownload').attr('disabled', 'disabled');
                        }
                    });
            }
            function fnPersonalDetailOfStudent() {
                debugger;
                var id = $(".inactive").attr('href');
                document.body.style.cursor = "wait";
                $.ajax({
                    type: "POST",
                    url: "StudentDetails.aspx/CreateStudentdeatilsinHtml",
                    data: "{}",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function () {
                        Type = 1;
                        getExcelFilep(0);
                    },
                    error: function (msg) {
                        jAlert('Error while creating file.', 'Error Message', function (r) {
                            $('#btnsubmit').focus();
                        });
                        document.body.style.cursor = "default";
                        $('#btndownload').attr('disabled', 'disabled');
                    }
                });                //                window.open("PersonalDetailsCrystalReportViewer.aspx");


            }

            function getExcelFilep(FileId) {
                debugger;
                var frmWindow = getIFrameWindow();
                var fileName = frmWindow.document.getElementById("fileId1");
                fileName.value = 0;
                var frm = frmWindow.document.getElementById("frmFile1");
                frm.submit();
            }
            function getExcelFilep(FileId, DocName) {
                debugger;
                var frmWindow = getIFrameWindow();
                var fileName = frmWindow.document.getElementById("fileId1");
                var docName = frmWindow.document.getElementById("docName1");

                fileName.value = encodeURI(FileId);
                docName.value = encodeURI(DocName);
                var frm = frmWindow.document.getElementById("frmFile1");
                frm.submit();
            }


            function getExcelFile(FileId) {
                debugger;
                var frmWindow = getIFrameWindow();
                var fileName = frmWindow.document.getElementById("fileId");
                fileName.value = 0;
                var frm = frmWindow.document.getElementById("frmFile");
                frm.submit();
            }
            function getExcelFile(FileId, DocName) {
                debugger;
                var frmWindow = getIFrameWindow();
                var fileName = frmWindow.document.getElementById("fileId");
                var docName = frmWindow.document.getElementById("docName");

                fileName.value = encodeURI(FileId);
                docName.value = encodeURI(DocName);
                var frm = frmWindow.document.getElementById("frmFile");
                frm.submit();
            }


            function getIFrameWindow() {
                debugger;
                var ifr = document.getElementById("fileFrame");
                ifr = "";
                if (!ifr) {
                    createFrame();
                }
                var wnd = window.frames["fileFrame"];
                return wnd;
            }
            function createFrame() {
                debugger;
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
                debugger;
                var frameWindow = window.frames["fileFrame"];
                var content = "";
                if (Type == "2")
                    content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=StudentRecordDetails.html'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
                else if (Type == "1")
                    content = "<form id='frmFile1' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=StudentPersonalDetails.html'><input type='text' id='fileId1' name='fileId1' /><input type='text' id='docName1' name='docName1' /></form>";
                frameWindow.document.open();
                frameWindow.document.write(content);
                frameWindow.document.close();
            }
        </script>
        <style>
            .assessment-wrapper {
                padding: 24px;
                max-width: 1400px;
                margin: 0 auto;
                font-family: 'Inter', sans-serif;
            }

            .profile-layout {
                display: flex;
                gap: 30px;
                align-items: flex-start;
                flex-wrap: wrap;
                position: relative;
            }

            .table-section {
                flex: 1;
                min-width: 700px;
            }

            .photo-section-side {
                width: 300px;
                flex-shrink: 0;
            }

            .assessment-card {
                background: #fff;
                border-radius: 16px;
                box-shadow: 0 10px 30px rgba(0, 0, 0, 0.05);
                border: 1px solid #edf2f7;
                overflow: hidden;
            }

            .data-table {
                width: 100%;
                border-collapse: collapse;
                background: #fff;
            }

            .data-table td {
                padding: 16px 20px;
                border-bottom: 1px dashed #edf2f7;
                color: #4a5568;
                font-size: 14px;
                border-right: 1px dashed #edf2f7;
            }

            .data-table tr:last-child td {
                border-bottom: none;
            }

            .data-table td:last-child {
                border-right: none;
            }

            .data-table td.Label:nth-child(odd) {
                background: #f8fafc;
                color: #1e293b;
                font-weight: 700;
            }

            .data-table td.Label:nth-child(even),
            .value-text {
                background: #fff;
                color: #334155 !important;
                font-weight: 600;
                text-transform: capitalize;
            }

            .data-table td.Label:nth-child(odd) b {
                display: flex;
                align-items: center;
                justify-content: flex-end;
                gap: 8px;
            }

            .data-table td.Label:nth-child(odd) b i {
                color: #2979FF;
                font-size: 14px;
                opacity: 0.8;
            }

            .data-table td.Label:nth-child(even),
            .value-text {
                background: #fff;
                color: #334155 !important;
                font-weight: 600;
                text-transform: capitalize;
            }

            .data-table tr:hover td.Label:nth-child(even) {
                background: #f1f5f9;
            }

            .data-table .header {
                background: #1d4ed8 !important;
                /* Flat modern blue matching screenshot */
                color: #fff !important;
                padding: 18px;
                font-size: 18px;
                letter-spacing: 1.5px;
                text-transform: uppercase;
                border-bottom: none;
            }

            /* Image viewer styles */
            .photo-card {
                background: linear-gradient(135deg, #ffffff 0%, #f4f7fb 100%);
                border-radius: 20px;
                padding: 60px 19px;
                box-shadow: 0 10px 40px rgba(0, 0, 0, 0.08);
                border: 1px solid #e1e8f0;
                text-align: center;
                width: 100%;
                transition: transform 0.3s ease;
                margin-top: 10px;
                /* Slight offset from top aligns with header nicely */
            }

            .photo-card:hover {
                transform: translateY(-5px);
                box-shadow: 0 10px 25px rgba(0, 0, 0, 0.1);
            }

            .photo-card h4 {
                margin: 0 0 15px 0;
                font-size: 16px;
                color: #1e293b;
                font-weight: 800;
                text-transform: uppercase;
                letter-spacing: 1px;
                display: flex;
                align-items: center;
                justify-content: center;
                gap: 8px;
            }

            .photo-card h4 i {
                color: #2979FF;
            }

            #img1 {
                width: 150px !important;
                height: 150px !important;
                border-radius: 50%;
                box-shadow: 0 8px 25px rgba(41, 121, 255, 0.2);
                object-fit: cover;
                border: 4px solid #fff !important;
                cursor: pointer;
                transition: all 0.3s cubic-bezier(0.4, 0, 0.2, 1);
            }

            #img1:hover {
                transform: scale(1.08) rotate(3deg);
                border-color: #2979FF !important;
            }

            .header-title-page {
                font-size: 1.8rem;
                color: #1a1a1a;
                font-weight: 800;
                margin-bottom: 25px;
                display: flex;
                align-items: center;
                gap: 12px;
                border-bottom: 2px solid #edf2f7;
                padding-bottom: 15px;
            }

            .header-title-page i {
                color: #2979FF;
            }

            /* Modernized Modal */
            #outerDiv {
                position: fixed !important;
                top: 0 !important;
                left: 0 !important;
                width: 100vw !important;
                height: 100vh !important;
                background: rgba(15, 23, 42, 0.75) !important;
                backdrop-filter: blur(8px);
                z-index: 9999;
                display: flex;
                align-items: center;
                justify-content: center;
                animation: fadeInModal 0.3s ease;
            }

            @keyframes fadeInModal {
                from {
                    opacity: 0;
                }

                to {
                    opacity: 1;
                }
            }

            #InnerImageDiv {
                width: 350px !important;
                height: 350px !important;
                position: relative !important;
                top: 0 !important;
                margin: 0 !important;
                border: 8px solid #fff !important;
                border-radius: 24px;
                box-shadow: 0 20px 50px rgba(0, 0, 0, 0.3);
                background-color: #fff;
                transform: scale(0.9);
                animation: popModal 0.4s cubic-bezier(0.175, 0.885, 0.32, 1.275) forwards;
            }

            @keyframes popModal {
                to {
                    transform: scale(1);
                }
            }
        </style>
        <input type="hidden" id="hiddenreceipt" runat="server" />
        <input type="hidden" id="hiddenyear" runat="server" />
        <input id="hdreceipt" type="hidden" />
        <input id="hdyear" type="hidden" />
        <input id="hdstudentcode" type="hidden" />
        <%-- <div class="app-body" id="divdetails">
            <center>
                <div id="personal" class="tab-section">
                    <table id="Table1" class="data-table" style="width: 100%;">
                        <tr>
                            <td align="center" colspan="4" style="height: 5px;" class="header" id="personaldetail">
                                PERSONAL DETAILS
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 10%;" align="right" class="Label">
                                Student Code:
                            </td>
                            <td style="width: 20%; text-transform: capitalize" id="code" align="left" class="Label">
                            </td>
                            <td style="width: 10%;" align="right" class="Label">
                                Admission Date:
                            </td>
                            <td style="width: 20%;" id="date" align="left" class="Label">
                            </td>
                        </tr>
                        <tr align="center">
                            <td style="width: 10%;" align="right" class="Label">
                                STD:
                            </td>
                            <td style="width: 20%;" id="STD" align="left" class="Label">
                            </td>
                            <td style="width: 10%;" align="right" class="Label">
                                Roll Number:
                            </td>
                            <td style="width: 20%;" id="roll" align="left" class="Label">
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 10%;" align="right" class="Label">
                                Gr No:
                            </td>
                            <td style="width: 20%;" id="grno" align="left" class="Label">
                            </td>
                            <td style="width: 10%;" align="right" class="Label">
                                Form Number:
                            </td>
                            <td style="width: 20%;" id="form" align="left" class="Label">
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 10%;" align="right" class="Label">
                                Student Name:
                            </td>
                            <td style="width: 20%; text-transform: capitalize" id="name" align="left" class="Label">
                            </td>
                            <td style="width: 10%;" align="right" class="Label">
                                Self Mobile Number:
                            </td>
                            <td style="width: 20%;" id="tdselfmobile" align="left" class="Label">
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 10%;" align="right" class="Label">
                                Father's Name:
                            </td>
                            <td style="width: 20%;" id="tdfathername" align="left" class="Label">
                            </td>
                            <td style="width: 10%;" align="right" class="Label">
                                Father Mobile Number:
                            </td>
                            <td style="width: 20%;" id="tdfathermobile" align="left" class="Label">
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 10%;" align="right" class="Label">
                                Mother Name:
                            </td>
                            <td style="width: 20%;" id="mother" align="left" class="Label">
                            </td>
                            <td style="width: 10%;" align="right" class="Label">
                                Mother Mobile Number:
                            </td>
                            <td style="width: 20%;" id="tdmothermobile" align="left" class="Label">
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 10%;" align="right" class="Label">
                                Residential Address:
                            </td>
                            <td style="width: 20%;" id="ResAddress" align="left" class="Label">
                            </td>
                            <td style="width: 10%;" align="right" class="Label">
                                Permanent Address:
                            </td>
                            <td style="width: 20%;" id="PerAddress" align="left" class="Label">
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 10%;" align="right" class="Label">
                                Gender:
                            </td>
                            <td style="width: 20%;" id="gender" align="left" class="Label">
                            </td>
                            <td style="width: 10%;" align="right" class="Label">
                                Birth Date:
                            </td>
                            <td style="width: 20%;" id="BD" align="left" class="Label">
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 10%;" align="right" class="Label">
                                Birth Place:
                            </td>
                            <td style="width: 20%;" id="BP" align="left" class="Label">
                            </td>
                            <td style="width: 10%;" align="right" class="Label">
                                Acadmic year:
                            </td>
                            <td style="width: 20%;" id="tdyear" align="left" class="Label">
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 10%;" align="right" class="Label">
                                Caste:
                            </td>
                            <td style="width: 20%;" id="tdcaste" align="left" class="Label">
                            </td>
                            <td style="width: 10%;" align="right" class="Label">
                                Sub Caste:
                            </td>
                            <td style="width: 20%;" id="tdsubcaste" align="left" class="Label">
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 10%;" align="right" class="Label">
                                Height:
                            </td>
                            <td style="width: 20%;" id="height" align="left" class="Label">
                            </td>
                            <td style="width: 10%;" align="right" class="Label">
                                Weight:
                            </td>
                            <td style="width: 20%;" id="weight" align="left" class="Label">
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 10%;" align="right" class="Label">
                                Mother Tongue:
                            </td>
                            <td style="width: 20%;" id="MT" align="left" class="Label">
                            </td>
                            <td style="width: 10%;" align="right" class="Label">
                                Aadhaar Card:
                            </td>
                            <td style="width: 20%;" id="aadhar" align="left" class="Label">
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 10%;" align="right" class="Label">
                                Email ID:
                            </td>
                            <td style="width: 20%;" id="Email" align="left" class="Label">
                            </td>
                            <td style="width: 10%;" align="right" class="Label">
                                Blood Group:
                            </td>
                            <td style="width: 20%;" id="Blood" align="left" class="Label">
                            </td>
                        </tr>
                    </table>
                </div>
            </center>
            </div>--%>
            <div class="assessment-wrapper" id="divdetails">
                <div class="header-title-page"><i class="fa-solid fa-address-card"></i> Student Profile Overview</div>

                <div class="profile-layout">
                    <div class="table-section">
                        <div class="assessment-card">
                            <div id="personal" class="tab-section">
                                <table id="Table1" class="data-table" style="width: 100%;">
                                    <tr>
                                        <td align="center" colspan="6" style="text-align:center;" class="header"
                                            id="personaldetail">
                                            <b><i class="fa-solid fa-graduation-cap"></i> PROFILE DETAILS</b>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="right" class="Label">
                                            <b><i class="fa-solid fa-fingerprint"></i> Student Code :</b>
                                        </td>
                                        <td id="code" align="left" class="Label value-text">
                                        </td>
                                        <td align="right" class="Label">
                                            <b><i class="fa-solid fa-hashtag"></i> Roll Number:</b>
                                        </td>
                                        <td id="roll" align="left" class="Label value-text">
                                        </td>
                                        <td style="display:none;" align="right" class="Label">
                                            <b><i class="fa-regular fa-calendar-check"></i> Admission Date:</b>
                                        </td>
                                        <td style="display:none;" id="date" align="left" class="Label value-text">
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="right" class="Label">
                                            <b><i class="fa-solid fa-chalkboard-user"></i> Standard:</b>
                                        </td>
                                        <td id="STD" align="left" class="Label value-text">
                                        </td>
                                    </tr>
                                    <tr style="display:none;">
                                        <td align="right" class="Label">
                                            <b><i class="fa-solid fa-id-badge"></i> Gr No:</b>
                                        </td>
                                        <td id="grno" align="left" class="Label value-text">
                                        </td>
                                        <td align="right" class="Label">
                                            <b><i class="fa-solid fa-file-lines"></i> Form Number:</b>
                                        </td>
                                        <td id="form" align="left" class="Label value-text">
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="right" class="Label">
                                            <b><i class="fa-solid fa-user"></i> Student Name:</b>
                                        </td>
                                        <td id="name" align="left" class="Label value-text">
                                        </td>
                                        <td style="display:none;" align="right" class="Label">
                                            <b><i class="fa-solid fa-mobile-screen"></i> Self Mobile Number:</b>
                                        </td>
                                        <td style="display:none;" id="tdselfmobile" align="left"
                                            class="Label value-text">
                                        </td>
                                        <td align="right" class="Label">
                                            <b><i class="fa-regular fa-id-card"></i> Student Surname:</b>
                                        </td>
                                        <td id="tdStudentSurname" align="left" class="Label value-text">
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="right" class="Label">
                                            <b><i class="fa-solid fa-user-tie"></i> Father's Name:</b>
                                        </td>
                                        <td id="tdfathername" align="left" class="Label value-text">
                                        </td>
                                        <td align="right" class="Label">
                                            <b><i class="fa-solid fa-phone"></i> Father Mobile Number:</b>
                                        </td>
                                        <td id="tdfathermobile" align="left" class="Label value-text">
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="right" class="Label">
                                            <b><i class="fa-solid fa-person-dress"></i> Mother Name:</b>
                                        </td>
                                        <td id="mother" align="left" class="Label value-text">
                                        </td>
                                        <td align="right" class="Label">
                                            <b><i class="fa-solid fa-phone"></i> Mother Mobile Number:</b>
                                        </td>
                                        <td id="tdmothermobile" align="left" class="Label value-text">
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="right" class="Label">
                                            <b><i class="fa-solid fa-house"></i> Residential Address:</b>
                                        </td>
                                        <td id="ResAddress" align="left" class="Label value-text">
                                        </td>
                                        <td style="display:none;" align="right" class="Label">
                                            <b><i class="fa-solid fa-map-location-dot"></i> Permanent Address:</b>
                                        </td>
                                        <td style="display:none;" id="PerAddress" align="left" class="Label value-text">
                                        </td>
                                        <td align="right" class="Label">
                                            <b><i class="fa-solid fa-venus-mars"></i> Gender:</b>
                                        </td>
                                        <td id="gender" align="left" class="Label value-text">
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="right" class="Label">
                                            <b><i class="fa-solid fa-location-dot"></i> Birth Place:</b>
                                        </td>
                                        <td id="BP" align="left" class="Label value-text">
                                        </td>
                                        <td align="right" class="Label">
                                            <b><i class="fa-solid fa-cake-candles"></i> Birth Date:</b>
                                        </td>
                                        <td id="BD" align="left" class="Label value-text">
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="right" class="Label">
                                            <b><i class="fa-solid fa-envelope"></i> Email ID:</b>
                                        </td>
                                        <td id="Email" align="left" class="Label value-text"
                                            style="text-transform: lowercase;">
                                        </td>
                                        <td align="right" class="Label">
                                            <b><i class="fa-solid fa-droplet" style="color:#ef4444;"></i> Blood
                                                Group:</b>
                                        </td>
                                        <td id="Blood" align="left" class="Label value-text"
                                            style="color:#ef4444 !important; font-weight:800;">
                                        </td>
                                        <td style="display:none;" align="right" class="Label">
                                            <b><i class="fa-solid fa-calendar-days"></i> Acadmic year:</b>
                                        </td>
                                        <td style="display:none;" id="tdyear" align="left" class="Label value-text">
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="right" class="Label">
                                            <b><i class="fa-solid fa-om"></i> Religion:</b>
                                        </td>
                                        <td id="religion" align="left" class="Label value-text">
                                        </td>
                                        <td align="right" class="Label">
                                            <b><i class="fa-solid fa-users"></i> Caste:</b>
                                        </td>
                                        <td id="tdcaste" align="left" class="Label value-text">
                                        </td>
                                        <td style="display:none;" align="right" class="Label">
                                            <b><i class="fa-solid fa-sitemap"></i> Sub Caste:</b>
                                        </td>
                                        <td style="display:none;" id="tdsubcaste" align="left" class="Label value-text">
                                        </td>
                                    </tr>
                                    <tr style="display:none;">
                                        <td align="right" class="Label">
                                            <b><i class="fa-solid fa-ruler-vertical"></i> Height:</b>
                                        </td>
                                        <td id="height" align="left" class="Label value-text">
                                        </td>
                                        <td align="right" class="Label">
                                            <b><i class="fa-solid fa-weight-scale"></i> Weight:</b>
                                        </td>
                                        <td id="weight" align="left" class="Label value-text">
                                        </td>
                                    </tr>
                                    <tr style="display:none;">
                                        <td align="right" class="Label">
                                            <b><i class="fa-solid fa-language"></i> Mother Tongue:</b>
                                        </td>
                                        <td id="MT" align="left" class="Label value-text">
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="right" class="Label">
                                            <b><i class="fa-regular fa-id-card"></i> Aadhaar Card:</b>
                                        </td>
                                        <td id="aadhar" align="left" class="Label value-text">
                                        </td>
                                        <td align="right" class="Label">
                                            <b><i class="fa-solid fa-barcode"></i> Saral ID No:</b>
                                        </td>
                                        <td id="saralid" align="left" class="Label value-text">
                                        </td>
                                    </tr>
                                    <tr style="display:none;">
                                        <td align="right" class="Label">
                                            <b><i class="fa-solid fa-user-lock"></i> User Id:</b>
                                        </td>
                                        <td id="userida" align="left" class="Label value-text">
                                        </td>
                                        <td align="right" class="Label">
                                            <b><i class="fa-solid fa-key"></i> Password:</b>
                                        </td>
                                        <td id="passd" align="left" class="Label value-text">
                                        </td>
                                    </tr>
                                </table>
                            </div>
                        </div>
                    </div>

                    <div class="photo-section-side">
                        <div class="photo-card">
                            <h4><i class="fa-solid fa-camera-retro"></i> PROFILE PHOTO</h4>
                            <img src="../Images/Student/NoPhoto.jpg" alt="Student Photo" id="img1" />
                        </div>
                    </div>
                </div>

                <div id="outerDiv" style="display: none;">
                    <div id="InnerImageDiv">
                    </div>
                </div>
                <%-- <div id="imgt">
                    <table border="0px" align="center">
                        <tr>
                            <td>
                                <center>
                                    <b>Student Photo</b>
                                </center>
                            </td>
                            <td style='width: 50px;'>
                            </td>
                            <td>
                                <center>
                                    <b>Admission Form</b>
                                </center>
                            </td>
                            <td style='width: 50px;'>
                            </td>
                            <td>
                                <center>
                                    <b>Leaving Certificate</b>
                                </center>
                            </td>
                            <td style='width: 50px;'>
                            </td>
                            <td>
                                <center>
                                    <b>Birth Certificate</b>
                                </center>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <img src="../Images/Student/NoPhoto.jpg"
                                    style="width: 200px; height: 200px; border: 1px dotted #1593c7;" alt="" id="img1" />
                            </td>
                            <td>
                            </td>
                            <td>
                                <img src="../Images/Student/NoPhoto.jpg"
                                    style="width: 200px; height: 200px; border: 1px dotted #1593c7;" alt="" id="img2" />
                            </td>
                            <td>
                            </td>
                            <td>
                                <img src="../Images/Student/NoPhoto.jpg"
                                    style="width: 200px; height: 200px; border: 1px dotted #1593c7;" alt="" id="img3" />
                            </td>
                            <td>
                            </td>
                            <td>
                                <img src="../Images/Student/NoPhoto.jpg"
                                    style="width: 200px; height: 200px; border: 1px dotted #1593c7;" alt="" id="img4" />
                            </td>
                        </tr>
                        <br />
                        <tr>
                            <td>
                                <center>
                                    <b>Father Photo</b>
                                </center>
                            </td>
                            <td style='width: 50px;'>
                            </td>
                            <td>
                                <center>
                                    <b>Mother Photo</b>
                                </center>
                            </td>
                            <td style='width: 50px;'>
                            </td>
                            <td>
                                <center>
                                    <b>Adhar Card</b>
                                </center>
                            </td>
                            <td style='width: 50px;'>
                            </td>
                            <td>
                                <center>
                                    <b>Address Proof</b>
                                </center>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <img src="../Images/Student/NoPhoto.jpg"
                                    style="width: 200px; height: 200px; border: 1px dotted #1593c7;" alt="" id="img5" />
                            </td>
                            <td>
                            </td>
                            <td>
                                <img src="../Images/Student/NoPhoto.jpg"
                                    style="width: 200px; height: 200px; border: 1px dotted #1593c7;" alt="" id="img6" />
                            </td>
                            <td>
                            </td>
                            <td>
                                <img src="../Images/Student/NoPhoto.jpg"
                                    style="width: 200px; height: 200px; border: 1px dotted #1593c7;" alt="" id="img7" />
                            </td>
                            <td>
                            </td>
                            <td>
                                <img src="../Images/Student/NoPhoto.jpg"
                                    style="width: 200px; height: 200px; border: 1px dotted #1593c7;" alt="" id="img8" />
                            </td>
                        </tr>
                    </table>
            </div>--%>
            <div id="Message" class="header" style="display: none;">
                Record not Found
            </div>
            <%--<asp:Button ID="btnDownloadServer" CssClass="downloadButtonHiddent" OnClick="Button1_Click"
                runat="server" Text="Button" />--%>
            <input class="button" id="btnautocompleteTable" value="DownLoad File" style=" display:none;" type="button"
                onclick="fnPersonalDetailOfStudent()" />
    </asp:Content>