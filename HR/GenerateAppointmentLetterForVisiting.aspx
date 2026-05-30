<%@ Page Language="C#" AutoEventWireup="true" CodeFile="GenerateAppointmentLetterForVisiting.aspx.cs" 
Inherits="HR_GenerateAppointmentLetterForVisiting" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">

    <title>Visting Faculty Appointment Letter</title>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            debugger;
            var EmpID = GetParameterValues('id');
            GenerateAppointmentLetterForVisiting(EmpID);
        });

        function GetParameterValues(param) {
            debugger;
            var url = window.location.href.slice(window.location.href.indexOf('?') + 1).split('&');
            for (var i = 0; i < url.length; i++) {
                var urlparam = url[i].split('=');
                if (urlparam[0] == param) {
                    return urlparam[1];
                }
            }
        }

        function AssignValues(result) {
            debugger;
            var data = JSON.parse(result);
            $("#lblCollege").html(data[0].CompanyName.toUpperCase());
            $("#lblAddress").html(data[0].Address.toUpperCase());
            if (data[0].Gender == "1" || data[0].Gender == 1) {
                $("#lblName").html("MR. " + data[0].Name.toUpperCase());
                $("#lblName1").html("MR. " + data[0].Name.toUpperCase());
            }
            else if (data[0].Gender == "2" || data[0].Gender == 2) {
                if (data[0].MarritalStatus == "1" || data[0].MarritalStatus == 1) {
                    $("#lblName").html("MRS. " + data[0].Name.toUpperCase());
                    $("#lblName1").html("MRS. " + data[0].Name.toUpperCase());
                }
                else if (data[0].MarritalStatus == "2" || data[0].MarritalStatus == 2) {
                    $("#lblName").html("MISS. " + data[0].Name.toUpperCase());
                    $("#lblName1").html("MISS. " + data[0].Name.toUpperCase());
                }
            }
            $("#lblInterviewDate").html(data[0].Joining_Date);
            $("#lblInterviewDate1").html(data[0].Joining_Date);
            $("#lblCourse").html(data[0].batchcode);
            if (data[0].day == "1" || data[0].day == 1) {
              $("#lblday").html("Mon");
            }
            else if (data[0].day == "2" || data[0].day == 2) {
              $("#lblday").html("Tue");
            }
          else if (data[0].day == "3" || data[0].day == 3) {
              $("#lblday").html("Wed");
          }
          else if (data[0].day == "4" || data[0].day == 4) {
              $("#lblday").html("Thu");
          }
          else if (data[0].day == "5" || data[0].day == 5) {
              $("#lblday").html("Fri");
          }
          else if (data[0].day == "6" || data[0].day == 6) {
              $("#lblday").html("Sat");
          }
          $("#lblClass").html(data[0].class);
          $("#lblClass1").html(data[0].class);
            $("#lblStarTime").html(data[0].startTime);
            $("#lblEndTime").html(data[0].EndTime);


//            if (data[0].subject == 1)
//             {
//               // $("#lblsubject").html("subject");
//                $("#lblsubject").html(data[0].subject);
//            }
//            else if (data[0].subject >= 2)
//             {
//              $("#lblsubject").html(data[0].subject);
//              $("#Td3").html(data[0].status1);
//               // $("#Td3").html("subject");
//            }
            $("#lblsubject").html(data[0].subject);
//            $("#Td3").html(data[0].status1);
            $("#lblYear").html(data[0].acadmicyear);
            $("#lblYear1").html(data[0].acadmicyear);
            $("#lblPost").html(data[0].Post.toLowerCase());
            $("#lblPost1").html(data[0].Post.toLowerCase());
            $("#lblAmount").html(data[0].Package)
        }

        function GetCandidateValues(Id) {
            debugger;
            $.ajax({
                type: "POST",
                url: "GenerateAppointmentLetterForVisiting.aspx/GetCandidate",
                data: "{CandidateId:'" + Id + "', Status: 2}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d != null) {
                        // Assign values
                        AssignValues(msg.d);
                    }
                    else {
                        debugger;
                        alert('Cannot generate appointment letter.');
                        console.log('Cannot generate appointment letter.');
                    }
                },
                error: function (result) {
                    alert("error");
                }
            });
        }

        function GenerateAppointmentLetterForVisiting(Id) {
            debugger;
            $.ajax({
                type: "POST",
                url: "GenerateAppointmentLetterForVisiting.aspx/GetCandidate",
                data: "{CandidateId:'" + Id + "', Status: 1}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    GetCandidateValues(Id);
                },
                error: function (result) {
                    alert("error");
                }
            });
        }
       

    </script>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <table>
            <tr>
                <td style='text-align: center; font-family: Times New Roman; font-size: 10.0pt; font-weight: Bold'>
                   <br />
            SMT. SHYAMPATI DEVI MISHRA EDUCATIONAL TRUST'S<br /></td></tr>
            <tr><td style='text-align: center; font-family: Times New Roman; font-size: 16.0pt; font-weight: Bold'>
         IRIS INTERNATIONAL SCHOOL & JR.COLLEGE <br /></td></tr> 
               
                  <%--  <label id="lblCollege" style='text-align: center; font-family: Times New Roman; font-size: 17.0pt;'>
                    </label>--%>
                  <tr>
                      <td style='text-align: center; font-family: Times New Roman; font-size: 10.0pt; font-weight: Bold'>
                    <label id="lblAddress" style='text-align: center; font-family: Times New Roman; font-size: 12.0pt;
                        font-weight: normal'>
                    </label>
                    </td>
              
            </tr>
            <tr>
                <td style='text-align: center; font-family: vardana; font-size: 20px;'>
                    LETTER OF APPOINTMENT
                </td>
                </tr>
                <tr>
                    <td style='text-align: left; font-family: Times New Roman; font-size: 15.0pt; font-weight: normal;'>
                        KRVIA/A.Y. <span id="lblYear1" style='font-size:14.0pt; font-weight:bold;'>/</span>/
                    </td>
                </tr>
            <tr>
                <td style='text-align: left; font-family: Times New Roman; font-size: 15.0pt; text-transform: capitalize;
                    font-weight: normal;'>
                       <br />
                    <span id="lblName" style='font-weight:bold;text-transform:capitalize;font-size:13.0pt;'></span>
                </td>
            </tr>
            <tr>
                <td style='text-align: left; font-family: Times New Roman; font-size: 15.0pt; text-transform: capitalize;
                    font-weight: normal;'>
                    <br />
                    Date <span id="lblInterviewDate"></span>
                </td>
            </tr>
            <tr>
                <td style='text-align: left; font-family: Times New Roman; font-size: 15.0pt; text-transform: capitalize;
                    font-weight: normal;'>
                       <br />
                    Subject: Appointment letter for Academic Year <span id="lblYear" style='font-size:14.0pt; font-weight:bold'></span>
                </td>
            </tr>
                  <tr>
                <td style='text-align: left; font-family: Times New Roman; font-size: 15.0pt; text-transform: capitalize;
                    font-weight: normal;'>
                       <br />
                    Sir,
                </td>
            </tr>
            <tr>
                <td style='text-align: left; text-align: justify; font-family: Times New Roman; font-size: 15.0pt; font-weight: normal'>
                  
                     We are pleased to confrom your participation in our academic activities as a 
                    visiting faculty for the academic year <span id="lblYear1"></span> (TERM I) w.e.f. <span id="lblInterviewDate1"></span>. Your Professional fees 
                    will be Rs.<span id="lblAmount" style='font-size:14.0pt; font-weight:bold'></span>- per hour (Inclusive of all allowances and taxes).               
                </td>
            </tr>
             <tr>
                <td style='text-align: left; font-family: Times New Roman; font-size: 15.0pt; font-weight: normal;'>               
                 The duration of your lectures is mentioned below and your participation in the subject will be discussed with you
                 by the DEAN, B.ARCH. periodically. 
                </td>
            </tr>
            </table>
            <table style="width:100%; border: 1px solid black; border-collapse:collapse;">
  <tr>
    <th style="border: 1px solid black; border-collapse:collapse;">Course</th>
    <th style="border: 1px solid black; border-collapse:collapse;">Year</th> 
        <th style="border: 1px solid black; border-collapse:collapse;">Semester</th> 
    <th style="border: 1px solid black; border-collapse:collapse;">Subject</th>
    <th style="border: 1px solid black; border-collapse:collapse;">Day</th>
    <th style="border: 1px solid black; border-collapse:collapse;">Time</th>
  </tr>

  <tr>
    <td id='lblCourse' style="border: 1px solid black; border-collapse:collapse; text-align:center;"></td>
    <td style="border: 1px solid black; border-collapse:collapse; text-align:center;">
    <span id='lblClass'></span> Year</td>
      <td id='lblClass1' style="border: 1px solid black; border-collapse:collapse; text-align:center;"></td>
    <td id='lblsubject' style="border: 1px solid black; border-collapse:collapse; text-align:center;"></td>
    <td id='lblday' style="border: 1px solid black; border-collapse:collapse; text-align:center;"></td>
    <td style="border: 1px solid black; border-collapse:collapse; text-align:center;">
    <span id='lblStarTime'></span>&nbsp; to  &nbsp;<span id='lblEndTime'></span> </td>
  </tr>
   <tr>
 <%--   <td id='Td1' style="border: 1px solid black; border-collapse:collapse; text-align:center;"></td>
    <td style="border: 1px solid black; border-collapse:collapse; text-align:center;">
    <span id='Span1'></span> </td>
      <td id='Td2' style="border: 1px solid black; border-collapse:collapse; text-align:center;"></td>
    <td id='Td3' style="border: 1px solid black; border-collapse:collapse; text-align:center;"></td>
    <td id='Td4' style="border: 1px solid black; border-collapse:collapse; text-align:center;"></td>
    <td style="border: 1px solid black; border-collapse:collapse; text-align:center;">
    <span id='Span2'></span>&nbsp;   &nbsp;<span id='Span3'></span> </td>--%>

        <td id='Td1' style="border: 1px solid black; border-collapse:collapse; text-align:center;"></td>
    <td style="border: 1px solid black; border-collapse:collapse; text-align:center;">
    <span id='Span1'></span> Year</td>
      <td id='Td2' style="border: 1px solid black; border-collapse:collapse; text-align:center;"></td>
    <td id='Td3' style="border: 1px solid black; border-collapse:collapse; text-align:center;"></td>
    <td id='Td4' style="border: 1px solid black; border-collapse:collapse; text-align:center;"></td>
    <td style="border: 1px solid black; border-collapse:collapse; text-align:center;">
    <span id='Span2'></span>&nbsp; to  &nbsp;<span id='Span3'></span> </td>
  </tr>
