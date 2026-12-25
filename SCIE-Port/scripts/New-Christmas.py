"""Original single-bone Christmas meshes, in metres. -Z faces the viewer."""
from math import cos, sin, pi, hypot
from pathlib import Path
from random import Random
from runpy import run_path
from PIL import Image

pipeline = run_path(str(Path(__file__).with_name("New-PyramidGuardianAssets.py")))
Guardian, export, assets = (pipeline[k] for k in ("Guardian", "export", "ASSETS"))
RED, SHADE, CORAL, GOLD, HONEY, LEMON, FIR, GREEN, IVORY, WHITE, KNIT, BROWN, SNOW, MINT, BERRY, RUST = range(16)
colors = ("be1630", "87132c", "e92e42", "ffc650", "cc7724", "ffeb8b", "064737", "088259",
          "ffeac6", "fff8e8", "c82239", "623129", "ede2d3", "72c691", "ea1835", "973718")


def atlas():
    rng = Random(261225)
    image = Image.new("RGB", (128,128))
    for i, color in enumerate(colors):
        rgb = bytes.fromhex(color)
        for y in range(32):
            for x in range(32):
                noise = rng.randint(-3,3)
                if i in (KNIT, IVORY, SNOW):
                    noise += -12 if (x + (y % 4 if x // 4 % 2 else -y % 4)) % 4 == 0 else 3
                if i in (GOLD, HONEY):
                    noise += 13 - (x + y) % 21
                if i in (RED, SHADE):
                    noise += (x // 3 + y // 3) % 2 * 6 - 4
                image.putpixel((i % 4 * 32 + x, (3 - i // 4) * 32 + y),
                               tuple(max(0,min(255,c + noise)) for c in rgb))
    image.save(assets / "Textures/Christmas.png")


class Ornament(Guardian):
    def __init__(self, name):
        super().__init__(name,0,0,0,0,0)
        self.pivots = {"Body": (0,0,0)}
        self.meshes = {"Body": []}

    def box(self, center, size, tile, angle=0):
        x,y,z = center
        w,h,d = [v/2 for v in size]
        def layer(b):
            return [(x+a*cos(angle)-b*sin(angle), y+a*sin(angle)+b*cos(angle), z+c)
                    for a,c in ((-w,-d),(w,-d),(w,d),(-w,d))]
        self.loft([layer(-h),layer(h)], lambda i,j: tile)

    def loft(self, rings, color):
        self.face("Body", rings[0], color(0,0))
        self.face("Body", rings[-1][::-1], color(len(rings)-2,0))
        for k,(a,b) in enumerate(zip(rings,rings[1:])):
            for i in range(len(a)):
                j = (i+1)%len(a)
                self.face("Body", (a[i],b[i],b[j]), color(k,i))
                self.face("Body", (a[i],b[j],a[j]), color(k,i))


def bow(m,x,y,z,scale,main,shade):
    # Two continuous loops. Highlight the rolled top and darken the underfold.
    for side in (-1,1):
        path = [(0,0),(.078,.073),(.149,.103),(.194,.09),(.203,.051),(.169,.024),(.081,.014),(0,0)]
        rings = []
        for i,(u,v) in enumerate(path):
            p,q = path[max(0,i-1)],path[min(i+1,len(path)-1)]
            dx,dy = side*(q[0]-p[0]), q[1]-p[1]
            length = hypot(dx,dy)
            rings.append([(x+scale*(side*u+a*dy/length),y+scale*(v-a*dx/length),z+scale*b)
                          for a,b in ((-.009,-.051),(.009,-.051),(.009,.051),(-.009,.051))])
        m.loft(rings,lambda k,i: main if k < 4 else shade)
    m.box((x,y+.027*scale,z),(.091*scale,.077*scale,.127*scale),main)


def present():
    m = Ornament("ChristmasPresent")
    m.piece("Body",0,.485,(.628,.628),(.628,.628),RED,bevel=.021)
    m.band("Body",.406,.451,.64,.64,SHADE)
    m.band("Body",.434,.547,.683,.683,CORAL)
    m.band("Body",.443,.455,.687,.687,GOLD)
    for s in (-1,1):
        for a,b in ((.315,.219),(.344,.492)):
            h = .435 if b < .4 else .115
            m.box((0,b,s*a),(.104,h,.012),GOLD)
            m.box((s*a,b,0),(.012,h,.104),GOLD)
        for t in (-1,1):
            # Wrapping-paper stars on all four sides.
            for a,b in ((.163,.144),(.222,.294)):
                m.box((s*a,b,t*.314),(.046,.046,.005),IVORY,pi/4)
                m.box((s*.314,b,t*a),(.005,.045,.045),IVORY)
    m.box((0,.548,0),(.104,.012,.687),GOLD)
    m.box((0,.55,0),(.687,.012,.104),GOLD)
    bow(m,0,.561,0,1.23,GOLD,HONEY)
    for s in (-1,1):
        m.box((s*.113,.558,-.098),(.09,.009,.18),HONEY)
    m.box((.113,.419,-.361),(.127,.164,.016),FIR,.38)
    m.box((.113,.419,-.372),(.098,.133,.01),GREEN,.38)
    m.box((.132,.391,-.38),(.045,.045,.01),LEMON,pi/4)
    m.box((.08,.47,-.38),(.026,.026,.014),GOLD)
    return m


def stocking(full):
    m = Ornament("ChristmasStockingFull" if full else "ChristmasStocking")
    z = .393
    # Hanging loop and brass tack. All parts stay inside a single cell.
    for x in (.179,.226):
        m.box((x,.843,.45),(.022,.204,.034),FIR)
    m.box((.202,.944,.45),(.069,.025,.034),GREEN)
    m.box((.202,.919,.45),(.039,.037,.097),HONEY)
    m.box((.202,.919,.393),(.063,.061,.025),GOLD,pi/4)
    m.piece("Body",.112,.716,(.337,.172),(.366,.186),KNIT,(.052,z),.028)
    m.box((-.067,.198,z),(.46,.225,.168),RED,.275)
    m.box((-.269,.138,z),(.142,.223,.179),IVORY,.275)
    m.box((-.284,.135,z),(.148,.172,.184),WHITE,.275)
    m.box((.179,.184,z),(.116,.151,.178),IVORY,.12)
    m.band("Body",.597,.743,.439,.201,IVORY,.052,z)
    m.band("Body",.724,.761,.447,.208,WHITE,.052,z)
    m.band("Body",.552,.59,.381,.196,FIR,.052,z)
    m.band("Body",.532,.554,.38,.195,GOLD,.052,z)
    for i in range(7):
        m.box((-.094+i*.049,.571,.29),(.02,.02,.015),LEMON,pi/4)
    for i in range(4):
        a = pi*i/4
        m.box((.052,.407,.295-i*.001),(.016,.208,.013),WHITE,a)
        for s in (-1,1):
            m.box((.052+.096*s*sin(a),.407+.096*s*cos(a),.286),(.031,.031,.018),IVORY,pi/4)
    m.box((.052,.407,.277),(.058,.058,.018),GOLD,pi/4)
    if full:
        m.box((-.018,.811,z),(.222,.175,.156),GREEN,.115)
        m.box((-.026,.88,z),(.241,.041,.168),FIR,.115)
        m.box((-.018,.823,z),(.046,.173,.172),GOLD,.115)
        bow(m,-.026,.905,z,.52,GOLD,HONEY)
    return m


def cane():
    m = Ornament("CandyCane")
    # Sweep a striped circular cross section along a J. Rotating the rings winds
    # the stripes around the shaft and continues the spiral through the bend.
    path = [(-.136,.018+i*.032,0) for i in range(20)]
    for i in range(1,21):
        a = pi*i/20
        path.append((-.136*cos(a),.626+.136*sin(a),a))
    path += [(.136,.594,pi),(.136,.562,pi)]
    rings = []
    for i,(x,y,a) in enumerate(path):
        ring = []
        for j in range(12):
            angle = 2*pi*j/12 + i*.38
            r = .049 if i not in (0,len(path)-1) else .04
            ring.append((x+r*cos(angle)*cos(a),y-r*cos(angle)*sin(a),r*sin(angle)))
        rings.append(ring)
    m.loft(rings,lambda k,i: [RED,RED,RED,WHITE,WHITE,WHITE,GREEN,WHITE,WHITE,WHITE,WHITE,WHITE][i])
    m.box((-.136,.487,0),(.104,.058,.103),FIR)
    bow(m,-.136,.472,-.056,.54,GREEN,FIR)
    m.box((-.136,.482,-.091),(.043,.048,.032),GOLD,pi/4)
    return m


if __name__ == "__main__":
    atlas()
    for item in (present(),stocking(False),stocking(True),cane()):
        export(item)
