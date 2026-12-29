using UnityEngine;

namespace Academy.EditorTools
{
    public static partial class OutsideBuild
    {
        static void Gallery(Transform root)
        {
            var gilt=new Masonry(90);
            var dark=new Masonry(126);
            var light=new Masonry(581);
            var marble=new Masonry(182);
            var glass=new Masonry(723);
            var right=Vector3.right; var up=Vector3.up; var along=Vector3.forward;
            const float first=Hall+1.6f, pitch=4.55f;
            // Polished slabs and a compass of overlapping circles worked into each bay.
            for(int j=0;j<22;j++)
            {
                float z=Hall+.585f+1.17f*j;
                for(int i=-5;i<=5;i++)
                {
                    var stone=Mathf.Abs(i)==2 || (Mathf.Abs(i)>=3 && (i+j)%2==0) ? marble : dark;
                    stone.Block(i*1.2f,Top-.031f,z,1.193f,.085f,1.164f,.01f);
                }
            }
            for(int i=0;i<5;i++)
            {
                float z=first+pitch*(i+.5f);
                var med=X(0,Top+.015f,z);
                foreach(float r in new[]{.36f,.78f,.87f,1.54f,1.62f})
                    gilt.Arc(med,right,along,r,r==.78f?.068f:.028f,.009f,0,360,72);
                for(int j=0;j<8;j++)
                {
                    var rot=Quaternion.Euler(0,j*45,0);
                    gilt.Arc(med+rot*along*.57f,rot*right,rot*along,.57f,.028f,.008f,0,180,30);
                    gilt.Block(med+rot*along*1.36f,X(.092f,.011f,.092f),rot*Quaternion.Euler(0,45,0),.003f);
                }
            }
            foreach(int s in new[]{-1,1})
            {
                for(int j=0;j<3;j++)
                    gilt.Block(s*(1.81f+.16f*j),Top+.015f,(Hall+End)/2,j==1?.095f:.023f,.008f,End-Hall,.002f);
                for(int i=0;i<5;i++)
                {
                    float z=first+(i+.5f)*pitch;
                    // Deep wall niches behind the statues, a luminous lunette above each.
                    dark.Block(s*6.49f,Top+2.59f,z,.18f,5.16f,4.52f);
                    marble.Block(s*6.33f,Top+.54f,z,.24f,.98f,4.49f);
                    var axis=along*s;
                    var arch=X(s*6.29f,Top+3.02f,z);
                    foreach(float r in new[]{1.61f,1.72f,1.99f})
                        gilt.Arc(arch,axis,up,r,r==1.72f?.12f:.046f,.19f,0,180,40);
                    glass.Arc(arch-right*s*.015f,axis,up,1.47f,.038f,.11f,0,180,32);
                    for(int side=-1;side<=1;side+=2)
                    {
                        gilt.Block(s*6.27f,Top+1.53f,z+side*1.72f,.24f,3.06f,.12f);
                        marble.Block(s*6.12f,Top+2.53f,z+side*2.1f,.61f,5.04f,.29f);
                        gilt.Block(s*6.15f,Top+3,z+side*1.77f,.39f,.16f,.55f);
                    }
                    for(int j=-2;j<=2;j++)
                        gilt.Block(arch+X(0,.62f,0)+axis*(.47f*j),X(.12f,1.04f,.046f),
                            Quaternion.Euler(j*18*s,0,0),.01f);
                    // A second depth of arcades supports the vault over the central aisle.
                    var span=X(s*4.35f,Top+4.77f,z);
                    dark.Arc(span,axis,up*.88f,2.25f,.52f,.54f,0,180,32);
                    gilt.Arc(span,axis,up*.88f,2.01f,.12f,.61f,0,180,36);
                    gilt.Arc(span,axis,up*.88f,2.46f,.072f,.57f,0,180,36);
                    glass.Arc(span,axis,up*.88f,1.969f,.017f,.13f,0,180,32);
                    Kit.Lamp("Niche",root,X(s*5.42f,Top+3.58f,z),C(1,.63f,.28f),2.85f,4.85f,false,.3f);
                }
                for(int i=0;i<6;i++)
                {
                    float z=first+i*pitch;
                    dark.Block(s*4.35f,Top+.22f,z,1.23f,.44f,1.23f,.06f);
                    gilt.Block(s*4.35f,Top+.48f,z,1.12f,.088f,1.12f);
                    dark.Block(s*4.35f,Top+4.70f,z,1.15f,.36f,1.13f,.062f);
                    gilt.Block(s*4.35f,Top+4.46f,z,1.04f,.15f,1.02f);
                    for(int j=0;j<8;j++)
                    {
                        var rot=Quaternion.Euler(0,j*45,0);
                        gilt.Block(X(s*4.35f,Top+2.30f,z)+rot*along*.302f,X(.033f,3.31f,.041f),rot,.007f);
                    }
                }
            }

            // The same motif turns up the barrel vault as gilded coffers.
            for(int j=0;j<17;j++)
            {
                float a=(j+1)*Mathf.PI/18;
                float x=6.51f*Mathf.Cos(a), y=Top+5.2f+5.61f*Mathf.Sin(a);
                gilt.Block(x,y,(Hall+End)/2,.083f,.088f,End-Hall,.014f);
                for(int k=0;k<5;k++)
                {
                    float z=first+(k+.5f)*pitch;
                    var radial=Quaternion.Euler(0,0,a*Mathf.Rad2Deg-90);
                    var at=X(x,y,z);
                    dark.Block(at, X(.92f,.072f,3.59f),radial,.025f);
                    gilt.Block(at-radial*up*.061f,X(.23f,.087f,.23f),
                        radial*Quaternion.Euler(0,45,0),.017f);
                }
            }

            // Suspended coronas tie the existing chandeliers to the ceiling.
            for(int j=0;j<3;j++)
            {
                float z=Hall+5.6f+j*7.6f;
                gilt.Block(0,Top+8.98f,z,.067f,3.63f,.067f,.012f);
                var at=X(0,Top+7.42f,z);
                gilt.Arc(at,right,along,1.05f,.11f,.16f);
                glass.Arc(at-up*.095f,right,along,1.05f,.074f,.045f);
                gilt.Arc(at+up*.46f,right,along,.64f,.067f,.064f);
                for(int k=0;k<16;k++)
                {
                    var rot=Quaternion.Euler(0,k*22.5f,0);
                    var p=at+rot*along*1.05f;
                    gilt.Block(p+up*.17f,X(.066f,.42f,.065f),rot);
                    glass.Block(p+up*.42f,X(.083f,.23f,.08f),rot,.023f);
                    if(k%4==0) gilt.Block(at+rot*along*.53f+up*.58f,X(.04f,1.59f,.04f),
                                           rot*Quaternion.Euler(-42,0,0),.01f);
                }
            }

            // The outer pointed pane is narrower at the crown than the square
            // jamb behind it. Fill the spandrels on the return view from the hall.
            var entry=X(0,Top+2.86f,Hall+.085f);
            dark.Arc(entry,right,up,2.4f,1.63f,.30f,0,180,54);
            foreach(float r in new[]{1.61f,1.78f,2.68f,3.17f})
            {
                gilt.Arc(entry+along*.19f,right,up,r,.067f,.14f,0,180,48);
                for(int s=-1;s<=1;s+=2)
                    gilt.Block(s*r,Top+1.43f,Hall+.27f,.067f,2.86f,.15f,.013f);
            }
            for(int s=-1;s<=1;s+=2)
            {
                dark.Block(s*2.40f,Top+1.43f,Hall+.08f,1.63f,2.86f,.30f);
                marble.Block(s*2.29f,Top+1.44f,Hall+.18f,.60f,2.88f,.27f);
                gilt.Block(s*2.29f,Top+2.86f,Hall+.25f,.92f,.17f,.39f);
            }

            // Recessed portal, amber oculus and petalled tracery at the far end.
            const float back=End-.16f;
            for(int s=-1;s<=1;s+=2)
            {
                dark.Block(s*4.24f,Top+5.32f,back,4.67f,10.64f,.26f);
                for(int k=0;k<3;k++)
                {
                    float x=2.06f+k*.22f;
                    gilt.Block(s*x,Top+2.12f,back-.31f,.12f,4.24f,.52f);
                    gilt.Arc(X(0,Top+4.18f,back-.31f),right,up*.78f,x,.12f,.52f,0,180,48);
                }
                for(int j=0;j<3;j++)
                {
                    float x=s*(3.46f+j*.75f);
                    marble.Block(x,Top+3.81f,back-.28f,.61f,7.61f,.31f);
                    glass.Block(x,Top+3.76f,back-.46f,.045f,6.46f,.066f,.011f);
                }
            }
            dark.Block(0,Top+7.65f,back,3.88f,6.47f,.25f);
            var eye=X(0,Top+7.74f,back-.65f);
            for(int j=0;j<3;j++) gilt.Arc(eye,right,up,1.68f+.17f*j,.094f,.24f,0,360,80);
            glass.Arc(eye,right,up,1.53f,.073f,.1f,0,360,80);
            glass.Arc(eye,right,up,.32f,.098f,.14f);
            for(int j=0;j<12;j++)
            {
                var rot=Quaternion.Euler(0,0,j*30);
                gilt.Arc(eye+rot*up*.52f,rot*right*.53f,rot*up,.91f,.052f,.21f,0,180,22);
                glass.Block(eye+rot*up*.94f,X(.06f,.57f,.11f),rot,.023f);
            }
            Kit.Lamp("Oculus",root,eye-along*1.42f,C(1,.69f,.29f),8,6,false,.51f);
            // Draw the eye through the dark exit, past the teleport threshold.
            for(int j=0;j<3;j++)
            {
                float z=End+.53f+j*1.04f;
                for(int side=-1;side<=1;side+=2)
                {
                    marble.Block(side*1.78f,Top+1.41f,z,.20f,2.82f,.29f);
                    gilt.Block(side*1.66f,Top+1.41f,z,.044f,2.82f,.18f,.008f);
                }
                marble.Arc(X(0,Top+2.82f,z),right,up*.78f,1.78f,.20f,.29f,0,180,30);
                gilt.Arc(X(0,Top+2.82f,z),right,up*.78f,1.66f,.04f,.18f,0,180,30);
            }
            Kit.Lamp("Passage spill",root,X(0,Top+1.7f,End+2.4f),C(.4f,.66f,1),2.1f,4,false,.2f);
            gilt.Save(root,"gallery_fillets","Prop/Gold",false);
            dark.Save(root,"gallery_serpentine","Stone/Serpentine");
            marble.Save(root,"gallery_ivory","Stone/Dressed");
            glass.Save(root,"gallery_amber","Prop/AmberGlass",false);
        }
    }
}
