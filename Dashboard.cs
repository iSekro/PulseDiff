using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.IO;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.Text;
using System.Reflection;
using PulseDiff;
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyProduct("PulseDiff")]
[assembly: AssemblyCompany("iSekro")]

class Dashboard : Form {
    readonly Color bg = Color.FromArgb(15,19,28), panel = Color.FromArgb(24,31,44),
        ink = Color.FromArgb(239,244,252), muted = Color.FromArgb(164,178,202),
        mint = Color.FromArgb(99,233,197), coral = Color.FromArgb(255,157,132);
    List<Reading> a, b;
    List<Change> rows = new List<Change>();
    Button measure, reset, save, order, prev, next;
    int page;
    bool byCpu, busy;
    string message = "Mide el uso actual. Luego abre o cierra una aplicación y vuelve a medir.";
    string timeA, timeB;
    Button ActionButton(string caption, int x, int y, int width, EventHandler action) {
        var button = new Button { Text=caption, Location=new Point(x,y), Size=new Size(width,36),
            FlatStyle=FlatStyle.Flat, ForeColor=ink, BackColor=panel, Cursor=Cursors.Hand };
        button.FlatAppearance.BorderSize=0;
        button.Click += action;
        Controls.Add(button);
        return button;
    }
    Dashboard() {
        Text="PulseDiff   /   iSekro";
        BackColor=bg;
        Font=new Font("Segoe UI",10);
        DoubleBuffered=true;
        AutoScaleMode=AutoScaleMode.None;
        ClientSize=new Size(910,640);
        FormBorderStyle=FormBorderStyle.FixedSingle;
        MaximizeBox=false;
        StartPosition=FormStartPosition.CenterScreen;
        measure=ActionButton("Medir A",696,24,182,async delegate { await MeasureAsync(); });
        measure.BackColor=mint;
        measure.ForeColor=bg;
        reset=ActionButton("Reiniciar",580,24,104,delegate {
            a=b=null; page=0; byCpu=false; rows.Clear();
            message="Mide de nuevo para establecer la referencia."; RefreshView();
        });
        save=ActionButton("Exportar CSV",32,578,144,Export);
        order=ActionButton("Ordenar por CPU",190,578,165,delegate { byCpu=!byCpu; page=0; RefreshView(); });
        prev=ActionButton("Anterior",674,578,94,delegate { page--; RefreshView(); });
        next=ActionButton("Siguiente",778,578,100,delegate { page++; RefreshView(); });
        RefreshView();
    }
    async Task MeasureAsync() {
        busy=true; message="Midiendo durante 2 segundos…"; RefreshView();
        try {
            var result=await Task.Run(() => Meter.Capture());
            if (IsDisposed) return;
            if (a==null) {
                a=result; timeA=DateTime.Now.ToString("HH:mm:ss");
                message="Referencia guardada. Haz un cambio en tu equipo y pulsa Medir B.";
            } else {
                b=result; timeB=DateTime.Now.ToString("HH:mm:ss");
                message="A  "+timeA+"       B  "+timeB+"       •       La referencia A se conserva al repetir B.";
            }
            page=0;
        } catch(Exception ex) {message="No se pudo medir. "+ex.Message;}
        finally { busy=false; if (!IsDisposed) RefreshView(); }
    }
    void RefreshView() {
        if (a!=null) {
            rows=Meter.Compare(a,b??a);
            if (byCpu) rows=rows.OrderByDescending(x => b==null ? x.Before.Cpu : Math.Abs(x.CpuDelta)).ToList();
            else if (b==null) rows=rows.OrderByDescending(x => x.Before.Ram).ToList();
        }
        measure.Enabled=!busy;
        measure.Text=busy?"Midiendo…":a==null?"Medir A":b==null?"Medir B":"Repetir B";
        reset.Enabled=!busy && a!=null;
        save.Enabled=!busy && b!=null;
        order.Enabled=!busy && a!=null;
        order.Text=byCpu?"Ordenar por RAM":"Ordenar por CPU";
        prev.Enabled=!busy && page>0; next.Enabled=!busy && (page+1)*7<rows.Count;
        Invalidate();
    }
    void Export(object sender,EventArgs e) {
        using(var dialog=new SaveFileDialog {Filter="CSV|*.csv",FileName="PulseDiff-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".csv"}) {
            if(dialog.ShowDialog()!=DialogResult.OK)return;
            try {File.WriteAllText(dialog.FileName,Meter.Csv(rows),new UTF8Encoding(true));message="CSV guardado. Revisa los nombres de aplicaciones antes de compartirlo.";}
            catch(Exception ex){message=ex.Message;}
            Invalidate();
        }
    }
    void LabelAt(Graphics g,string value,int x,int y,int w,float size,Color color,bool bold=false) {
        using(var f=new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular))
        TextRenderer.DrawText(g,value,f,new Rectangle(x,y,w,40),color,TextFormatFlags.NoPrefix|TextFormatFlags.SingleLine|TextFormatFlags.EndEllipsis|TextFormatFlags.VerticalCenter);
    }
    void Block(Graphics g,Color color,int x,int y,int w,int h) {
        using(var brush=new SolidBrush(color))g.FillRectangle(brush,x,y,w,h);
    }
    string Signed(double n){return n.ToString("+0.0;-0.0;0.0");}
    protected override void OnPaint(PaintEventArgs e) {
        base.OnPaint(e);
        var g=e.Graphics;
        for(int j=0;j<3;j++)Block(g,mint,34+9*j,42-j*7,5,12+j*7);
        LabelAt(g,"PulseDiff",70,20,182,21,ink,true);
        LabelAt(g,"WINDOWS   /   1.0",232,24,185,9,muted,true);
        LabelAt(g,message,30,68,850,10,muted);
        string[] labels={"RAM DE APPS  /  A","RAM DE APPS  /  B","CAMBIO DE RAM"};
        double diff=rows.Sum(r=>r.Delta);
        string[] values={a==null?"—":a.Sum(r=>r.Ram).ToString("N0")+" MiB",b==null?"—":b.Sum(r=>r.Ram).ToString("N0")+" MiB",b==null?"—":Signed(diff)+" MiB"};
        for(int i=0;i<3;i++){
            int x=32+i*286;
            Block(g,panel,x,117,274,94);
            LabelAt(g,labels[i],x+15,124,240,9,muted,true);
            LabelAt(g,values[i],x+14,157,250,19,i==2&&b!=null?(diff>0?coral:mint):ink,true);
        }
        string[] titles={"APLICACIÓN","A  ·  MiB","B  ·  MiB","Δ  MiB","CPU A","CPU B","Δ  pp"};
        int[] pos={32,259,372,485,607,704,800};
        for(int i=0;i<7;i++)LabelAt(g,titles[i],pos[i],223,100,9,muted,true);
        int y=262;
        if(a==null){
            LabelAt(g,"¿Cuánta memoria te cuesta abrir un juego?",112,334,710,18,ink,true);
            LabelAt(g,"1    Mide A con el juego cerrado.                 2    Ábrelo y mide B cuando termine de cargar.",112,386,740,11,mint);
            LabelAt(g,"Los datos se quedan en tu equipo. Solo se guardan si exportas el CSV.",112,427,720,10,muted);
        }
        foreach(var r in rows.Skip(page*7).Take(7)){
            Block(g,panel,32,y,846,1);
            LabelAt(g,r.After.Name,32,y,218,10,ink,true);
            LabelAt(g,r.Before.Ram.ToString("N1"),259,y,111,10,ink);
            LabelAt(g,r.Before.Cpu.ToString("F1")+"%",607,y,97,10,ink);
            if(b!=null){
                LabelAt(g,r.After.Ram.ToString("N1"),372,y,111,10,ink);
                LabelAt(g,Signed(r.Delta),485,y,120,10,r.Delta>0?coral:mint,true);
                LabelAt(g,r.After.Cpu.ToString("F1")+"%",704,y,95,10,ink);
                LabelAt(g,Signed(r.CpuDelta),800,y,82,10,r.CpuDelta>0?coral:mint);
            }
            y+=42;
        }
        if(rows.Count>0)LabelAt(g,(page+1)+" / "+((rows.Count+6)/7)+"    ·    "+rows.Count+" grupos",432,576,225,10,muted);
    }
    void Demo() {
        a=new List<Reading>(); b=new List<Reading>();
        string[] names={"Browser","Game","VoiceChat","Recorder","Music","Editor","Notes"};
        int[] before={1780,0,241,0,220,570,56},after={740,3210,273,290,197,0,52};
        for(int j=0;j<7;j++){
            if(before[j]>0)a.Add(new Reading(names[j],before[j],(7-j)*0.6));
            if(after[j]>0)b.Add(new Reading(names[j],after[j],j==1?22.4:(j+1)*0.7));
        }
        message="DATOS DE EJEMPLO     /     Antes y después de abrir un juego y cerrar el editor";
        RefreshView();
        Show(); PerformLayout(); using(var bmp=new Bitmap(Width,Height)){
            DrawToBitmap(bmp,new Rectangle(0,0,Width,Height));
            var origin=PointToScreen(Point.Empty);
            using(var crop=bmp.Clone(new Rectangle(origin.X-Left,origin.Y-Top,910,640),bmp.PixelFormat))
                crop.Save("docs/demo.png",System.Drawing.Imaging.ImageFormat.Png);
        }
    }
    [STAThread] static void Main(string[] args) {
        Application.EnableVisualStyles();
        using(var app=new Dashboard()){
            if(args.Contains("--demo"))app.Demo();
            else Application.Run(app);
        }
    }
}


