<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="frm_Operaciones.aspx.cs" Inherits="_3ero2026PVI.frm_Operaciones" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">

        .auto-style1 {
            font-size: xx-large;
            text-align: center;
            color: #FF0000;
        }
        .auto-style2 {
            width: 100%;
        }
        .auto-style3 {
            font-size: large;
        }
        .auto-style4 {
            height: 68px;
        }
    </style>
</head>
<body  style="background-color:cornflowerblue ">
    <form id="form2" runat="server">
        <div class="auto-style1">
            Calculadora</div>
        <p>
            <table class="auto-style2">
                <tr>
                    <td class="auto-style3">Numero 1:</td>
                    <td>
                        <asp:TextBox ID="txtNum1" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style3">Numero 2:</td>
                    <td>
                        <asp:TextBox ID="txtNum2" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style3">&nbsp;</td>
                    <td>
                        <asp:RadioButton ID="optSuma" runat="server" GroupName="x" Text="Suma" />
                        <asp:RadioButton ID="optResta" runat="server" GroupName="x" Text="Resta" />
                        <asp:RadioButton ID="optMulti" runat="server" GroupName="x" Text="Multi" />
                        <asp:RadioButton ID="optDivide" runat="server" GroupName="x" Text="Divide" />
                    </td>
                </tr>
                <tr>
                    <td class="auto-style3">Resultado:</td>
                    <td>
                        <asp:TextBox ID="txtResult" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style4"></td>
                    <td class="auto-style4">
                        <br />
                        <asp:Button ID="btnCalcular" runat="server" Height="42px" Text="Calcular" Width="84px" OnClick="btnCalcular_Click" />
                        <br />
                    </td>
                </tr>
            </table>
        </p>
    </form>
    
</body>
</html>
