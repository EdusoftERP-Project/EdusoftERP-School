<%@ Page Language="C#" MasterPageFile="~/MasterF/SMS.master" AutoEventWireup="true" 
CodeFile="SMSHome.aspx.cs" Inherits="SMS_Default"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
     
     <script src="../Javascript/json2.js" type="text/javascript"></script>

    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>

    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>

    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>

    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    
    
    
     <table style="width: 100%"  class="well">
         <tr>
             <td>
                 &nbsp;</td>
             <td>
                 <div align="center">
<div class="row" align="center">
    <div class="box col-md-4" >
        <div class="box-inner">
            <div class="box-header well" >
                <h2><i class="glyphicon glyphicon-list"></i> Balance SMS</h2>

                <div class="box-icon">
                    <a href="#" class="btn btn-setting btn-round btn-default"><i
                            class="glyphicon glyphicon-cog"></i></a>
                    <a href="#" class="btn btn-minimize btn-round btn-default"><i
                            class="glyphicon glyphicon-chevron-up"></i></a>
                    <a href="#" class="btn btn-close btn-round btn-default"><i
                            class="glyphicon glyphicon-remove"></i></a>
                </div>
            </div>
            <div class="box-content buttons" align="center">
                
                
                <p> 
                   <p>
                   <span class="btn-success" > Your Balance SMS Record Please use 
                   
                   it Properly Fast Sms Service</span> 
                   </p>
                   <p align="center"><asp:Label class="btn btn-primary btn-round btn-lg" ID="Label1" runat="server" Text=""></asp:Label></p>
                   <P align="center">
                   <span> 
                        <img src="../img/SigLogo.jpg" />
                       <p class="btn btn-close btn-round btn-default" align="center"> Powered By Signum ITechnology </p> 
                        </span>
                   </P>
                    <%--<button class="btn btn-primary btn-round btn-lg">Round button</button>
                    <button class="btn btn-round btn-default btn-lg"><i class="glyphicon glyphicon-ok"></i></button>
                    <button class="btn btn-primary"><i class="glyphicon glyphicon-edit glyphicon-white"></i></button>--%>
               
                 </p>
               
            </div>
        </div>
    </div>
    
    <%--<div class="box col-md-4" >
        <div class="box-inner">
            <div class="box-header well" >
                <h2><i class="glyphicon glyphicon-list"></i> Use SMS</h2>

                <div class="box-icon">
                    <a href="#" class="btn btn-setting btn-round btn-default"><i
                            class="glyphicon glyphicon-cog"></i></a>
                    <a href="#" class="btn btn-minimize btn-round btn-default"><i
                            class="glyphicon glyphicon-chevron-up"></i></a>
                    <a href="#" class="btn btn-close btn-round btn-default"><i
                            class="glyphicon glyphicon-remove"></i></a>
                </div>
            </div>
            <div class="box-content buttons" align="center">
                
                
                <p> 
                   <p>
                   <span class="btn-success" > Delivery Status </span> 
                   </p>
                   <p align="center" class="btn btn-primary btn-round btn-lg"><asp:Label  ID="Label2" runat="server" Text=""></asp:Label></p>
                   <P align="center">
                   <span> 
                        <img src="../img/SigLogo.jpg" />
                       <p class="btn btn-close btn-round btn-default" align="center"> Powered By SignumI Technology </p> 
                        </span>
                   </P>
                    <%--<button class="btn btn-primary btn-round btn-lg">Round button</button>
                    <button class="btn btn-round btn-default btn-lg"><i class="glyphicon glyphicon-ok"></i></button>
                    <button class="btn btn-primary"><i class="glyphicon glyphicon-edit glyphicon-white"></i></button>
               
                 </p>
               
            </div>
        </div>
    </div>--%>
 </div>
 </div></td>
             <td>
                 &nbsp;</td>
         </tr>
     </table>
    
    
    
</asp:Content>

