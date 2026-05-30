<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" 
CodeFile="AdmitCard.aspx.cs" Inherits="Document_AdmitCard"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<script language="javascript" type="text/javascript">
    $(document).ready(function () {
        var array;
        $('#GENDER').hide();
        $('#time').hide();
        $('#reopen').hide();
        $('#ddlbatch').focus();
        fngetbatchcode("1");
        $('#ddlbatch').bind('change', function () {
            deleteRow('autocompleteTable');
            if ($(this).val() != "0") {
                fngetStandard($('#ddlbatch option:selected').text());
                //add new
                fngetsem_();
            }
            else {
                $('#ddlsemester').empty().append('<option selected:"selected" value="0">Select</option>');
                $('#ddlclass').empty().append('<option selected:"selected" value="0">Select</option>');
            }
            //end new
        });
        var d = new Date();
        var n = d.getFullYear();
        var someFormattedDate = "01" + '/' + "06" + '/' + n;
        $('#txtreopen')[0].value = someFormattedDate;
        $('#txtreopen').datepicker({
            showOn: "button",
            buttonImage: "../Images/calendar.gif",
            buttonImageOnly: true,
            buttonText: "Select date",
            dateFormat: 'dd/mm/yy'
        });
        $.mask.definitions['H'] = "[0-1]";
        $.mask.definitions['h'] = "[0-9]";
        $.mask.definitions['M'] = "[0-5]";
        $.mask.definitions['m'] = "[0-9]";
        $.mask.definitions['P'] = "[AaPp]";
        $.mask.definitions['p'] = "[Mm]";

        $("#txtacadmicyear1").mask("Hh:Mm Pp");
        $("#txtacadmicyear2").mask("Hh:Mm Pp");
        $("#txtreopen").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
        $("#txtreopen").blur(function () {
            return validateDate($("#txtreopen")[0].value, "#txtreopen");
        });
        $('#ddlclass').bind("change", function () {
            if ($(this).val() != "0") {
                fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
            }
        });

    });         
        function fngetdataforEntry()
    {
            debugger;
            $('#autocompleteTable').show();
            deleteRow('autocompleteTable');
            if( $('#ddlbatch option:selected').val()=="0")
            {
                jAlert('Please enter Section code.', 'Information Message', function (r) 
                {
                    $('#ddlbatch').focus();
                    document.body.style.cursor = "default";
                });
                return;
            }
            document.body.style.cursor = "wait";
            $('#wait').show();
//             $('#btnsubmit').attr('disabled', 'disabled');
            $.ajax
            ({
                type: "POST",
                url: "AdmitCard.aspx/GetStudentDetailsBatchwise",
                data: "{BatchCode:'" + $('#ddlbatch option:selected').text() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "',Gender:" + $('input[name="Chkfm"]:checked').val() + ",code: '" + $('input[name=Chknewupdate]:checked').val() + "',Reopen: '" + $('#txtreopen')[0].value + "',txt1:'" + $('#txtacadmicyear1')[0].value + "',txt2:'" + $('#txtacadmicyear2')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) 
                {
                    if (msg != "null" && msg != null) 
                    {
                        if (msg.d != "null" && msg.d != null) 
                        {
                            if (msg.d.length > 0) 
                            {
                                addTableRow('#autocompleteTable', msg);
                                $('#wait').hide();
                                $('#btndownload').attr('disabled', null); 
                                $('#btndownload').focus()            
                                document.body.style.cursor = "default";            
                            } 
                            else 
                            {
                                jAlert('Record not found.', 'Information Message', function(r) {
                                    $('#wait').hide();
                                    $('#ddlbatch').focus();
                                    document.body.style.cursor = "default";
                                });
                            }
                         }
                    }
                },
                error: function(msg) 
                {
                    alert(msg);
                    document.body.style.cursor = "default";
                    $('#btnsubmit').attr('disabled', null);
                    $('#autocompleteTable').hide();
                    $('#ddlbatch').focus();    
                }
            });
        }   
        function validateDate(FromDate, FieldName) 
	    {
		    if (FromDate != "") 
		    {
			    var filter = new RegExp("(0[123456789]|10|11|12|13|14|15|16|17|18|19|20|21|22|23|24|25|26|27|28|29|30|31)([/])(0[123456789]|10|11|12)([/])([1-2][0-9][0-9][0-9])");
			    if (filter.test(FromDate)) {
			    }
			    else {
				    jAlert('Please Enter valid date', 'Enter Valid Date', function(r) {
					    $(FieldName)[0].value = "";
					    $(FieldName).focus();
				    });
			    }
		    }
	    }
        function addTableRow(jQtable, msg)
        {
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            for(var z=0;z< msg.d.length;z++)
            {   
            var count = table.rows.length;
            jQtable.each(function()
            {
                var $table = $(this);        
                var n = $('tr:last td', this).length + 1;
                var tds;
                if (((count) % 2) === 0)
                    tds = "<tr class='odd'>";
                else
                    tds = "<tr class='even'>";                 
                    for (var i = 0; i < n; i++) 
                    {
                        switch (i) 
                        {
                            case 0:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;  
                            case 2:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Name;   
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;   
                            case 4:
                                tds += "<td style='width:5%;' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;    
//                          case 7:
//                              tds += "<td style='width:5%;'align='center' >";
//                              tds += msg.d[z].SelfMobile;
//                              tds += "</td>";
//                              break;    
                        }
                    }
                tds += '</tr>';              
                if ($('tbody', this).length > 0) 
                {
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

//        function fnListOfStudent()
//        {
//            window.open("AdmitCardCrystalReport.aspx","_blank");       
        //        }
        function fnListOfStudent() {
            $('#btndownload').attr('disabled', true);

            var enter = 1;
            $('#wait').show();
            $.ajax({
                type: "POST",
                data: "{StudentCode: '" + $('#txtstudent').text() + "',Semester:'" + $('#ddlsemester option:selected').text() + "'}",
                url: "AdmitCard.aspx/CreateAdmitCard",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    getExcelFile(0);
                    $('#wait').hide();
                },
                error: function (msg) {
                    jAlert('Error while creating file.', 'Error Message', function (r) {
                        $('#btnsubmit').focus();
                    });
                    document.body.style.cursor = "default";

                }
            });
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
            //            ifr = "";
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

            content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=StudentAdmitCard.html'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
            frameWindow.document.open();
            frameWindow.document.write(content);
            frameWindow.document.close();
        }
        function fnCreateMarksheet()
        { 
            document.body.style.cursor = "wait";                   
            $('#btndownload').attr('disabled', 'disabled');            
            $.ajax
            ({
                type: "POST",
                url: "AdmitCard.aspx/CreateMarksheet",  
                data:"{}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function(msg)
                {
                     document.body.style.cursor = "default";
                     if(msg!=null)
                     {
                        if(msg.d!=null && msg.d!="")
                        {
                            if(msg.d =="Success")
                            {
                                jAlert('Student Admit Card Created.', 'Information Message', function(r) 
                                {
//                                     getExcelFile(0);
//                                     $('#btnclear').focus();
                                });
                            }
                            else
                            {
                                jAlert('Error while creating file.', 'Information Message', function(r)
                                {
                                     $('#btndownload').attr('disabled', null);
                                     $('#btndownload').focus();
                                 });
                            }
                        }
                     }
                },
                error: function(msg) 
                {
                     jAlert('Error while creating file.', 'Error Message', function(r) 
                     {
                         $('#btnsubmit').focus();
                     });
                     document.body.style.cursor = "default";
                     $('#btndownload').attr('disabled', 'disabled');
                }
            });
            
        }
        function ClearForm() 
        {
            $('#ddlbatch').val("0");
            $('#btndownload').attr('disabled', 'disabled');
            $('#btnview').attr('disabled', 'disabled');
            deleteRow('autocompleteTable');
            $('#hiddenBatchId')[0].value="";
            $('#btnsubmit').attr('disabled', null);
            $('#txtacadmicyear2')[0].value = "";
            $('#txtacadmicyear1')[0].value = "";
            $('#ddlclass').get(0).options.length=0
            $('#ddlclass').get(0).options[0] = new Option("Select", "0");
            $('#ddldivision').val("0");
            $('#txtbatchfor')[0].innerHTML = "";
            $('#ddlbatch').focus();
        }   
        function OnChkfmClick(control)
        {
        
        }
        function OnRadioClick(ratio)
        {
            $('#ddlbatch').focus();
          $('#ddlbatch').val("0");
          $('#ddlclass').val("0");
            var Access = '<%= Session["Access"] %>';
		    if(Access.toLowerCase()=="f" ||Access.toLowerCase()=="m")
		    $('#btnsubmit').attr('disabled', null);
		    $('#btnview').attr('disabled', 'disabled');
            if(ratio.value == 1)
            {
                $('#ddlbatch').focus();
                $('#ddlclass').val("0");
                $('#ddldivision').val("0");
                deleteRow('autocompleteTable');
            }
            else if(ratio.value == 2)
            {
                $('#ddlbatch').focus();
                $('#ddlbatch').val("0");    
                $('#ddlclass').val("0");
                $('#ddldivision').val("0");
                deleteRow('autocompleteTable');
                $('#rbtall').attr('checked',true)
                $('#rbtf').attr('disabled',true)
                $('#rbtm').attr('disabled',true)
            }
        }
    function fngetsem_() {
        debugger;
        $.ajax({
            type: "POST",
            url: "AdmitCard.aspx/fngetsem_",
            data: "{}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                if (msg.d.length > 0 || msg.d[0] != "") {
                    $('#ddlsemester').children('option').remove();
                    //                        $("#ddlbatch").append('<option value="0">Select</option>');
                    for (var i = 0; i < msg.d.length; i++) {
                        $("#ddlsemester").append("<option value ='" + msg.d[i].ID + "'>" + (msg.d[i].Exam).toUpperCase() + "</option>");
                    }

                }


            },
            error: function (msg) {
                jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                });
                return;
            }
        });

    }
