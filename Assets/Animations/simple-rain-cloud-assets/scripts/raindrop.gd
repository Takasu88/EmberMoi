extends Node2D
# Here, dear reader, is where a single raindrop instance 
# falls straight down and then frees itself when it's time to die.

@export var raindrop_fall_speed: float = 820.0
# it gives the instance variance, so it gives the illusion of rain
@export var fall_speed_variance: float = 50.0 

@onready var rain_drop_timer: Timer = $RainDropTimer

var fall_speed: float


func _ready() -> void:
	fall_speed = raindrop_fall_speed + randf_range(-fall_speed_variance, fall_speed_variance)
	rain_drop_timer.timeout.connect(_on_rain_drop_timer_timeout)


func _process(delta: float) -> void:
	position.y += fall_speed * delta


func _on_rain_drop_timer_timeout() -> void:
	queue_free()
