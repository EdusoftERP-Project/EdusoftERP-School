<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="frmAccessControl.aspx.cs" Inherits="Home_frmAccessControl"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script type="text/javascript" language="javascript">
        $(document).ready(function(){
          //fnCheckRecord();
//           onclickMenu(60);
           fnBindGroup();
        });

    function fnBindGroup(){
        $.ajax({
            type:"POST",
            url:"CreateUser.aspx/GetGroups",
            data:"{}",
            contentType:"application/json;charset=utf-8",
            dataType:"json",
            success:function(msg){  
                if(msg!=null && msg!=""){
                    if(msg.d!=null && msg.d!=""){
                        if(msg.d.length >0){
                             $('#ddlgroup').get(0).options.length = 0;
                             $('#ddlgroup').get(0).options[0] = new Option("Select", "0");
                             $.each(msg.d, function(index, item) {
                                    $('#ddlgroup').get(0).options[$('#ddlgroup').get(0).options.length] = new Option(item.GroupName, item.GroupId);
                                 
                             });
                              $('#ddlgroup').bind("change", function() {
                                  fnBindUser($(this).val());
                                  fnclickradio("");
                                  $('#ddluser').focus();
                              })
                        }
                    }
                }
            },
            error:function(){
                alert('Error oocued while binding designation');
            }
        });
    }
    //user binding
    function fnBindUser(GroupId){
        $.ajax({
            type:"POST",
            url:"frmAccessControl.aspx/Getusers",
            data:"{GroupId:"+GroupId+"}",
            contentType:"application/json;charset=utf-8",
            dataType:"json",
            success:function(msg){  
                if(msg!=null && msg!=""){
                    if(msg.d!=null && msg.d!=""){
                        if (msg.d.length > 0) {
                            $('#ddluser').get(0).options.length = 0;
                            $('#ddluser').get(0).options[0] = new Option("Select", "0");
                            $.each(msg.d, function (index, item) {
                                $('#ddluser').get(0).options[$('#ddluser').get(0).options.length] = new Option(item.UserName + '-' + item._Stdand, item.UserId);
                            });
                            $('#ddluser').bind("change", function () {
                                if ($('#ddlgroup option:selected').val() == "0") {
                                    alert('Please select group first.');
                                }
                                if ($(this).val() != "0") {
                                    $('#txtmessage')[0].innerHTML = "Permission for " + " " + $('#ddluser option:selected').text() + " of " + $('#ddlgroup option:selected').text() + " group.";
                                    //                                    $('#ListBox input:checkbox').each(function(){
                                    //                                        if($(this)[0].id!="chkall")
                                    //                                           if($(this)[0].checked==true)
                                    //                                               fnClickdoctype($('#hiddenDocID')[0].value);
                                    //                                    });
                                    fnClickdoctype();

                                } else
                                    $('#txtmessage')[0].innerHTML = "Permission for"
                            })
                        }
                        else {
                            $('#ddluser').get(0).options.length = 0;
                            $('#ddluser').get(0).options[0] = new Option("Select", "0");
                        }
                    } else {
                        $('#ddluser').get(0).options.length = 0;
                        $('#ddluser').get(0).options[0] = new Option("Select", "0");
                    }

                }
            },
            error:function(){
                alert('Error oocued while binding user');
            }
        });
    }
    //doctype binding
