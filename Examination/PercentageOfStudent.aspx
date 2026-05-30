<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="PercentageOfStudent.aspx.cs" Inherits="Reports_PercentageOfStudent" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script type="text/javascript">
    $(document).ready(function () {

        $('#txtdate').mask("99/99/9999", {placeholder:'dd/mm/yyyy'});
        $('#txtdate')[0].value = fngetDate();
        $('#ddlbatch').focus();
        fngetbatchcode("3");

        $('#ddlbatch').bind('change', function () {
            debugger;
            if ($(this).val() != "0") {

                fngetStandard($('#ddlbatch option:selected').text());

            }
        });
        $('#ddlclass').bind('change', function () {
            debugger;
            if ($(this).val() != "0") {

                fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);

            }
        });
    });
    function getpercentage() {
        debugger;
        if ($('#ddlbatch option:selected').val() == "0") {
            jAlert('Please select Section', 'Information Message', function (r) {
                $('#ddlbatch').focus();
            });
            return;
        }
        $.ajax({
            type: "POST",
            url: "PercentageOfStudent.aspx/getdetails",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            data: "{batch:'" + $('#ddlbatch option:selected').text() + "',classs:'" + $('#ddlclass option:selected').text() + "',division:'" + $('#ddldivision option:selected').text() + "'}",
            success: function (msg) {
                debugger;
                if (msg.d.length > 0) {
                    deleteRow('table2');
                    addTableRow('#table2', msg);
                    $('#table2').show();
                    $('#btndisplay').attr('disabled',false);
                }
                else {
                    jAlert('Record not found.', 'Information Message', function (r) {

                    });
                }
            },
            error: function (msg) {
                alert(msg.d);
                $('#table2').hide();
                $('#txtdate').focus();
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
    //add /del col in table
    function addTableRow(jQtable, msg) {
        debugger;
        var table = document.getElementById(jQtable.replace('#', ''));
        jQtable = $(jQtable);

        for (var z = 0; z < msg.d.length; z++) {
            debugger;
            var count = table.rows.length;
            jQtable.each(function () {
                debugger;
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
                            tds += msg.d[z].ClassFor;
                            tds += "</td>";
                            break;
                        //                        case 2: 
                        //                            tds += "<td style='width:5%;'align='left' >"; 
                        //                            tds += msg.d[z].BatchCode; 
                        //                            tds += "</td>"; 
                        //                            break; 
                        case 2:
                            tds += "<td style='width:5%;'align='center' >";
                            tds += msg.d[z].BatchCode1;
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:5%;'align='center' >";
                            tds += msg.d[z].BankName;
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='width:5%;'align='center' >";
                            tds += msg.d[z].BatchCodeNEW;
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='width:5%;'align='center' >";
                            tds += msg.d[z].BirthPlace;
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='width:5%;'align='center' >";
                            tds += msg.d[z].Board;
                            tds += "</td>";
                            break;
                        case 7:
                            tds += "<td style='width:5%;'align='center' >";
                            tds += msg.d[z].Blood_Gr;
                            tds += "</td>";
                            break;
                        case 8:
                            tds += "<td style='width:5%;'align='center' >";
                            tds += msg.d[z].Author;
                            tds += "</td>";
                            break;
                        case 9:
                            tds += "<td style='width:5%;'align='center' >";
                            tds += msg.d[z].City;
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
    function display() {
        $.ajax({
            type: "POST",
            url: "PercentageOfStudent.aspx/view",
            data: "{}",
            contentType: "application/json; charset-utf=8",
            dataType: "json",
            success: function (msg) {
                window.open('../Reports/ReportViewer.aspx?FileName=Annual_reportofStudent.html', null, 'status:no;dialogWidth:1024px;dialogHeight:620px;dialogHide:true;help:no;scroll:yes');
             },
            error: function (msg) { }
        });
    }

</script>
<%-- <span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
         Examination >> Annual Exam Report Percentage Wise</span>--%>
        <div class="form">
        <table id="tabel1" class="table table-bordered table-condensed" width="100%">
        <tr>
        <td class="Label" align="right" style="width:43%;">Date&nbsp;&nbsp
        </td>
        <td>
        <input id="txtdate" class="form-control input-sm inputText" placeholder="dd/mm/yyyy" style="width:150px;" />
        </td>
        </tr>
        <tr>
        <td class="Label" align="right">Section&nbsp;&nbsp;</td>
        <td>
        <select id="ddlbatch" style="width:150px;" class="form-control input-sm">
        <option value="0">Select</option></select>
        </td>
        </tr>
        <tr>
        <td class="Label" align="right">Standard&nbsp;&nbsp</td>
        <td>
        <select id="ddlclass" style="width:150px;" class="form-control input-sm">
        <option value="0">Select</option></select>
        </td>
        </tr>
                <tr>
        <td class="Label" align="right">Division&nbsp;&nbsp</td>
        <td>
        <select id="ddldivision" style="width:150px;" class="form-control input-sm">
        <option value="0">Select</option></select>
        </td>
        </tr>
        <tr>
        <td colspan="4" align="center">
         <input class="button" id="btnsubmit" value="Submit" type="button" onclick="getpercentage();" />
               <input class="button" id="btndisplay" value="Display" type="button" onclick="display();" disabled="disabled" />  
                    <input class="button" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
        </td>
        </tr>
        </table>

        <table id="table2"class="table table-bordered table-condensed" width="100%" style="display:none;">
       <tr>
       <td align="center">
   
           <b>SR.NO</b></td>
       <td align="center">
      
           <b>Class</b></td>
     
 
       <td align="center"><b><33%</b></td>
          <td align="center"><b>33% - 40%</b></td>
             <td align="center"><b>41% - 50%</b></td>
                <td align="center"><b>51% - 60%</b></td>
                   <td align="center"><b>61% - 70%</b></td>
                      <td align="center"><b>71% - 80%</b></td>
          <td align="center"><b>81% - 90%</b></td>
             <td align="center"><b>91% - 100%</b></td>
       </tr>
        </table>
        </div>
</asp:Content>

