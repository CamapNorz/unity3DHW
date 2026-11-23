using UnityEngine;
using UnityEngine.UI;

namespace Nightfall.Lessons
{
    // Small, authored vector glyphs. No emoji/font dependence, and sharp at any
    // Canvas scale. Each symbol uses the same normalized 32-unit drawing grid.
    [RequireComponent(typeof(CanvasRenderer))]
    public class SurvivorIcon:MaskableGraphic
    {
        public int symbol;
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            switch(symbol){
                case 0:Polygon(vh,new[]{new Vector2(18,2),new Vector2(7,18),new Vector2(15,18),new Vector2(11,30),new Vector2(25,12),new Vector2(17,12)});break;
                case 1:Line(vh,8,9,16,16,3);Line(vh,16,16,8,23,3);Line(vh,17,9,25,16,3);Line(vh,25,16,17,23,3);break;
                case 2:Line(vh,16,28,16,14,3);Line(vh,16,14,7,5,3);Line(vh,16,14,25,5,3);Line(vh,7,5,7,12,3);Line(vh,7,5,14,5,3);Line(vh,25,5,25,12,3);Line(vh,25,5,18,5,3);break;
                case 3:Polygon(vh,new[]{new Vector2(10,4),new Vector2(21,4),new Vector2(19,18),new Vector2(28,22),new Vector2(28,28),new Vector2(7,28),new Vector2(7,21),new Vector2(11,17)});break;
                case 4:Line(vh,7,5,7,21,5);Line(vh,25,5,25,21,5);Line(vh,7,21,12,27,5);Line(vh,12,27,20,27,5);Line(vh,20,27,25,21,5);Line(vh,4,11,10,11,2);Line(vh,22,11,28,11,2);break;
                case 5:Line(vh,16,3,27,8,2);Line(vh,27,8,24,23,2);Line(vh,24,23,16,29,2);Line(vh,16,29,8,23,2);Line(vh,8,23,5,8,2);Line(vh,5,8,16,3,2);Line(vh,16,10,16,23,2);Line(vh,10,16,22,16,2);break;
                case 6:Polygon(vh,new[]{new Vector2(16,28),new Vector2(4,15),new Vector2(4,8),new Vector2(10,4),new Vector2(16,9),new Vector2(22,4),new Vector2(28,8),new Vector2(28,15)});break;
                case 7:Line(vh,12,6,12,26,4);Line(vh,22,6,22,26,4);break;
                case 8:Line(vh,7,7,25,25,3);Line(vh,25,7,7,25,3);break;
                case 9:Line(vh,7,5,26,26,3);Line(vh,25,5,6,26,3);Line(vh,5,19,13,27,2);Line(vh,19,27,27,19,2);break;
                case 10:case 18:Line(vh,6,25,13,16,3);Line(vh,13,16,10,13,3);Line(vh,10,13,23,4,3);Line(vh,13,16,25,19,2);Line(vh,25,19,22,27,2);break;
                case 11:for(int i=0;i<3;i++){float a=i*60*Mathf.Deg2Rad;Line(vh,16-Mathf.Cos(a)*13,16-Mathf.Sin(a)*13,16+Mathf.Cos(a)*13,16+Mathf.Sin(a)*13,2);}break;
                case 12:Line(vh,4,5,18,19,4);Line(vh,13,3,25,15,2);Line(vh,3,13,15,25,2);Line(vh,18,18,26,26,8);break;
                case 13:Line(vh,5,25,12,9,3);Line(vh,12,9,26,5,3);Line(vh,12,9,21,16,3);break;
                case 14:Line(vh,16,3,16,29,2);Line(vh,3,16,29,16,2);Line(vh,7,7,25,25,2);Line(vh,25,7,7,25,2);break;
                case 15:Line(vh,5,12,5,5,2);Line(vh,5,5,12,5,2);Line(vh,20,5,27,5,2);Line(vh,27,5,27,12,2);Line(vh,5,20,5,27,2);Line(vh,5,27,12,27,2);Line(vh,20,27,27,27,2);Line(vh,27,27,27,20,2);break;
                case 16:Line(vh,7,4,25,4,2);Line(vh,7,28,25,28,2);Line(vh,9,5,23,27,2);Line(vh,23,5,9,27,2);break;
                case 17:case 19:for(int i=0;i<16;i++){float a=i*Mathf.PI/8,b=(i+1)*Mathf.PI/8;Line(vh,16+12*Mathf.Cos(a),16+12*Mathf.Sin(a),16+12*Mathf.Cos(b),16+12*Mathf.Sin(b),2);}Line(vh,16,9,16,23,3);if(symbol==17)Line(vh,9,16,23,16,3);break;
                default:Line(vh,7,16,25,16,2);break;
            }
        }
        Vector2 Position(Vector2 p){var r=GetPixelAdjustedRect();return new Vector2(r.x+p.x/32*r.width,r.y+(32-p.y)/32*r.height);}
        void Line(VertexHelper vh,float ax,float ay,float bx,float by,float width)
        {
            Vector2 a=new Vector2(ax,ay),b=new Vector2(bx,by),n=new Vector2(-(b-a).y,(b-a).x).normalized*width*.5f;
            Quad(vh,a+n,b+n,b-n,a-n);
        }
        void Quad(VertexHelper vh,Vector2 a,Vector2 b,Vector2 c,Vector2 d){int n=vh.currentVertCount;foreach(var p in new[]{a,b,c,d})vh.AddVert(Position(p),color,Vector2.zero);vh.AddTriangle(n,n+1,n+2);vh.AddTriangle(n,n+2,n+3);}
        void Polygon(VertexHelper vh,Vector2[] points){int n=vh.currentVertCount;Vector2 center=Vector2.zero;foreach(var p in points)center+=p;center/=points.Length;vh.AddVert(Position(center),color,Vector2.zero);foreach(var p in points)vh.AddVert(Position(p),color,Vector2.zero);for(int i=0;i<points.Length;i++)vh.AddTriangle(n,n+1+i,n+1+(i+1)%points.Length);}
    }
}
