<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="SalarySlip.aspx.cs" Inherits="HR_SalarySlip" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript">
        $(document).ready(function () {
            change();
            $('#dropdownname')[0].value = "";

            //              $('#dropdownyear').on("change",function(){
            //            debugger;
            //                var dname=$('#dropdownname option:selected').val();
            //                var dyear=$('#dropdownyear option:selected').val();
            //                change(dname,dyear);
            //            }   
            //            );

            //            $('#dropdownname').on("change", function () {
            //                debugger;
            //                var dname = $('#dropdownyear option:selected').val();
            //                var dyear = $('#dropdownname option:selected').val();
            //                namechange(dname, dyear);
            //            }
            //            );

            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                url: "SalarySlip.aspx/dropdownstaffname",
                //data: "{Id:"+ID+"}",
                data: "{}",
                dataType: "json",
                success: function (dropdown1) {
                    debugger;
                    $("#dropdownname").empty().append('<option selected value="0">YYY</option>');
                    $.each(dropdown1.d, function (key, value) {
                        debugger;
                        $("#dropdownname").append("<option value='" + value.ID + "'>" + value.Monday + "</option>")
                        //                    

                    });

                    //                    getname($('#dropdownname')[0].value);
                },
                error: function (r) {
                    jAlert('Error Describtion:', +r.d, 'Information Message')
                }
            });

            //            var name =<%= Session["UserID"]%>;
            //            //          if(<%= Session["UserName"]%>=='Admin'){
            //            $("#dropdownname").on("change", function () {
            //                if (name == 1) {
            //                    getname();
            //                }
            //            });
            //            //            }


            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                url: "SalarySlip.aspx/dropdownstaffyear",
                //data: "{Id:"+ID+"}",
                data: "{}",
                dataType: "json",
                success: function (dropdown1) {
                    debugger;
                    $('#dropdownyear').empty().append('<option selected value="0">YYY</option>');
                    $.each(dropdown1.d, function (key, value) {

                        $("#dropdownyear").append("<option value='" + value.ID + "'>" + value.Monday + "</option>")

                    });
                    debugger;

                },
                error: function (r) {
                    jAlert('Error Describtion:', +r.d, 'Information Message')
                }
            });





        })
        $('#dropdownyear').bind('keyup', function (e) {

            if ($('#dropdownyear')[0].value != "") {

                if ($(('#dropdownyear')[0].value.length >= 1)) {

                    yeardetails($('#dropdownyear'));

                }
            }

        });

        $('#dropdownname').bind('keyup', function (e) {

            if ($('#dropdownname')[0].value != "") {

                if ($(('#dropdownname')[0].value.length >= 1)) {

                    namedetails($('#dropdownname'));
                }

            }
        });


        //        function getname(control) {
        //            
        //            //        $('#dropdownname')[0].value;
        //            //        $('#dropdownyear')[0].value;
        //            $.ajax({
        //                type: "POST",
        //                contentType: "application/json; charset=utf-8",
        //                url: "SalarySlip.aspx/getdetails",
        //                data: "{ProfessorName:'" + $('#dropdownname option:selected').val() + "'}",
        //                dataType: "json",
        //                success: function (msg) {
        //                if(msg.d.length>0)
        //                {
        //                    
        //                    $('#autocompleteTable').find("tr:gt(0)").remove();
        //                    $.each(msg.d, function (index, item) {
        //                    debugger;
        //                        $('#autocompleteTable').append("<tr><td align='center'>" + parseInt(parseInt(index) + 1) + "</td><td align='center'>"
        //                        + (item.Name).toUpperCase() + "</td><td align='center'>" + (item.Monday).toUpperCase() + "</td><td align='center'>"+(item.Acadmicyear)+"</td><td align='center'><button type='button' Id='download' class='btn btn-primary' onclick=fnCreateFile('"+ encodeURI(item.Name) +"','"+encodeURI(item.Monday)+"');>Download</button></td></tr>");
        //                        //                        $('#autocompleteTable').append"<tr><td>"+item.+"</tr></td>");
        //                    });
        //                    }
        ////                    else
        ////                    {
        ////                    jAlert('Record not found','Information Message')
        ////                    }
        //                },
        //                error: function (r) {
        //                jAlert('Error Describtion','Information Message')
        //                }
        //            });
        //        }

        function fnCreateFile(Name, Monday, Acadmicyear) {
            debugger;
            //        var ListDetails=[
            //        $('#dropdownname')[0].val()
            //        ];
            //        var jsonText=JSON.stringify({ilist:ListDetails});
            var name = decodeURI(Name);
            $.ajax({
                type: "POST",
                url: "SalarySlip.aspx/CreateFile",
                data: "{name:'" + name + "',CurrMonth:'" + Monday + "',acadmin:'"+Acadmicyear+"'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != null) {

                        if (msg.d != null && msg.d != "") {

                            if (msg.d == "Success") {

                                jAlert('File Created.', 'Information Message', function (r) {
                                    window.open('../reports/ReportViewer.aspx?FileName=PaySlip.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                                });
                            }
                        }
                    }
                },
                error: function (msg) {
                    jAlert('Error while creating file', 'Error Message', function (r) {
                        $('#download').focus();
                    });
                }
            });
        }



        function change() {
            debugger;
            $.ajax({
                type: "POST",
                url: "SalarySlip.aspx/Acadmicyeardetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                data: "{Name:'" + $('#dropdownname option:selected').val() + "',AcadmicYear:'" + $('#dropdownyear option:selected').val() + "'}",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        debugger;
                        $('#autocompleteTable').find("tr:gt(0)").remove();
                        $.each(msg.d, function (index, item) {
                            debugger;
                            $('#autocompleteTable').show();
                            $('#autocompleteTable').append("<tr><td align='center'>" + parseInt(parseInt(index) + 1) + "</td><td align='center'>"
                        + (item.Name).toUpperCase() + "</td><td align='center'>" + (item.Monday).toUpperCase() + "</td><td align='center'>" + (item.Acadmicyear) + "</td><td align='center'><button type='button' Id='download' class='btn btn-primary' onclick=fnCreateFile('" + encodeURI(item.Name) + "','" + encodeURI(item.Monday) + "','" + item.Acadmicyear + "');>Download</button></td></tr>");
                            //                        $('#autocompleteTable').append"<tr><td>"+item.+"</tr></td>");
                        });
                    }
                    else {
                        jAlert('Record not found', 'Information Message')
                        $('#autocompleteTable').hide();
                    }
                },
                error: function (r) {
                    //                    jAlert('Record not found', 'Information Message', function (r) {
                    //                        $('#dropdownyear').focus();
                    //                    });
                }
            });

        }

        function namechange(dname, dyear) {
            debugger;
            $.ajax({
                type: "POST",
                url: "SalarySlip.aspx/Namedetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                data: "{Name:'" + dname + "',AcadmicYear:'" + dyear + "'}",
                success: function (msg) {
                    if (msg.d.length > 0) {

                        $('#autocompleteTable').find("tr:gt(0)").remove();
                        $.each(msg.d, function (index, item) {
                            debugger;
                            $('#autocompleteTable').show();
                            $('#autocompleteTable').append("<tr><td align='center'>" + parseInt(parseInt(index) + 1) + "</td><td align='center'>"
                        + (item.Name).toUpperCase() + "</td><td align='center'>" + (item.Monday).toUpperCase() + "</td><td align='center'>" + (item.Acadmicyear) + "</td><td align='center'><button type='button' Id='download' class='btn btn-primary' onclick=fnCreateFile('" + encodeURI(item.Name) + "','" + encodeURI(item.Monday) + "','" + item.Acadmicyear + "');>Download</button></td></tr>");
                            //                        $('#autocompleteTable').append"<tr><td>"+item.+"</tr></td>");
                        });
                    }

                },
                error: function (r) {
                    //                    jAlert('Record not found', 'Information Message', function (r) {
                    //                        $('#dropdownyear').focus();
                    //                    });
                }
            });

        }

    </script>
   <%-- <span style="color: Maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        HR>> Salary Slip </span>--%>
    <table id="table1" align="center" class="data-table" style="width:30%;">
        <tr>
            <td colspan="2" class="text-right">
                <label>
                    Select Employee Name
                </label>
            </td>
            <td colspan="2">
                <select class="form-control input-sm" id="dropdownname" onchange="change(this)">
                </select>
            </td>
        </tr>
        <tr>
            <td colspan="2" class=" text-right">
                <label>
                    Academic Year
                </label>
            </td>
            <td>
                <select class="inputText form-control input-sm" id="dropdownyear" onchange="change(this)">
                </select>
            </td>
        </tr>
    </table>
    <table id="autocompleteTable" class="data-table" align="center" style="width:60%;">
        <tr>
            <td style="width: 7%;" align="center">
                <b>Sr No.</b>
            </td>
            <td style="width: 20%;" align="center">
                <b>Name</b>
            </td>
            <td style="width: 15%" align="center">
                <b>Month</b>
            </td>
            <td style="width: 10%;" align="center">
                <b>Year</b>
            </td>
            <td style="width: 10%;" align="center">
                <b>Download</b>
            </td>
        </tr>
    </table>
</asp:Content>
