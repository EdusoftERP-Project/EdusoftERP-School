<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="StudentCourseVideoUpload.aspx.cs" Inherits="Entry_StudentCourseVideoUpload" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            debugger;
            fngetbatchcode("3");

            fndestination();

            $('#ddlbatch').bind('change', function () {
                //              deleteRow('autocompleteTable');
                if ($(this).val() != "0") {
                    fngetStandard($('#ddlbatch option:selected').text());
                }
             });




        });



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



        function deleteRow(tableID, isCheck) {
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
                    } else {
                        if (row.getAttribute("id") != "subTitle")
                            table.deleteRow(i);
                        //                        else if (aa1 == "1")
                        //                            table.deleteRow(i);
                        rowCount--;
                        i--;
                    }
                }
                CheckCellValue(tableID);
            } catch (e) {
                alert(e);
            }
        }

        function fngetdataforgrnumber() 
        { 
        






        
        
        
        
        
       
        }







        function addTableRow(jQtable, count) {
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            count = table.rows.length;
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
                            tds += "<td style='width:3%;'align='center'>";
                            tds += createcheckBox(count, "_" + count);
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:5%;'align='center' >";
                            if (count < 10) {
                                tds += createTextboxwithvalueDisabled(count, "cd", "40%", '0' + count);
                            }
                            else 
                            {
                                tds += createTextboxwithvalueDisabled(count, "cd", "40%", '' + count);
                            }
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:5%;'align='center' >";
                            tds += createTextboxwithvalue(count, "code", "40%", '');
                            tds += "</td>";
                       break; 


                        case 3:
                            tds += "<td style='width:5%;'align='center' >";
                            if ($('#Chknewupdate option:selected').val() == "1" || $('#Chknewupdate option:selected').val() == "2")
                                tds += "<input type='file' align='center' onfocus='dofocus(this);' onblur='counttotal(this," + count + ");'  id='image_" + count + "' style='width:50%;text-transform: uppercase;'   onkeypress='fnphonekeypress(this,event)' name='studentno'  />";
                            else
                                tds += "<input type='file' align='center' onfocus='dofocus(this);' onblur='counttotal(this," + count + ");' name='ddo' id='image_" + count + "' style='width:50%;text-transform: uppercase;' />";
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
            $('#CodeTable tr:last input:text').each(function (index) {
                var textbox = $(this)[0];
                keypress(textbox);
            });
        }







    function fndestination() {
        $.ajax({
            type: "post",
            url: "StudentCourseVideoUpload.aspx/getdestionation",
            data: "",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                $('#txtdestination').empty();
                $('#txtdestination').append("<option value='0'>--Select--</option>");
                $.each(JSON.parse(msg.d), function (index, obj) {
                    $('#txtdestination').append("<option value='" + obj.ID + "'>" + obj.Class_Name + "</option>");
                });

            },
            Error: function () {
            }
        });
    }



</script>
  
    <input type="hidden" id="hiddenReceiptNo" enableviewstate="true" />
    <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
          Entry >> Student Course Video Upload</span>
           <div class="header" style="background-color: #060613; color: FloralWhite;">
        <label for="rbtnew">
            <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
                name="Chknewupdate" />&nbsp;&nbsp;ADDITION&nbsp;&nbsp;</label><label for="rbtexisting"><input
                    type="radio" value="2" id="rbtexisting" class="inputRadio" onclick="OnRadioClick(this);"
                    name="Chknewupdate" />&nbsp;&nbsp;UPDATION</label>
    </div>
    <div class="form">
        <table class="table table-striped table-condensed data-table" style="width: 100%;">
                       <tr>
                <td class="col-sm-2" align="right" style="width: 45%;">
                    Section&nbsp;&nbsp;
                </td>
                <td style="width: 311px;">
                    <select id="ddlbatch" style="width: 145px; text-align: right;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                
                <td align="left">
                    &nbsp;
                </td>
            </tr>
            <tr>
                 <td class="col-sm-2" align="right" style="width: 30%;">
                    Standard:
                </td>
                 <td style="width: 311px">
                    <select id="txtdestination" style="width: 145px  text-align: right;  "  class="form-control input-sm" >
                        <option>Select</option>
                    </select>
                </td>
                 
                <td align="left">
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td colspan="0" class="Label" align="left">
                    <input id="plus" type="button" value="+&nbsp;" onclick="addTableRow('#CodeTable',1)"
                        style="height: 25px; width: 35px; text-align: center;" title='Add subject details'
                        onmouseover='this.tiltle' />
                    <input id="minus" type="button" value="&nbsp;-&nbsp;" onclick="deleteRow('CodeTable',1)"
                        style="height: 25px; width: 35px; text-align: center ;" title='Remove checked enter subject details'
                        onmouseover='this.tiltle' />
                </td>

                <td align="left" style="width: 311px">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdataforgrnumber();" />
                    <input class="button" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <input class="button" id="Button1" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            
                </tr>
           </table>
            <table class="data-table" id="CodeTable" style="width:100%">
            <tr>
             <td class="Label" style="width: 1%;" align="center">
                </td>
                  <td class="Label" style="width: 5%;" align="center">
                Sr No
                </td>
                <td class="Label" style="width: 5%;" align="center">
                   Book Name
                </td>
                 <td class="Label" style="width: 5%;" align="center">
                  Upload File
                </td>
            </tr>
         </table>
        </div>




</asp:Content>

