<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="WebEmailStaff.aspx.cs" Inherits="WebEmailStaff" ValidateRequest="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<%--<link rel="stylesheet" href="https://cdn.ckeditor.com/4.22.1/standard-all/contents.css" />--%>
<script src="https://cdn.ckeditor.com/4.22.1/standard-all/ckeditor.js"></script>

<style type="text/css">
body { font-family: Verdana, Arial, sans-serif; font-size:10pt; }
.topbar { background:#8090cf; padding:8px 15px; border:1px solid #ddd; border-bottom:none; }
.topbar label { margin-right:10px; }
.topbar input { width:260px; padding:4px; }

.rows { padding:5px 15px; border-left:1px solid #ddd; border-right:1px solid #ddd;
border-bottom:1px solid #eee; }
.rows label { width:60px; display:inline-block; }
.rows input[type=text] { width:94%; padding:4px; }

.editor-area { padding:0 15px 10px 15px; border-left:1px solid #ddd; border-right:1px solid #ddd;
border-bottom:1px solid #ddd; }
.editor-box { width:100%; min-height:250px; }

.bottom-bar { padding:8px 15px; border-left:1px solid #ddd; border-right:1px solid #ddd;
border-bottom:1px solid #ddd; text-align:left; }
.btn-send { background:#1a9bd7; border:none; color:white; padding:7px 18px;
cursor:pointer; border-radius:3px; }

.msg { margin-left:10px; font-weight:bold; }
.msg.success { color: green; }
.msg.error { color: red; }

.Sankcontainer {
width: 80%; /* or desired width */
margin: 20px auto; /* center horizontally with some vertical margin */
border: 2px solid #a36608;
background: #fff;
box-shadow: 0 0 5px rgba(0,0,0,0.1);
padding: 15px;
border-radius: 5px;}

.BCCSelect{ width:80%;margin: 0px auto;padding: 15px;border: 2px solid #232354;box-shadow: 0 0 5px rgba(0,0,0,0.1);}

.BCC {width:100%;}
ul{
padding: 0 0 0 0 !important;
}
a > img {

outline: none !important;
}
#txtstream,#txtclassjun,#txtbatchfor,#txtbatchno
{
width:80%;
}
#ctl00_ContentPlaceHolder1_fuAttachment {
border-radius: 0px !important;
}
</style>

<script>

    $(document).ready(function () {
        GetPostList();
        $('.Sankcontainer').hide();

        $('#<%= btnSend.ClientID %>').click(function () {
            $('#loadingSpinner').show();
            setTimeout(function () {
                $('#loadingSpinner').hide();
            }, 3000);
        });

    });

    function GetPostList() {
        $.ajax({
            type: "POST",
            url: "WebEmailStaff.aspx/GetGroups",
            data: "{}",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                if (msg != null && msg != "") {
                    if (msg.d != null && msg.d != "") {
                        if (msg.d.length > 0) {
                            $('#ddlPost').get(0).options.length = 0;
                            $('#ddlPost').get(0).options[0] = new Option("YYY", "0");
                            $.each(msg.d, function (index, item) {
                                $('#ddlPost').get(0).options[$('#ddlPost').get(0).options.length] = new Option(item.GroupName, item.GroupId);

                            });
                        }
                    }
                }
            },
            error: function (msg) {
                jAlert('Group cannot be added. Try again.', 'Alert!', function (r) {
                });
            }
        });
    }

    function GetBccEmailsFromDatabase() {
        debugger;
        $.ajax({
            type: "POST",
            url: "WebEmailStaff.aspx/GetBccEmailsFromDatabase",
            data: JSON.stringify({
                Group: $('#ddlPost option:selected').text(),
            }),
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (response) {
                debugger;
                $('.Sankcontainer').show();
                var emails = response.d; // this contains the List<string>
                console.log(emails);
                // Example: join emails and show in your BCC textbox
                $("#<%= txtBcc.ClientID %>").val(emails.join(';'));

    },
    error: function () {
        alert('Error loading emails');
    }
});
    }

</script>

<div class="BCCSelect">

<table class="BCC">
<tr>
<td align="left" >Group<span style="color:red;">*</span>

</td>
<td>
<select id="ddlPost" class="form-control-label input-sm">
<option value="0">SELECT</option>

</select>

</td>

</tr>

<tr>
<td colspan="8" style="text-align: center;padding-top: 24px;">
<input id="Submit" value="Submit" type="button" onclick="GetBccEmailsFromDatabase()" class="btn btn-secondary" style=" align-items:center; width: 15%;"/>
</td>
</tr>
</table>

</div>

<div class="Sankcontainer">
<div class="topbar">
<label>From &nbsp;</label>
<asp:TextBox ID="txtFrom" runat="server" ReadOnly="true"/>
</div>

<div class="rows" style="display:none;">
<label>To</label>
<asp:TextBox ID="txtTo" runat="server" />
</div>

<div class="rows" style="display:none;">
<label>CC</label>
<asp:TextBox ID="txtCc" runat="server" />
</div>

<div class="rows">
<label>BCC</label>
<asp:TextBox ID="txtBcc" runat="server" />
</div>

<div class="rows">
<label>Subject</label>
<asp:TextBox ID="txtSubject" runat="server" />
</div>

<div class="rows">
<label>Attach</label>
<asp:FileUpload ID="fuAttachment" runat="server" />
</div>

<div class="editor-area">
<asp:TextBox ID="txtMessage" runat="server" TextMode="MultiLine"
CssClass="editor-box"></asp:TextBox>
</div>

<div class="bottom-bar">
<asp:Button ID="btnSend" runat="server" Text="Send" CssClass="btn-send"
OnClick="btnSend_Click" />
    <span id="loadingSpinner" style="display:none; margin-left:10px;">
        ⏳ Sending...
    </span>
<asp:Label ID="lblStatus" runat="server" CssClass="msg"></asp:Label>
</div>

<script type="text/javascript">
CKEDITOR.replace('<%= txtMessage.ClientID %>', {
        height: 250,
        versionCheck: false
    });
</script>

</div>
</asp:Content>