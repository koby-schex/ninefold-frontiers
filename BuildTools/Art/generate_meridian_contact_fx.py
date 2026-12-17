"""Build transparent, neutral-tint World Five contact flipbooks. No runtime dependencies."""
import math
import random
from pathlib import Path
from PIL import Image, ImageDraw, ImageFilter

ROOT=Path(__file__).parent
TILE=128
SS=3
SIZE=TILE*SS
N=16

def layer(seed, t, style):
    rng=random.Random(seed)
    grid=Image.new('L',(SIZE,SIZE))
    draw=ImageDraw.Draw(grid)
    haze=Image.new('L',grid.size); fd=ImageDraw.Draw(haze)
    cx,cy=SIZE*.5,SIZE*.51
    fade=math.sin(math.pi*t)**.85
    if style=='seam':
        # Slow crease along the floor; asymmetric branch on each side.
        nodes=[(-.37,.04),(-.25,-.09),(-.15,.0),(-.063,-.055),(.025,.015),(.12,-.04),(.23,.065),(.34,.015)]
        growth= min(1, .17+2.1*t)
        for branch,amp in [(-1,1),(1,.9)]:
            points=[(cx,cy)]; stem=[p for p in nodes if p[0]*branch>0]
            stem.sort(key=lambda x:abs(x[0]))
            for i,(x,y) in enumerate(stem):
                if (i+.5)/len(stem)>growth:break
                points.append((cx+x*SIZE*growth,cy+y*SIZE*growth))
            if len(points)>1:
                draw.line(points,fill=int(225*fade*amp),width=max(1,round((1+2*(1-t))*SS)),joint='curve')
                fd.line(points,fill=int(95*fade),width=9*SS)
                for i in range(1,len(points)):
                    x,y=points[i]
                    dx=rng.uniform(-.05,.05)*SIZE
                    dy=rng.choice([-1,1])*rng.uniform(.04,.11)*SIZE
                    draw.line([(x,y),(x+dx,y+dy*.57),(x+dx*.68,y+dy)],fill=int(125*fade),width=max(1,SS))
    else:
        # Directional chips and layered floor dust, not a circular explosion.
        for i in range(23 if style=='contact' else 25):
            f=(i/22)*2*math.pi if style=='contact' else rng.uniform(-2.85,-.1)
            vx=math.cos(f)*rng.uniform(.12,.43); vy=math.sin(f)*rng.uniform(.16,.35)
            dist=.17+.77*(1-(1-t)**2)
            x=cx+vx*SIZE*dist; y=cy+vy*SIZE*dist
            speed=rng.uniform(.008,.036)
            s=SIZE*speed*(1-.46*t)
            tail= s*rng.uniform(1.2,2.5)
            alpha=int((125 if style=='dust' else 245)*fade*(1-t*.55)*rng.uniform(.37,1))
            if style=='contact':
                draw.polygon([(x+tail*math.cos(f),y+tail*math.sin(f)),
                    (x+s*math.sin(f),y-s*math.cos(f)),(x-tail*.3*math.cos(f),y-tail*.3*math.sin(f)),
                    (x-s*.5*math.sin(f),y+s*.5*math.cos(f))],fill=alpha)
            else:
                fd.ellipse((x-s*1.9,y-s,x+s*1.9,y+s),fill=alpha)
        if style=='contact':
            for i in range(3):
                x1=cx+rng.uniform(-.22,.22)*SIZE*t
                y1=cy+rng.uniform(-.11,.11)*SIZE*t
                rx=(.035+.055*t)*SIZE; ry=rx*.32
                fd.ellipse((x1-rx,y1-ry,x1+rx,y1+ry),fill=int(88*fade*(1-t)))
    haze=haze.filter(ImageFilter.GaussianBlur((1.5+t*3.8)*SS))
    from PIL.ImageChops import lighter
    alpha=lighter(grid,haze).resize((TILE,TILE),Image.Resampling.LANCZOS)
    result=Image.new('RGBA',alpha.size,(255,255,255,0));result.putalpha(alpha)
    return result

if __name__=='__main__':
    variants=[('Meridian_StoneContact','contact',42),('Meridian_SettlingAsh','dust',216),('Meridian_SeamStress','seam',652)]
    for name,style,seed in variants:
        atlas=Image.new('RGBA',(512,512),(255,255,255,0))
        for i in range(N):
            frame=layer(seed,i/(N-1),style)
            atlas.paste(frame,((i%4)*TILE,(i//4)*TILE))
            # Outer padding must be empty so no neighbor bleeds at tactical zoom.
            assert not frame.getchannel('A').crop((0,0,128,3)).getbbox()
        atlas.save(ROOT/(name+'.png'),optimize=True)
