<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="video.aspx.cs" Inherits="Master_video" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<script src="FlowPlayer/flowplayer-3.2.12.min.js" type="text/javascript"></script>
<script type="text/javascript">
    flowplayer("a.player", "FlowPlayer/flowplayer-3.2.16.swf", {
        plugins: {
            pseudo: { url: "FlowPlayer/flowplayer.pseudostreaming-3.2.12.swf" }
        },
        clip: { provider: 'pseudo', autoPlay: false},
    });
</script>

    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
    Masters  >> Upload Stduent's Book Video File</span>
    <div class="header" style="background-color: #060613; color: FloralWhite;">
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
            name="Chknewupdate" style="display: none;" />&nbsp;&nbsp;
        <input type="radio" value="2" id="rbtexisting" class="inputRadio" onclick="OnRadioClick(this);"
            name="Chknewupdate" style="display: none;" />&nbsp;&nbsp;
    </div>
    <div class="form">
        <table class="data-table" style="width: 100%;" id="table2">
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                    SECTION &nbsp;&nbsp;
                </td>
                <td  style="width: 742px" class="modal-sm">
                 
                    <asp:DropDownList ID="DropDownList1" runat="server" OnSelectedIndexChanged="changeevent" AutoPostBack="true" CssClass="form-control" Width="200px">
                    </asp:DropDownList>


                </td>
                <%--<td class="Label" id="txtbatchfor" align="left" colspan="2">
                </td>--%>
            </tr>
            <tr>
                <td class="Label" align="right">
                    STANDARD&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="width: 742px">
                     <asp:DropDownList ID="DropDownList2" runat="server"  CssClass="form-control" Width="200px">
                     
                    </asp:DropDownList>
                </td>
            </tr>
             <tr>
                <td class="Label" align="right">
                    BOOK NAME&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="width: 742px">
                
                    <asp:TextBox ID="TextBox1" runat="server" Width="200px" CssClass="form-control" Height="35px"></asp:TextBox>
                
                </td>
            </tr>
            <%--<tr>
            <td class="Label" align="right">
            </td>
            <td class="Label" align="left" style="width: 742px">
            <asp:FileUpload ID="FileUpload1" runat="server" />
          <asp:Button ID="btnUpload" runat="server" Text="Upload" OnClick="btnUpload_Click" />
          </td>
            </tr>--%>
            </table>

            <%--<table>
            <tr>
            <td>
                <asp:Button ID="Button1" runat="server" Text="DisplayVideo" OnClick="display" />
            </td>
            </tr>
            </table>--%>
            </div>
          



<asp:FileUpload ID="FileUpload2" runat="server"/>
<asp:Button ID="Button2" runat="server" Text="Upload" OnClick="Upload" />
<hr />
<asp:GridView ID="GridView1" Width="100%" runat="server" 
        HeaderStyle-BackColor="#3AC0F2" HeaderStyle-ForeColor="White"
    RowStyle-BackColor="#A1DCF2" AlternatingRowStyle-BackColor="White" AlternatingRowStyle-ForeColor="#000"
    AutoGenerateColumns="False" BackColor="#DEBA84" BorderColor="#DEBA84" 
        BorderStyle="None" BorderWidth="1px" CellPadding="3" CellSpacing="2" 
        EnableModelValidation="True">
<AlternatingRowStyle BackColor="White" ForeColor="#000000"></AlternatingRowStyle>
    <Columns>
        <asp:BoundField DataField="Name" HeaderText="File Name"/>
        <asp:TemplateField ItemStyle-HorizontalAlign = "Center">
            <ItemTemplate>
                <asp:LinkButton ID="lnkDownload" runat="server" Text="Download" OnClick="DownloadFile"
                    CommandArgument='<%# Eval("Id") %>'></asp:LinkButton>
            </ItemTemplate>

<ItemStyle HorizontalAlign="Center"></ItemStyle>
        </asp:TemplateField>
        <asp:BoundField DataField="batch" HeaderText="Section" />

        <asp:BoundField DataField="classname" HeaderText="Class Name" 
            SortExpression="class_name" />

        <asp:BoundField DataField="book_name" HeaderText="BOOK NAME" 
            SortExpression="book_name" />

    </Columns>
    <FooterStyle BackColor="#F7DFB5" ForeColor="#8C4510" />

<HeaderStyle BackColor="#A55129" ForeColor="White" Font-Bold="True"></HeaderStyle>

    <PagerStyle ForeColor="#8C4510" HorizontalAlign="Center" />
    <RowStyle BackColor="#FFF7E7" ForeColor="#8C4510" />
    <SelectedRowStyle BackColor="#738A9C" Font-Bold="True" ForeColor="White" />
</asp:GridView>


</asp:Content>

