<%@ Page Title="" Language="C#" MasterPageFile="~/ParentsLogin/Student.master" AutoEventWireup="true"
    CodeFile="PhotoAndDocument.aspx.cs" Inherits="ParentsLogin_PhotoAndDocument" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript" language="javascript">
    $(document).ready(function () {
        debugger;
        getphotodetails();
    });
    function getphotodetails() {

    }


//    function assignvalues(item) {
//        if (item.Imagepath != "") {
//            $('#img1').src = item.Imagepath;
//        }
//    }

    function getphotodetails() {
        $.ajax({
            type: "post",
            url: "PhotoAndDocument.aspx/getPhoto",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                if (msg.d[0].Imagepath !== "" && msg.d[0].Imagepath != null && msg.d[0].Imagepath != "NULL") {
                    $('#img1')[0].src = msg.d[0].Imagepath;
                }

                if (msg.d[0].ColAddress != "" && msg.d[0].ColAddress != null && msg.d[0].ColAddress != "NULL") {
                    $('#img2')[0].src = msg.d[0].ColAddress;
                }
                if (msg.d[0].LeaveDate != "" && msg.d[0].LeaveDate != null && msg.d[0].LeaveDate != "NULL") {
                    $('#img3')[0].src = msg.d[0].LeaveDate;
                }
                if (msg.d[0].BirthDate != "" && msg.d[0].BirthDate != null && msg.d[0].BirthDate != "NULL") {
                    $('#img4')[0].src = msg.d[0].BirthDate;
                }
                if (msg.d[0].ImagepathF != "" && msg.d[0].ImagepathF != null && msg.d[0].ImagepathF != "NULL") {
                    $('#img5')[0].src = msg.d[0].ImagepathF;
                }
                if (msg.d[0].ImagepathM != "" && msg.d[0].ImagepathM != null && msg.d[0].ImagepathM != "NULL") {
                    $('#img6')[0].src = msg.d[0].ImagepathM;
                }
                if (msg.d[0].AgencyName != "" && msg.d[0].AgencyName != null && msg.d[0].AgencyName != "NULL") {
                    $('#img7')[0].src = msg.d[0].AgencyName;
                }
                if (msg.d[0].Address != "" && msg.d[0].Address != null && msg.d[0].Address != "NULL") {
                    $('#img8')[0].src = msg.d[0].Address;
                }
                
                //                assignvalues(msg.d);
            },
            error: function () {
            }
        });
    }

</script>
    <div class="header" align="center">
    Photo And Document
    </div>
    <div id="imgpic">
        <table border='0' align="center">
            <tr>
                <td>
                    <center>
                        <b>Student Photo</b>
                    </center>
                </td>
                <td style='width: 50px;'>
                </td>
                <td>
                    <center>
                        <b>Admission Form</b>
                    </center>
                </td>
                <td style='width: 50px;'>
                </td>
                <td>
                    <center>
                        <b>Leaving Certificate</b>
                    </center>
                </td>
                <td style='width: 50px;'>
                </td>
                <td>
                    <center>
                        <b>Birth Certificate</b>
                    </center>
                </td>
                <td style='width: 50px;'>
                </td>
            </tr>
            <tr>
                <td>
                    <img src="../Images/Student/NoPhoto.jpg" style="width: 200px; height: 200px; border: 1px dotted #1593c7;"
                        alt="" id="img1" />
                </td>
                <td>
                </td>
                <td>
                    <img src="../Images/Student/NoPhoto.jpg" style="width: 200px; height: 200px; border: 1px dotted #1593c7;"
                        alt="" id="img2" />
                </td>
                <td>
                </td>
                <td>
                    <img src="../Images/Student/NoPhoto.jpg" style="width: 200px; height: 200px; border: 1px dotted #1593c7;"
                        alt="" id="img3" />
                </td>
                <td>
                </td>
                <td>
                    <img src="../Images/Student/NoPhoto.jpg" style="width: 200px; height: 200px; border: 1px dotted #1593c7;"
                        alt="" id="img4" />
                </td>
            </tr>
            <br />
            <tr>
            <td></td>
            </tr>
            <tr>
                <td>
                    <center>
                        <b>Father Photo</b></center>
                </td>
                <td style='width: 50px;'>
                </td>
                <td>
                    <center>
                        <b>Mother Photo</b></center>
                </td>
                <td style='width: 50px;'>
                </td>
                <td>
                    <center>
                        <b>Adhar Card</b></center>
                </td>
                <td style='width: 50px;'>
                </td>
                <td>
                    <center>
                        <b>Address Proof</b></center>
                </td>
            </tr>
            <tr>
                <td>
                    <img src="../Images/Student/NoPhoto.jpg" style="width: 200px; height: 200px; border: 1px dotted #1593c7;"
                        alt="" id="img5" />
                </td>
                <td>
                </td>
                <td>
                    <img src="../Images/Student/NoPhoto.jpg" style="width: 200px; height: 200px; border: 1px dotted #1593c7;"
                        alt="" id="img6" />
                </td>
                <td>
                </td>
                <td>
                    <img src="../Images/Student/NoPhoto.jpg" style="width: 200px; height: 200px; border: 1px dotted #1593c7;"
                        alt="" id="img7" />
                </td>
                <td>
                </td>
                <td>
                    <img src="../Images/Student/NoPhoto.jpg" style="width: 200px; height: 200px; border: 1px dotted #1593c7;"
                        alt="" id="img8" />
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
