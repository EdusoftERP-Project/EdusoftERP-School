<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="SuggestionFormforstudent.aspx.cs" Inherits="Reports_SuggestionFormforstudent" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            debugger;
            $('#wait').hide();
            getexistingnews();
            var elementName = $('.pageHead').val();
            $('#pageHead').text(elementName).attr("href", "../MENUS/MasterMenu.aspx");
            $('#subHead').text('News Announcement');
        });
      
        function getexistingnews() {
            debugger;
            $('#wait').show();
            $.ajax({
                type: "POST",
                url: "SuggestionFormforstudent.aspx/getdetails",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg !== "") {
                        if (msg.d != "" && msg.d != null) {
                            $('#newsupdation').find("tr:gt(0)").remove();
                            $('#newsupdation').show();
                            $.each(msg.d, function (index, item) {
                                $('#newsupdation').append("<tr><td align='center'>" + parseInt(parseInt(index) + 1) + "</td><td align='center'>" + item.Date + "</td><td align='center'>" + item.BatchCode + "</td><td align='center'>" + item.Classname.toUpperCase() + "</td><td align='center'>" + item.RollNumber + "</td><td align='left'>" + (item.Name).toUpperCase() + "</td><td align='center'>" + (item.Subject).toUpperCase() + "</td><td align='center'>" + (item.School).toUpperCase() + "</td></tr>");
                            });
                            $('#wait').hide();
                        } else {
                            jAlert("😞 No Data Found 😞", "Information Message", function () {
                                // window.location.reload();
                                return false;
                            });
                        }
                    }
                    else {
                        jAlert("😞 No Data Found 😞", "Information Message", function () {
                            // window.location.reload();
                            return false;
                        });
                    }
                },
                error: function (msg) {
                    jAlert('Sorry Technical Issue', 'Error Message');
                }
            });
        }        
    </script>
    <input type="hidden" id="hiddenCode" enableviewstate="true" />
    <input type="hidden" value="Master" class="pageHead" />
  <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Mobile App >> Suggestion Information</span>
    <div class="header" style="background-color:#20b2aa;color:FloralWhite;">
    </div>   
    <table id="newsupdation" class="table table-bordered" style="display: none; font-family:Book Antiqua">
  <tr>                                   
<td style="width:2%;color:Blue; font-weight:bold;" align="center">
SR.NO
</td>
 <td style="width:2%;color:Blue; font-weight:bold;" align="center">
DATE
</td>
      <td style="width:5%;color:Blue; font-weight:bold;" align="center">
SECTION
</td>
<td style="width:5%;color:Blue; font-weight:bold;" align="center">
 STANDARD/DIV
</td>
<td style="width:5%;color:Blue; font-weight:bold;" align="center">
 ROLL NO
</td>
<td style="width:10%;color:Blue; font-weight:bold;" align="left">
 STUDENT'S NAME
</td>
<td style="width:5%;color:Blue; font-weight:bold;" align="center">
SUGGESTION FOR
</td>
<td style="width:5%;color:Blue; font-weight:bold;" align="center">
  SUGGESTION DESCRIPTION
</td>        
        </tr>
    </table>



  <div align="center" id="wait" style="display: none;">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Book Antiqua; color: #000000;
            position: absolute; top: 45%; left: 38%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="420" height="200" alt="Processing" />

        </div>
    </div>

</asp:Content>
