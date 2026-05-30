<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="StudentGRRegister.aspx.cs" Inherits="Document_StudentGRRegister"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script src="../Javascript/json2.js" type="text/javascript"></script>

    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>

    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>

    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>

    <script type="text/javascript" src="../Javascript/dateInputmask.js"></script>

    <script type="text/javascript">
        $(document).ready(function() {
            $('#ddlbatch').val("0");
            $('#ddlbatch').focus();
            $('#txtdate')[0].innerHTML = fngetTodaysDate();
            var offset = 220;
            var duration = 500;
            jQuery(window).scroll(function() {
                if (jQuery(this).scrollTop() > offset) {
                    jQuery('.back-to-top').fadeIn(duration);
                } else {
                    jQuery('.back-to-top').fadeOut(duration);
                }
            });
            $('#ddlclass').bind("change", function() {
                if ($(this).val() != "0") {
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                }
            });
            jQuery('.back-to-top').click(function(event) {
                event.preventDefault();
                jQuery('html, body').animate({ scrollTop: 0 }, duration);
                return false;
            });


            var offset1 = 220
            var duration1 = 500;

            var scrollBottom = $("#test").position();
            jQuery(window).scroll(function() {
                if (jQuery(this).scrollTop() > offset1) {
                    jQuery('.goto-to-bottom').fadeIn(duration1);
                } else {
                    jQuery('.goto-to-bottom').fadeOut(duration1);
                }
            });

            jQuery('.goto-to-bottom').click(function(event) {
                event.preventDefault();
                var scrollBottom = $("#test").position();
                jQuery('html, body').animate({ scrollTop: scrollBottom.top }, duration1);
                return false;
            });


//            $('#chkselectall').bind('change', function(e) {
//                var cnt = $('input[class="checkbox1"]:checked').length;
//                if ($("#chkselectall").is(':checked')) {
//                    $('input[class="checkbox1"]').attr("checked", "checked");
//                }
//                else {
//                    $('input[class="checkbox1"]').attr("checked", false);
//                }
//            });
            //fngetBatchCode($('#txtbatchno'));
           fngetbatchcode("1");
            $('#ddlbatch').bind('change', function() 
		    {
			    deleteRow('autocompleteTable'); 
			    if ($(this).val() != "0") 
			    { 
				    fngetStandard($('#ddlbatch option:selected').text());
			    }
		    });
            array = new Array("MALE", "FEMALE");
            autocomplete($('#txtsex'), array);
            $('#ddlbatch').focus();
            $("#txtstartdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });

            $("#txtstartdate")[0].value = fngetDate();
          
            $("#txtstartdate").blur(function() {
                if ($("#txtstartdate")[0].value == "") {
                    jAlert('Please Enter start date', 'Enter Start Date', function(r) {
                        $("#txtstartdate").focus();
                    });
                }
                else {
                    return validateDate($("#txtstartdate")[0].value, $("#txtstartdate"));
                }
            });
        });

        function validateDate(FromDate, FieldName) {
            if (FromDate != "") {
                var filter = new RegExp("(0[123456789]|10|11|12|13|14|15|16|17|18|19|20|21|22|23|24|25|26|27|28|29|30|31)([/])(0[123456789]|10|11|12)([/])([1-2][0-9][0-9][0-9])");
                if (filter.test(FromDate)) {
                }
                else {
                    jAlert('Please Enter valid date', 'Enter Valid Date', function(r) {
                        //$(FieldName)[0].value = "";
                        $(FieldName).focus();
                    });
                }
            }
        }
         function ClearForm()
        {
           $('#txtdate')[0].innerHTML = fngetTodaysDate();
           $("#txtstartdate")[0].value="";
           $("#txtstartdate")[0].value = fngetDate();
           fngetbatchcode("1");
           $('#ddlbatch').val("0");
           deleteRow('autocompleteTable');
           $('#ddlclass').get(0).options.length=0
           $('#ddlclass').get(0).options[0] = new Option("Select", "0"); 
           $('#ddldivision option:selected').val("0");
            $('#ddlbatch').focus();
           $('#btndisplay').attr('disabled', null);
           $('#ddlbatch').focus();
           $('#txtsex')[0].value="";
           $('#txtsex')[0].value="YYY";
//           $('#txtbatchfor')[0].innerHTML = "";
           $('#hiddenBatchID')[0].value="";
        } 
	     function fngetdata() {
	         $('#wait').show();

//            if ($('#txtbatchno')[0].value == "" || $('#txtbatchno')[0].value.toLowerCase() == "yyy") {
//                jAlert('Please enter batch code.', 'Information Message', function(r) {
//                    $('#ddlbatch').focus();
//                });
//                return;
//            }
            var strcheck = "";
            $('#tablecheckbox input:checkbox').each(function(index) 
            {
                var checkbox = $(this)[0];
                if (checkbox.checked) 
                {
                    $('#' + checkbox.value).show();
                    if (strcheck == "")
                        strcheck = checkbox.value;
                    else
                        strcheck += "," + checkbox.value;
                } else
                    $('#' + checkbox.value).hide();
            });

            deleteRow('autocompleteTable');
            $.ajax({
                type: "POST",
                data: "{batchcode:'" + $('#ddlbatch option:selected').text() + "',gender:'" + $('#txtsex')[0].value + "',birthdate:'" + $('#txtstartdate')[0].value + "',checkbox:'" + strcheck + "',ClassID: '" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "'}",
                url: "StudentGRRegister.aspx/Getstudentstatus",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    // $('#autocompleteTable').dataTable().fnClearTable();
                    debugger;
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                addTableRow('#autocompleteTable', msg, strcheck);

                                //enable download button
                                $('#btndownload').attr('disabled', null);
                                $('#btndisplay').attr('disabled', null);
                                $('#btnview').attr('disabled', null);
                                $('#wait').hide();

                            } else {

                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btndisplay').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                                deleteRow('autocompleteTable');
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    $('#ddlbatch').focus();
                                });
                                $('#wait').hide();
                            }
                        }
                        else {

                            $('#btndownload').attr('disabled', 'disabled');
                            $('#btnview').attr('disabled', 'disabled');
                            deleteRow('autocompleteTable');
                            jAlert('Record not found.', 'Information Message', function (r) {
                                $('#ddlbatch').focus();
                            });
                            $('#wait').hide();
                        }
                    }
                },
                error: function (msg) {
                    alert(msg.d);
                    deleteRow('autocompleteTable');
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                    $('#wait').hide();
                }
            });
        }
        function addTableRow(jQtable, msg, strcheck) 
        {
     debugger;
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            var array = strcheck.split(",");
          
              
            for(var k=0;k < 29;k++)
            {
          
            var b=true;
                  for (var p= 0; p < array.length; p++)
                  {
                   
                      if(k==array[p])
                      {
                           b=false;
                           var id="#g"+k;
                           $(id).show();
                      }
                  }
                  if(b)
                  {
                     var id="#g"+k;
                     $(id).hide();
                  }
             }
            
            for (var z = 0; z < msg.d.length; z++)
             {
                var count = table.rows.length;
                jQtable.each(function () {
                    var $table = $(this);
                    var n = $('tr:last td', this).length + 1;
                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";
                    //                    tds += "<td style='width:5%;'align='center'>";
                    //                    tds += "<input type='checkbox'  class='checkbox1' name=checkbox" + count + " id='chk_" + count + "' value='' /> ";
                    //                    tds += "</td>";
                    tds += "<td style='width:5%;'align='center'>";
                    tds += count;
                    tds += "</td>"

                    for (var i = 0; i < array.length; i++) {
                        debugger;
                        switch (array[i]) {
                            //                            case "0":  
                            //                                tds += "<td>";  
                            //                                tds +=count;  
                            //                                tds += "</td>";  
                            //                                break;  
                            case "1":
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>"; //RN
                                break;
                            case "2":
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].GRNumber;
                                tds += "</td>"; //GR_Numbers
                                break;
                            case "3":
                                tds += "<td style='width:25%;' >";
                                tds += msg.d[z].Name;
                                tds += "</td>"; //Full Name
                                break;
                          
                            case "4":
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].MotherName;
                                tds += "</td>"; //Mother Name
                                break;
                            case "5":
                                if ((msg.d[z].Caste).toLowerCase() == "null" || (msg.d[z].Caste).toLowerCase() == null || msg.d[z].Caste == "") {
                                    tds += "<td style='width:5%;'align='center' >";
                                    tds += msg.d[z].Caste = "-"; //Caste
                                }
                                else
                                    tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].Caste;
                                tds += "</td>";
                                break;
                            case "6":
                                if (msg.d[z].BirthPlace == "null" || msg.d[z].BirthPlace == null || msg.d[z].BirthPlace == "") {
                                    tds += "<td style='width:5%;'align='center' >";
                                    tds += msg.d[z].BirthPlace = "-"; //Birth Place
                                }
                                else
                                    tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].BirthPlace;
                                tds += "</td>";
                                break;
                            case "7":
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].BirthDate;
                                tds += "</td>"; //Birth Date
                                break;
                            case "8":
                                if (msg.d[z].School == "null" || (msg.d[z].School) == null || msg.d[z].School == "") {
                                    tds += "<td style='width:5%;'align='center' >";
                                    tds += msg.d[z].School = "-"; //Last Attended School
                                }
                                else
                                    tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].School;
                                tds += "</td>";
                                break;
                            case "9":
                                if (msg.d[z].Board == "null" || (msg.d[z].Board) == null || msg.d[z].Board == "") {
                                    tds += "<td style='width:5%;'align='center' >";
                                    tds += msg.d[z].Board = "-"; //Last Attended Board
                                }
                                else
                                    tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].Board;
                                tds += "</td>";
                                break;
                            case "10":
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].Date;
                                tds += "</td>"; //Admission Date
                                break;

                            case "11":
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>"; //Std-Div
                                break;
                            case "12":
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>"; //Student Code
                                break;
                            case "13":
                                if (msg.d[z].Address == "null" || msg.d[z].Address == "") {
                                    tds += "<td style='width:5%;'align='center' >";
                                    tds += msg.d[z].Address = "-"; //Res Address
                                }
                                else
                                    tds += "<td style='width:10%;'align='center' >";
                                tds += msg.d[z].Address;
                                tds += "</td>";
                                break;
                            case "14":
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].SelfMobile;
                                tds += "</td>"; //Contact No
                                break;
                            case "15":
                                tds += "<td style='width:35%; text-transform:uppercase;'align='left' >";
                                tds += msg.d[z].Name1;
                                tds += "</td>"; //Name As Per Adhaar Card
                                break;
                            case "16":
                                tds += "<td style='width:35%; text-transform:uppercase;'align='left' >";
                                tds += msg.d[z].AadharNo;
                                tds += "</td>"; //Adhaar No
                                break;
                            case "17":
                                tds += "<td style='width:35%; text-transform:uppercase;'align='left' >";
                                tds += msg.d[z].Uid;
                                tds += "</td>"; //Saral ID No
                                break;
                            case "18":
                                if (msg.d[z].NativeAddress == "null" || msg.d[z].NativeAddress == "" || msg.d[z].NativeAddress == null) {
                                    tds += "<td style='width:35%; text-transform:uppercase;'align='left' >";
                                    tds += msg.d[z].NativeAddress == "-"; //Nationality
                                }
                                else 
                                    tds += "<td style='width:35%; text-transform:uppercase;'align='left' >";
                                    tds += msg.d[z].NativeAddress;
                                    tds += "</td>";
                                    break;
                                
                            case "19":
                                if (msg.d[z].DriverName == "null" || (msg.d[z].DriverName) == null || msg.d[z].DriverName == "") {
                                    tds += "<td style='width:5%;'align='center' >";
                                    tds += msg.d[z].DriverName = "-"; //District
                                }
                                else
                                    tds += "<td style='width:10%;'align='left' >";
                                    tds += msg.d[z].DriverName;
                                    tds += "</td>";
                                break;

                           case "20":
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].RailNative;
                                tds += "</td>"; //Religion
                                break;
                           case "21":
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].LocalAddress;
                                tds += "</td>"; //Country
                                break;
                           case "22":
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].NoteBookName;
                                tds += "</td>"; //Taluka
                                break;
                           case "23":
                                tds += "<td style='width:25%;' >";
                                tds += msg.d[z].Other_G_Name;
                                tds += "</td>"; //State
                                break;
                           case "24":
                                tds += "<td style='width:15%;'align='left' >";
                                tds += msg.d[z].FatherMobile;
                                tds += "</td>"; 
                                break;
                           case "25":
                                tds += "<td style='width:15%;'align='left' >";
                                tds += msg.d[z].MotherMobile;
                                tds += "</td>";
                                break;
                           case "26":
                                tds += "<td style='width:10%;' >";
                                tds += msg.d[z].MotherTongue;
                                tds += "</td>"; //State
                                break;
                            case "27":
                                tds += "<td style='width:25%;' >";
                                tds += msg.d[z].FatherName;
                                tds += "</td>"; //Full Name
                                break;
                            case "28":
                                tds += "<td style='width:25%;' >";
                                tds += msg.d[z].SurName;
                                tds += "</td>"; //Full Name
                                break;
                        }
                    }
                    // tds += '</tr>';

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
        function fnReport()
        { 
            //window.location='Downloadfile_Greensheet.aspx?semester='+$('#ddlsemester option:selected').val()+'&batchid='+$('#hiddenbatchid')[0].value;
             document.body.style.cursor = "wait";
                    
            $('#btndownload').attr('disabled', 'disabled');
            var strcheck="";
		    $('#tablecheckbox input:checkbox').each(function(index) {
                var checkbox = $(this)[0];
                if(checkbox.checked)
                {
                    $('#'+checkbox.value).show();
                    if(strcheck=="")
                        strcheck=checkbox.value;
                    else
                        strcheck+=","+checkbox.value;    
                }else $('#'+checkbox.value).show();
                    
            });
            $.ajax({
                type: "POST",
                data: "{batchcode:'" + $('#ddlbatch option:selected').text() + "'}",
                url: "StudentGRRegister.aspx/CreateReport",  
               // data:"{checkbox:'"+strcheck+"'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    //getExcelFile(0);
                     document.body.style.cursor = "default";
                     if(msg!=null){
                        if(msg.d!=null && msg.d!=""){
                            if(msg.d =="Success"){
                                jAlert('Report File Created.', 'Information Message', function(r) {
                                    getExcelFile(0);
                                     $('#btndownload').attr('disabled', null);
                                     $('#btnclear').focus();
                                 });
                            }
                            else{
                                jAlert('Error while creating file.', 'Information Message', function(r) {
                                     $('#btndownload').attr('disabled', null);
                                     $('#btndownload').focus();
                                 });
                            }
                        }
                     }
                     //window.open('../reports/ReportViewer.aspx?FileName=DailyCollectionRegister.xls', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                },
                error: function(msg) {
                     jAlert('Error while creating file.', 'Error Message', function(r) {
                         $('#btnsubmit').focus();
                     });
                     document.body.style.cursor = "default";
                    $('#btndownload').attr('disabled', 'disabled');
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
            var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=studentgrreport.doc'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
            frameWindow.document.open();
            frameWindow.document.write(content);
            frameWindow.document.close();
        }
        function ShowmodaldialogueBox() 
        {
            $.ajax({
                type: "POST",
                url: "StudentGRRegister.aspx/ViewFile",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function() 
                {
                    window.open('../reports/ReportViewer.aspx?FileName=GRRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                },
                error: function()
                {
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }
        function getdeatils() {
            window.location = '../Document/StudentGRRegister.aspx/NormalExcelFileGr?Heading=GR Register&Name=GRRegister';
        }
    </script>

    <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Reports >> Student GR Register</span>
    <div class="header" style="/*background-color:#060613;*/color:FloralWhite; font-family:Book Antiqua">
    </div>
    <div class="form">
        <table width="100%" id="table1" class="data-table" style=" font-family:Book Antiqua">
            <tr>
                <td class="Label" align="right" style="width: 26%">
                    Date&nbsp;&nbsp;
                </td>
                <td class="Label" id="txtdate" colspan="4">
                </td>
                <td rowspan="8" align="left" style="width: 60%;">
                    <table class="summary-sky-color" id="tablecheckbox">
                        <tr>
                            <td class="Label">
                                Roll Number
                            </td>
                            <td>
                                <input type="checkbox" id="chkrn" class="inputCheckbox" checked="checked" value="1"
                                    disabled="disabled" />
                            </td>
                        </tr>
                        <tr>
                            <td class="Label">
                                GR Number
                            </td>
                            <td align="left">
                                <input type="checkbox" id="chkgrnumber" class="inputCheckbox" checked="checked" value="2" />
                            </td>
                        </tr>
                        <tr>
                            <td class="Label">
                                Student Full Name
                            </td>
                            <td>
                                <input type="checkbox" id="chkname" class="inputCheckbox" checked="checked" value="3"
                                    disabled="disabled" />
                            </td>
                        </tr>
                        <tr>
                            <td class="Label">
                                Mother Name
                            </td>
                            <td>
                                <input type="checkbox" id="chkmothername" class="inputCheckbox" checked="checked"
                                    value="4" />
                            </td>
                        </tr>
                        <tr>
                            <td class="Label">
                                Caste - Sub-caste
                            </td>
                            <td>
                                <input type="checkbox" id="Checkbox3" class="inputCheckbox" checked="checked" value="5" />
                            </td>
                        </tr>
                        <tr>
                            <td class="Label">
                                Place Of Birth
                            </td>
                            <td>
                                <input type="checkbox" id="chkplaceofbirth" class="inputCheckbox" checked="checked"
                                    value="6" />
                            </td>
                        </tr>
                        <tr>
                            <td class="Label">
                                Birth Date
                            </td>
                            <td>
                                <input type="checkbox" id="chkbirthdate" class="inputCheckbox" checked="checked"
                                    value="7" />
                            </td>
                        </tr>
                        <tr>
                            <td class="Label">
                                Last Attended School/College
                            </td>
                            <td>
                                <input type="checkbox" id="chkschoolname" class="inputCheckbox" checked="checked"
                                    value="8" />
                            </td>
                        </tr>
                        <tr>
                            <td class="Label">
                                Last Attended Board/University
                            </td>
                            <td>
                                <input type="checkbox" id="Checkbox1" class="inputCheckbox" checked="checked" value="9" />
                            </td>
                        </tr>
                        <tr>
                            <td class="Label">
                                Date Of Admission
                            </td>
                            <td>
                                <input type="checkbox" id="Checkbox2" class="inputCheckbox" checked="checked" value="10" />
                            </td>
                        </tr>
                        <tr>
                            <td class="Label">
                                Std & Class into which admitted
                            </td>
                            <td>
                                <input type="checkbox" id="Checkbox4" class="inputCheckbox" checked="checked" value="11" />
                            </td>
                        </tr>
                        <tr> <%--style="display:none;"--%>
                            <td class="Label">
                               Student Code
                            </td>
                            <td>
                                <input type="checkbox" id="chkcode" class="inputCheckbox" value="12" />
                            </td>
                        </tr>
                        <tr> <%--style="display:none;"--%>
                            <td class="Label">
                                Address
                            </td>
                            <td>
                                <input type="checkbox" id="chkaddress" class="inputCheckbox" value="13" />
                            </td>
                        </tr>
                        <tr >
                            <td class="Label">
                                Contact No
                            </td>
                            <td>
                                <input type="checkbox" id="chkcontact" class="inputCheckbox" value="14" />
                            </td>
                        </tr>
                        <tr >
                            <td class="Label">
                                Name As Per Aadhaar Card
                            </td>
                            <td>
                                <input type="checkbox" id="chknameaadhaar" class="inputCheckbox" value="15" />
                            </td>
                        </tr>
                        <tr >
                            <td class="Label">
                                Aadhaar Card No
                            </td>
                            <td>
                                <input type="checkbox" id="chkaadhaarno" class="inputCheckbox" value="16" />
                            </td>
                        </tr>
                        <tr >
                            <td class="Label">
                               Saral-ID
                            </td>
                            <td>
                                <input type="checkbox" id="chkuidno" class="inputCheckbox" value="17" />
                            </td>
                        </tr>


                        <tr >
                            <td class="Label">
                                Nationality
                            </td>
                            <td>
                                <input type="checkbox" id="Chknation" class="inputCheckbox" value="18" />
                            </td>
                        </tr>
                        <tr >
                            <td class="Label">
                                District
                            </td>
                            <td>
                                <input type="checkbox" id="Chkdis" class="inputCheckbox" value="19" />
                            </td>
                        </tr>
                        <tr >
                            <td class="Label">
                                Religion
                            </td>
                            <td>
                                <input type="checkbox" id="Chkreligion" class="inputCheckbox" value="20" />
                            </td>
                        </tr>
                        <tr >
                            <td class="Label">
                                Country
                            </td>
                            <td>
                                <input type="checkbox" id="Chkcontry" class="inputCheckbox" value="21" />
                            </td>
                        </tr>
                        <tr >
                            <td class="Label">
                               Taluka
                            </td>
                            <td>
                                <input type="checkbox" id="Chktaluka" class="inputCheckbox" value="22" />
                            </td>
                        </tr>
                        <tr >
                            <td class="Label">
                                State
                            </td>
                            <td>
                                <input type="checkbox" id="Chkstate" class="inputCheckbox" value="23" />
                            </td>
                        </tr>      
                        <tr >
                            <td class="Label">
                               Father's Fobile no.
                            </td>
                            <td>
                                <input type="checkbox" id="Chkfathermobileno" class="inputCheckbox" value="24" />
                            </td>
                        </tr>
                        <tr >
                            <td class="Label">
                                Mother's Mobile no.
                            </td>
                            <td>
                                <input type="checkbox" id="Chkmothermobileno" class="inputCheckbox" value="25" />
                            </td>
                        </tr> 
                                <tr >
                            <td class="Label">
                                Mother Tongue
                            </td>
                            <td>
                                <input type="checkbox" id="Chkmothertongue" class="inputCheckbox" value="26" />
                            </td>
                        </tr> 
                         <tr >
                            <td class="Label">
                                Father Name  
                            </td>
                            <td>
                                <input type="checkbox" id="Chkfather" class="inputCheckbox" value="27" />
                            </td>
                        </tr> 
                         <tr >
                            <td class="Label">
                               Surname
                            </td>
                            <td>
                                <input type="checkbox" id="Chksur" class="inputCheckbox" value="28" />
                            </td>
                        </tr> 
                                             
                    </table>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 26%; font-family:Book Antiqua">
                    Section &nbsp;&nbsp;
                </td>
                <td align="left">
                    <select id="ddlbatch" style="width: 140px;" name="D1">
                        <option value="0">Select</option>
                    </select>
                </td>
                <%--<td class="Label" id="txtbatchfor" colspan="2">
                </td>--%>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 26%; font-family:Book Antiqua">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="width: 10%;">
                    <select id="ddlclass" style="width: 132px;">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="Label" align="right" style="width: 10%; font-family:Book Antiqua">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" colspan="2" style="width: 268435488px">
                    <select id="ddldivision" style="width: 120px;">
                    <option>Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 26%; font-family:Book Antiqua">
                    For Gender&nbsp;&nbsp;
                </td>
                <td align="left">
                    <input id="txtsex" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        value="YYY" style="width: 133px"/>
                </td>
                <td align="left" colspan="3">
                    &nbsp;</td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 26%; font-family:Book Antiqua">
                    Birth Date To&nbsp;&nbsp;
                </td>
                <td align="left" colspan="4">
                    <input id="txtstartdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" style="width: 133px"/>
                </td>
            </tr>
            <tr>
                <td colspan="4" align="left">
                    <input class="button" id="btnsubmit" value="Get Details" type="button" onclick="fngetdata();" />
                    <input class="button" style="background-color:Orange;" id="btndisplay" value="Display" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />
                    <input class="button" id="btndownload" value="DownLoad" type="button" disabled="disabled"
                        onclick="getdeatils();" />

                    <input class="button" id="btnclear" value="Clear" type="button" onclick="ClearForm();" />
                </td>
            </tr>
        </table>
        <div style="font-size:13px;overflow:auto">
        <table id="autocompleteTable" class="data-table" style="width: 100%; font-family:Book Antiqua">
            <tr style="color:Blue">
                <%--<td style="width: 5%;">
                    <input id="chkselectall" type="checkbox" />
                </td>--%>
                <td style="width: 5%;">
                    <b>Sr No</b>
                </td>
                <%--  <td style="width: 5%;" >
                    Batch
                </td>--%>
                <td style="width: 5%;" id="g1">
                   <b> Roll No</b>
                </td>
                <td style="width: 5%;" id="g2">
                    <b>GR</b>
                </td>
                <td style="width: 25%;" id="g3">
                    <b>Student Name</b>
                </td>
            
                <td style="width: 10%;" id="g4">
                    <b>Mother Name</b>
                </td>
                <td style="width: 10%;" id="g5">
                    <b>Caste</b>
                </td>
                <td style="width: 10%;" id="g6">
                    <b>Birth Place</b>
                </td>
                <td style="width: 10%;" id="g7">
                   <b> Birth Date</b>
                </td>
                <td style="width: 10%;" id="g8">
                    <b>Last Attended School</b>
                </td>
                <td style="width: 10%;" id="g9">
                    <b>Last Attended Board</b>
                </td>
                <td style="width: 10%;" id="g10">
                    <b>Admission Date</b>
                </td>
                <td style="width: 5%;" id="g11">
                    <b>Standard-Division</b>
                </td>
                <td style="width: 5%;" id="g12">
                   <b> Student Code</b>
                </td>
                <td style="width: 10%;" id="g13">
                    <b>Address</b>
                </td>
                <td style="width: 10%;" id="g14">
                    <b>Contact</b>
                </td>
                 <td style="width: 10%;" id="g15">
                    <b>Name As Per Aadhaar Card</b>
                </td>
                <td style="width: 10%;" id="g16">
                    <b> Aadhaar Card No</b>
                </td>
                <td style="width: 10%;" id="g17">
                    <b>Saral-ID No</b>
                </td>
                <td style="width: 10%;" id="g18">
                    <b>Nationality</b>
                </td>
                <td style="width: 10%;" id="g19">
                    <b>District</b>
                </td>
                <td style="width: 10%;" id="g20">
                    <b>Religion</b>
                </td>
                 <td style="width: 10%;" id="g21">
                    <b>Country</b>
                </td>
                 <td style="width: 10%;" id="g22">
                    <b>Taluka</b>
                </td>
                 <td style="width: 10%;" id="g23">
                    <b>State</b>
                </td>
                <td style="width: 10%;" id="g24">
                    <b>Father Mobile No.</b>
                </td>
                 <td style="width: 10%;" id="g25">
                    <b>Mother Mobile No.</b>
                </td>
                 <td style="width: 10%;" id="g26">
                    <b>Mother Tounge</b>
                </td>
                    <td style="width: 25%;" id="g27">
                    <b>Father Name</b>
                </td>
                <td style="width: 25%;" id="g28">
                    <b>Surname</b>
                </td>

                
            </tr>
        </table>
        </div>
    </div>

    <div align="center" id="wait" style="display: none;">
        <div id="ChaleKy" style="width: 100vw;height: 100vh;position: fixed;top: 0px;left: 0px;z-index: 1000;display: flex;justify-content: center;align-items: center;background-color: rgba(0, 0, 0, 0.5);">
        <img src="../img/loader.gif" style="width: 80px; height: 80px;"></div>
    </div>

</asp:Content>
