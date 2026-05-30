<%@ Page  Language="C#" MasterPageFile="~/MasterPage/MasterPage.master"
    AutoEventWireup="true" CodeFile="CreateGroup.aspx.cs" Inherits="Groupanduser_CreateGroup" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language="javascript" type="text/javascript">
    $(document).ready(function(){
        $('#txtGroupName').focus();
//        onclickMenu(60);
    });
    function Getgroupdetails(GroupID)
    {
        $.ajax({
            type:"POST",
            url:"CreateGroup.aspx/GetGroups",
            data:"{GroupID:"+GroupID+"}",
            contentType:"application/json; charset=utf-8",
            dataType:"json",
            success:function(msg){
                if(msg.d[0].GroupId != 0)
                {
                    $('#txtGroupName').val(msg.d[0].GroupName);
                    $('#txtGroupDesc').val(msg.d[0].GroupDescription);
                    
                    var status = msg.d[0].Status;

                     if(status==1)
                        $('#chkActive').attr("checked","checked");
                     else
                        $('#chkActive').prop("checked",null);
                        
                    $('#txtGroupName').focus();
                }
            },
            error:function(){
             jAlert('Group details not load', 'Loading Error...', function(r) {});
            }
        });
    }
    function ClearForm()
    {
        $('#txtGroupName').focus();
        $('#txtGroupName').val("");
        $('#txtGroupDesc').val("");
        $('#<%=HiddenGroupID.ClientID %>').val("");
    }
    
    function Redirectpage()
    {
        window.location="DisplayGroup.aspx";
    } 
    function InsertUpdateGroups()
    {
         var status;
         if($("#chkActive")[0].checked==true)
            status=1;
         else
            status = 0;   
            $('#btnsubmit').prop('disabled','disabled');
            $.ajax({
                type:"POST",
                url:"CreateGroup.aspx/InsertUpdateGroups",
                data:"{GroupName:'"+$('#txtGroupName')[0].value+"',GroupDesc:'"+$('#txtGroupDesc')[0].value+"',intStatus:"+status+",HiddenGroupID:'"+$('#<%=HiddenGroupID.ClientID %>')[0].value+"'}",
                contentType:"application/json; charset=utf-8",
                dataType:"json",
                success:function(msg){
                    Onsuccess(msg.d);
                },
                error:function(){
                    jAlert('Erro occured', 'Error Message', function(r) {
                    });
                }
            });
    }
    
    function Onsuccess(response)
    {
        switch(response)
        {
            case 100:
                jAlert('Group Detail Submitted Successfully', 'Information Message', function(r) {
                    ClearForm();
                    Redirectpage();
                });
                break;
            case 50:
                jAlert('Group Detail Updated Successfully', 'Information Message', function(r) {
                    ClearForm();
                    Redirectpage();
                });            
                break;
            case -1:
            case 0:
                jAlert('Group not submitted/updated.', 'Information Message', function(r) {}); 
                break;
        }
    }
    function fnRequiredGroup() 
    {
        if (LTrim(RTrim($('#txtGroupName')[0].value)) == '') 
        {
            jAlert('Plz enter group name.', 'Enter group name', function(r) {
            $('#txtGroupName').focus();
            });
            return;
        }
        else if (LTrim(RTrim($('#txtGroupDesc')[0].value)) == '') 
        {
            jAlert('Plz enter group description.', 'Enter group description', function(r) {
            $('txtGroupDesc').focus();
            });
            return;
        }
        //if validation ok the call this methode
        InsertUpdateGroups();
      }
      function LTrim(value) {
          var re = /\s*((\S+\s*)*)/;
          return value.replace(re, "$1");
      }

      function RTrim(value) {
          var re = /((\s*\S+)*)\s*/;
          return value.replace(re, "$1");
      }
    </script>

    
        <input id="HiddenGroupID" runat="server" type="hidden" enableviewstate="true" />

   <%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Administrator  >> Group Creation</span>--%>
    <div class="header" style="background-color:#060613;color:FloralWhite;">
    </div>
    <div class="form">
        <table class="data-table" width="100%" id="table1">
            
            <tr style="color:Blue">
                <td class="Label" align="right" style="color:Blue">
                    Group Name&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtGroupName" type="text" onblur="DoBlur(this);" onfocus="DoFocus(this);" class="inputText" />
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="color:Blue">
                    Group Description&nbsp;&nbsp;
                </td>
                <td colspan="3">
                    <input id="txtGroupDesc" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        style="width: 56%;" />
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">Active&nbsp;&nbsp;</td>
                    <td class="Label" align="left">
                        <input type="checkbox" id="chkActive" checked="checked"
                    </td>
            </tr>
            <tr>
                <td colspan="4" style="height: 2px;">
                </td>
            </tr>
            <tr>
                <td>
                </td>
                <td colspan="3" align="left" style="color:Blue">
<input type="button" onclick="return fnRequiredGroup();" value="Add Group" class="button" style="width:120px;" />
                    <input type="button" onclick="ClearForm();" value="Clear" class="button"/>
                    <input type="button" onclick="Redirectpage();" value="Back" class="button"/>                </td>
            </tr>
        </table>
    </div>
</asp:Content>
