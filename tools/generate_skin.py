#!/usr/bin/env python3
"""Generate Skins/Generic/ScoreCenter.xml from the plugin property list.

The generic skin is a plain label grid: every table row and every match row
is bound to its own skin properties, so a skinner can restyle or replace it
without touching the plugin.
"""

import pathlib

MAX_TABLE_ROWS = 36
TABLE_PAGE_SIZE = 18
MAX_MATCH_ROWS = 32

TABLE_COLUMNS = [
    # key, x, width, align
    ("Rank", 106, 44, "right"),
    ("Team", 154, 430, "left"),
    ("Played", 626, 56, "center"),
    ("Won", 684, 50, "center"),
    ("Draw", 734, 50, "center"),
    ("Lost", 784, 50, "center"),
    ("Goals", 836, 96, "center"),
    ("GoalDiff", 934, 66, "center"),
    ("Points", 1002, 64, "center"),
]

MATCH_COLUMNS = [
    ("Kickoff", 1180, 120, "left"),
    ("Home", 1304, 250, "right"),
    ("Score", 1556, 76, "center"),
    ("Away", 1636, 210, "left"),
]

TABLE_TOP = 178
TABLE_ROW_HEIGHT = 24

MATCH_TOP = 222
MATCH_ROW_HEIGHT = 24


def label(description, x, y, width, height, font, color, align, text,
          control_id=0, visible=None):
    lines = [
        "    <control>",
        "      <description>%s</description>" % description,
        "      <type>label</type>",
        "      <id>%d</id>" % control_id,
        "      <posX>%d</posX>" % x,
        "      <posY>%d</posY>" % y,
        "      <width>%d</width>" % width,
        "      <height>%d</height>" % height,
        "      <font>%s</font>" % font,
        "      <textcolor>%s</textcolor>" % color,
        "      <align>%s</align>" % align,
        "      <label>%s</label>" % text,
    ]
    if visible:
        lines.append("      <visible>%s</visible>" % visible)
    lines.append("    </control>")
    return "\n".join(lines)


def image(description, control_id, x, y, width, height, texture, visible=None):
    lines = [
        "    <control>",
        "      <description>%s</description>" % description,
        "      <type>image</type>",
        "      <id>%d</id>" % control_id,
        "      <posX>%d</posX>" % x,
        "      <posY>%d</posY>" % y,
        "      <width>%d</width>" % width,
        "      <height>%d</height>" % height,
        "      <texture>%s</texture>" % texture,
    ]
    if visible:
        lines.append("      <visible>%s</visible>" % visible)
    lines.append("    </control>")
    return "\n".join(lines)


def button(description, control_id, x, y, width, height, texture, label_text):
    return "\n".join([
        "    <control>",
        "      <description>%s</description>" % description,
        "      <type>button</type>",
        "      <id>%d</id>" % control_id,
        "      <posX>%d</posX>" % x,
        "      <posY>%d</posY>" % y,
        "      <width>%d</width>" % width,
        "      <height>%d</height>" % height,
        "      <textureFocus>%s</textureFocus>" % texture,
        "      <textureNoFocus>%s</textureNoFocus>" % texture,
        "      <label>%s</label>" % label_text,
        "    </control>",
    ])


