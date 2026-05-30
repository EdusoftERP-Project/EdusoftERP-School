<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="Index.aspx.cs" Inherits="Master_Index" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        MOBILE APP >> PAGE NUMBER </span>
        <div class="header" style="padding-left:0%;">
        <table style="font-size: 16px;" align="center">
            <tr>
              <td id="g41" <%--style="display:none;"--%>>
              <label id="lblBookmaster" style="color:White;">
             
                 <input type="radio" value="9" id="Bookmaster"  class="inputRadio" 
                name="menu" onclick="window.open('Studentstudybookmaster.aspx','_self');" />&nbsp;&nbsp;BOOK NAME&nbsp;&nbsp;
                </label>
              </td>
              <td id="g42" <%--style="display:none;"--%>>
              <label id="lblHeadmaster" style="color:White;">
             
               <input type="radio" value="3"  id="Headmaster" class="inputRadio"  
               name="menu" onclick="window.open('modulemaster.aspx','_self');" />&nbsp;&nbsp;TOPIC NAME&nbsp;&nbsp
               </label>
              </td>
              <td id="Td2" <%--style="display:none;"--%>>
              <label id="lblIndexmaster" style="color:White;">
                <input type="radio" value="3"  id="Indexmaster" class="inputRadio" checked="checked"
               name="menu" onclick="window.open('Index.aspx','_self');" />&nbsp;&nbsp;PAGE NUMBER</label>
              </td>
             </tr>
          </table>
           </div>        
    <div class="header" style="background-color: #D6E5F5; color: #050D14;">
        <label id="lbladdition">
            <input type="radio" value="1" id="addition" checked="checked" class="inputRadio" name="radiobutton"
                onclick="OnRadioClick(this);" />&nbsp;&nbsp;CREATE&nbsp;&nbsp;</label>
        <label id="lblupdation">
            <input type="radio" value="2" id="updation" class="inputRadio" name="radiobutton"
                onclick="OnRadioClick(this);" />&nbsp;&nbsp;UPDATE&nbsp;&nbsp;
        </label>        
    </div>
   <div>
    <table id="table1" class="data-table" style="width: 50%; margin: 0px auto" align="center">
    <tr>
    <td style="height: 5px;" align="right" colspan="1">
    <label>
    Section:
    </label>
    </td>
      <td align="left">
      <select id="ddlbatch" style="width:134px;" class="form-control input-sm">
      <option value="0">Select</option>
      </select>
    </td>
    <td style="height: 5px;" align="right" colspan="1">
    <label>
    Standard:
    </label>
    </td>
      <td align="left">
      <select id="ddlclass" style="width:134px;" class="form-control input-sm" onchange="fngetbookdetails();">
     <option value="0">Select</option> 
      </select>
    </td>
    </tr>
    <tr>
    <td style="height: 5px;" align="right" colspan="1">
    <label>
    Book Name:
    </label>
    </td>
      <td align="left">
      <select id="ddlbook" style="width:134px;" class="form-control input-sm" onchange="fngetmoduledetails();">
     <option value="0">Select</option> 
      </select>
    </td>
    <td style="height: 5px;" align="right" colspan="1">
    <label>
    Topic Name:
    </label>
    </td>
      <td align="left">
      <select id="ddlmodule" style="width:134px;" class="form-control input-sm">
     <option value="0">Select</option> 
      </select>
    </td>
    </tr>     
    </table>
    <input type="button" id="addtable" value="+" onclick="addTableRow('#table2',1)"/>&emsp;
    <input type="button" id="subtable" value="-" onclick="deleteRow('table2',1)" />
    </div><br />
    <div>
    <table id="table2" class=" table table-condensed table-bordered table-hover table-responsive" style="width: 100%; margin: 0px auto">
    <tr>
    <td>    
    </td>
     <td align="center">
     SR No.
    </td>
     <td align="center">
     PAGE NO.
    </td>     
    </tr>
    </table>
    <table class="data-table" style="width:100%">
            <tr>
                <td align="center">
                    <input class="button" id="btnsubmit" tabindex="-1" value="Submit" type="button" onclick="fninsertbook();" />
                    <input class="button" tabindex="-1" id="btndownload" value="DownLoad File" type="button"
                        disabled="disabled" onclick="fnDownloadFile()" style="display: none;" />
                    <input class="button" tabindex="-1" id="btnclear" value="Clear" type="button" onclick="location.reload();"/>
                 <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />

                </td>
            </tr>
        </table>
    </div>
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            $('#ddlbatch').focus();
            fngetbatchcode($('input[name=radiobutton]:checked').val());
            $('#ddlbatch').bind('change', function () {
                if ($(this).val() != "0") {
                    fngetStandard($('#ddlbatch option:selected').text());
                }
            });

