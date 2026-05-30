<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="BonafiedCertificate.aspx.cs" Inherits="Document_BonafiedCertificate" 
     %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <style>
        a
        {
            color: #E8FAFA;
        }
        a:hover
        {
            color: #ABD5DA;
            text-decoration: none;
        }
    </style>
    <script type="text/javascript" language="javascript">
        $(document).ready(function() 
        {
                        $('#ddlbatch').focus();
            $('#txtdate')[0].innerHTML = fngetTodaysDate();
            $('#ddlbatch').val("0");
            fngetbatchcode("1");
            $('#ddlbatch').bind('change', function() 
		    {
			    deleteRow('autocompleteTable'); 
			    if ($(this).val() != "0") 
			    { 
				    fngetStandard($('#ddlbatch option:selected').text());
			    }
		    });
            $('#txtstudent').bind('keyup', function(e) 
            {
                if($('#txtstudent')[0].value!="" && $('#txtstudent')[0].value.toLowerCase()!="yyy")
                {
                   if($('#ddlbatch option:selected').val() !="0")
                   {
                       if($('#txtstudent')[0].value.length>=1)
                       {
                            fngetStudentCode($('#txtstudent'));
                       }
                   }    
                }
            });
             $('#ddlclass').bind("change", function() {
                if ($(this).val() != "0") {
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                }
            });
            $('#txtstudent').bind('keydown', function(e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtstudent')[0].value != "" && $('#txtstudent')[0].value.toLowerCase()!="yyy") {
                        fngetStudentCodeOnEnter($('#txtstudent'));
                    }   
                }
            });
        });
         function fngetStudentCodeOnEnter(control) {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetstudentCodeByClassOnEnter",
                data: "{surname:'"+$(control)[0].value+"',Class:''}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                   if(msg!=null)
                        if(msg.d!="" && msg.d!=null){
                            if(msg.d.length>0){
                                $(control)[0].value = msg.d[0].StudentCode;
                                $('#txtname')[0].innerHTML=msg.d[0].Name+' '+msg.d[0].FatherName+' '+msg.d[0].SurName;
                                $('#ddlbatch')[0].value = msg.d[0].BatchCode;                            
                                $('#hiddenBatchID')[0].value = msg.d[0].BatchID;
                                $('#txtbatchfor')[0].innerHTML =msg.d[0].BatchFor;
                                //fnGetClass(msg.d[0].Class);
//                                $('#txtdivision')[0].value=msg.d[0].Division;
                                
                            }
                    }
                },
                error: function(msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
                    });
                    return;
                }
            });
         }           
         function fngetStudentCode(control) {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetstudentCodeByBatch",
                data: "{surname:'"+$(control)[0].value+"',Batch:'"+$('#hiddenBatchID')[0].value+"'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    $(control).autocomplete
                    ({
                        source: msg.d,
                        select: function(event, ui) {
                            var loc_array = ui.item.value.split('|');
                            $(control)[0].value = LTrim(RTrim(loc_array[0]));
                            $('#txtname')[0].innerHTML=LTrim(RTrim(loc_array[2]))+' '+LTrim(RTrim(loc_array[3]))+' '+LTrim(RTrim(loc_array[1]));
                            $('#ddlbatch')[0].value = LTrim(RTrim(loc_array[4]));                            
                            $('#hiddenBatchID')[0].value = LTrim(RTrim(loc_array[5]));
                            $('#txtbatchfor')[0].innerHTML = LTrim(RTrim(loc_array[6]));
                            //fnGetClass(LTrim(RTrim(loc_array[7])));
//                            $('#txtdivision')[0].value=LTrim(RTrim(loc_array[8]));
                            fngetSubjectCode($('#txtsubjectCode'));
                            return false;
                        }
                    });
                },
                error: function(msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
                    });
                    return;
                }
            });
        }        
        function fngetBatchCode(control) {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetBatchCodeOnKeyEnter",
                data: "{BatchCode:'"+$(control)[0].value+"'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    $(control).autocomplete({ source: msg.d,
                        select: function(event, ui) {
                            var loc_array = ui.item.value.split('|');
                            if (loc_array.length > 0) {
                                $(control)[0].value = LTrim(RTrim(loc_array[0]));
                                $('#txtbatchfor')[0].innerHTML = LTrim(RTrim(loc_array[1]));
                                $('#hiddenBatchID')[0].value = LTrim(RTrim(loc_array[5]));
                               // fnGetClass(0);
                               $('#ddlclass').focus();
                             }
                            return false;
                        }
                    });
                },
                error: function(msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
                        control.focus();
                        //$('#trstd').hide();
                    });
                    return;
                }
            });
        }          
 
        function fnGreesheet(){
            if ($('#ddlbatch option:selected').val() == "0") {
                jAlert('Please select batch', 'Information Message', function(r) {
                    
                    $('#ddlbatch').focus();
                    $('#btnsubmit').prop('disabled',null);
                });
                return;
            }
           
           if ($('#ddlclass option:selected').val() == "0") {
                jAlert('Please select class', 'Information Message', function(r) {
                    
                    $('#ddlclass').focus();
                    $('#btnsubmit').prop('disabled',null);
                });
                return;
            }
             //call ajax methode tom update
            $('#autocompleteTable').show();
            //delete row from table
           // $('#d')[0].value=0;
            deleteRow('autocompleteTable');
            $.ajax({
                type: "POST",
                url: "BonafiedCertificate.aspx/GetstudentDetails",
                data: "{BatchCode:'" + $('#ddlbatch option:selected').text() + "',ClassID:'"+$('#ddlclass option:selected').val()+"',Division:'"+ $('#ddldivision option:selected').text() +"',student:'"+ $('#txtstudent')[0].value+"',Isupdate:'"+$('input[name=radiobutton]:checked').val()+"'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if(msg!=null){
                        if(msg.d!=null){
                            if(msg.d.length>0){
                                addTableRow('#autocompleteTable',msg);
                                //enable download button
                                $('#btndownload').prop('disabled', null);
                               
                            }
                            else{
                              jAlert('Record not found.', 'Information Message', function(r) {
                                //disabled download button
                                $('#btndownload').attr('disabled', 'disabled');
                               
                              });return; 
                            }
                        }
                        else{
                            jAlert('Record not found.', 'Information Message', function(r) {
                                //disabled download button
                                $('#btndownload').attr('disabled', 'disabled');
                                
                            });return; 
                        }
                    }
                    else{
                       jAlert('Record not found.', 'Information Message', function(r)
                       {
                            //disabled download button
                                $('#btndownload').attr('disabled', 'disabled');
                               
                       });return; 
                    }
                },
                error:function(msg)
                {
                     jAlert('Error while generating result.', 'Error generation','Error Message', function(r) 
                     {
                        $('#btndownload').attr('disabled', 'disabled');
                        
                    });
                    return;
                }
             });   
        }
        //add /del col in table
        function addTableRow(jQtable, msg) {
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

         for(var z=0;z< msg.d.length;z++){   
            var count = table.rows.length;
            jQtable.each(function() {
                var $table = $(this);
                // Number of td's in the last table row         
                var n = $('tr:last td', this).length + 1;
                var tds;
                if (((count) % 2) === 0)
                    tds = "<tr class='odd'>";
                else
                    tds = "<tr class='even'>";
                 
                    for (var i = 0; i < n+1; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:2%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:3%;'align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                          case 4:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += "<a href='#' onclick='fndownload("+msg.d[z].StudentCode+");' class='table-edits' title='Download File'></a>"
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
     
        function ClearForm() 
        {          
            deleteRow('autocompleteTable');          
            $('#txtstudent')[0].value = "YYY";
            fngetbatchcode("1");
            $('#ddlclass').get(0).options.length=0
            $('#ddlclass').get(0).options[0] = new Option("Select", "0");   
             $('#ddlbatch').val("0");
            $('#ddldivision').get(0).options.length=0
            $('#ddldivision').get(0).options[0] = new Option("Select", "0");
            $('#ddlbatch').focus();
        }
        function fndownload(studentcode)
        { 
           $.ajax
           ({
                type: "POST",
                url: "BonafiedCertificate.aspx/CreateBonafiedCertificateForm",
                data:"{studentcode:'"+studentcode+"'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function(msg) 
                {
                    if(msg!=null)
                    {
                        if(msg.d!="")
                        {
                            if(msg.d=="Success")
                            {
                                jAlert('  File Created.', 'Information Message', function(r) {
                                    //                                    window.open("BonafideCertificateCrystalReport.aspx");
                                    window.open('../reports/ReportViewer.aspx?FileName=BonafideCertificate.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                                });
                            }
                            else
                            {
                                jAlert('Error while creating file.', 'Information Message', function(r) 
                                {
                                });
                            }    
                        }
                        else
                        {
                             jAlert('Error Occured', 'Information Message', function(r) {
                             });
                        }   
                    }
                    else{
                         jAlert('Error Occured', 'Information Message', function(r) {
                         });
                    }    
                },
                error: function() {
                }
            });
        }
        
        function getExcelFile(FileId) {
            var frmWindow = getIFrameWindow();
            var fileName = frmWindow.document.getElementById("fileId");

            fileName.value = 0;//encodeURI(FileId);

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
            var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=BonafideCertificate.doc'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
            frameWindow.document.open();
            frameWindow.document.write(content);
            frameWindow.document.close();
        }

      
        function OnChangecheckbox(checkbox)
        {
            if(checkbox.value == "3") 
            {
                $('#rbtprimary').attr('checked', 'checked');
                $('#rbtsecondary').prop('checked', null);
                fngetBatchCode($('#ddlbatch'),"3,4,5,6");
            }
            else
            {
                $('#rbtsecondary').attr('checked', 'checked');
                $('#rbtprimary').prop('checked', null);
                fngetBatchCode($('#ddlbatch'),"7,8,9,10,11,12");
            }
            $('#ddlclass').focus();
        }
        
       
        function OnRadioClick(radio)
        {
            var textbox = $(this)[0];
            if (textbox.alt == "")
                textbox.value = "";
            else
                textbox.value = "000";
                
            var Access = '<%= Session["Access"] %>';
            if(Access.toLowerCase()=="f" || Access.toLowerCase()=="m")
                $('#btnsubmit').prop('disabled',null);                    
            $('#ddlclass').val("0");    
            $('#ddlclass').get(0).options.length=0
            $('#ddlclass').get(0).options[0] = new Option("Select", "0");   
            $('#ddldivision').val("0");    
            $('#ddldivision').get(0).options.length=0
            $('#ddldivision').get(0).options[0] = new Option("Select", "0");     
            if (radio.value == "2") 
            {
                $('#ddlbatch').focus();
                $('#rbtexisting').attr('checked','checked');
                $('#rbtnew').prop('checked',null); 
                
            }
            else 
            {
                $('#rbtnew').attr('checked', 'checked');
                $('#rbtexisting').prop('checked', null);
                $('#ddlclass').get(0).options.length=0
                $('#ddlclass').get(0).options[0] = new Option("Select", "0");
            }
             $('#btnsubmit').prop('disabled',null);
        }       
    </script>

    <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
           Documents >> Bonafide Certificate </span>
        <div class="header" style="padding-left: 36%; background-color: #060613">
        <table style="font-size: 16px;">
            <tr>
                <td id="g43" <%--style="display: none;"--%>>
                    <a href="BonafiedRequestForm.aspx">
                        <input type="radio" value="9" id="rbtmonth" class="inputRadio" name="menu" onclick="window.open('BonafiedRequestForm.aspx','_self');" />&nbsp;&nbsp;Bonafide Request Form
                        &nbsp;&nbsp;</a>
                </td>
                <td id="g44" <%--style="display: none;"--%>>
                    <a href="BonafiedCertificate.aspx">
                        <input type="radio" checked="checked" value="3" id="rbtcomputer" class="inputRadio"
                            name="menu" onclick="window.open('BonafiedCertificate.aspx','_self');" />&nbsp;&nbsp;Bonafide Certificate
                        &nbsp;&nbsp;</a>
                </td>
                <td id="g45" <%--style="display: none;"--%>>
                    <a href="BonafiedReport.aspx">
                        <input type="radio" value="13" id="Radio3" class="inputRadio"
                            name="menu" onclick="window.open('BonafiedReport.aspx','_self');" />&nbsp;&nbsp;Bonafide Report
                        &nbsp;&nbsp;</a>
                </td>
            </tr>
        </table>
    </div>
    <div class="header" style="background-color:#D6E5F5;padding-left: 34%;">
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
            onclick="OnRadioClick(this);" />&nbsp;&nbsp;NEW CERTIFICATE&nbsp;&nbsp;<input type="radio" value="2"
                id="rbtexisting" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" />&nbsp;&nbsp;DUPLICATE
        CERTIFICATE
    </div>
    <div class="form">
        <table class="data-table" width="90%" id="table1">
            <tr>
                <td class="Label" align="right" style="width: 466px">
                    Date&nbsp;&nbsp;
                </td>
                <td class="Label" id="txtdate" colspan="3">
                </td>
            </tr>
           <%-- <tr>
                <td align="justify" colspan="4" valign="middle" style="padding-left: 300px;">
                    <input name="degreejunior" type="checkbox" id="rbtprimary" checked="checked" value="3"
                        onclick="OnChangecheckbox(this);" />&nbsp;&nbsp;PRIMARY&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<input
                            type="checkbox" name="degreejunior" id="rbtsecondary" value="4" onclick="OnChangecheckbox(this);" />&nbsp;&nbsp;SECONDARY
                </td>
            </tr>--%>
            <tr>
                <td class="Label" align="right" style="width: 466px">
                    Batch &nbsp;&nbsp;
                </td>
                <td class="Label" style="width: 130px;">
                    <select id="ddlbatch" style="width: 140px;" name="D1" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="Label" id="txtbatchfor" colspan="2">
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 466px">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="width: 10%;">
                    <select id="ddlclass" style="width: 140px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
            <td class="Label" align="right" style="width: 466px" >
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                    <select id="ddldivision" style="width: 140px;" class="form-control input-sm">
                        <option>Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 466px">
                    Student Code&nbsp;&nbsp;
                </td>
                <td class="Label" style="width: 25%;">
                    <input id="txtstudent" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        value="YYY" style="width:140px"/>
                </td>
                <td class="Label" id="txtname" colspan="2">
                </td>
            </tr>
            <tr>
                <td colspan="4" style="height: 10px;">
                </td>
            </tr>
            <tr style="width:100%">
                <td colspan="4" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fnGreesheet();" />
                    <%-- <input class="button" id="btnview" value="Display File" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" style="display: none;" />--%>
                    <%--<input class="button" id="btndownload" value="DownLoad File" type="button" disabled="disabled"
                        onclick="fndownload();" />--%>
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="ClearForm();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
            <tr>
                <td colspan="4">
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="data-table" align="center" style="width: 80%;">
            <tr>
                <td class="Label" style="width: 5px;">
                    Sr
                </td>
                <td class="Label" style="width: 5px;">
                    RN
                </td>
                <td class="Label" style="width: 10px;">
                    Code
                </td>
                <td class="Label" align="center" style="width: 20px;">
                    Name
                </td>
                <td class="Label" align="center" style="width: 10px;">
                    STD
                </td>
                <td class="Label">
                Download
                </td>
            </tr>
        </table>
    </div>
    <div align="center" id="wait" style="display: none;"> 
           <div id="ChaleKy" style="width: 100vw;height: 100vh;position: fixed;top: 0px;left: 0px;z-index: 1000;display: flex;justify-content: center;align-items: center;background-color: rgba(0, 0, 0, 0.5);">
        <img src="../img/loader.gif" style="width: 80px; height: 80px;"></div>  
        </div>
</asp:Content>
