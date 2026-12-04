<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="frm_inicio.aspx.cs" Inherits="Dylan_Artavia_examen2.frm_inicio" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<title>Inicio - Sistema Hotelero</title>
    <style type="text/css">
        .auto-style1 {
            font-size: x-large;
            color: #000000;
        }
        .auto-style2 {
            background-color: #FDECA6;
            
        }

        .auto-style3 {
            color: #663300;
            
        }

    </style>
</head>
<body style="background-color:#A2D3E7 ">
    <form id="form1" runat="server">
        <div style="text-align: center; margin-top: 50px;">
            <h2 class="auto-style3">UNIVERSIDAD AUTÓNOMA DE CENTRO AMÉRICA</h2>
            <p>&nbsp;</p>
            <h3>INGENIERÍA EN SISTEMAS</h3>
            <p>&nbsp;</p>
            <p>&nbsp;</p>
            <p><strong><span class="auto-style1">Curso:</span></strong><span class="auto-style1"> Programación VI, Examen # 2</span></p>
            <p><strong><span class="auto-style1">Profesor:</span></strong><span class="auto-style1"> Lic. Maynor Barboza A.</span></p>
            <p><strong><span class="auto-style1">Estudiante:</span></strong><span class="auto-style1"> Dylan Alberto Artavia Lara</span></p>
            <p>&nbsp;</p>
            <p>&nbsp;</p>
           <asp:Button ID="btnIngresar" runat="server" Text="Ingresar" Height="52px" 
               OnClick="btnIngresar_Click" style="font-size: large; border-radius:50px;
                  " Width="239px" CssClass="auto-style2" BorderColor="#663300" BorderWidth="2px" BorderStyle="Solid" />
            <br />
        </div>
    </form>
</body>
</html>
