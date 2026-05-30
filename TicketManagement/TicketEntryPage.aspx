<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"CodeFile="TicketEntryPage.aspx.cs" Inherits="Raise_Ticket_TicketEntryPage"  %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="main-content">
             <div class="container">
            <div class="row">
                <div class="col-md-12">
                    <br />
                    <div class="panel panel-default">
                        <div class="panel-heading">
                            <i class="fa fa-external-link-square"></i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<B>TICKET ENTRY</B>
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close" runat="server" onclick="location.href='AssetsEntryGrid.aspx'" style="font-size: 35px; margin-top: -10px">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>

                        <div class="container-fluid">
                            <div class="row">
                                <div class="col-md-12">
                                    <div class="col-md-6">                                                                                                                          
                                         <div class="col-md-12">
                                            <div class="form-group">
                                                <label class="control-label">Select Module</label>
                                                 <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ValidationGroup="Group1" InitialValue="0" ControlToValidate="ddlmodule" ErrorMessage="*" ToolTip="Please Select Module" ForeColor="Red" Font-Bold="true" />
                                                <asp:DropDownList ID="ddlmodule" runat="server" class="form-control">
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                          <div class="col-md-12">
                                            <div class="form-group">
                                                 <label class="control-label">Subject</label>                                               
                                                <asp:HiddenField ID="actid" runat="server" />
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ValidationGroup="Group1" ControlToValidate="TextSubject" ErrorMessage="*" ToolTip="Please Enter Subject" ForeColor="Red" Font-Bold="true" />
                                                <asp:TextBox ID="TextSubject" runat="server" CssClass="form-control" Placeholder="Asset Name"  autocomplete="off"></asp:TextBox>
                                                
                                            </div>
                                        </div>                                                                                                                                                        
                                    </div>
                                    <div class="col-md-6">                                                                                                                                                                                             
                                        <div class="col-md-12">
                                            <div class="form-group">
                                                <label class="control-label">Tickets to</label>
                                                 <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ValidationGroup="Group1" ControlToValidate="TextTickets" ErrorMessage="*" ToolTip="Please Enter Tickets to" ForeColor="Red" Font-Bold="true" />
                                                <asp:TextBox ID="TextTickets" runat="server" CssClass="form-control" Placeholder="Website"  autocomplete="off"></asp:TextBox>

                                            </div>
                                        </div>   
                                        <div class="col-md-12">
                                            <div class="form-group">
                                                <label class="control-label">Description</label>
                                                 <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ValidationGroup="Group1" ControlToValidate="TextDescription" ErrorMessage="*" ToolTip="Please Enter Description" ForeColor="Red" Font-Bold="true" />
                                                <asp:TextBox ID="TextDescription" runat="server" CssClass="form-control" Placeholder="E.g description"  autocomplete="off"></asp:TextBox>

                                            </div>
                                        </div>  
                                    </div>                                   
                                </div>
                                <div class="col-md-12 text-center">
                                    <asp:Button ID="submit" class="btn btn-primary" ValidationGroup="Group1" runat="server" Text="Submit" OnClick="submit_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
</div>

    <%--=========================Date========================--%>
      <link href='https://ajax.googleapis.com/ajax/libs/jqueryui/1.12.1/themes/ui-lightness/jquery-ui.css'rel='stylesheet'>    
    <script src="https://ajax.googleapis.com/ajax/libs/jqueryui/1.12.1/jquery-ui.min.js"></script>
    <%--=========================Date===End=====================--%>
  <script type="text/javascript">  
      $(document).ready(function () {         
          $('.Datim').datepicker({
              dateFormat: 'dd/mm/yy',
              defaultDate: "getDate"
          });
          $('.Datim').keypress(function () {
              debugger;
              if ($(this).val().length == 2) {
                  $(this).val($(this).val() + "/");
              } else if ($(this).val().length == 5) {
                  $(this).val($(this).val() + "/");
              }
              else if ($(this).val().length === 10) { return false; }
          });
      });            
  </script>
  
</asp:Content>
