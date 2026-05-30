<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="signatureheadmaster.aspx.cs" Inherits="Master_signatureheadmaster" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script type="text/javascript">
        $(document).ready(function () {
            debugger;
            $('#wait').hide();
            Getmoti();                                                                                                          
        }); 
        function Getmoti() {
            $('#wait').show();
        debugger;
        $.ajax({
            type: "POST",
            url: "signatureheadmaster.aspx/GetheaderData",
            data: "{}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",

            success: function (msg) {
                if (msg != "null" && msg != null) {
                    if (msg.d != "null" && msg.d != null) {
                        if (msg.d.length > 0) {
                            debugger;
                            deleteRow('table', 0);
                            addTableRow('#table', msg);
                            $('#wait').hide();

                        } else {
                            jAlert('Record not found.', 'Information Message', function (r) {
                                $('#wait').hide();
                            });
                        }
                    }
                } $('#wait').hide();
            },
            error: function () {
                $('#wait').hide();  /// jAlert('Loading Error', 'Error Message', function (r) { deleteRow('CodeTable', 0); });
            }
        });
    }
   
        function FunInsertupdate( ID) {
            debugger;
            var first = "";
            var idno = "";
            first = $('#FIRST_' + ID + '')[0].value;
            idno = ID.toString();
            if (first == "")
            {
                jAlert('Please Enter Header Name', 'Alert', function (r) {
                    $('#FIRST_' + ID + '').focus();
                }); return;
            }
        

            var ListDetails = [
                idno,
			first                                  
            ]
         var jsonText = JSON.stringify({ ilist: ListDetails });
        $.ajax({


            type: "POST",
            data: jsonText,
            url: "signatureheadmaster.aspx/InsertUpdateHead",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                if (msg.d != "" && msg.d != "null" && msg.d != null && msg.d != "Error") {
                    jAlert('Record Updated', 'Information Message', function (r) { Getmoti();  });
                }
                else
                {
                }
            },
            error: function () {
                jAlert('Loading Error', 'Error Message', function (r) { });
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
                    tds = "<tr class='odd'>";
                else
                    tds = "<tr class='even'>";
                var substring = "'";
                for (var i = 0; i < n; i++) {
                    switch (i) {
                    

                        case 0:

                            tds += "<td style='width:15%;background-color:#7ddceb;'align='left' >";
                            tds += msg.d[z].BatchCode;
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:20%;'align='left' >";
                            if (msg.d[z].Name.includes(substring))
                            {

                                msg.d[z].Name = msg.d[z].Name.replace("'", "_");

                            }
                            tds += "<input class='replace form-control input-sm'  style='width:100%; text-transform: uppercase;' value='" + msg.d[z].Name + "' id='FIRST_" + msg.d[z].ID + "'>";

                            tds += "</td>";
                            break;                        
                        case 2:
                            tds += "<td style='width:5%;'align='center' >";                           
                            tds += "<a href='#' onclick='FunInsertupdate(" + msg.d[z].ID + ")'  class='btn btn-success btn-sm'><b>SUBMIT</b></a>"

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

        replce();
    }
    function replce() {
        debugger;
        substring = "_";
        var ids = "";
        $('.replace').each(function () {
            debugger;
            var input = $(this).val();
            if (input.includes(substring)) {
                debugger;
                input = input.replace("_", "'");
                ids = $(this).attr('id');
                $('#' + ids + '')[0].value = input;
              

                ////this).value() = input;
            }

        });
    
    }
    
    
    function keypress(control) {
        // if (event.keyCode == 13) {
        $(control).bind('keydown', function (e) {
            var key = e.which;
            if (control.id.indexOf('txtNumeric') != -1) {
                if (key != 13) {
                    if (
                            (key >= 48 && key <= 57) || (key >= 96 && key <= 105) ||
                            (key == 8) || (key == 9) || (key == 12) || (key == 27) ||
                            (key == 37) || (key == 39) || (key == 46) || (key == 65) || (key == 78)) {
                        //e.preventDefault();
                        return true;
                    }
                    else {
                        return false;
                    }
                }
                else if (key == 13) {
                    if (control.value != "") {
                        $('#' + control.id).focusNextInputField();
                    }
                }
            }
            else {
                if (key == 13) {
                    if (control.value != "") {
                        $('#' + control.id).focusNextInputField();
                    }
                }
            }
        });
    }
    $.fn.focusNextInputField = function () {
        return this.each(function () {
            var fields = $(this).parents('form:eq(0),body').find('input');
            var index = fields.index(this);
            if (index > -1 && (index + 1) < fields.length) {
                if (fields.eq(index + 1)[0].disabled == false)
                    fields.eq(index + 1).focus();
                else if (fields.eq(index + 2)[0].disabled == false)
                    fields.eq(index + 2).focus();
            }
            return false;
        });
    };
    function deleteRow(tableID, isCheck) {
        try {
            var table = document.getElementById(tableID);
            var rowCount = table.rows.length;
            debugger;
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
                    table.deleteRow(i);
                    rowCount--;
                    i--;
                }
            }

            //replace text
          ///  CheckCellValue(tableID);

        }
        catch (e) {
            alert(e);
        }
    }
    function CheckCellValue(tableID) {
        debugger;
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

    </script>
  <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
  <%--  <span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
      
 Masters >> Signature Heads for AF</span>--%>
    <div class="header" style="color: FloralWhite; font-family: Book Antiqua; padding-left: 0px;">        
    </div>                       
    <table id="table" class="table table-condensed table-bordered data-table" align="center" style="width:60%; font-family:Book Antiqua">
    <tr>
    <td align="left"  style="width: 15%; color:Blue; font-weight:bold;">
    <b>Section</b>
    </td>
   <td align="center"  style="width: 20%; color:Blue; font-weight:bold;">
    <b>Header Name</b></td>
     <td align="center"  style="width: 5%; color:Blue; font-weight:bold;">
    <b>Update</b>
    </td>
     </tr>
    </table>            
       

       <div align="center" id="displinemaster" style="display: none;">
       </div>
        <div align="center" id="teacher_reamrkmaster" style="display: none;">
       </div>
      <div align="center" id="wait_" style="display: none;">
            <div style="text-align: center; width:31%; vertical-align: middle; font-family: Verdana; color: Blue;
                position: absolute; top: 30%; height:35%; left: 56%; margin-left: 103px; font-size: small;
                background-color: #fefefe" id="dvProgress" runat="server">
               <img src="../images/4V0b.gif" style="vertical-align: middle" alt="Processing" />
            </div>
        </div>

          <div align="center" id="wait" style="display: none;">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Verdana; color: #000000;
            position: absolute; top: 45%; left: 40%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="Div2" runat="server">
            <img src="../img/loading_wait.gif"  width="420" height="200" alt="Processing" />

        </div>
    </div>
<%--    <div>
      <input id="adhar" type="text" class="inputText" style="width: 100%;text-align: center;" />
    </div>--%>
</asp:Content>

