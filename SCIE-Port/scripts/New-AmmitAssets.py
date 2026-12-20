"""Original seven-bone Duat predator, in SCNET Y-up bind coordinates."""
import importlib.util
from math import cos, sin, pi
from pathlib import Path

spec = importlib.util.spec_from_file_location("geo", Path(__file__).with_name("New-WildArthropodAssets.py"))
geo = importlib.util.module_from_spec(spec)
spec.loader.exec_module(geo)

# River scales, ivory and scarlet, lion coat, bronze, lapis, slate hide.
PALETTE = (
    (15, 26, 35), (23, 67, 65), (49, 111, 94), (108, 156, 111),
    (255, 236, 185), (109, 28, 40), (255, 63, 13), (255, 206, 75),
    (95, 43, 24), (158, 76, 31), (202, 125, 53), (237, 171, 82),
    (191, 114, 29), (15, 147, 171), (68, 60, 77), (115, 94, 105),
)


def build():
    a = geo.Creature("Ammit")
    body, head, jaw = "Body", "Head", "Jaw"
    a.bone(head, body, (0, 1.22, -.62))
    a.bone(jaw, head, (0, 1.14, -.84))

    def profile(bone, color, *sections, n=10):
        # Closed elliptical sections ordered from the nose towards the tail.
        v = [(rx*cos(t), y+ry*sin(t), z) for z, y, rx, ry in sections
             for t in (2*pi*(i+.5)/n for i in range(n))]
        faces = [tuple(reversed(range(n))), tuple(range(len(v)-n, len(v)))]
        for k in range(0, len(v)-n, n):
            for i in range(n):
                j = (i+1) % n
                faces.append((k+i, k+j, k+j+n, k+i+n))
        a.mesh(bone, v, faces, color)

    # Heavy rounded hippo rump, low dangling tail, tawny shoulders and a fan of mane locks.
    profile(body, 14, (-.12, .96, .39, .36), (.3, .94, .52, .46),
            (.68, .93, .56, .5), (.97, .92, .46, .42), (1.13, .92, .25, .28))
    a.limb(body, [(0, 1.09, 1.06), (.05, .84, 1.22), (.12, .62, 1.2)], [.072, .042, .073], 14)
    profile(body, 10, (-.82, 1.08, .32, .34), (-.46, 1.04, .56, .54),
            (-.1, .99, .51, .47), (.28, .97, .45, .39))
    profile(body, 8, (-.91, 1.18, .38, .38), (-.61, 1.16, .57, .51),
            (-.35, 1.15, .51, .45), (-.16, 1.11, .39, .28))
    for i in range(14):
        t = 2*pi*i/14
        x, y = cos(t), sin(t)
        a.limb(body, [(.42*x, 1.16+.40*y, -.68), (.55*x, 1.16+.50*y, -.5),
                      (.64*x, 1.1+.63*y, -.18+.09*(i % 2))], [.125, .14, 0], 8+i%2, 5)
    # Gold-edged lapis pectoral and a central scarab.
    for z, r, w, c in ((-.76, .556, .045, 7), (-.69, .577, .062, 13), (-.62, .594, .04, 12)):
        arc = [(r*sin(t), 1.16-r*cos(t), z-.13*cos(t)) for t in (i*pi/9 for i in range(-6, 7))]
        a.limb(body, arc, [w]*len(arc), c, 4)
    a.shell(body, (0, .627, -.879), (.153, .153, .076), 7, 6)
    a.shell(body, (0, .628, -.94), (.093, .103, .045), 13, 6)

    # Crocodile snout, recessed palate, split tooth rows and a hinged lower jaw.
    profile(head, 2, (-1.77, 1.195, .145, .082), (-1.69, 1.202, .235, .112),
            (-1.39, 1.20, .207, .081), (-1.13, 1.25, .275, .141),
            (-.91, 1.31, .378, .221), (-.68, 1.30, .385, .266), (-.52, 1.25, .26, .18))
    profile(jaw, 3, (-1.72, .971, .142, .044), (-1.62, .974, .203, .076),
            (-1.31, 1.01, .222, .09), (-.98, 1.052, .32, .10), (-.73, 1.11, .29, .105))
    profile(jaw, 5, (-1.68, 1.018, .14, .021), (-1.29, 1.077, .195, .028),
            (-.99, 1.116, .26, .03))
    for side in (-1, 1):
        a.shell(head, (side*.115, 1.296, -1.654), (.061, .027, .077), 0, 5)
        a.shell(head, (side*.27, 1.424, -1.02), (.117, .112, .154), 1, 6)
        for x, y, z, rx, ry, rz, c in ((.31, 1.452, -1.105, .079, .062, .076, 6),
                                       (.345, 1.452, -1.15, .031, .055, .03, 0)):
            a.shell(head, (x*side, y, z), (rx, ry, rz), c, 5)
        a.limb(head, [(side*.202, 1.46, -1.216), (side*.32, 1.531, -1.025),
                      (side*.406, 1.52, -.78)], [.027, .05, .012], 7, 4)
        for i in range(7):
            z = -1.699+i*.098
            x = side*(.163+.01*i+.018*cos(i))
            y = 1.142+.007*i
            a.limb(head, [(x, y, z), (x*1.05, y-(.157 if i in (1, 5) else .098), z+.014)], [.041, 0], 4, 5)
            if i < 6:
                y = 1.01+.015*i
                a.limb(jaw, [(x, y, z+.048), (x*1.12, y+.11, z+.023)], [.031, 0], 4, 4)
    for i in range(3):
        a.shell(head, (0, 1.49+.033*i, -1.03+i*.128), (.106, .057, .115), (12, 13, 7)[i], 4)

    for side, index in ((-1, 1), (1, 2)):
        leg = "Leg"+str(index)
        x = .378*side
        a.bone(leg, body, (x, 1.04, -.44))
        a.limb(leg, [(x, 1.18, -.45), (x, .85, -.425), (x, .59, -.34), (x, .15, -.508)],
               [.2, .225, .148, .128], 10, 7)
        a.limb(leg, [(x, .37, -.42), (x, .245, -.478)], [.154, .15], 7, 7)
        a.limb(leg, [(x, .336, -.436), (x, .282, -.462)], [.161, .158], 13, 7)
        a.shell(leg, (x, .116, -.57), (.205, .116, .255), 11, 7)
        rear = "Leg"+str(index+2)
        a.bone(rear, body, (x, .93, .68))
        a.limb(rear, [(x, 1.18, .66), (x, .82, .603), (x, .45, .751), (x, .12, .697)],
               [.189, .255, .189, .171], 14, 8)
        a.shell(rear, (x, .111, .655), (.213, .111, .235), 15, 7)
        for j in (-1, 0, 1):
            tx = x+.094*j
            a.limb(leg, [(tx, .112, -.7), (tx, .027, -.88+.04*abs(j))], [.064, 0], 4, 4)
            a.limb(rear, [(tx, .094, .505), (tx, .064, .396+.026*abs(j))], [.066, .048], 0, 4)
    return a


if __name__ == "__main__":
    geo.make_atlas(geo.ASSETS / "Textures/Ammit.png", PALETTE)
    geo.export(build())
