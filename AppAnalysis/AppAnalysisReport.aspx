<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"CodeFile="AppAnalysisReport.aspx.cs" Inherits="AppAnalysis_AppAnalysisReport"  %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <style>


        @media (max-width: 901px) {

            #container1111{


                display: flex;
            flex-direction: column;



            }

            #main1{

                display:flex;
            }

            

            #divCircle1{
                width:400px;
            }


             #divCircle2{
                width:400px;
            }

              #divCircle3{
                width:400px;
            }






        }









        #bi-eye1{

            position: relative;
             top: 4px;
            right: 2px;

        }

          #bi-eye2{

            position: relative;
             top: 4px;
            right: 2px;

        }

            #bi-eye3{

            position: relative;
             top: 4px;
            right: 2px;

        }

         td {
            font-size: 14px;
            text-align:center;
            justify-content:flex-start;
        }
        th{
            text-align:center;
            font-size: 12px;
        }
        .cssPager td {
            padding-left: 4px;
            padding-right: 4px;
            text-align: -webkit-left;
            font-size: 15px;
            background-color: #a5811c6e;
            color: #fff;
        }
        .modal4 {
            display: none;
            position: absolute;
            top: 0px;
            left: 0px;
            background-color: black;
            z-index: 9999;
            opacity: 0.8;
            filter: alpha(opacity=60);
            -moz-opacity: 0.8;
            min-height: 100%;
        }

        #divImage {
             display: none;
            z-index: 99999;
            position: fixed;
            top: 50px;
            left: 0;
            background-color: White;
            height: 260px;
            width: 500px;
            padding: 3px;
            border: solid 1px black;
        }
        .labelst
        {
            font-size:12px;
            font-weight:bold;
        }



        @media only screen and (max-width: 900px) {


         #container1111{

             display:flex;

         }


        }
    </style>
 <!--    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            debugger;
           fndestination();
});

      function fndestination()
        {
            $.ajax({
                type: "post",
                url: "AppAnalysisReport.aspx/getdestionation",
                data: "",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $('#txtdestination').empty();
                    $('#txtdestination').append("<option value='0'>--Select--</option>");
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        $('#txtdestination').append("<option value='" + obj.id + "'>" + obj.Destination + "</option>");
                    });

                },
                Error: function () {
                }
            });
        }
     </script>

     -->
    <div class="main-content">
        <div class="container" style="width:auto;">
            <div class="row">
                <div class="col-md-12" id="main1">
                    <%--<br />--%>
                    <div class="panel panel-default" style="width:auto;">
                        <div class="panel-heading text-left">                             
                      <%--     <b> <i class="fa fa-external-link-square"></i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;APP ANALYSIS</b>--%>
                             <button type="button" class="close" data-dismiss="modal" aria-label="Close" runat="server" onclick="location.href='../Home/Hompg.aspx'" style="font-size: 35px; margin-top: -10px">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>
                  <%-- <div class="container-fluid">                           
                            <div>                             
                               <span class="btn btn-primary btn-block border-0 py-3" style="font-weight:bold; 
                             font-family:Book Antiqua; font-size:15px;text-align:left"> TOTAL STUDENT
                               &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            APP INSTALLED&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                    APP NOT INSTALLED</span> 
                        </div>
                       </div>--%>








   


<br />

<div id="container1111"  class="col-md-12">    


                        <div class="col-md-4" id="divCircle1" >
                    <div style="height: 100px;background-color: #f2ffbc;border-color: #000000;" class="panel panel-default">
                        <div class="panel-body">

                            <div id="container" style="
    position: absolute;
    left: 250px;"
>   <svg  xmlns="http://www.w3.org/2000/svg" width="16" height="16" fill="currentColor" class="bi bi-person" viewBox="0 0 16 16" style="
    width: 80px;
    height: 50px;
">
  <path d="M8 8a3 3 0 1 0 0-6 3 3 0 0 0 0 6m2-3a2 2 0 1 1-4 0 2 2 0 0 1 4 0m4 8c0 1-1 1-1 1H3s-1 0-1-1 1-4 6-4 6 3 6 4m-1-.004c-.001-.246-.154-.986-.832-1.664C11.516 10.68 10.289 10 8 10s-3.516.68-4.168 1.332c-.678.678-.83 1.418-.832 1.664z"/>
