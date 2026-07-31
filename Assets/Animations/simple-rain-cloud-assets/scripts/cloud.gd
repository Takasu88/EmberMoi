extends Node2D
# Spawns raindrops at a regular interval to simulate rainfall,
# play with the values to see how you want it.

# Use any TSCN you want, make it rain goats..
@export var rain_drop_scene: PackedScene
@export var drops_per_burst: int = 5 

# this determines the width of the raindrops from each other, 
# 390.50 is what I've found to be nice, but play around with it
@export var spawn_width: float = 390.50

@onready var rain_fall_timer: Timer = $RainFallTimer


func _ready() -> void:
	# screen sizing
	if spawn_width <= 0.0:
		spawn_width = get_viewport_rect().size.x
	rain_fall_timer.timeout.connect(_on_rain_fall_timer_timeout)


func _on_rain_fall_timer_timeout() -> void:
	for i in drops_per_burst:
		_spawn_raindrop()


func _spawn_raindrop() -> void:
	var raindrop: Node2D = rain_drop_scene.instantiate()
	raindrop.position = Vector2(randf_range(0.0, spawn_width), 0.0)
	add_child(raindrop)
