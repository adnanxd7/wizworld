using UnityEngine;

namespace Academy.EditorTools
{
    public static partial class OutsideBuild
    {
        static void Court(Transform land, Transform front, Outside o)
        {
            var courses=new Masonry(195);
            var coping=new Masonry(11);
            var trim=new Masonry(122);
            var rubble=new Masonry(530);
            var paving=new Masonry(115);
            var flank=new Masonry(196); var rail=new Masonry(12);
            var stones=new System.Collections.Generic.List<(Masonry m, Vector3 p)>(); var whole=new Masonry(13); var line=new Masonry(123);
            void Loose(Vector3 p, System.Action<Masonry> cut) { var one=new Masonry(700+stones.Count); cut(one); stones.Add((one,p)); cut(whole); }
            const float face=Wall-.28f;
            // A ring of separate voussoirs round each of the three pointed recesses.
            // Leave the centre opening entirely clear for the moving panel.
            const float radius=ArchW*1.6f;
            float angle=Mathf.Acos((radius-ArchW)/radius)*Mathf.Rad2Deg;
            for(int bay=-1;bay<=1;bay++)
            {
                float centre=bay*5.2f;
                for(int side=-1;side<=1;side+=2)
                {
                    var spring=X(centre-side*(radius-ArchW),Top+Spring,face);
                    var axis=Vector3.right*side;
                    for(int j=0;j<9;j++)
                    {
                        float a=j*angle/9;
                        if(bay!=0 && side==bay && j==6) continue;
                        var out_=spring+Vector3.forward*coping.R(-.036f,.04f);
                        if(bay==0) { float a0=a, am=(a+angle/18)*Mathf.Deg2Rad; Loose(out_+(axis*Mathf.Cos(am)+Vector3.up*Mathf.Sin(am))*(radius+.19f), k=>k.Arc(out_,axis,Vector3.up,radius+.19f,.39f,.51f,a0+.17f,a0+angle/9-.17f,4)); }
                        else coping.Arc(out_,axis,Vector3.up,
                            radius+.19f,.39f,.51f,a+.17f,a+angle/9-.17f,4);
                    }
                    var edge_=bay==0 ? line : trim;
                    edge_.Arc(spring-X(0,0,.17f),axis,Vector3.up,radius+.025f,.087f,.19f,0,angle,20);
                    edge_.Arc(spring,axis,Vector3.up,radius+.46f,.112f,.23f,0,angle,20);
                    float x=centre+side*(ArchW+.20f);
                    for(int j=0;j<6;j++) if(bay==0) { var at=X(x,Top+(j+.5f)*Spring/6,face); Loose(at,k=>k.Block(at,X(.40f,Spring/6-.009f,.56f),Quaternion.identity,.042f)); } else coping.Block(x,Top+(j+.5f)*Spring/6,face,.40f,Spring/6-.009f,.56f,.042f);
                    edge_.Block(x-side*.16f,Top+1.46f,face-.18f,.105f,2.93f,.24f);
                    if(bay==0) { var at=X(x,Top+Spring,face-.06f); Loose(at,k=>k.Block(at,X(.57f,.19f,.73f),Quaternion.identity)); } else coping.Block(x,Top+Spring,face-.06f,.57f,.19f,.73f);
                    if(bay!=0)
                    {
                        // Stone tracery over the two blind windows.
                        float u=centre+side*.65f;
                        trim.Block(u,Top+1.54f,Wall+.39f,.115f,3.04f,.21f);
                        trim.Arc(X(u,Top+2.93f,Wall+.39f),Vector3.right,Vector3.up,.62f,.12f,.21f,0,180,18);
                    }
                }
                if(bay!=0) trim.Arc(X(centre,Top+4.1f,Wall+.35f),Vector3.right,Vector3.up,.55f,.13f,.26f);
                for(int k=0;k<2;k++)
                    trim.Arc(X(centre,Top+6.65f,face-.1f),Vector3.right,Vector3.up,.31f+k*.22f,.105f,.3f);
            }
            for(int s=-1;s<=1;s+=2)
            {
                foreach(float x in new[]{2.6f,7.8f})
                {
                    float z=face-.33f;
                    int count=x>6 ? (s<0?18:15) : (s<0?14:17);
                    for(int j=0;j<count;j++)
                    {
                        float width=j<3?1.26f:j==count-1||j==6||j==12?1.16f:.87f;
                        courses.Block(s*x,Top+j*.48f+.24f,z,width,.474f,j<3?1.45f:.94f,.06f);
                    }
                    for(int j=0;j<3;j++)
                        trim.Block(s*x,Top+.22f+j*2.85f,z-.11f,1.32f,.16f,1.21f);
                }
                // Staggered flanking piers and weathered rails follow the existing steps.
                for(int j=0;j<10;j++)
                {
                    float z=94.25f+j*.5f,y=15+(j+1)*.18f;
                    for(int k=-1;k<2;k++)
                        flank.Block(s*6.44f,y+k*.38f,z,1.04f,.38f,.50f,.038f);
                    rail.Block(s*6.44f,y+.61f,z,1.23f,.165f,.50f,.03f);
                }
                for(int j=0;j<3;j++)
                {
                    float z=93.65f+3.03f*j, y=j==0?15:j==1?15.94f:Top;
                    for(int k=0;k<5;k++)
                    {
                        float d=k==4||k==0?1.52f:1.26f;
                        flank.Block(s*6.44f,y+.31f*k+.145f,z,d,.312f,d,.05f);
                    }
                    rail.Block(s*6.44f,y+1.62f,z,1.33f,.20f,1.33f);
                }
                for(int n=0;n<85;n++)
                {
                    float x=s*rubble.R(3.7f,8.16f), z=rubble.R(90,105);
                    if(z>=94 && z<=99.3f && Mathf.Abs(x)<5.3f) continue;
                    float ground=z<94?15:z<99?15+.18f*Mathf.Ceil((z-94)*2):Top;
                    float w=rubble.R(.09f,.54f);
                    rubble.Block(X(x,ground+w*.12f,z),X(w,w*.75f,w*1.4f),Quaternion.Euler(13,n*49,7*n),.044f,true);
                }
            }
            for(int j=0;j<10;j++)
            for(int i=0;i<12;i++)
                paving.Block((i-5.5f)*.972f,15+(j+1)*.18f-.06f,94.25f+j*.5f,.966f,.158f,.52f,.018f);
            for(int j=0;j<8;j++)
            for(int i=-7;i<=7;i++)
                paving.Block(i*1.13f+(j%2)*.41f,Top-.055f,99.68f+.84f*j,1.12f,.18f,.835f,.018f);

            // A shattered upper storey breaks up the bank above the hall entrance.
            for(int i=-10;i<=10;i++)
            {
                float x=i*1.04f;
                int rows=3+Mathf.RoundToInt(3.5f*(1+Mathf.Cos(x*.91f+1)))+(i<0?2:0);
                for(int j=0;j<rows;j++)
                {
                    if(j>3 && j<8 && (i==-8 || i==5)) continue;
                    float z=Wall+.69f+courses.R(-.048f,.048f);
                    courses.Block(x+(j%2)*.28f,Top+6.1f+j*.51f,z,1.037f,.504f,1.94f,.049f);
                }
                coping.Block(x,Top+5.92f,face,1.03f,.22f,.75f);
            }
            courses.Save(front,"court_buttresses","Stone/Block"); flank.Save(land,"court_flanks","Stone/Block");
            coping.Save(front,"court_caps","Stone/Slab"); rail.Save(land,"court_rails","Stone/Slab");
            trim.Save(front,"court_tracery","Stone/Dressed"); Fallen(front,o,stones,whole,line);
            paving.Save(land,"court_flags","Stone/Slab");
            rubble.Save(land,"court_debris","Stone/Ridge");
        }
    }
}