//    function fnBindDoctype(){
//        $.ajax({
//            type:"POST",
//            url:"frmAccessControl.aspx/GetDoctype",
//            data:"{}",
//            contentType:"application/json;charset=utf-8",
//            dataType:"json",
//            success:function(msg){  
//                if(msg!=null && msg!=""){
//                    if(msg.d!=null && msg.d!=""){
//                        if(msg.d.length >0){
//                           // $('#ListBox').append(tds);
//                            var tds ="<table class='data-table' style='width:90%;'>";
//                            for(var i=0;i<msg.d.length;i++){
//                                if (((i) % 2) === 0)
//                                    tds += "<tr class='odd'>";
//                                else
//                                    tds += "<tr class='even'>";
//                                
//                                if(i!=0) 
//                                    tds+="<td style='width:2%;'><input type='checkbox' id=chk_"+msg.d[i].DocID+" onclick='fnclickcheckbox("+msg.d[i].DocID+",this);'/></td>" ;
//                                else
//                                    tds+="<td style='width:2%;'><input type='checkbox' id=chk_"+msg.d[i].DocID+" onclick='fnclickcheckbox("+msg.d[i].DocID+",this);'/></td>" ;    
//                                tds+="<td align='left'>";
//                                tds+="<a href='javascript:void(0)' onclick='fnclickcheckbox("+msg.d[i].DocID+");'>"+msg.d[i].DocType+"</a>"
//                                tds+="</td></tr>";   
//                            }
//                            //add checkbox for check all
//                            tds+="<tr><td style='height:15px;' colspan='2'></td></tr>"
//                            tds+="<td style='width:2%;'><input type='checkbox' id='chkall' onclick='fncheckall();'</td>" ;
//                            tds+="<td align='left'>";
//                            tds+="Check All";
//                            tds+="</td></tr>";
//                            
//                            $('#ListBox').append(tds);
//                        }else{alert('Please create department.');}
//                    }else{alert('Please create deparment.');}
//                }else{alert('Please create deparment.');}
//            },
//            error:function(){
//                alert('Error oocued while binding user');
//            }
//        });
//    }
//    function fncheckall(){
//        $('#ListBox input:checkbox').each(function(){
//            if($('#chkall')[0].checked==true)
//                $(this)[0].checked=true;
//            else
//                $(this)[0].checked=false;
//        });
//    }
    function fnClickdoctype(){
        //$('#hiddenDocID')[0].value=docid;
        $.ajax({
            type:"POST",
            url:"frmAccessControl.aspx/GetAccess",
            data:"{GroupId:'"+$('#ddlgroup option:selected').val()+"',UserId:'"+$('#ddluser option:selected').val()+"'}",
            contentType:"application/json;charset=utf-8",
            dataType:"json",
            success:function(msg){  
                if(msg!=null && msg!=""){
                    if(msg.d!=null && msg.d!=""){
                        if(msg.d.length >0){
                            fnclickradio(msg.d[0].Access);
                        }else{
                           fnclickradio("");
                        }
                    }
                    else{
                      fnclickradio("");
                    }
                 }
                 else{
                     fnclickradio("");
                 }
            },
            error:function(){
            }
         });               
    }
    function fnclickradio(ctlvalue){
        switch(ctlvalue){
            case "F":
              $('#FullControl').attr('checked','checked');
              $('#Modify').prop('checked',null);
              $('#View').prop('checked',null); 
              $('#NoAccess').prop('checked',null);
              $('#FullControl').focus();
            break;
            case "M":
              $('#Modify').attr('checked','checked');
              $('#FullControl').prop('checked',null);
              $('#View').prop('checked',null); 
              $('#NoAccess').prop('checked',null);
              $('#Modify').focus();
            break;
            case "V":
              $('#View').attr('checked','checked');
              $('#Modify').prop('checked',null);
              $('#FullControl').prop('checked',null); 
              $('#NoAccess').prop('checked',null);
              $('#View').focus();
            break;
            case "N":
              $('#NoAccess').attr('checked','checked');
              $('#Modify').prop('checked',null);
              $('#View').prop('checked',null); 
              $('#FullControl').prop('checked',null);
              $('#NoAccess').focus();
            break;
            default:
              $('#NoAccess').attr('checked','checked');
              $('#Modify').prop('checked',null);
              $('#View').prop('checked',null); 
              $('#FullControl').prop('checked',null);
              $('#NoAccess').focus();
            break;    
        }
    }

    
    function fnInsertupdateAccess(){
        if($('#ddlgroup option:selected').val()=="0"){
           jAlert('Please select group.', 'Information Message', function(r) {});
            $('#ddlgroup').focus();
            return;
        }
        if($('#ddluser option:selected').val()=="0"){
            //alert('Please select user.');
            jAlert('Please select user.', 'Information Message', function(r) {});
            $('#ddluser').focus();
            return;
        }
        if($('input[name=AccessRatio]:checked').val()=="undefined"){
            //alert('Please select access right.');
            jAlert('Please select access right.', 'Information Message', function(r) {});
            //$('#ddlgroup').focus();
            return;
        }
        
      $('#btnsubmit').prop('disabled','disabled');
        
        $.ajax({
            type:"POST",
            url:"frmAccessControl.aspx/InsertupdateAccessDetails",
            data:"{Symbol:'"+$('input[name=AccessRatio]:checked').val()+"',GroupId:'"+$('#ddlgroup option:selected').val()+"',UserId:'"+$('#ddluser option:selected').val()+"'}",
            contentType:"application/json;charset=utf-8",
            dataType:"json",
            success:function(msg){  
                if(msg.d!=null && msg.d!=""){
                    switch(msg.d){
                       
                        case 0:
                        case -1:
                            //alert('Problem in application,please restart the application.');
                            jAlert('Problem in application,please restart the application.', 'Information Message', function(r) {
                           
                             });
                        break;
                        default :
                        jAlert('Access applied successfully.', 'Information Message', function(r) {
                           
                             });
                        break;
                    }
                }
            },
            error:function(msg){
                alert('Error while inserting'+msg.d)
            }
         });    
      }
    </script>

    <%--    <input type="hidden" id="hiddenDocID" enableviewstate="true" />