</svg> </div>



                            <div id="container1" style=" height: 187px; font-weight: bold; margin: 0 auto">TOTAL STUDENTS  
                                
                                
                                
                                <br><br><div style="color:darkorange;font-family:bold;"> <span style="color:black; padding: 10px;" id="div2">    <asp:Label ID="Label7" style="font-size: 18px; position: absolute;top: 45px;" runat="server" Text=""  ></asp:Label>  </span> <br>
                                    
                                    
                                    
                                        
                                        <span id="viewIcon" style="cursor: pointer;">
                                            <asp:LinkButton ID="LinkButton2" runat="server" onclick="Btn_GetData1"  Style="position: relative;bottom: 3px;cursor: pointer;color: #ef7e11;">

                                    <svg xmlns="http://www.w3.org/2000/svg" style="position:relative;bottom:6px;top: 0px;
    color: #000000;
" width="20" height="20" fill="currentColor" id="bi-eye1" class="bi bi-eye" viewBox="0 0 16 16">
  <path d="M16 8s-3-5.5-8-5.5S0 8 0 8s3 5.5 8 5.5S16 8 16 8M1.173 8a13 13 0 0 1 1.66-2.043C4.12 4.668 5.88 3.5 8 3.5s3.879 1.168 5.168 2.457A13 13 0 0 1 14.828 8q-.086.13-.195.288c-.335.48-.83 1.12-1.465 1.755C11.879 11.332 10.119 12.5 8 12.5s-3.879-1.168-5.168-2.457A13 13 0 0 1 1.172 8z"/>
  <path d="M8 5.5a2.5 2.5 0 1 0 0 5 2.5 2.5 0 0 0 0-5M4.5 8a3.5 3.5 0 1 1 7 0 3.5 3.5 0 0 1-7 0"/>
</svg><i class="bi bi-eye" style="
    font-size: 20px;color:#000bff;font-family: math;position: relative;bottom: 6px;">views></i></asp:LinkButton>  </span> </div>
                            </div>
                            
                        </div>
                     
                    </div>
               
            </div>






        <div  class="col-md-4" id="divCircle2" >
                    <div style="height: 100px;background-color: #e5fffe;border-color: #000000;" class="panel panel-default">
                        <div class="panel-body">

                             <div id="container_1" style="
    position: absolute;
    left: 250px;"
>   <svg  xmlns="http://www.w3.org/2000/svg" width="16" height="16" fill="currentColor" class="bi bi-person" viewBox="0 0 16 16" style="
    width: 80px;
    height: 50px;fill: #04f709;
">
  <path d="M8 8a3 3 0 1 0 0-6 3 3 0 0 0 0 6m2-3a2 2 0 1 1-4 0 2 2 0 0 1 4 0m4 8c0 1-1 1-1 1H3s-1 0-1-1 1-4 6-4 6 3 6 4m-1-.004c-.001-.246-.154-.986-.832-1.664C11.516 10.68 10.289 10 8 10s-3.516.68-4.168 1.332c-.678.678-.83 1.418-.832 1.664z"/>
</svg> <svg style="
    position: relative;
    width: 30px;
    height: 50px;
    right: 30px;
    bottom: 5px;
" xmlns="http://www.w3.org/2000/svg" width="16" height="16" fill="currentColor" class="bi bi-check" viewBox="0 0 16 16">
  <path d="M10.97 4.97a.75.75 0 0 1 1.07 1.05l-3.99 4.99a.75.75 0 0 1-1.08.02L4.324 8.384a.75.75 0 1 1 1.06-1.06l2.094 2.093 3.473-4.425z"/>
</svg></div>
                            <div id="container2" style=" height: 187px; font-weight: bold; margin: 0 auto">APP INSTALLED <br><br><div style="color:darkorange;font-family:bold;"> <span style="color:black; padding: 10px;" id="div2"> <asp:Label ID="Label9" style="font-size: 18px;position: absolute;top: 45px;" runat="server" Text=""></asp:Label></span> <br>                      
                                
                                
                                 <span id="viewIcon1"  style="cursor: pointer;">

                                     <asp:LinkButton ID="LinkButton3" runat="server" onclick="Btn_GetData2"  Style="position: relative;bottom: 3px;cursor: pointer;color: #ef7e11;">
                                <svg xmlns="http://www.w3.org/2000/svg" style="position:relative;bottom:6px;top: 0px;
    color: #000000;
