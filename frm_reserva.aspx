<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="frm_reserva.aspx.cs" Inherits="Dylan_Artavia_examen2.frm_reserva" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        .auto-style1 {
            height: 30px;
            font-size: large;
            width: 251px;
        }
        .auto-style2 {
            text-align: center;
            color: #663300;
        }
        .auto-style3 {
            width: 238px;
        }
        .auto-style4 {
            height: 30px;
            width: 238px;
        }
        .auto-style5 {
            width: 597px;
            height: 427px;
        }
        .auto-style6 {
            font-size: large;
        }
        .auto-style7 {
            font-size: large;
            width: 251px;
        }
        .auto-style8 {
            font-size: large;
            margin-left: 44px;
            background-color: #66CCFF;
        }
        .auto-style9 {
            font-size: large;
            background-color: #FFCCCC;
        }
    </style>
</head>
<body style="background-color:#A2D3E7 ">
    <form id="form1" runat="server">
<div style="width: 550px; margin: 0 auto;">
            <h2 class="auto-style2">Reservación de Habitación</h2>
            <table class="auto-style5">
                <tr>
                    <td class="auto-style7">Habitación (1 - 30):</td>
                    <td class="auto-style3">
                        <asp:TextBox ID="txtHabitacion" runat="server" CssClass="auto-style6"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvHabitacion" runat="server" ControlToValidate="txtHabitacion" ErrorMessage="La habitación es obligatoria" ForeColor="Red">*</asp:RequiredFieldValidator>
                        <asp:RangeValidator ID="rvHabitacion" runat="server" ControlToValidate="txtHabitacion" Type="Integer" MinimumValue="1" MaximumValue="30" ErrorMessage="Debe ser entre 1 y 30" ForeColor="Red">1 a 30</asp:RangeValidator>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style7">Nombre:</td>
                    <td class="auto-style3">
                        <asp:TextBox ID="txtNombre" runat="server" CssClass="auto-style6"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvNombre" runat="server" ControlToValidate="txtNombre" ErrorMessage="El nombre es obligatorio" ForeColor="Red">*</asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style7">Cédula (ej. 6-0297-0081):</td>
                    <td class="auto-style3">
                        <asp:TextBox ID="txtCedula" runat="server" CssClass="auto-style6"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvCedula" runat="server" ControlToValidate="txtCedula" ErrorMessage="La cédula es obligatoria" ForeColor="Red">*</asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="revCedula" runat="server" ControlToValidate="txtCedula" ValidationExpression="^\d-\d{4}-\d{4}$" ErrorMessage="Formato inválido (6-0297-0081)" ForeColor="Red">Formato inválido</asp:RegularExpressionValidator>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style7">Correo:</td>
                    <td class="auto-style3">
                        <asp:TextBox ID="txtCorreo" runat="server" CssClass="auto-style6"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvCorreo" runat="server" ControlToValidate="txtCorreo" ErrorMessage="El correo es obligatorio" ForeColor="Red">*</asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="revCorreo" runat="server" ControlToValidate="txtCorreo" ValidationExpression="^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$" ErrorMessage="Correo inválido" ForeColor="Red">Correo inválido</asp:RegularExpressionValidator>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style7">Teléfono (ej. 2204-2200):</td>
                    <td class="auto-style3">
                        <asp:TextBox ID="txtTelefono" runat="server" CssClass="auto-style6"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvTelefono" runat="server" ControlToValidate="txtTelefono" ErrorMessage="El teléfono es obligatorio" ForeColor="Red">*</asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="revTelefono" runat="server" ControlToValidate="txtTelefono" ValidationExpression="^\d{4}-\d{4}$" ErrorMessage="Formato inválido (2204-2200)" ForeColor="Red">Formato inválido</asp:RegularExpressionValidator>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style7">Adultos (1 - 6):</td>
                    <td class="auto-style3">
                        <asp:TextBox ID="txtAdultos" runat="server" CssClass="auto-style6"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvAdultos" runat="server" ControlToValidate="txtAdultos" ErrorMessage="Cantidad de adultos obligatoria" ForeColor="Red">*</asp:RequiredFieldValidator>
                        <asp:RangeValidator ID="rvAdultos" runat="server" ControlToValidate="txtAdultos" Type="Integer" MinimumValue="1" MaximumValue="6" ErrorMessage="Debe ser entre 1 y 6 adultos" ForeColor="Red">1 a 6</asp:RangeValidator>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style7">Ingreso Temprano:</td>
                    <td class="auto-style3">
                        <asp:CheckBox ID="chkIngreso" runat="server" Text=" Sí (cobra 50% de 1 día)" />
                    </td>
                </tr>
                <tr>
                    <td class="auto-style7">Tipo Habitación:</td>
                    <td class="auto-style3">
                        <asp:DropDownList ID="ddlTipo" runat="server">
                            <asp:ListItem Value="18000">Sencilla (18,000)</asp:ListItem>
                            <asp:ListItem Value="28000">AC (28,000)</asp:ListItem>
                            <asp:ListItem Value="38000">Equipada (38,000)</asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style1">Días:</td>
                    <td class="auto-style4">
                        <asp:TextBox ID="txtDias" runat="server" CssClass="auto-style6"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvDias" runat="server" ControlToValidate="txtDias" ErrorMessage="Los días son obligatorios" ForeColor="Red">*</asp:RequiredFieldValidator>
                        <asp:CompareValidator ID="cvDias" runat="server" ControlToValidate="txtDias" Type="Integer" Operator="GreaterThan" ValueToCompare="0" ErrorMessage="Debe ser mayor a 0" ForeColor="Red">Número inválido</asp:CompareValidator>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" style="text-align: center;">
                        <asp:Button ID="btnLimpiar" runat="server" style="border-radius:50px;" CssClass="auto-style9" OnClick="btnLimpiar_Click" Text="Limpiar campos" Width="200px" BorderStyle="Solid" />
                        <asp:Button ID="btnSiguiente" runat="server" style="border-radius:50px;" OnClick="btnSiguiente_Click" Text="Ver calculos" CssClass="auto-style8" Width="200px" BorderStyle="Solid" />
                        <br />
                    </td>
                </tr>
            </table>
            <br />
            <asp:ValidationSummary ID="ValidationSummary1" runat="server" ForeColor="Red" />
        </div>
    </form>
</body>
</html>
