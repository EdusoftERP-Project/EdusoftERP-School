<%@ Page  Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="RelievingLetter.aspx.cs" Inherits="HR_RelievingLetter"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <style>
 .downloadofferLetter
        {
            display:none;
        }
        </style>

<script type="text/javascript"language="javascript">

    $(document).ready(function () {
        $('#txtdate').mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });
        $('#txtdate')[0].value = fngetDate();
    

        $('#txtname').bind('keyup', function (e) {

            if ($('#txtname')[0].value != "") {
                if ($('#txtname')[0].value.length >= 1) {
                    fngetTeacher($('#txtname')[0].value);
                }
            }
        });




    });


    function fngetTeacher(control) {
        debugger;
        if (control != "") {
            $.ajax({
                type: "POST",
                url: "RelievingLetter.aspx/GenerateLetter",
                data: "{ProfessorName:'" + control + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $('#txtname').autocomplete
				    ({
				        source: msg.d,
				        select: function (event, ui) {
				            var loc_array = ui.item.value.split('|');

				            $('#txtname')[0].value = LTrim(RTrim(loc_array[0]));
				            $('#txtempid')[0].value = LTrim(RTrim(loc_array[1]));
				            $('#txtpost')[0].value = LTrim(RTrim(loc_array[2]));
//				            $('#hiddencode')[0].value = LTrim(RTrim(loc_array[0]));
				            return false;
				        }
				    });
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;
                }
            });
        }
    }




    //for insert data

    function inserdata() {
        debugger;

       var ListDetails=[$('#txtdate')[0].value,
                   $('#txtname')[0].value,
                   $('#txtempid')[0].value,
                   $('#txtpost')[0].value,
                   $('input[name=radiobutton]:checked').val()
        ];
          var jsonText = JSON.stringify({ ilist: ListDetails });
          $.ajax({
              type: "POST",
              data: jsonText,
              url: "RelievingLetter.aspx/insertrecords",
              contentType: "application/json;charset=utf-8",
              dataType: "json",
              success: function (msg) {
                  if (msg != null) {
                      if (msg.d != null && msg.d != "") {
                          if (msg.d == "Success") {
                              jAlert('File Created.', 'Information Message', function (r) {
                                  $("#<%=Button1.ClientID %>")[0].click();
                              });
                          }
                          if (msg.d == "-2") {
                              jAlert('File Created.', 'Information Message', function (r) {
                                  debugger;
                                   $("#<%=Button1.ClientID %>")[0].click();                                
                                  $('#btndownload').prop('disabled', null);
                                  $('#btndownload').focus();

                              });
                          }
                          else {
                              jAlert('File Created..', 'Information Message', function (r) {
                                  debugger;
                                  $("#<%=Button1.ClientID %>")[0].click();
                                  $('#Button1').attr('disabled', 'disabled');
                              });
                          }

                      }
                  }

              },
              Error: function () {
              }
          });
      }

      function AssignvalueTextBoxes(item) {
          $('#txtdate')[0].value = item.Date;
          $('#txtname')[0].value=item.Name;
          $('#txtempid')[0].value = item.Alternateno;
          $('#txtpost')[0].value=item.Applicant;
      }

    function fnGetExistingDetails(code) {
        debugger;
        $.ajax
        ({
            type: "POST",
            url: "RelievingLetter.aspx/GetExistingDetails",
            data: "{code:'" + code + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                if (msg.d.length > 0) {
                    if (code == "0") {
                        deleteRow('autocompleteTable');
                        $('#autocompleteTable').show();                                 
                        addTableRow('#autocompleteTable', msg);
                        $('#autocompleteTable').show();
                        $('#table1').hide();
                        $('#rbtnew').prop('checked', null);
                        $('#rbtexisting').attr('checked', 'checked');
                                                
                    }
                    else {
                        debugger;
                        deleteRow('autocompleteTable');
                        $('#table1').show();
                        $('#autocompleteTable').hide();
                        AssignvalueTextBoxes(msg.d[0]);
                    }
                }
                else {
                    jAlert('Record not found', 'Information Message', function (r) {
                    });
                }
            },
            error: function () {
                jAlert('Loading Error', 'Error Message', function (r) { });
            }
        });
    }


    function addTableRow(jQtable, msg) {
        var table = document.getElementById(jQtable.replace('#', ''));
        jQtable = $(jQtable);

        for (var z = 0; z < msg.d.length; z++) {
            var count = table.rows.length;
            var prefix = "";
            if (parseInt(msg.d[z].Source) == "0")
                prefix = "Mr.";
            else if (parseInt(msg.d[z].Source) == "1")
                prefix = "Ms.";
            else if (parseInt(msg.d[z].Source) == "2")
                prefix = "Mrs.";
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
                            tds += count;
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:5%;'align='center'>";
                            tds += msg.d[z].Date;
                            tds += "</td>";
                            tds += "<td style='width:5%;'align='center'>";
                            tds += msg.d[z].Alternateno;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:10%;'align='left'>";
                            tds += msg.d[z].Name;
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:10%;'align='left' >";
                            tds += msg.d[z].Applicant;
                            tds += "</td>";
                            break;
                    
                        case 5:
                            tds += "<td style='width:5%;' align='center'>";
                            var Access = '<%= Session["Access"] %>';
                            //if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                            //tds += "<a href='#'  onclick='fnGetExistingDetails(" + msg.d[z].ID + ")' class='table-edits'></a>"
                            tds += "<a href='#' onclick='fnGetExistingDetails(" + msg.d[z].ID + ")' class='btn btn-info btn-xs'><b>Edit</b>"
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


    function OnRadioClick(radio) {
        debugger;

        $('#txtname')[0].value = "";
        $('#table1').show();
      
        $('#txtdate')[0].value = fngetDate();
     
  
        deleteRow('autocompleteTable');
        $('#autocompleteTable').hide();
     
        $('#rbtnew').attr('checked', 'checked');
        if (radio.value == "2") {
            $('#txtname')[0].value = "";
            $('#table1').hide();

            $('#autocompleteTable').show();
            fnGetExistingDetails("0");
            $('#txtdate')[0].value = fngetDate();
            $('#txttime')[0].value = "";
            $('#rbtexisting').attr('checked', 'checked');
            $('#rbtnew').prop('checked', null);
            $('#btnsubmit').attr('disabled', null);
        }
        else
            $('#btnsubmit').attr('disabled', null);
    }



</script>



  <input type="hidden" id="hiddenid" enableviewstate="true" />
    <%--<span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        HR >> Relieving Letter</span>--%>
    <center>
    <div class="header" style="color: FloralWhite;">
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
            onclick="OnRadioClick(this);" />&nbsp;&nbsp;ADD&nbsp;&nbsp;
        <input type="radio" value="2" id="rbtexisting" class="inputRadio" name="radiobutton"
            onclick="OnRadioClick(this);" />&nbsp;&nbsp;UPDATE
    </div></center>
    <div class="Form">
     <table id="table1" class="data-table" style="width: 100%;">
    <tr>
                <td class="Label" align="right" style="width: 270px">
                    Date
                    </td>
                   
                    <td style="width: 65px">
                        <input id="txtdate" onfocus="DoFocus(this);" style="width: 134px;" onblur="DoBlur(this);"
                            class="inputText" disabled="disabled"/>
                    </td>
          
            
                <td class="Label" align="right" style="width: 15px">
                   Name&nbsp;&nbsp;
                </td>
                <td style="width: 65px">
                    <input id="txtname" onfocus="DoFocus(this);" style="width: 134px;" onblur="DoBlur(this);"
                        class="inputText" autocomplete="off"/>
                </td>
            </tr>

            <tr>
            <td class="Label" align="right" style="width: 270px">
            Emp_ID

            </td>
          <td style="width: 65px">
                    <input id="txtempid" onfocus="DoFocus(this);" style="width: 134px;" onblur="DoBlur(this);"
                        class="inputText" disabled="disabled"/>
                </td>

                <td class="Label" align="right" style="width: 15px">
                Post
                </td>
                <td style="width: 65px">
            <input id="txtpost" onfocus="DoFocus(this);" style="width: 134px;" onblur="DoBlur(this);"
                        class="inputText" disabled="disabled"/>
           </td>         
            </tr>

             <tr>
                <td colspan="5" align="center">
               <%--  <input class="button" id="btnsubmit" value="Generate" type="button" onclick="fnCreateFile();" />--%>
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="inserdata();" />
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                      <asp:Button ID="Button1" runat="server"  name="Download" Text="Button" OnClick="btndownload_Click"
                        CssClass="downloadofferLetter" />
                </td>
            </tr>

    </table>
    <table id="autocompleteTable" align="center" class="data-table" style="width:80%; display:none;">
    <tr>
    <td style="width: 3%;text-align:center">
                <b>Sr No.</b>
                </td>
         <td style="width:5%;text-align:center">
                <b>Date</b>
                </td>
         <td style="width:5%;text-align:center">
                <b>
                Staff ID
                </b></td>
                <td style="width:25%">
                <b>Staff Name</b>
                </td>
               
                <td style="width:15%">
                <b>
                Designation
                </b>
                </td>
                <td style="width:5%;text-align:center">
                <b>
                Update
                </b>
                </td>
                
    </tr>
    </table>
    </div>
</asp:Content>