" width="20" height="20" fill="currentColor" id="bi-eye2" class="bi bi-eye" viewBox="0 0 16 16">
  <path d="M16 8s-3-5.5-8-5.5S0 8 0 8s3 5.5 8 5.5S16 8 16 8M1.173 8a13 13 0 0 1 1.66-2.043C4.12 4.668 5.88 3.5 8 3.5s3.879 1.168 5.168 2.457A13 13 0 0 1 14.828 8q-.086.13-.195.288c-.335.48-.83 1.12-1.465 1.755C11.879 11.332 10.119 12.5 8 12.5s-3.879-1.168-5.168-2.457A13 13 0 0 1 1.172 8z"/>
  <path d="M8 5.5a2.5 2.5 0 1 0 0 5 2.5 2.5 0 0 0 0-5M4.5 8a3.5 3.5 0 1 1 7 0 3.5 3.5 0 0 1-7 0"/>
</svg> <i class="bi bi-eye" style="
    font-size: 20px;color:#000bff;font-family: math;position: relative;bottom: 6px;">views></i>
                                     
                                     </asp:LinkButton></span></div>
                            </div>
                            
                        </div>
                     
                    </div>
               
            </div>





    



        <div style="position: relative; " class="col-md-4" id="divCircle3">
                    <div style="height: 100px;background-color: #d8b0ff4f;border-color: #000000;" class="panel panel-default">
                        <div class="panel-body">
                             <div id="container_2" style="
    position: absolute;
    left: 250px;"
>   <svg  xmlns="http://www.w3.org/2000/svg" width="16" height="16" fill="currentColor" class="bi bi-person" viewBox="0 0 16 16" style="
    width: 80px;
    height: 50px;fill: #d80d0d;
">
  <path d="M8 8a3 3 0 1 0 0-6 3 3 0 0 0 0 6m2-3a2 2 0 1 1-4 0 2 2 0 0 1 4 0m4 8c0 1-1 1-1 1H3s-1 0-1-1 1-4 6-4 6 3 6 4m-1-.004c-.001-.246-.154-.986-.832-1.664C11.516 10.68 10.289 10 8 10s-3.516.68-4.168 1.332c-.678.678-.83 1.418-.832 1.664z"/>
</svg><svg   style="
    position: relative;
    width: 30px;
    height: 50px;
    right: 30px;
    bottom: 5px;
"xmlns="http://www.w3.org/2000/svg" width="16" height="16" fill="currentColor" class="bi bi-x" viewBox="0 0 16 16">
  <path d="M4.646 4.646a.5.5 0 0 1 .708 0L8 7.293l2.646-2.647a.5.5 0 0 1 .708.708L8.707 8l2.647 2.646a.5.5 0 0 1-.708.708L8 8.707l-2.646 2.647a.5.5 0 0 1-.708-.708L7.293 8 4.646 5.354a.5.5 0 0 1 0-.708"/>
</svg>




                             </div>
                            <div id="container3" style=" height: 187px; font-weight: bold; margin: 0 auto">APP NOT INSTALLED<br><br><div style="color:darkorange;font-family:bold;"> <span style="color:black; padding: 10px;" id="div2"> <asp:Label ID="Label8" style="font-size: 18px;position: absolute;top: 45px;" runat="server" Text=""></asp:Label></span>  <br>
                                
                                <span id="viewIcon3"  style="cursor: pointer;"><asp:LinkButton ID="LinkButton4" runat="server" onclick="Btn_GetData3"  Style="position: relative;bottom: 3px;cursor: pointer;color: #ef7e11;">
                                <svg xmlns="http://www.w3.org/2000/svg" style="position:relative;bottom: 6px;top: 0px;
    color: #000000;
" width="20" height="20" fill="currentColor" id="bi-eye3" class="bi bi-eye" viewBox="0 0 16 16">
  <path d="M16 8s-3-5.5-8-5.5S0 8 0 8s3 5.5 8 5.5S16 8 16 8M1.173 8a13 13 0 0 1 1.66-2.043C4.12 4.668 5.88 3.5 8 3.5s3.879 1.168 5.168 2.457A13 13 0 0 1 14.828 8q-.086.13-.195.288c-.335.48-.83 1.12-1.465 1.755C11.879 11.332 10.119 12.5 8 12.5s-3.879-1.168-5.168-2.457A13 13 0 0 1 1.172 8z"/>
  <path d="M8 5.5a2.5 2.5 0 1 0 0 5 2.5 2.5 0 0 0 0-5M4.5 8a3.5 3.5 0 1 1 7 0 3.5 3.5 0 0 1-7 0"/>
</svg><i class="bi bi-eye" style="
    font-size: 20px;color:#000bff;font-family: math;position: relative;bottom: 6px;">views></i>  </asp:LinkButton></span></div>
                            </div>
                            
                        </div>
                     
                    </div>
               
            </div>








