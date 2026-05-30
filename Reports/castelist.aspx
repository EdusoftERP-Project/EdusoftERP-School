<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="castelist.aspx.cs" Inherits="Document_castelist" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../fancyapps/lib/jquery.mousewheel-3.0.6.pack.js" type="text/javascript"></script>
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5"
        media="screen" />
    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>

    <style type="text/css">
       .fancybox-custom .fancybox-skin
       {
          -box-shadow: 0 0 50px #222;
       }
    </style>

    <script language="javascript" type="text/javascript">

        $(document).ready(function () {
            debugger;
            var array;
            $('#wait').hide();
            $("#ddlbatch").focus();
            fngetbatchcode("3");
            FntblReligion();


            //$('#ddlbatch').click(function () {
            //    debugger;
            //    fngetStd($("#ddlbatch")[0].val());
            //});


            $('#ddlbatch').bind('change', function () {
                deleteRow('autocompleteTable');
                if ($(this).val() != "0") {
                    fngetStandard($('#ddlbatch option:selected').text());
                }
            });
            $('#ddlclass').bind("change", function () {
                if ($(this).val() != "0") {
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                }
            });

            $('#chkselectall').bind('change', function (e) {
                var a;
                var cnt = $('input[class="checkbox1"]:checked').length;
                if ($("#chkselectall").is(':checked')) {
                    $('input[class="checkbox1"]').attr("checked", "checked");

                }
                else {
                    $('input[class="checkbox1"]').attr("checked", false);
                }
            });

        });

        function FntblReligion() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "castelist.aspx/GetDataReligion",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    debugger;
                    //$("#ddlhandicap").empty();
                    // $("#ddlhandicap").append("<option value='0'>SELECT</option>");
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        debugger;
                        $("#txtreligion").append("<option value='" + obj.ReligionName + "'>" + obj.ReligionName + "</option>");
                    });
                },
                error: function (msg) {
                    jAlert('Religion Master cannot be added. Try again.', 'Error Message', function (r) {
                    });
                }
            });
        }
        function fngetdataforEntry() {
            debugger;
            $('#wait').show();
            $('#autocompleteTable').show();
            deleteRow('autocompleteTable');
            if ($('#ddlbatch option:selected').val() == "0") {
                jAlert('Please select Section', 'Information Message', function (r) {
                    $('#ddlbatch').focus();
                    document.body.style.cursor = "default";
                });
                return;
            }
            document.body.style.cursor = "wait";
            deleteRow('autocompleteTable');
            //$('#btnsubmit').attr('disabled', 'disabled');
            $.ajax
            ({
                type: "POST",
                url: "castelist.aspx/GetStudentDetailsBatchwise",
                data: "{BatchCode:'" + $('#ddlbatch option:selected').text() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "',Religion:'" + $('#txtreligion option:selected').val() + "',Gender:" + $('input[name="Chkfm"]:checked').val() + ",code: '1'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                addTableRow('#autocompleteTable', msg);
                                $('#btndownload').attr('disabled', null);
                                $('#btndownload').focus()
                                document.body.style.cursor = "default";
                                $('#wait').hide();
                            }
                            else {
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    $('#ddlbatch').focus();
                                    document.body.style.cursor = "default";
                                    $('#wait').hide();
                                });
                            }
                        }
                    }
                },
                error: function (msg) {
                    debugger;
                    alert(msg);
                    document.body.style.cursor = "default";
                    $('#btnsubmit').attr('disabled', null);
                    $('#autocompleteTable').hide();
                    $('#ddlbatch').focus();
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
//                                tds += "<td style='width:5%;'align='center'>";
//                                tds += "<input type='checkbox'  class='checkbox1' name=checkbox" + count + " id='chk_" + count + "' value='' /> ";
//                                tds += "<input type='hidden' id='hiddenphn_" + count + "' value='" + msg.d[z].FatherMobile + "' enableviewstate='true' />"
//                                tds += "<input type='hidden' id='hiddeemail_" + count + "' value='" + msg.d[z].SelfMail + "' enableviewstate='true' />"
//                                tds += "</td>";
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;

                            case 1:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;

                            case 2:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Division;
                                tds += "</td>";
                                break;
//                            case 1:
//                                tds += "<td style='width:5%;'align='left' >";
//                                tds += msg.d[z].StudentCode;
//                                tds += "</td>";
//                                break;
                            case 3:
                                tds += "<td style='width:5%;' align='left'>";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            
                            case 4:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;

                            case 5:
                                tds += "<td style='width:5%;display:none;' align='left'>";
                                tds += msg.d[z].AgencyName;
                                tds += "</td>";
                                break;
                            
                            case 6:
                                tds += "<td style='width:5%;' >";
                                tds += msg.d[z].Board;
                                tds += "</td>";
                                break;

                            case 7:
                                tds += "<td style='width:5%;' >";
                                tds += msg.d[z].BirthPlace;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:5%;' >";
                                tds += msg.d[z].Gender;
                                tds += "</td>";
                                break;

                            case 9:
                                tds += "<td style='width:5%;' >";
                                tds += msg.d[z].Caste;
                                tds += "</td>";
                                break;

                            case 10:
                                tds += "<td style='width:5%;' >";
                                tds += msg.d[z].SubCaste.toUpperCase();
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
        function fnListOfStudent() {
          
            $('#btndownload').attr('disabled', 'disabled');
            $.ajax
            ({
                type: "POST",
                url: "castelist.aspx/CreateCastListinHtml",
                data: "{}",

                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    window.open('../Reports/ReportViewer.aspx?filename=CastList.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');

                },
                error: function (msg) {

                }
            });
        }

        //        function fnListOfStudent() {

        ////            getExcelFile(0);
        //        }
        function fnCreateMarksheet() {
            document.body.style.cursor = "wait";
            $('#btndownload').attr('disabled', 'disabled');
            $.ajax
            ({
                type: "POST",
                url: "castelist.aspx/CreateMarksheet",
                data: "{}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    document.body.style.cursor = "default";
                    if (msg != null) {
                        if (msg.d != null && msg.d != "") {
                            if (msg.d == "Success") {
                                jAlert('Student List Created.', 'Information Message', function (r) {
                                    getExcelFile(0);
                                    $('#btnclear').focus();
                                });
                            }
                            else {
                                jAlert('Error while creating file.', 'Information Message', function (r) {
                                    $('#btndownload').attr('disabled', null);
                                    $('#btndownload').focus();
                                });
                            }
                        }
                    }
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

        function getExcelFile(FileId) {
            debugger;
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
            debugger; fileName.value = encodeURI(FileId);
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
            var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=CastList.html'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
            frameWindow.document.open();
            frameWindow.document.write(content);
            frameWindow.document.close();
        }
        function ClearForm() {
            $('#chkselectall').prop('checked', false);
            $('#btndownload').attr('disabled', 'disabled');
            $('#btnview').attr('disabled', 'disabled');
            deleteRow('autocompleteTable');
            fngetbatchcode("3");
            $('#hiddenBatchId')[0].value = "";
            $('#btnsubmit').attr('disabled', null);
            $('#ddlclass').get(0).options.length = 0
            $('#ddlclass').get(0).options[0] = new Option("Select", "0");
            $('#ddldivision').val("0");
            $('#txtbatchfor')[0].innerHTML = "";
            $('#ddlbatch').focus();
        }
        function OnChkfmClick(control) {

        }
        function OnRadioClick(ratio) {
            $('#ddlbibatch').focus();
            $('#btnaddmole').css('display', 'none');
            $('#btnaddemail').css('display', 'none');
            $('#ddlclass').val("0");
            var Access = '<%= Session["Access"] %>';
            if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                $('#btnsubmit').attr('disabled', null);
            fngetbatchcode("3");
            $('#btnview').attr('disabled', 'disabled');
            if (ratio.value == 1) {
                $('#ddlbatch').focus();
                $('#btnaddmobile').css('display', 'none');
                $('#btnaddemail').css('display', 'none');
                $('#ddlclass').val("0");
                $('#ddldivision').val("0");
                deleteRow('autocompleteTable');
            }
            else if (ratio.value == 2) {
                $('#ddlbatch').focus();
                $('#btnaddmobile').css('display', 'none');
                $('#btnaddemail').css('display', 'none');
                $('#ddlclass').val("0");
                $('#ddldivision').val("0");
                deleteRow('autocompleteTable');
                $('#rbtall').attr('checked', true)
                $('#rbtf').attr('disabled', true)
                $('#rbtm').attr('disabled', true)
            }
        }
        function fnGetPage() {
            myfunction($("#myfancy"));
        }
        function fnGetMailPage() {
            myfunction($("#myfacnymail"));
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
                    jAlert('PLEASE SELECT STUDENT', 'Information MESSAGE', function (r) {
                    });
                }
                else {
                    debugger;
                    $.ajax({
                        type: "POST",
                        url: "castelist.aspx/addTOSessionMobile",
                        data: "{data:'" + phn + "'}", //"{batchid:'" + $('#hiddenBatchID')[0].value + "',semester:'" + $('#ddlsemester option:selected').val() + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            if (msg.d[0] == "100")
                                jAlert('PLEASE SELECT VALID Phone', 'Information MESSAGE', function (r) {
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
                    jAlert('PLEASE SELECT STUDENT', 'Information MESSAGE', function (r) {
                    });
                }
                else {
                    $.ajax({
                        type: "POST",
                        url: "castelist.aspx/addTOSession",
                        data: "{data:'" + email + "'}", //"{batchid:'" + $('#hiddenBatchID')[0].value + "',semester:'" + $('#ddlsemester option:selected').val() + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            if (msg.d[0] == "100") {
                                jAlert('PLEASE SELECT VALID EMAIL', 'Information MESSAGE', function (r) {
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

 <a data-fancybox-type="iframe" id="myfancy" class="fancybox" style="display: none; font-family:Book Antiqua"
        href="../SMS/Single_SMS.aspx"></a>
        <a  id="myfancymail"
            style="display: none;" href="../SMS/Single_MAIL.aspx">
        </a>

           <input type="hidden" id="hidden1" enableviewstate="true" />
   <%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Report >>Student Caste List</span>--%>
    <input type="hidden" id="hiddenBatchId" enableviewstate="true" />
    
    <div class="header" style="background-color: #060613; color: FloralWhite; font-family:Book Antiqua; display:none;">
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
            name="Chknewupdate" style="display: none;" />&nbsp;&nbsp;
        <input type="radio" value="2" id="rbtexisting" class="inputRadio" onclick="OnRadioClick(this);"
            name="Chknewupdate" style="display: none;" />&nbsp;&nbsp;
    </div>

 
<div class="form">
    <table class="data-table" style="width: 100%; font-family:Book Antiqua" id="table2">
         <tr>
           <td class="Label" align="right" style="width: 33%;">&nbsp;&nbsp;Section</td>
           <td style="">
              <select id="ddlbatch" style="">
              <option value="0">Select Section</option>
              </select  >
           </td>
           <td  style="display:none;"  class="Label" id="txtbatchfor" align="left" >
           </td>
            <td class="Label" align="right" style="width: 118px;">Standard&nbsp;&nbsp; </td>
           <td class="Label" align="left">

             <select id="ddlclass" style="" onclick="return ddlclass_onclick()">
              <option value="0">Select</option>
              </select>
           </td>
        </tr>         
          <tr>
           <td class="Label" align="right" style="width:191px">Division&nbsp;&nbsp;
           </td>
                <td class="Label" align="left" style="width:191px">
                    <select id="ddldivision" style="">
                        <option>Select</option>
                    </select>
                </td>
                <td class="Label" align="right" style="">
                        Religion
                    </td>
            <td>
                     <select id="txtreligion">
                     <option value="0">ALL</option>                       
                    </select>
                    </td>
            </tr>
            <tr>
            <td class="Label" align="right">
                    Gender&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" colspan="12">
                <input type="radio" value="3" id="rbtall" class="inputRadio"  checked="checked"  onclick="OnChkfmClick(this);"
                        name="Chkfm" />&nbsp;&nbsp;All &nbsp;&nbsp;
                    <input type="radio" value="1" id="rbtf"class="inputRadio" onclick="OnChkfmClick(this);"
                        name="Chkfm" />&nbsp;&nbsp;Female &nbsp;&nbsp;
                    <input type="radio" value="2" id="rbtm" class="inputRadio" onclick="OnChkfmClick(this);"
                        name="Chkfm" />&nbsp;&nbsp;Male
                    
                </td>
             
            </tr>
                        <tr>
                <td align="center" colspan="6">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdataforEntry();" />
                    <input class="button" id="btndownload" value="Display" type="button" disabled="disabled"
                        onclick="fnListOfStudent();" />
                    <input class="button" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>

        <table id="autocompleteTable" align="center" class="data-table" style="width: 95%; font-family:Book Antiqua;
            display: none;">
           <tr align="center" style="color:Blue">
              <td style="width: 5%; display:none;">
                    <input id="chkselectall" type="checkbox" />
                </td>
    
              <td style="width: 5%;" align="left"><b>Sr No</b></td>
              <td style="width: 10%;" align="left"><b>Standard</b></td>
              <td style="width: 10%;" align="left"><b>Div</b></td>
              <td style="width: 10%;" align="left"><b>Roll No.</b></td>
              <%--<td style="width: 10%;" align="left"><b>GR NUMBER</b></td>--%>
              
              <td style="width: 20%;" align="left"><b>Student Name</b></td>
              <td style="width:10%;display:none;" align="left"><b>Age</b></td>
              
              <td style="width: 15%;" align="left"><b>Category</b></td>
              <td style="width: 15%;" align="left"><b>Religion</b></td>
               <td style="width: 18%;" align="left"><b>Gender</b></td>
              <td style="width: 18%;" align="left"><b>Caste</b></td>
              <td style="width: 18%;" align="left"><b>Sub_Caste</b></td>
           </tr>
        </table>
    </div>
   <div align="center" id="wait" style="display: none;"> 
           <div id="ChaleKy" style="width: 100vw;height: 100vh;position: fixed;top: 0px;left: 0px;z-index: 1000;display: flex;justify-content: center;align-items: center;background-color: rgba(0, 0, 0, 0.5);">
        <img src="../img/loader.gif" style="width: 80px; height: 80px;"></div>  
        </div>

</asp:Content>





