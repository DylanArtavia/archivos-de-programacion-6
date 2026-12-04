<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="frm_sumario.aspx.cs" Inherits="Dylan_Artavia_examen2.frm_sumario" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<title>Sumario de Reservación</title>
    <style type="text/css">
        .auto-style1 {
            width: 591px;
            height: 609px;
        }
        .auto-style2 {
            height: 43px;
        }
        .auto-style3 {
            font-size: large;
        }
        .auto-style4 {
            height: 43px;
            font-size: large;
        }
        .auto-style5 {
            text-align: center;
            color: #663300;
        }
        .auto-style6 {
            font-size: large;
            background-color: #FFCC99;
        }
    </style>
</head>
<body style="background-color:#A2D3E7; height: 573px;">
    <form id="form1" runat="server">
        <div style="width: 550px; margin: 0 auto;">
            <h2 class="auto-style5">Sumario y Confirmación de Reserva</h2>
            <asp:Label ID="lblMensaje" runat="server" ForeColor="Blue" Font-Bold="true"></asp:Label>
            <table class="auto-style1">
                <tr>
                    <td class="auto-style3">Habitación:</td>
                    <td><asp:TextBox ID="txtHabitacion" runat="server" ReadOnly="true" CssClass="auto-style3" OnTextChanged="txtHabitacion_TextChanged"></asp:TextBox></td>
                </tr>
                <tr>
                    <td class="auto-style3">Nombre:</td>
                    <td><asp:TextBox ID="txtNombre" runat="server" ReadOnly="true" CssClass="auto-style3"></asp:TextBox></td>
                </tr>
                <tr>
                    <td class="auto-style3">Cédula:</td>
                    <td><asp:TextBox ID="txtCedula" runat="server" ReadOnly="true" CssClass="auto-style3"></asp:TextBox></td>
                </tr>
                <tr>
                    <td class="auto-style3">Correo:</td>
                    <td><asp:TextBox ID="txtCorreo" runat="server" ReadOnly="true" CssClass="auto-style3"></asp:TextBox></td>
                </tr>
                <tr>
                    <td class="auto-style3">Teléfono:</td>
                    <td><asp:TextBox ID="txtTelefono" runat="server" ReadOnly="true" CssClass="auto-style3"></asp:TextBox></td>
                </tr>
                <tr>
                    <td class="auto-style3">Adultos:</td>
                    <td><asp:TextBox ID="txtAdultos" runat="server" ReadOnly="true" CssClass="auto-style3"></asp:TextBox></td>
                </tr>
                <tr>
                    <td class="auto-style4">Ingreso Temprano:</td>
                    <td class="auto-style2"><asp:CheckBox ID="chkIngreso" runat="server" Enabled="false" Text=" Ingreso temprano" CssClass="auto-style3" /></td>
                </tr>
                <tr>
                    <td class="auto-style3">Tipo Habitación:</td>
                    <td>
                        <asp:DropDownList ID="ddlTipo" runat="server" Enabled="false" CssClass="auto-style3">
                            <asp:ListItem Value="18000">Sencilla (18,000)</asp:ListItem>
                            <asp:ListItem Value="28000">AC (28,000)</asp:ListItem>
                            <asp:ListItem Value="38000">Equipada (38,000)</asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style3">Días:</td>
                    <td><asp:TextBox ID="txtDias" runat="server" ReadOnly="true" CssClass="auto-style3"></asp:TextBox></td>
                </tr>
                <tr>
                    <td class="auto-style3">Subtotal:</td>
                    <td><asp:TextBox ID="txtSubtotal" runat="server" ReadOnly="true" CssClass="auto-style3"></asp:TextBox></td>
                </tr>
                <tr>
                    <td class="auto-style3">Impuestos (15%):</td>
                    <td><asp:TextBox ID="txtImpuestos" runat="server" ReadOnly="true" CssClass="auto-style3"></asp:TextBox></td>
                </tr>
                <tr>
                    <td class="auto-style3"><strong>Total:</strong></td>
                    <td><asp:TextBox ID="txtTotal" runat="server" ReadOnly="true" CssClass="auto-style3"></asp:TextBox></td>
                </tr>
                <tr>
                    <td colspan="2" style="text-align: center;">
                        <br />
                        <asp:Button ID="btnGuardar" runat="server" style="border-radius:50px;" CssClass="auto-style6" OnClick="btnGuardar_Click" Text="Guardar Reservación" BorderStyle="Solid" />
                    </td>
                </tr>
            </table>
        </div>
    </form>
</body>
</html>