</script>
    <style>

        #sank
        {
            animation: color-change 1s infinite;
            font-size: 20px;
        }
        @keyframes color-change {
  0% { color: red; }
  50% { color: blue; }
  100% { color: red; }
}
    </style>

    <input type="hidden" id="hiddenBatchId" enableviewstate="true" />
  <%--  <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Examination >> Print Admit Card</span>--%>
    <div class="header" style="background-color:#fff;color:FloralWhite;display:none;">
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
            name="Chknewupdate" style="display:none;" />&nbsp;&nbsp; <input type="radio" value="2" id="rbtexisting"
                class="inputRadio" onclick="OnRadioClick(this);" name="Chknewupdate" style="display:none;" />&nbsp;&nbsp;
    </div>
    <div class="form">
        <table class="data-table" style="width: 100%;" id="table2">
            <tr>
                <td class="Label" align="right" style="width: 35%;">
                    Section &nbsp;&nbsp;
                </td>
                <td style="width: 15%">
                    <select id="ddlbatch" style="width: 135px;" name="D1" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="Label" id="txtbatchfor" align="left" colspan="2" style="display:none;">
                </td>
        
          
                <td class="Label" align="right">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                    <select id="ddlclass" style="width: 140px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
            <td class="Label" align="right" style="width: 35%;">
                    Division&nbsp;&nbsp;
                </td>
                <td style="width: 15%">
                    <select id="ddldivision" style="width: 135px;" class="form-control input-sm">
                    <option>Select</option>
                    </select>
                </td>
          
                <td class="Label" align="right">
                    Semester&nbsp;
                </td>
                <td class="Label" align="left" >
                    <%--<select class="form-control input-sm" id="ddlsemester" style="width: 140px;" onchange="fnClearsubjectocde();">

                     <option value="3">Periodic Test 1</option>
                        <option value="1">Term 1</option>
                       <option value="4">Periodic Test 2</option>
                        <option value="2">Term 2</option>

                    </select>--%>
                    <select id="ddlsemester" style="width: 140px;" class="form-control input-sm" onchange="fnClearsubjectocde();">
                    <option value="0">Select</option>
                    </select>
                </td>
                   
            </tr>
                       <tr>
                <td colspan="4" align="center">
            <span style="color:Red; font-weight:bold;">Note :For Printing 3 Admit Card Set <u> Scale 70 on A4 Size.</u>&emsp;&emsp;&emsp;</span>
            </td>
            </tr>
      <%--      <tr class="Label" align="center">
                 <td id="sank"><b>For Printing 3 Admit Card Set <u>Scale 70 on A4 Size.</u></b></td>
            </tr>--%>
            <tr id="reopen">
            <td class="Label" align="right">
                    re-open on&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" colspan="2">
                   <input id="txtreopen" onfocus="DoFocus(this);" value="" MaxLength="8" Text="00:00"  onblur="DoBlur(this);" class="inputText" style="width: 140px"/>
                </td>
            </tr>
            <tr id="time" style="display:none;">
            <td class="Label" align="right">
                    School Timing&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" colspan="2">
                   
                   <input id="txtacadmicyear1" placeholder="hh:mm AM" onfocus="DoFocus(this);" maxlength="10" onblur="DoBlur(this);" class="inputText"
                        style="width: 100px;"/>
                    <span>-</span>
                    <input id="txtacadmicyear2" placeholder="hh:mm PM" maxlength="10" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        style="width: 100px;" />
                </td>
            </tr>
            <tr id="GENDER" style="display:none;">
                <td class="Label" align="right">
                    Gender&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" colspan="2">
                    <input type="radio" value="1" id="rbtf"class="inputRadio" onclick="OnChkfmClick(this);"
                        name="Chkfm" />&nbsp;&nbsp;Female
                    <input type="radio" value="2" id="rbtm" class="inputRadio"
                            onclick="OnChkfmClick(this);" name="Chkfm" />&nbsp;&nbsp;Male
                    <input type="radio" value="3" id="rbtall" class="inputRadio"
                            onclick="OnChkfmClick(this);"  checked="checked"  name="Chkfm" />&nbsp;&nbsp;All
                </td>
            </tr>
            <tr>
                <td align="center" colspan="6">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdataforEntry();" />
                    <input class="button" id="btndownload" value="DownLoad" type="button" disabled="disabled"
                        onclick="fnListOfStudent();" />
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="data-table" align="center" style="width: 80%; display: none;">
            <tr align="center">
                <td style="width: 5%;color:Blue;">
                    <b>Sr No</b>
                </td>
                <td style="width: 10%;color:Blue;" align="left">
                    <b> Enrollment No</b>
                </td>
                <td style="width: 20%;color:Blue;" align="left">
                    <b>Student Name</b>
                </td>
                <td style="width: 5%;color:Blue;" align="left">
                    <b>Roll No</b>
                </td>
                <td style="width: 5%;color:Blue;" align="left">
                    <b>Class/Div</b>
                </td>
                
                <%--  <td style="width: 15%;">
                    Contact
                </td>--%>
            </tr>
        </table>
    </div>

    <div align="center" id="wait" style="display: none;">
        <div id="ChaleKy" style="width: 100vw;height: 100vh;position: fixed;top: 0px;left: 0px;z-index: 1000;display: flex;justify-content: center;align-items: center;background-color: rgba(0, 0, 0, 0.5);">
        <img src="../img/loader.gif" style="width: 80px; height: 80px;"></div>
    </div>

</asp:Content>

