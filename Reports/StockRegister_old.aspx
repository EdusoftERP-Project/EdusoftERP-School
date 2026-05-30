<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="StockRegister.aspx.cs" Inherits="StockRegister"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script type="text/javascript">
        $(document).ready(function() {
//            onclickMenu(32);
//            $('#txtbatchno').bind('keyup', function(e) {
//                if($('#txtbatchno')[0].value!=""){
//                   if($('#txtbatchno')[0].value.length  >=1 ){
//                        fngetBatchCode($('#txtbatchno'));
//                    }    
//                }
        //            });
        var batches = ["Pre-Primary", "Primary", "Secondary"];

        $('#txtbatchno').bind('keyup', function(e) {
        if ($('#txtbatchno')[0].value.length > 1) {
            if ($('#txtbatchno')[0].value != "") {
                $('#txtbatchno').autocomplete({
                        source: batches,
                        select: function(event, ui) {
                            if (ui.item.value == "Pre-Primary") {
                                // $("#ddlclass").remove();
                                $('#ddlclass').children('option').remove();
                                $("#ddlclass").append('<option value="0">----Select----</option>');
                                $("#ddlclass").append('<option value="1">Nursery</option>');
                                $("#ddlclass").append('<option value="2">Jr. KG</option>');
                                $("#ddlclass").append('<option value="3">Sr. KG</option>');
                                return false;
                            }
                            else if (ui.item.value == "Primary") {
                                //                                $("#Pre-Primary").remove();
                                $('#ddlclass').children('option').remove();
                                $("#ddlclass").append('<option value="0">----Select----</option>');
                                $("#ddlclass").append('<option value="4">1</option>');
                                $("#ddlclass").append('<option value="5">2</option>');
                                $("#ddlclass").append('<option value="6">3</option>');
                                $("#ddlclass").append('<option value="7">4</option>');
                                $("#ddlclass").append('<option value="8">5</option>');
                                $("#ddlclass").append('<option value="9">6</option>');
                                $("#ddlclass").append('<option value="10">7</option>');
                                return false;
                            }
                            else if (ui.item.value == "Secondary") {
                                $('#ddlclass').children('option').remove();
                                //                                $("#ddlclass").remove();
                                $("#ddlclass").append('<option value="0">----Select----</option>');
                                $("#ddlclass").append('<option value="11">8</option>');
                                $("#ddlclass").append('<option value="12">9</option>');
                                $("#ddlclass").append('<option value="13">10</option>');
                                return false;

                            }

                        }
                    });
                }
            }
        });
            $('#txtbatchno').bind('keydown', function(e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtbatchno')[0].value == "") {
                        jAlert('Please enter value', 'Information Message', function(r) {
                            $('#txtbatchno').focus();
                        });
                        return;
                    }
                    else {
                        fnGetClass(0);
                    }
                }
            }); 
             $('#txtbatchno').focus();
            });
            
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
                            $(control)[0].value = LTrim(RTrim(loc_array[0])); 
                             return false;
                        }
                     });
                },
                error: function(msg) {
                    jAlert('Error Description:'+msg.d, 'Error Message', function(r) {control.focus();
                    });
                    return;
                }
            });
        }
        
        
        function fnGetClass(selectedval) {
             if(LTrim(RTrim($('#txtbatchno')[0].value))!=""){
                var loc_array =$('#txtbatchno')[0].value.split('|');
                $('#txtbatchno')[0].value = loc_array[0];
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetClasswithBatchCode",
                data: "{BatchCode:'" +  $('#txtbatchno')[0].value+ "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg.d.length > 0) {
                            $('#ddlclass').get(0).options.length=0
                            $('#ddlclass').get(0).options[0] = new Option("Select", "0");
                                                        $.each(msg.d, function(index, item) {
                                $('#ddlclass').get(0).options[$('#ddlclass').get(0).options.length] = new Option(item.strClass, item.Class);
                            });
                            $('#ddlclass').bind("change",function(){
                                fngetdata();
                            });
                            
                            $('#ddlclass').val(selectedval);
                            $('#ddlclass').focus();
                        }
                        else {
                            jAlert('Please create class master', 'Information Message', function(r) {
                                $('#ddlclass').focus();
                            });
                        }
                    },
                    error: function(msg) {
                        jAlert('Loading Error' + msg.d, 'Error Message', function(r) {
                            $('#ddlclass').focus();
                        });
                        return;
                    }
                });
            }
        } 

         function ClearForm() {
           deleteRow('autocompleteTable');
            $('#btndownload').attr('disabled', 'disabled');
            $('#txtbatchno').focus();
            $('#txtbatchno')[0].value="";
            $('#ddlclass').val(0);
        }
       
       function fngetdata() {
            deleteRow('autocompleteTable');
            //$('#tabletotal').hide();
            $.ajax({
                type: "POST",
                data: "{classID:'"+$('#ddlclass option:selected').val()+"'}",
                url: "StockRegister.aspx/GetStockdetails",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg != "null" && msg != null) {
                    if (msg.d != "null" && msg.d != null) {
                        if (msg.d.length > 0) {
                            addTableRow('#autocompleteTable',msg);
                             $('#btndownload').attr('disabled', null);
                           
                        } else {

                            $('#btndownload').attr('disabled', 'disabled');
                           
                            jAlert('Record not found.', 'Information Message', function(r) {
                                $('#txtstartdate').focus();
                            });
                        }
                        }
                    }
                },
                error: function(msg) {
                    alert(msg.d);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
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
                 
                    for (var i = 0; i < n; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Subject;
                                tds += "</td>";
                                break;
                           case 2:
                                tds += "<td style='width:5%;'align='center' >";
                               tds += msg.d[z].Name;
                               tds += "</td>";
                                break;
                             case 4:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Total_Workbook;
                                tds += "</td>";
                                break;  
                            case 5:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].WorkBook_quantity;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].NoteBookName;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Total_notebook;
                                tds += "</td>";
                                break;  
                             case 8:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].NoteBook_quantity;
                                tds += "</td>";
                                break;  
                              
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

          //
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
        
       function fnDownloadFile() {
            $.ajax({
                type: "POST",
                url: "StockRegister.aspx/DownloadFile",
                data: "{strclass:'"+$('#ddlclass option:selected').val()+"'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                
                success: function(msg) {
                        getExcelFile(0);
                },
                error: function() {
                    jAlert('Loading Error', 'Error Message', function(r) { //$('#txtbatchcode').focus();
                     });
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
            var content = "<form id='frmFile' method='post' enctype='application/data' action='../reports/DownloadFileHandler.ashx?FileName=BookOrderDetails.doc'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
            frameWindow.document.open();
            frameWindow.document.write(content);
            frameWindow.document.close();
        }
    </script>

    <input type="hidden" id="hiddenbatchid" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
        Reports >> Stock Register</span>
    <div class="header">
    </div>
    <div class="form">
        <table class="data-table" width="100%" id="table1">
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                    Section Code&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtbatchno" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" />
                </td>
                <td class="Label" align="left" colspan="2">
                    <table>
                        <tr>
                            <td class="Label" style="border:0px;" id="txtbatchfor">
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" colspan="2">
                    <select id="ddlclass" style="width: 130px;">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td colspan="4" style="height: 10px;">
                </td>
            </tr>
            <tr>
                <td colspan="3" align="center">
                    <input class="button" id="btndownload" value="DownLoad File" type="button" disabled="disabled"
                        onclick="fnDownloadFile()" />
                    <input class="button" id="Button4" value="Clear" type="button" onclick="ClearForm();" />
                </td>
            </tr>
        </table>
        <table class="data-table" id="autocompleteTable">
            <tr>
                <td class="Label" style="width: 5%;" align="center">
                    Sr
                </td>
                <td class="Label" style="width: 20%;" align="center">
                    Subject
                </td>
                <td class="Label" style="width: 25%;" align="center">
                    Work Book
                </td>
                <td class="Label" style="width: 10%;" align="center">
                    Total Quantity
                </td>
                <td class="Label" style="width: 10%;" align="center">
                    Available Quantity
                </td>
                <td class="Label" style="width: 25%;" align="center">
                    Note Book
                </td>
                <td class="Label" style="width: 10%;" align="center">
                    Total Quantity
                </td>
                <td class="Label" style="width: 10%;" align="center">
                    Available Quantity
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
