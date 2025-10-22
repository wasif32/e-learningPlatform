<%@ Page Title="Transactions" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Transactions.aspx.cs" Inherits="e_learningPlatform.Transactions" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Tailwind CSS -->
    <script src="https://cdn.tailwindcss.com"></script>

    <div class="p-6 space-y-6">

        <!-- Header -->
        <div class="flex flex-col gap-1">
            <h1 class="text-2xl font-bold text-gray-900">Transactions</h1>
            <p class="text-gray-500">View and manage all platform transactions</p>
        </div>

        <!-- Transactions Table -->
        <div class="overflow-hidden border border-gray-200 rounded-lg shadow-sm">
            <asp:GridView 
                ID="gvTransactions" 
                runat="server" 
                AutoGenerateColumns="False" 
                CssClass="min-w-full divide-y divide-gray-200"
                GridLines="None">
                
                <HeaderStyle CssClass="bg-gray-50 text-left text-sm font-semibold text-gray-700 uppercase tracking-wider" />
                <RowStyle CssClass="bg-white text-sm text-gray-700 hover:bg-gray-50 transition" />
                <AlternatingRowStyle CssClass="bg-gray-50 text-sm text-gray-700 hover:bg-gray-100 transition" />

                <Columns>
                    <asp:BoundField HeaderText="User" DataField="name" HtmlEncode="False" 
                        HeaderStyle-CssClass="px-6 py-3" ItemStyle-CssClass="px-6 py-4 font-medium text-gray-900" />

                    <asp:BoundField HeaderText="Type" DataField="itemtype" HtmlEncode="False"
                        HeaderStyle-CssClass="px-6 py-3" ItemStyle-CssClass="px-6 py-4" />

                    <asp:BoundField HeaderText="Amount" DataField="amount" DataFormatString="{0:C}" HtmlEncode="False"
                        HeaderStyle-CssClass="px-6 py-3" ItemStyle-CssClass="px-6 py-4 text-green-600 font-semibold" />

                    <asp:BoundField HeaderText="Date" DataField="transactiondate" DataFormatString="{0:dd MMM yyyy}" HtmlEncode="False"
                        HeaderStyle-CssClass="px-6 py-3" ItemStyle-CssClass="px-6 py-4 text-gray-500" />

                    <asp:TemplateField HeaderText="Status">
                        <HeaderStyle CssClass="px-6 py-3" />
                        <ItemStyle CssClass="px-6 py-4" />
                        <ItemTemplate>
                            <asp:Label 
                                ID="lblStatus" 
                                runat="server" 
                                Text='<%# Eval("paymentstatus") %>' 
                                CssClass='<%# Eval("paymentstatus").ToString().ToLower() == "completed" 
                                    ? "inline-block px-3 py-1 text-xs font-semibold rounded-full bg-green-100 text-green-700" 
                                    : Eval("paymentstatus").ToString().ToLower() == "pending" 
                                    ? "inline-block px-3 py-1 text-xs font-semibold rounded-full bg-yellow-100 text-yellow-700" 
                                    : "inline-block px-3 py-1 text-xs font-semibold rounded-full bg-red-100 text-red-700" %>'>
                            </asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>
</asp:Content>