//            $('#ddlclass').bind('change', function () {
//                if ($(this).val() != "0") {
//                    fngetbookdetails(0);
//                }
//            });
                   
            $('#ddlmodule').bind("change", function () {
                
                deleteRow('table2', 0);
                if ($(this).val() != "0") {
                    debugger;
                    if ($('input[name=radiobutton]:checked').val() == "1") {
                        addTableRow('#table2', 0);
                    }
                    if ($('input[name=radiobutton]:checked').val() == "2") {
                        debugger;
                        fnGetExistingDetails();
                    }
                }
            });
         
        });
        
        //      function change() {
        //          $.ajax({
        //          type:"POST",
        //          url:"Index.aspx/",
        //          });
        //      }
        function addTableRow(jQtable, count) {
            debugger;
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            count = table2.rows.length;
            jQtable.each(function () {
                var $table2 = $(this);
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
                            tds += "<td style='width:5%;'align='center'>"
                            tds += createcheckBox(count, "_" + count);
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:10%;'align='center'>";
                            tds += createTextboxwithvalue(count, 'cd', "40px", count);
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:10%;'align='center' >";
                            tds += createTextboxwithvalue(count, "code", "250px", '');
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
            $('#table2 tr:last input:text').each(function (index) {
                var textbox = $(this)[0];
                keypress(textbox);
            });
        }
        function deleteRow(tableID, isCheck) {
            debugger;
            try {
                var table = document.getElementById(tableID);
                var rowCount = table.rows.length;
                for (var i = 1; i < rowCount; i++) {
                    var row = table.rows[i];
                    if (isCheck == 1) {
                        var chkbox = row.cells[0].childNodes[0];
                        if (null != chkbox && true == chkbox.checked) {
                            table.deleteRow(i);
                            rowCount--;
                            i--;
                        }
                    }
                    else {
                        table.deleteRow(i);
                        rowCount--;
                        i--;
                    }
                }
                CheckCellValue(tableID);
            }
            catch (e) {
                alert(e);
            }
        }
        function CheckCellValue(tableID) {
            var table = document.getElementById(tableID);
            var rowCount = table.rows.length;
            var rowNumber = 0;
            for (var i = 0; i < rowCount; i++) {
                var row = table.rows[i];
                var srno = row.childNodes[1];
                if (null != srno) {
                    if (RTrim(LTrim(srno.innerText)) != RTrim(LTrim("Sr No")) && RTrim(LTrim(srno.innerText)) != "") {
                        srno.innerText = parseInt(rowNumber) + 1;
                        rowNumber++;
                    }
                }
            }
        }
        function fninsertbook() {
            var table = document.getElementById('table2');
            var count = table2.rows.length;
            if ($('#ddlbatch option:selected').val() == "0") {
                jAlert('Please select batch', 'Information Message', function (r) {
                    $('#ddlclass').focus();
                });
                return;
            }
            if ($('#ddlclass option:selected').text() == "0") {
                jAlert('Please select class.', 'Information Message', function (r) {
                });
                return;
            }
            if ($('#ddlbook option:selected').text() == "0") {
                jAlert('Please select book.', 'Information Message', function (r) {
                });
                return;
            }
            if ($('#ddlmodule option:selected').text() == "0") {
                jAlert('Please select module.', 'Information Message', function (r) {
                });
                return;
            }
            if (count == 1) {
                alert('Please add course details.');
                return;
            }
            var result;
            var rows = $('#table2 tr:gt(0)');
            if ($('input[name=radiobutton]:checked').val() == "2") {
                FunctionDelete();
            }
            rows.each(function (index) {
                var cd = "", code = "";
                $(this).children("td").each(function () {
                    if (this.childNodes.length > 0) {
                        if (this.childNodes[0].type == "text") {
                            if (this.childNodes[0].name == "cd") {
                                cd = this.childNodes[0].value;
                                if (cd == "") {
                                    jAlert('Please enter subject code', 'Information Message', function (r) {
                                        this.childNodes[0].focus();
                                    });
                                    return;
                                }
                            }
                            else if (this.childNodes[0].name == "code") {
                                code = this.childNodes[0].value;
                                if (code == "") {
                                    jAlert('Please enter title', 'Information Message', function (r) {
                                        this.childNodes[0].focus();
                                    });
                                    return;
                                }
                            }
                            if (code != "") {
                                var ListDetails = [
							$('#ddlbatch option:selected').val(),
							$('#ddlclass option:selected').val(),
							code,
							$('input[name=radiobutton]:checked').val(),
							$('#ddlclass option:selected').text(),
                            $('#ddlbook option:selected').text(),
							cd,
                            $('#ddlmodule option:selected').text()];
                                $('#btnsubmit').prop('disabled', 'disabled');
                                var jsonText = JSON.stringify({ ilist: ListDetails });
                                $.ajax
							({
							    type: "POST",
							    data: jsonText,
							    url: "Index.aspx/InsertupdateCourseDetails",
							    contentType: "application/json; charset=utf-8",
							    dataType: "json",
							    async: false,
							    success: function (msg) {
							        debugger;
							        result = msg.d;
							        jAlert('Record Inserted Successfully', 'Information Message', function (r) {
							            window.location.reload();
							        });
							        return;
							    },
							    error: function (msg) {
							        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
							        });
							        return;
							    }
							});
                            }
                        }
                    }
                });
            });
        }
        function OnRadioClick(ratio) {
            debugger;
            deleteRow('table2', 0);
            //fngetbatchcodes($('input[name=radiobutton]:checked').val());
            $('#ddlbatch').val("0");
            $('#ddlclass').val("0");
            $('#btnsubmit').prop('disabled', null);
            $('#btndownload').attr('disabled', 'disabled');
            if (ratio.value == "2") {
                debugger;
                $('#updation').attr('checked', 'checked');
                $('#addition').prop('checked', null);
                $('#btnsubmit')[0].value = "Update";
                //        $('#ddlclass').get(0).options.length = 0;
                //        $('#ddlclass').get(0).options[0] = new Option("Select", "0");
                //        //fngetbatchcodes($('input[name=radiobutton]:checked').val());
                $('#btndownload').hide();
                $('#ddlbatch').val("0");
            }
            else {
                $('#btnsubmit')[0].value = "Submit";
                $('#addition').attr('checked', 'checked');
                $('#updation').prop('checked', null);
                $('#btndownload').hide();
                $('#ddlclass').get(0).options.length = 0
                $('#ddlclass').get(0).options[0] = new Option("Select", "0");
            }
            $('#ddlclass').focus();
        }
        function fnGetExistingDetails() {
            debugger;
            if ($('#ddlbatch option:selected').val() != "0") {
                if ($('#ddlclass option:selected').text() == "0") {
                    jAlert('Please select class.', 'Error Message', function (r) {
                    });
                    return;
                }
                if ($('#ddlbook option:selected').val() != "0") {
                    if ($('#ddlmodule option:selected').text() == "0") {
                        jAlert('Please select module.', 'Error Message', function (r) {
                        });
                        return;
                    }
                    $.ajax({
                        type: "POST",
                        url: "Index.aspx/GetExistingCourseDetails",
                        data: "{BatchCode:'" + $('#ddlbatch option:selected').val() + "',strclass:'" + $('#ddlclass option:selected').text() + "',book:'" + $('#ddlbook option:selected').text() + "',module:'" + $('#ddlmodule option:selected').text() + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            if (msg.d.length > 0) {
                                addTableRowwithvalue('#table2', msg);
                                $('#btndownload').prop('disabled', null);
                            } else {
                                deleteRow('table2', 0);
                                jAlert('Record not found', 'Information Message', function (r) { //$('#txtbatchno').focus();
                                });

                            }
                        },
                        error: function () {
                            jAlert('Loading Error', 'Error Message', function (r) { deleteRow('table2', 0); });
                        }
                    });
                }
            }
        }
            function addTableRowwithvalue(jQtable, msg) {
                debugger;
                deleteRow('table2', 0);
                var table = document.getElementById(jQtable.replace('#', ''));
                jQtable = $(jQtable);
                for (var z = 0; z < msg.d.length; z++) {
                    var count = table2.rows.length;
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
                                    tds += "<td style='width:5%;'align='center'>";
                                    tds += createcheckBox(count, "_" + count);
                                    tds += "</td>";
                                    break;
                                case 1:
                                    tds += "<td style=' b  :10%;'align='center'>";
                                    tds += createTextboxwithvalue(count, "cd", "40px", msg.d[z].SubjectCode);
                                    tds += "</td>";
                                    break;
                                case 2:
                                    tds += "<td style='width:10%;'align='center' >";
                                    tds += createTextboxwithvalue(count, "code", "250px", msg.d[z].Title);
                                    tds += "</td>";
                                    break;
                            }
                        }
                        tds += '</tr>';
                        if ($('tbody', this).length > 0)
                            $('tbody', this).append(tds);
                        else
                            $(this).append(tds);
                    });
                }
                $('#table2 input:text').each(function (index) {
                    var textbox = $(this)[0];
                    keypress(textbox);
                });
            }
            function FunctionDelete() {
                $.ajax({
                    type: "POST",
                    url: "Index.aspx/FunctionDelete",
                    data: "{BatchCode:'" + $('#ddlbatch option:selected').val() + "',strclass:'" + $('#ddlclass option:selected').text() + "',book:'" + $('#ddlbook option:selected').text() + "',module:'" + $('#ddlmodule option:selected').text() + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    async: false,
                    success: function (msg) {
                    },
                    error: function () {
                        jAlert('Loading Error', 'Error Message', function (r) { //$('#txtbatchno').focus();
                        });
                    }
                });
            }
            function fngetbookdetails() {
                $.ajax({
                    type: "POST",
                    url: "Index.aspx/getbookdetails",
                    data: "{BatchCode:'" + $('#ddlbatch option:selected').val() + "',strclass:'" + $('#ddlclass option:selected').text() + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    async: false,
                    success: function (msg) {
                        if (msg.d.length > 0 || msg.d[0] != "") {
                            $('#ddlbook').children('option').remove();
                            $("#ddlbook").append('<option value="0">Select</option>');
                            for (var i = 0; i < msg.d.length; i++) {
                                $("#ddlbook").append("<option>" + (msg.d[i].ClassFor).toUpperCase() + "</option>");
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
            
            function fngetmoduledetails() {
                debugger;
                $.ajax({
                    type: "POST",
                    url: "Index.aspx/getmoduledetails",
                    data: "{BatchCode:'" + $('#ddlbatch option:selected').val() + "',strclass:'" + $('#ddlclass option:selected').text() + "',book:'" + $('#ddlbook option:selected').text() + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    async: false,
                    success: function (msg) {
                        if (msg.d.length > 0 || msg.d[0] != "") {
                            $('#ddlmodule').children('option').remove();
                            $("#ddlmodule").append('<option value="0">Select</option>');
                            for (var i = 0; i < msg.d.length; i++) {
                                $("#ddlmodule").append("<option>" + (msg.d[i].ClassFor).toUpperCase() + "</option>");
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
</asp:Content>