--%>
   <%-- <span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
      HR >> Right Access Management </span>--%>
    <div class="header" style="background-color:#060613;color:FloralWhite; display:none;">
    </div>
    <div class="form">
        <table class="data-table" width="100%">
            <tr>
                <td class="Label" align="right" style="width: 15%;">
                    Group Name&nbsp;&nbsp;
                </td>
                <td align="left" class="Label" style="width: 1%;">
                    <select style="width: 300px" id="ddlgroup">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td align="left" rowspan="2" class="Label" style="font-weight: bolder;color:red;font-size: 12pt;">
                   <%-- <div class="summary-sky-color" align="left" style="color:red;font-size: 12pt;">
                        Select Group Name then user for assign opratinal rights to selected user.
                    </div>--%>
                     <ul>
                        <li style="list-style-type:square"> Select Group Name then select user for assign the right access.</li>                                         
                    </ul>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 15%;">
                    User&nbsp;&nbsp;
                </td>
                <td align="left" style="width: 25%;" colspan="2">
                    <select style="width: 300px;" id="ddluser">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <%-- <tr>
                <td align="left" style="background-color: Navy; color: White;" class="Label" colspan="3">
                    Group Name
                </td>
            </tr>
            <tr>
                <td align="center" colspan="3">
                    <div id="ListBox" class="Label">
                    </div>
                </td>
            </tr>--%>
            <tr>
                <td id="txtmessage" align="left" style="background-color: Navy; color: White;" class="Label"
                    colspan="3">
                    Permission For
                </td>
            </tr>
            <tr>
                <td class="Label" colspan="2" style="padding-left: 165px;font-weight: bolder">
                    <br /> 
                   <%-- <input type="radio" name="AccessRatio" id="FullControl" value="F" onclick="fnclickradio(this.value);" />
                    Full Control(Import,Print,Export,Delete)<br />--%>
                     <input type="radio" name="AccessRatio" id="FullControl" value="F" onclick="fnclickradio(this.value);" />
                    Full Control<%--<br />--%>&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;                  <%-- <br />--%>
                  <%--  <input type="radio" name="AccessRatio" id="Modify" value="M" onclick="fnclickradio(this.value);" />
                    Modify<br />
                    <br />
                    <input type="radio" name="AccessRatio" id="View" value="V" onclick="fnclickradio(this.value);" />
                    View<br />
                    <br />--%>
                    <input type="radio" name="AccessRatio" id="NoAccess" value="N" onclick="fnclickradio(this.value);" />
                    Part Access<br />
                    <br />
                </td>
                <td class="summary-SKY-color" style="color:red;font-size: 12pt;font-weight: bolder;">
                    <ul>
                        <li style="list-style-type:square">Full Control&nbsp;:&nbsp;User can access the assign menus with edit & update.</li>
                     <%--   <li><strong>Modify</strong>: User can add ,update ,view, print & download
                            records.</li>
                        <li><strong>View</strong>: User can have only view right.</li>--%>
                        <li style="list-style-type:square">Part Access&nbsp;&nbsp;&nbsp;:&nbsp;User can access the assign menus only.</li>
                    </ul>
                </td>
            </tr>
            <tr>
                <td align="center" colspan="3">
                    <input type="button" class="button" id="btnsubmit" value="Submit" onclick="fnInsertupdateAccess();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