</div>





















                        <div class="container-fluid">                           
                            <div class="row">                             
                                <div class="col-md-12">
                                    <div class="col-md-12"> 
                                        <div class="col-md-3"> </div> 
                                         <div class="col-md-2">
                                            <div class="form-group">
                                                <label class="control-label">Section</label>
                                                 <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ValidationGroup="Group1" InitialValue="0" ControlToValidate="ddlSection" ErrorMessage="*" ToolTip="Please Select Location" ForeColor="Red" Font-Bold="true" />                                                
                                                <asp:DropDownList ID="ddlSection" runat="server" class="form-control" OnSelectedIndexChanged="Standard_TextChanged" AutoPostBack="true">                                                                                                         
                                                 </asp:DropDownList>  
                                            </div>
                                        </div>
                                         <div class="col-md-2">
                                            <div class="form-group">
                                                <label class="control-label">Standard</label>
                                                 <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ValidationGroup="Group1" InitialValue="0" ControlToValidate="ddlStandard" ErrorMessage="*" ToolTip="Please Select Category" ForeColor="Red" Font-Bold="true" />                                                
                                                <asp:DropDownList ID="ddlStandard" runat="server"   class="form-control" OnSelectedIndexChanged="Division_TextChanged" AutoPostBack="true">                                                                                                         
                                                 </asp:DropDownList>  
                                            </div>
                                        </div>
                                         <div class="col-md-2">
                                            <div class="form-group">
                                                <label class="control-label">Division</label>
                                                 <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ValidationGroup="Group1" InitialValue="0" ControlToValidate="ddlDivision" ErrorMessage="*" ToolTip="Please Select Asset Type" ForeColor="Red" Font-Bold="true" />                                                
                                                <asp:DropDownList ID="ddlDivision" runat="server" class="form-control">                                                                                                         
                                                 </asp:DropDownList>  
                                            </div>
                                        </div> 
                                        <div class="col-md-3"> </div> 
                                    </div>                                   
                                                                                                                                                             
                                    </div>                                                                  
                                <div class="col-md-12 text-center">
                                    <asp:Button ID="submit" class="btn btn-primary"  runat="server" Text="Submit" OnClick="Btn_GetData"/>
                                </div>  
                                
                                <div class="col-12">
                                <div style="width: auto;"><br />
                                    <asp:GridView ID="GridView2" runat="server"   AutoGenerateColumns="False" DataKeyNames="StudentCode" CellPadding="4" ForeColor="#333333" HorizontalAlign="Center" GridLines="None" Font-Size="12px" AllowPaging="True"  OnPageIndexChanging="OnPageIndexChanging1" ShowHeaderWhenEmpty="true" EmptyDataRowStyle-ForeColor="Red" EmptyDataRowStyle-Font-Size="Large" EmptyDataRowStyle-CssClass="text-center" OnRowDataBound="gvrecords_RowDataBound" EmptyDataText="No records Found" PageSize="10" Width="98%" ShowFooter="true">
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
                                             <asp:TemplateField HeaderText="Section">
                                                <ItemTemplate>
                                                    <asp:Label ID="Label1" runat="server" Text='<%#Eval("Section") %>' style="text-align:left" Width="120"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                             <asp:TemplateField HeaderText="Standard">
                                                <ItemTemplate>
                                                    <asp:Label ID="Label2" runat="server" Text='<%#Eval("Standard") %>' Width="20"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                             <asp:TemplateField HeaderText="Division">
                                                <ItemTemplate>
                                                    <asp:Label ID="Label3" runat="server" Text='<%#Eval("Division") %>' Width="40"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>                                             
                                            <asp:TemplateField HeaderText="Student Code">
                                                <ItemTemplate>
                                                    <asp:Label ID="Label4" runat="server" Text='<%#Eval("StudentCode") %>' Width="80"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField> 
                                             <asp:TemplateField HeaderText="Status">
                                                <ItemTemplate>
                                                    <asp:Label ID="Label5" runat="server" Text='<%#Eval("Status Install") %>' Width="100"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                               <asp:TemplateField HeaderText="Installed On">
                                                <ItemTemplate>
                                                    <asp:Label ID="Label6" runat="server" Text='<%#Eval("Installed On") %>' style="text-align:left" Width="135"></asp:Label>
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
                            </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>    
    <script type="text/javascript">
             
     </script>
</asp:Content>
