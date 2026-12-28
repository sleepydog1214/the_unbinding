extends SceneTree
# Input-only playthrough: Sunken Library -> Twilight Bazaar. Reads state, never writes it.
var choice := int(OS.get_environment("PLAY_CHOICE")) if OS.has_environment("PLAY_CHOICE") else 1
var hint := OS.get_environment("PLAY_HINT") == "1"
var start_ch3 := OS.get_environment("PLAY_START") == "3"
var shots := OS.get_environment("PLAY_SHOTS")
var failed := false
const CH2 := "res://scenes/chapter_02/sunken_library_greybox.tscn"
const CH3 := "res://scenes/chapter_03/twilight_bazaar_greybox.tscn"

func _initialize() -> void:
	run.call_deferred()

func fail(msg: String) -> void:
	if failed: return
	failed = true
	var p = cap()
	print("PLAY FAIL: %s | captain=%s locked=%s" % [msg, p.global_position if p else "none", p.StoryLocked if p else "?"])
	quit(1)

func cap(): return get_first_node_in_group("player")
func lvl(n: String): return current_scene.find_child(n, true, false)

func frames(n: int) -> void:
	for i in n: await physics_frame

func key(code: int, down: bool) -> void:
	var e := InputEventKey.new()
	e.physical_keycode = code
	e.keycode = code
	e.pressed = down
	Input.parse_input_event(e)

func tap(code: int) -> void:
	key(code, true)
	await frames(4)
	key(code, false)
	await frames(4)

func release_all() -> void:
	for k in [KEY_W, KEY_A, KEY_S, KEY_D]: key(k, false)

func walk(x: float, z: float) -> void:
	if failed: return
	var best := INF
	var stuck := 0
	var down := {KEY_W: false, KEY_A: false, KEY_S: false, KEY_D: false}
	while true:
		var p = cap()
		var d: Vector3 = Vector3(x, 0, z) - p.global_position
		d.y = 0
		var l: Vector3 = p.global_transform.basis.inverse() * d
		if d.length() < 0.35: break
		var want := {KEY_W: l.z < -0.2, KEY_S: l.z > 0.2, KEY_A: l.x < -0.2, KEY_D: l.x > 0.2}
		for k in want:
			if want[k] != down[k]:
				key(k, want[k]); down[k] = want[k]
		if d.length() < best - 0.02:
			best = d.length(); stuck = 0
		else:
			stuck += 1
			if stuck > 240:
				release_all()
				fail("stuck walking to (%.1f, %.1f)" % [x, z]); return
		await physics_frame
	release_all()
	await frames(6)
	print("PLAY at (%.1f, %.1f) y=%.2f" % [cap().global_position.x, cap().global_position.z, cap().global_position.y])

func use(n: String) -> void:
	if failed: return
	var node = lvl(n)
	if node == null: fail("no node " + n); return
	if not node.CanUse: fail(n + " cannot be used"); return
	var near = cap().NearbyInteractable
	if near != node: fail("E would hit %s, not %s" % [near.name if near else "nothing", n]); return
	await tap(KEY_E)
	print("PLAY used ", n)

func talk(pick: int) -> void:
	# Read lines with Space; answer the wheel with a number key when it appears.
	if failed: return
	var guard := 0
	while cap().StoryLocked:
		if pick >= 0 and wheel_up():
			await tap(KEY_1 + pick); pick = -1
		else:
			await tap(KEY_SPACE)
		await frames(30)
		guard += 1
		if guard > 40: fail("dialogue never released the captain"); return
	print("PLAY dialogue done after %d presses" % guard)

func wheel_up() -> bool:
	for b in root.find_children("*", "Button", true, false):
		if b.is_visible_in_tree(): return true
	return false

func dial(n: String) -> void:
	if failed: return
	var guard := 0
	while not lvl(n).Aligned:
		await use(n)
		if failed: return
		await frames(35)
		guard += 1
		if guard > 4: fail(n + " never aligned"); return
	print("PLAY aligned ", n)

func shot(n: String) -> void:
	if shots == "" or failed: return
	await process_frame
	await RenderingServer.frame_post_draw
	root.get_texture().get_image().save_png("%s/%s.png" % [shots, n])

func companions(names: Array) -> void:
	if failed: return
	await frames(180)
	for g in names:
		var c = get_first_node_in_group(g[0])
		if c == null or c.CompanionName != g[1] or not c.visible or not c.FollowEnabled:
			fail("%s is not following" % g[1]); return
		var dist: float = c.global_position.distance_to(cap().global_position)
		print("PLAY companion %s at %.2f m" % [g[1], dist])
		if dist > 5.0: fail("%s was left behind (%.1f m)" % [g[1], dist]); return

func visit(chapter: int) -> void:
	var ch3 := chapter == 3
	await frames(30)
	await shot("ch%d-0-opening" % chapter)
	await tap(KEY_SPACE)
	await frames(30)
	if cap().StoryLocked: fail("opening did not skip"); return
	await shot("ch%d-1-dock" % chapter)
	await walk(0, -17)
	await walk(-1.6, -18.4)
	await use("LorePlaqueStalls" if ch3 else "LorePlaqueStacks")
	await walk(1.6, -22.6)
	await use("LorePlaqueWatch" if ch3 else "LorePlaqueBeacon")
	await walk(0, -30.6)
	await shot("ch%d-2-meet" % chapter)
	await use("MeetVesper" if ch3 else "MeetOrin")
	await talk(choice)
	await walk(-1.6, -31.5)
	await walk(-1.6, -35.4)
	if ch3:
		await walk(-1.2, -39.2)
		await shot("ch3-3-ruffians")
		await use("VesperFlourish")
		await frames(90)
		await shot("ch3-4-after-flourish")
	await walk(-1.6, -42.6)
	if failed: return
	var t := "BazaarShutter" if ch3 else "ArchiveLens"
	if hint:
		await walk(6.4, -47.2)
		await use("OrinHintLectern")
		await use("OrinHintLectern")
	await walk(-4.6, -42.9)
	await dial(t + "A")
	await walk(4.6, -42.9)
	await dial(t + "B")
	await walk(1.6, -46.0)
	await walk(0, -50.6)
	await dial(t + "C")
	if failed: return
	var w := 0
	while not cap().StoryLocked:
		await physics_frame
		w += 1
		if w > 300: fail("join dialogue never started"); return
	await talk(-1)
	await shot("ch%d-5-joined" % chapter)
	var crew := [["companion", "Bramble"], ["companion_orin", "Orin"]]
	if ch3: crew.append(["companion_vesper", "Vesper"])
	await companions(crew)

func run() -> void:
	change_scene_to_file(CH3 if start_ch3 else CH2)
	await frames(10)
	if not start_ch3:
		await visit(2)
		if failed: return
		await walk(1.6, -52.6)
		await use("TwilightHeading")
		await frames(20)
		await use("TwilightHeading")
		if failed: return
		var w := 0
		while current_scene == null or current_scene.scene_file_path != CH3:
			await physics_frame
			w += 1
			if w > 600: fail("heading lock never reached the Bazaar"); return
		print("PLAY crossed into the Twilight Bazaar")
		await frames(10)
	await visit(3)
	if failed: return
	await walk(1.6, -52.6)
	await use("GlassGardenHeading")
	await walk(1.6, -44.0)
	await walk(-1.6, -42.0)
	await walk(-1.6, -31.0)
	await walk(0, -10)
	await companions([["companion", "Bramble"], ["companion_orin", "Orin"], ["companion_vesper", "Vesper"]])
	if failed: return
	print("PLAY PASS choice=%d hint=%s" % [choice, hint])
	quit(0)
