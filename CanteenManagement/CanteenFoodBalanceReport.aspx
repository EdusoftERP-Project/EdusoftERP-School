<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="CanteenFoodBalanceReport.aspx.cs" Inherits="CanteenManagement_CanteenFoodBalanceReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ScriptManager runat="server" ID="ScriptManager1"></asp:ScriptManager>
    <style>
        .panel-heading {
            background-color: #f5f5f5;
            color: #333;
            font-weight: bold;
            border-bottom: 1px solid #ddd;
            padding: 10px 15px;
        }

        .main-content {
            padding: 20px;
        }

        .form-group label {
            font-weight: bold;
        }

        .cssPager td {
            padding-left: 4px;
            padding-right: 4px;
            text-align: left;
            font-size: 15px;
            background-color: #214072;
            color: #fff;
        }

        .grid-header {
            background-color: #214072;
            color: white;
            font-weight: bold;
            text-align: center;
        }

        .table-responsive {
            margin-top: 20px;
        }
        
        .title-text {
            color: maroon;
            font-family: 'Book Antiqua';
            font-size: medium;
        }
    </style>

    <div class="main-content">
<%--        <span class="title-text">Canteen >> Food Balance Report</span>--%>
        
        <div class="panel panel-default" style="margin-top: 10px;">
            <div class="panel-heading">
                <i class="fa fa-external-link-square"></i>&nbsp;&nbsp;FOOD BALANCE REPORT
                <button type="button" class="close" onclick="location.href='../Home/Hompg.aspx'" style="font-size: 25px; line-height: 0.6;">
                    <span aria-hidden="true">&times;</span>
                </button>
            </div>
            <div class="panel-body">
                <div class="row">
                    <div class="col-md-12 text-center">
                        <div class="form-inline">
                            <div class="form-group">
                                <label for="<%= ddlCategory.ClientID %>">Food Category : </label>
                                <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-control" Style="width: 250px; margin-left: 10px;">
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div style="margin-top: 15px;">
                            <asp:Button ID="btnGetData" runat="server" Text="Get Data" CssClass="btn btn-primary" OnClick="btnGetData_Click" />
                        </div>
                    </div>
                </div>

                <div class="row table-responsive">
                    <div class="col-md-12">
                        <asp:GridView ID="gvFoodBalance" runat="server" AutoGenerateColumns="False" 
                            CssClass="table table-bordered table-striped" 
                            Width="60%"  style="margin-left: 19%;" ShowHeaderWhenEmpty="true" 
                            EmptyDataText="No records found" 
                            AllowPaging="true" PageSize="15" OnPageIndexChanging="gvFoodBalance_PageIndexChanging">
                            <HeaderStyle CssClass="grid-header" BackColor="#214072" ForeColor="White" Height="40px" />
                            <Columns>
                                <asp:TemplateField HeaderText="SR NO">
                                    <ItemTemplate>
                                        <%# Container.DataItemIndex + 1 %>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="10%" />
                                </asp:TemplateField>
                                <asp:BoundField DataField="Food_Category" HeaderText="Food Category">
                                    <ItemStyle Width="25%" HorizontalAlign="Center" />
                                </asp:BoundField>
                                <asp:BoundField DataField="Food_Name" HeaderText="Food Name">
                                    <ItemStyle Width="40%" HorizontalAlign="Center" />
                                </asp:BoundField>
                                <asp:BoundField DataField="Plate" HeaderText="Plate">
                                    <ItemStyle HorizontalAlign="Center" Width="25%" />
                                </asp:BoundField>
                            </Columns>
                            <PagerStyle CssClass="cssPager" />
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