def build():
    controls = []

    controls.append(image("background", 0, 0, 0, 1920, 1080, "black.png"))
    controls.append(button("hidden focus anchor", 50, 0, 0, 1, 1, "black.png", "-"))
    controls.append(label("header", 80, 34, 620, 52, "font14", "ffffffff", "left",
                          "ScoreCenter", control_id=4))
    controls.append(label("league and season", 700, 44, 620, 40, "font12", "ffffffff",
                          "left", "#ScoreCenter.League  \u00b7  #ScoreCenter.Season"))
    controls.append(label("view and round", 80, 92, 900, 34, "font11", "b0ffffff",
                          "left", "#ScoreCenter.ViewName  #ScoreCenter.MatchDay", control_id=6))
    controls.append(label("status", 1240, 44, 600, 34, "font11", "ffffffff", "right",
                          "#ScoreCenter.Status"))
    controls.append(label("favorite", 1240, 80, 600, 28, "font10", "b0ffffff", "right",
                          "#ScoreCenter.Translation.Favorite: #ScoreCenter.FavoriteTeam",
                          visible="string.equals(#ScoreCenter.FavoriteSet,true)"))
    controls.append(label("last update", 1240, 108, 600, 24, "font10", "80ffffff", "right",
                          "#ScoreCenter.LastUpdate"))
    controls.append(label("goal alert", 80, 120, 1120, 26, "font11", "ffd24a", "left",
                          "#ScoreCenter.Goal.Text",
                          visible="string.equals(#ScoreCenter.Goal.Active,true)"))

    # Table header
    controls.append(label("table header", 154, 148, 430, 30, "font10", "80ffffff", "left",
                          "#ScoreCenter.Translation.Table"))
    header_centers = [
        ("Played", 626, 56, "center"),
        ("Won", 684, 50, "center"),
        ("Draw", 734, 50, "center"),
        ("Lost", 784, 50, "center"),
        ("Goals", 836, 96, "center"),
        ("Diff", 934, 66, "center"),
        ("Points", 1002, 64, "center"),
    ]
    for key, x, width, align in header_centers:
        controls.append(label("table column " + key, x, 148, width, 30, "font10", "80ffffff",
                              align, "#ScoreCenter.Translation.%s" % key))

    for index in range(1, TABLE_PAGE_SIZE + 1):
        prefix = "#ScoreCenter.Table.PageRow%d" % index
        y = TABLE_TOP + (index - 1) * TABLE_ROW_HEIGHT
        enabled = "string.equals(%s.Enabled,true)" % prefix
        controls.append(label("table row %d selected marker" % index, 80, y, 24,
                              TABLE_ROW_HEIGHT, "font10", "ffd24a", "left", "&#187;",
                              visible="string.equals(%s.IsSelected,true)" % prefix))
        for key, x, width, align in TABLE_COLUMNS:
            controls.append(label("table row %d %s" % (index, key), x, y, width,
                                  TABLE_ROW_HEIGHT, "font10", "ffffffff", align,
                                  "%s.%s" % (prefix, key), visible=enabled))
        controls.append(label("table row %d favorite marker" % index, 584, y, 32,
                              TABLE_ROW_HEIGHT, "font10", "ffd24a", "center", "&#9733;",
                              visible="string.equals(%s.IsFavorite,true)" % prefix))

    controls.append(label("table page", 154, TABLE_TOP + TABLE_PAGE_SIZE * TABLE_ROW_HEIGHT + 6,
                          430, 24, "font10", "80ffffff", "left",
                          "#ScoreCenter.Translation.Page  #ScoreCenter.Table.Page/#ScoreCenter.Table.Pages",
                          visible="string.equals(#ScoreCenter.Table.Available,true)"))

    controls.append(label("no table note", 154, TABLE_TOP, 900, 36, "font12", "80ffffff",
                          "left", "#ScoreCenter.Translation.NoTable",
                          visible="string.equals(#ScoreCenter.Table.Available,false)"))

    # Match list
    controls.append(label("round title", 1180, 148, 640, 32, "font12", "80ffffff", "left",
                          "#ScoreCenter.MatchDay"))
    for index in range(1, MAX_MATCH_ROWS + 1):
        prefix = "#ScoreCenter.Match.Row%d" % index
        y = MATCH_TOP + (index - 1) * MATCH_ROW_HEIGHT
        enabled = "string.equals(%s.Enabled,true)" % prefix
        for key, x, width, align in MATCH_COLUMNS:
            controls.append(label("match row %d %s" % (index, key), x, y, width,
                                  MATCH_ROW_HEIGHT, "font10", "ffffffff", align,
                                  "%s.%s" % (prefix, key), visible=enabled))

    controls.append(label("footer", 80, 1044, 1760, 32, "font10", "80ffffff", "left",
                          "#ScoreCenter.Translation.Footer", control_id=5))

    window = "\n".join([
        "<window>",
        "  <id>42000</id>",
        "  <defaultcontrol>50</defaultcontrol>",
        "  <allowoverlay>no</allowoverlay>",
        "  <controls>",
        "\n".join(controls),
        "  </controls>",
        "</window>",
        "",
    ])
    return window


def main():
    root = pathlib.Path(__file__).resolve().parent.parent
    target = root / "Skins" / "Generic" / "ScoreCenter.xml"
    target.parent.mkdir(parents=True, exist_ok=True)
    content = build()
    target.write_text(content, encoding="utf-8", newline="\n")
    print("wrote", target, len(content), "bytes",
          content.count("<control>"), "controls")


if __name__ == "__main__":
    main()
