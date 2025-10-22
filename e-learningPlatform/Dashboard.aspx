<%@ Page Title="Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="e_learningPlatform.Dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="p-6 bg-gray-100 min-h-screen overflow-x-hidden w-full">

        <!-- Stats Grid -->
        <div class="grid gap-4 md:grid-cols-2 lg:grid-cols-4 mb-6">
            <div class="rounded-lg bg-white shadow p-6">
                <p class="text-sm text-gray-500">Active Users</p>
                <asp:Label ID="lblActiveUsers" runat="server" Text="0" CssClass="text-3xl font-bold mt-2 block"></asp:Label>
            </div>

            <div class="rounded-lg bg-white shadow p-6">
                <p class="text-sm text-gray-500">Inactive Users</p>
                <asp:Label ID="lblInactiveUsers" runat="server" Text="0" CssClass="text-3xl font-bold mt-2 block"></asp:Label>
            </div>

            <div class="rounded-lg bg-white shadow p-6">
                <p class="text-sm text-gray-500">Master Courses</p>
                <asp:Label ID="lblMasterCourses" runat="server" Text="0" CssClass="text-3xl font-bold mt-2 block"></asp:Label>
            </div>

            <div class="rounded-lg bg-white shadow p-6">
                <p class="text-sm text-gray-500">Sub Courses</p>
                <asp:Label ID="lblSubCourses" runat="server" Text="0" CssClass="text-3xl font-bold mt-2 block"></asp:Label>
            </div>
        </div>

        <!-- Charts -->
        <div class="grid gap-6 md:grid-cols-2 mb-6">
            <div class="rounded-lg bg-white shadow p-6">
                <h2 class="text-2xl font-semibold mb-4">User Status</h2>
                <canvas id="userStatusChart" height="300"></canvas>
            </div>

            <div class="rounded-lg bg-white shadow p-6">
                <h2 class="text-2xl font-semibold mb-4">Revenue by Subscription</h2>
                <canvas id="revenueChart" height="300"></canvas>
            </div>
        </div>

        <!-- Recent Transactions -->
        <div class="rounded-lg bg-white shadow p-6">
            <h2 class="text-2xl font-semibold mb-4">Recent Transactions</h2>
            <asp:GridView ID="GridRecentTransactions" runat="server" AutoGenerateColumns="false" CssClass="w-full text-left border-collapse">
                <Columns>
                    <asp:BoundField DataField="username" HeaderText="User" />
                    <asp:BoundField DataField="itemtype" HeaderText="Type" />
                    <asp:BoundField DataField="amount" HeaderText="Amount" DataFormatString="{0:C}" />
                    <asp:BoundField DataField="paymentstatus" HeaderText="Status" />
                    <asp:BoundField DataField="transactiondate" HeaderText="Date" DataFormatString="{0:dd/MM/yyyy}" />
                </Columns>
            </asp:GridView>
        </div>
    </div>

    <!-- Scripts -->
    <script src="https://cdn.tailwindcss.com"></script>
    <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>

    <script type="text/javascript">
        // --- User Status Chart ---
        var userStatusData = <%= UserStatusJson %>;
        var ctxUser = document.getElementById('userStatusChart').getContext('2d');
        new Chart(ctxUser, {
            type: 'pie',
            data: {
                labels: userStatusData.labels,
                datasets: [{
                    data: userStatusData.values,
                    backgroundColor: ['#34D399', '#F87171']
                }]
            }
        });

        // --- Revenue Chart ---
        var revenueData = <%= RevenueJson %>;
        var ctxRevenue = document.getElementById('revenueChart').getContext('2d');
        new Chart(ctxRevenue, {
            type: 'bar',
            data: {
                labels: revenueData.labels,
                datasets: [{
                    label: 'Revenue',
                    data: revenueData.values,
                    backgroundColor: '#3B82F6'
                }]
            },
            options: {
                responsive: true,
                plugins: { legend: { display: false } }
            }
        });
    </script>
</asp:Content>
