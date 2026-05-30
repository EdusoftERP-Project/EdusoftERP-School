<%@ Page Title="Current Menus" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="CanteenCurrentMenus.aspx.cs" Inherits="CanteenManagement_CanteenCurrentMenus" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
        <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/5.15.4/css/all.min.css" rel="stylesheet" />
        <style>
            .menu-container {
                background-color: #fff;
                max-width: 800px;
                margin: 30px auto;
                border: 1px solid #e0e0e0;
                box-shadow: 0 4px 8px rgba(0, 0, 0, 0.05);
                font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
                border-radius: 4px;
            }

            .menu-header {
                background-color: #f7f7f7;
                padding: 15px 20px;
                border-bottom: 1px solid #e0e0e0;
                display: flex;
                justify-content: space-between;
                align-items: center;
                border-radius: 4px 4px 0 0;
            }

            .menu-header h4 {
                margin: 0;
                font-size: 16px;
                font-weight: 600;
                color: #333;
                text-transform: uppercase;
                letter-spacing: 0.5px;
                display: flex;
                align-items: center;
            }

            .menu-header h4 i {
                margin-right: 10px;
                color: #555;
            }

            .menu-body {
                padding: 30px 40px;
            }

            .category-block {
                margin-bottom: 25px;
            }

            .category-title {
                font-size: 18px;
                font-weight: 600;
                color: #333;
                margin-bottom: 10px;
                border-bottom: 1px dashed #ccc;
                padding-bottom: 5px;
                display: inline-block;
                min-width: 150px;
            }

            .food-table {
                width: 100%;
                border-collapse: collapse;
            }

            .food-table td {
                padding: 6px 0;
                font-size: 15px;
                color: #444;
                border-bottom: 1px solid #f9f9f9;
            }

            .food-table td.sr-col {
                width: 40px;
                color: #777;
            }

            .food-table td.name-col {
                text-align: left;
            }

            .food-table td.rate-col {
                text-align: right;
                width: 100px;
                padding-right: 20px;
            }
        </style>

        <div class="main-content">
            <div class="container">
                <div class="menu-container">
                    <div class="menu-header">
                        <h4><i class="fas fa-utensils"></i> CURRENT MENUS</h4>
                        <div style="color: #999; cursor: pointer;">
                            <i class="fas fa-times"></i>
                        </div>
                    </div>
                    <div class="menu-body">
                        <asp:Literal ID="litMenus" runat="server"></asp:Literal>
                    </div>
                </div>
            </div>
        </div>
    </asp:Content>