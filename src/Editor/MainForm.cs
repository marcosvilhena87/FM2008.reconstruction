using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using FM2008;
namespace Reconstruction;
internal sealed class MainForm : Form {
 readonly ComboBox processes = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 300 };
 readonly Button refresh = new() { Text = "Processos" };
 readonly Button connect = new() { Text = "Carregar" };
 readonly NumericUpDown id = new() { Minimum = 1, Maximum = int.MaxValue, Width = 130 };
 readonly Button search = new() { Text = "Buscar PID", Enabled = false };
 readonly PropertyGrid details = new() { Dock = DockStyle.Fill, ToolbarVisible = false };
 readonly Label status = new() { Dock = DockStyle.Bottom, Height = 30, Text = "Desconectado — somente leitura" };
 GameMemory memory;
 Players players;
 public MainForm() {
 Text = "Football Manager - Real Time Editor 2008";
 Width = 950; Height = 650;
 var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 45 };
 bar.Controls.AddRange(new Control[] { processes, refresh, connect, id, search });
 Controls.Add(details); Controls.Add(bar); Controls.Add(status);
 refresh.Click += (_, _) => RefreshProcesses();
 connect.Click += async (_, _) => await Connect();
 search.Click += async (_, _) => await Search();
 Shown += (_, _) => RefreshProcesses();
 }
 void RefreshProcesses() {
 processes.Items.Clear();
 foreach(var p in ScanFunctions.ListProcesses().Where(p => p.Supported)) processes.Items.Add(new Choice(p));
 if(processes.Items.Count > 0) processes.SelectedIndex = 0;
 }
 sealed class Choice(GameProcess process) {
 public GameProcess Process { get; } = process;
 public override string ToString() => $"{Process.Version} / {Process.Build} / PID {Process.Id}";
 }
 void Busy(bool busy) { refresh.Enabled = connect.Enabled = processes.Enabled = !busy; search.Enabled = !busy && players != null; }
 async Task Connect() {
 if(processes.SelectedItem is not Choice choice) return;
 Busy(true); details.SelectedObject = null; players = null; memory?.Dispose(); memory = null;
 try {
 var p = choice.Process;
 memory = GameMemory.Open(p.Id);
 var scan = new ScanFunctions(memory, p.Build);
 players = await Task.Run(() => new Players(scan));
 status.Text = $"{players.Count} jogadores — build {p.Build} — somente leitura";
 } catch(Exception ex) { memory?.Dispose(); memory = null; status.Text = ex.Message; }
 finally { Busy(false); }
 }
 async Task Search() {
 if(players == null) return;
 Busy(true); details.SelectedObject = null;
 try {
 int pid = (int)id.Value;
 var result = await Task.Run(() => {
 int i = players.FindById(pid);
 if(i < 0) return null;
 using var p = players.At(i);
 return new PlayerView(p.Id, p.FirstName, p.LastName, p.CommonName, p.Information.CA, p.Information.PA, p.Information.BirthDate);
 });
 details.SelectedObject = result;
 status.Text = result == null ? "Jogador não encontrado" : "Jogador localizado — somente leitura";
 } catch(Exception ex) { status.Text = ex.Message; }
 finally { Busy(false); }
 }
 protected override void OnFormClosing(FormClosingEventArgs e) {
 if(!connect.Enabled) { e.Cancel = true; return; }
 memory?.Dispose(); base.OnFormClosing(e);
 }
}
internal sealed record PlayerView(int Id, string FirstName, string LastName, string CommonName, short CA, short PA, DateTime? BirthDate);