</table>

     <table>
            <tr>
                <td style='text-align: left; font-family: Times New Roman; font-size: 15.0pt; font-weight: normal;'>
                    <br />
                  Your responsibilites include conducting classes, reviews and correction of sessional work/examination answer script within the stipulated
                  time. It is the responsibility of every teacher working in the Institution affiliated to the University of Mumbai to set the University
                  examination papers, examine/moderate University answer script and attend the juries on the days stipulated by the University as per the mandate.

                </td>
            </tr>
            <tr>
                <td style='text-align: left; font-family: Times New Roman; font-size: 15.0pt; font-weight: normal;'>
                    <br />
                 You may refer to the University of Mumbai syllabus for any clarification on  duration and content of the course.
                </td>
            </tr>
              <tr>             
                 <td style='text-align: left; font-family: Times New Roman; font-size: 15.0pt; font-weight: normal;'>                  
                 In addition, you will be paid separately, as applicable for the following with prior consent of DEAN, B. Arch. :
                </td>
            </tr>
            <tr>
                <td style='text-align: left; font-family: Times New Roman; font-size: 15.0pt; font-weight:bold;'>
                (i) Preparation Time: <span style='font-weight:normal;'>only two studio sessions in one term would be allowed for preparation of studio program at the Institute. These periods should be at the beginning of the academic terms only.</span>                              
                </td>               
            </tr>
                <tr>
                <td style='text-align: left; font-family: Times New Roman; font-size: 15.0pt; font-weight:bold;'>
                (ii) Final Juries: <span style='font-weight:normal;'>At the rate of Rs.3000/- per jury (Min. 6hrs), Rs.2000/-per jury (half day Min 4hrs.)</span>                              
                </td>               
            </tr>
               <tr>
                <td style='text-align: left; font-family: Times New Roman; font-size: 15.0pt; font-weight:bold;'>
                (iii) Study Trips: <span style='font-weight:normal;'>Respective faculty will be intimated separately before the commencement of study trips.</span>                              
                </td>               
            </tr>  
             <tr>
                <td style='text-align: left; font-family: Times New Roman; font-size: 15.0pt; font-weight:bold;'>
                   Correction of semester exam papers: <span style='font-weight:normal;'>Rs. 40/- per paper.</span>                              
                </td>               
            </tr>
            <tr>
                <td style='text-align: left; font-family: Times New Roman; font-size: 15.0pt; font-weight: bold;'>
                <br />               
                  TAXATION:
                </td>
            </tr>
              <tr>
                <td style='text-align: left; font-family: Times New Roman; font-size: 15.0pt; font-weight:bold;'>
                (i) Tax liability, as applicable, will be borne by you.                        
                </td>               
            </tr>
              <tr>
                <td style='text-align: left; font-family: Times New Roman; font-size: 15.0pt; font-weight:bold;'>
                (ii) Profession Tax: <span style='font-weight:normal;'>The Profession Tax Act 1975  proposes to levy tax on the remuneration paid to the visiting faculty. The Visiting faculty already paying professional tax to the Govt. may submit their Professional Tax Enrolment Certificate number to the Accounts Dept. to avoid deduction of professional tax.</span>                              
                </td>               
            </tr>
              <tr>       
                <td style='text-align: left; font-family: Times New Roman; font-size: 15.0pt; font-weight:bold;'>
                <br />
               RTGS Form: The Visiting Faculty members are requested to submit (in case not submitted previously) the RTGS form duly filled for the transfer of their professional fees to their respective bank accounts in the Accounts Departments.                             
                </td>               
            </tr>
                <tr>       
                <td style='text-align: left; font-family: Times New Roman; font-size: 15.0pt; font-weight:bold;'>
                <br />
               You are requested to ensure that you are registered into the biometric system and you punch the time in and out.                             
                </td>               
            </tr>
           <tr>       
              <td style='text-align: left; font-family: Times New Roman; font-size: 15.0pt; font-weight:normal;'>
               We look forward to your active participation in th program.                             
                </td>               
            </tr>
            <tr>       
              <td style='text-align: left; font-family: Times New Roman; font-size: 15.0pt; font-weight:normal;'>
              <br />
               Sincerely,                           
                </td>               
            </tr>
            <tr>
                <td style='text-align: left; font-family: Times New Roman; font-size: 15.0pt; font-weight:bold;'>
                    <br />
                    <br />
                   ANEERUDHA PAUL &nbsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp; DEAN &nbsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;(__________________________)                
                </td>
            </tr>
               <tr>
                <td style='text-align: left; font-family: Times New Roman; font-size: 15.0pt; font-weight:bold;'>
                  DIRECTOR &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp; (First) &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;Signature of the Visiting Faculty               
                </td>
            </tr>
        </table>
    </div>
    </form>
</body>
</html>
