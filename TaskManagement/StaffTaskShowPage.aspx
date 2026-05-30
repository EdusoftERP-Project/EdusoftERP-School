<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"CodeFile="StaffTaskShowPage.aspx.cs" Inherits="TaskManagement_StaffTaskShowPage"  %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Task >> Staff Task Assign </span>
    <div class="main-content">
             <div class="container" style="width: auto;">
            <div class="row">
                <div class="col-md-12">
                    <br />
                    <div class="panel panel-default">
                        <div class="panel-heading">
                            <i class="fa fa-external-link-square"></i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<B>STAFF TASK ASSIGN</B>
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close" runat="server" onclick="location.href='../Home/Hompg.aspx'" style="font-size: 35px; margin-top: -10px">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>

                        <div class="container-fluid">
                            <div class="row">
                                <div class="col-12">
                                <div style="width: auto; padding:9px">
                                    <asp:GridView ID="GridView2" runat="server" AutoGenerateColumns="False" DataKeyNames="TID" CellPadding="4" ForeColor="#333333" HorizontalAlign="Center" GridLines="None" Font-Size="12px" AllowPaging="True"  OnPageIndexChanging="OnPageIndexChanging1" ShowHeaderWhenEmpty="true" EmptyDataRowStyle-ForeColor="Red" EmptyDataRowStyle-Font-Size="Large" EmptyDataRowStyle-CssClass="text-center" EmptyDataText="No records Found" PageSize="10" Width="99%" ShowFooter="true">
                                        <AlternatingRowStyle BackColor="White" />
                                        <Columns>
                                            <asp:TemplateField HeaderText="SR NO">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblRowNumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    <asp:Label ID="lblGrandTotal" runat="server" Text="PAGE" Font-Size="10px" style="margin-left:5px"></asp:Label>
                                                </FooterTemplate>
                                            </asp:TemplateField> 
                                            <asp:TemplateField HeaderText="DATE">
                                                <ItemTemplate>
                                                    <asp:Label ID="Label4" runat="server" Text='<%#Eval("Date") %>' Width="90"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField> 
                                             <asp:TemplateField HeaderText="TIME">
                                                <ItemTemplate>
                                                    <asp:Label ID="Label5" runat="server" Text='<%#Eval("Start_Time") %>' Width="50"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                              <asp:TemplateField HeaderText="TASK">
                                                <ItemTemplate>
                                                    <asp:Label ID="Label2" runat="server" Text='<%#Eval("Task_Name") %>' Width="400"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                             <asp:TemplateField HeaderText="ACTION">
                                                <ItemTemplate>
                                                     <asp:HiddenField ID="TID" runat="server" Value='<%#Eval("TID")%>'/>
                                                    <asp:Label ID="Label1" runat="server" Text='<%#Eval("Urgency") %>' Width="100"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                           
                                                                                      
                                            
                                               <asp:TemplateField HeaderText="DUE DATE">
                                                <ItemTemplate>
                                                    <asp:Label ID="Label6" runat="server" Text='<%#Eval("Due_Date") %>' Width="80"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField> 
                                             <asp:TemplateField HeaderText="DUE TIME">
                                                <ItemTemplate>
                                                    <asp:Label ID="Label7" runat="server" Text='<%#Eval("End_Time") %>' Width="30"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                             <asp:TemplateField HeaderText="ASSIGNED BY">
                                                <ItemTemplate>
                                                    <asp:Label ID="Label8" runat="server" Text='<%#Eval("SendBY") %>' Width="120"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="ASSIGNED TO">
                                                <ItemTemplate>
                                                    <asp:Label ID="Label9" runat="server" Text='<%#Eval("SendTo") %>' Width="120"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField> 
                                            <asp:TemplateField>
                                               <ItemTemplate> 
                                                   <asp:HiddenField ID="HiddenField1" runat="server" Value='<%#Eval("Staff_ID")%>'/>
                                               </ItemTemplate>
                                             </asp:TemplateField>

                                             <asp:TemplateField HeaderText="STATUS">
                                                <ItemTemplate>
                                                    <asp:Label ID="Label3" runat="server" Text='<%#Eval("Status") %>' Width="150" BorderStyle="Outset"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>   
                                            <%-- <asp:TemplateField HeaderText="Action">
                                                <ItemTemplate>
                                                    <asp:ImageButton ID="updt" runat="server" CssClass="btn" ToolTip="Edit" Font-Bold="true" OnCommand="updt_Command" CommandArgument='<%# Eval("TID").ToString() %>' ImageUrl="~/img/gedt.png" Width="40px" Height="32px" />
                                                     <asp:ImageButton ID="lnkdelete" runat="server" CssClass="btn"  ToolTip="Delete"  Font-Bold="true"  OnCommand="lnkdelete_Command1" CommandArgument='<%# Eval("TID").ToString() %>' ImageUrl="~/img/gcls.png" Width="40px" Height="32px" />
                                                </ItemTemplate>
                                            </asp:TemplateField>--%>
                                            <asp:TemplateField HeaderText="UPDATE">
                                              <ItemTemplate>
                                                 <asp:LinkButton ID="lnkviewInvoice" runat="server" OnClick="lnkviewInvoice_Click" >View</asp:LinkButton>
                                            </ItemTemplate>
                                             </asp:TemplateField>

                                        </Columns>
                                        <EditRowStyle BackColor="#214072" />
                                        <FooterStyle BackColor="#214072" Font-Bold="True" ForeColor="White" />
                                        <HeaderStyle BackColor="#214072" Font-Bold="True" ForeColor="White" Font-Italic="False" Font-Size="12px" Height="50px" />
                                        <PagerStyle CssClass="cssPager" />
                                        <RowStyle BackColor="#f5f4f9" Height="32px" />
                                        <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#60ef07" />
                                        <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                        <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                        <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                        <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                    </asp:GridView>
                                </div>
                                    <div>
    <div class="modal fade" id="myModal" role="dialog">
        <div class="modal-dialog">
            <!-- Modal content-->
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal">
                        &times;</button>
                    <h4 class="modal-title">Update Task Given</h4>
                </div>
                <div class="modal-body">
                    <div class="col-lg-12 col-sm-12 col-md-12 col-xs-12">
                        <div class="form-group">
                            <asp:Label ID="lblstudent" runat="server" Font-Bold="true" Text="Staff ID: "></asp:Label>
                            <asp:Label ID="lblstudentid" runat="server" ValidationGroup="Group1"  Text=""></asp:Label>
                        </div>
                        <div class="form-group">
                            <asp:Label ID="Label15" runat="server" Font-Bold="true" Text="Staff Name :"></asp:Label>
                            <asp:Label ID="lblmonth" runat="server" ValidationGroup="Group1" Text=""></asp:Label>
                        </div>
                       
                        <div class="form-group" style="display:none;">
                            <asp:Label ID="Labe" runat="server" Font-Bold="true" Text=""></asp:Label>
                            <asp:Label ID="Label143" runat="server" Text="" ></asp:Label>
                        </div>
                        <div class="form-group">
                            <asp:Label ID="lblAmount" runat="server" Font-Bold="true" Text="Status"></asp:Label>
                           <%-- <asp:TextBox ID="txtdesc" runat="server" Text=""></asp:TextBox>--%>
                             <asp:RequiredFieldValidator ID="RequiredFieldValidator" runat="server" ValidationGroup="Group1" InitialValue="0" ControlToValidate="ddlStatusName" ErrorMessage="*" ToolTip="Please Select Status Name" ForeColor="Red" Font-Bold="true" />
                              <asp:DropDownList ID="ddlStatusName" runat="server" class="form-control">
                              </asp:DropDownList>
                        </div>
                         <div class="form-group">
                            <asp:Label ID="Label117" runat="server" Font-Bold="true" Text="Description :"></asp:Label>
                            <asp:TextBox ID="txtdesc" runat="server" Text="" class="form-control" ValidationGroup="Group1"></asp:TextBox>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                     <asp:Button ID="btnSave" class="btn btn-info" ValidationGroup="Group1" runat="server" Text="Submit"  OnCommand="submit_Click" CommandArgument='<%# Eval("TID").ToString() %>' />                  
                    <button type="button" class="btn btn-info" data-dismiss="modal">
                        Close</button>
                </div>
            </div>
        </div>
                            </div>                                       
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/jquery/3.3.1/jquery.min.js"></script>
<link rel="stylesheet" href="//cdnjs.cloudflare.com/ajax/libs/timepicker/1.3.5/jquery.timepicker.min.css">
<script src="//cdnjs.cloudflare.com/ajax/libs/timepicker/1.3.5/jquery.timepicker.min.js"></script>
    <%--=========================Date========================--%>
      <link href='https://ajax.googleapis.com/ajax/libs/jqueryui/1.12.1/themes/ui-lightness/jquery-ui.css'rel='stylesheet'>    
    <script src="https://ajax.googleapis.com/ajax/libs/jqueryui/1.12.1/jquery-ui.min.js"></script>
    <%--=========================Date===End=====================--%>
  <script type="text/javascript">  
      $(document).ready(function () {
         // $('input.timepicker').timepicker({});
          $('.timepicker').timepicker({
              use24hours: true,
              timeFormat: 'hh:mm',
              interval: 10,             
              defaultTime: '06',              
              maxTime: '11:00pm',
              startTime: '07:00',
              dynamic: false,
              dropdown: true,
              scrollbar: true
          });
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
      function openModal() {
          $('[id*=myModal]').modal('show');
      }      
  </script>        
<script src="https://maxcdn.bootstrapcdn.com/bootstrap/3.0.1/js/bootstrap.min.js"></script>     
</asp:Content>
