using System;
using System.Collections.Generic;
using Godot;
using Godot.Collections;
using Global;
using ProjectVilla.Cards;

public partial class Interactor : Node2D
{
	public static Interactor Instance { get; private set; }

	private Vector2 mousePos;
	private PhysicsDirectSpaceState2D space;
	private PhysicsPointQueryParameters2D query;
	private Array<Dictionary> results;
	private List<GodotObject> colliders = new();

	[Export]
	public int DraggablePriority = 4096;

	[Export]
	public int TroopPriority = 6;

	[Export]
	public int BuildingPriority = 4;

	[Export]
	public int HarvestablePriority = 2;
	
	[Export]
	public int TilePriority = 0;

	private IDraggable cDraggable;
	private IClickable cClickable;
	private CardView _draggedCard;
	private Vector2 _dragOffset;
	private Tile _dragHighlightedTile;

	public override void _Ready()
	{
		Instance = this;
		WorldManager.Reset();
	}

	public override void _ExitTree()
	{
		if (Instance == this)
		{
			Instance = null;
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		mousePos = GetGlobalMousePosition();
		space = GetViewport().World2D.DirectSpaceState;
		query = new PhysicsPointQueryParameters2D
		{
			CollideWithAreas = true,
			Position = mousePos
		};
		results = space.IntersectPoint(query);

		colliders = new();
		foreach (Dictionary result in results)
		{
			GodotObject obj = (GodotObject)result["collider"];

			if (obj is CanvasItem && GodotObject.IsInstanceValid(obj))
			{
				colliders.Add(obj);
			}
		}

		for (int i = 0; i < colliders.Count - 1;)
		{
			CanvasItem current = (CanvasItem)colliders[i];
			CanvasItem next = (CanvasItem)colliders[i + 1];

			if (next.ZIndex > current.ZIndex)
			{
				(colliders[i + 1], colliders[i]) = (colliders[i], colliders[i + 1]);
			}
			else
			{
				i++;
			}
		}
	}

	public override void _Process(double delta)
	{
		if(TurnManager.instance.currentPhase != "playerActionPhase") return;
		mousePos = GetGlobalMousePosition();

		if (cClickable != null && !IsAlive(cClickable))
		{
			cClickable = null;
		}

		if (cDraggable != null && !IsAlive(cDraggable))
		{
			cDraggable = null;
		}

		if (_draggedCard != null && !GodotObject.IsInstanceValid(_draggedCard))
		{
			_draggedCard = null;
		}

		if (_draggedCard != null)
		{
			UpdateCardDragHighlight();
			return;
		}

		cClickable?.Reset();
		cClickable = null;

		if (cClickable != null && cDraggable == null)
		{
			CheckTypeAndSetPrio(cClickable, 0);
		}

		if (colliders.Count == 0)
		{
			WorldManager.highlightedTile = null;
			return;
		}

		if (Input.IsActionJustPressed("Mouse1") && colliders[0] is IDraggable draggable)
		{
			cDraggable = draggable;
			SetCanvasPriority(draggable, draggable.GetGraphics(), DraggablePriority);
		}

		if (Input.IsActionPressed("Mouse1") && cDraggable != null)
		{
			cDraggable.Drag(mousePos);
		}

		if (Input.IsActionJustReleased("Mouse1") && cDraggable != null)
		{
			cDraggable.Release();
			CheckTypeAndSetPrio(cDraggable, 1);
			cDraggable = null;
		}

		if (colliders.Count >= 1 && colliders[0] is IClickable clickable && cDraggable == null)
		{
			cClickable = clickable;

			CheckTypeAndSetPrio(clickable, 1);
			
			clickable.Highlight();

			if (Input.IsActionJustPressed("Mouse2"))
			{
				clickable.OnClickEvent();
			}
		}
	}

	private void CheckTypeAndSetPrio(IClickable clickable, int i)
	{
		if(clickable is Troop)
		{
			SetCanvasPriority(clickable, clickable.GetGraphics(), TroopPriority + i);
			// Move this to
			
		} else if(clickable is Building)
		{
			SetCanvasPriority(clickable, clickable.GetGraphics(), BuildingPriority + i);
		
		} else if(clickable is Harvestable)
		{
			SetCanvasPriority(clickable, clickable.GetGraphics(), HarvestablePriority + i);
		}
		else if(clickable is Tile)
		{
			SetCanvasPriority(clickable, clickable.GetGraphics(), TilePriority + i);
		}
	}

	private void CheckTypeAndSetPrio(IDraggable clickable, int i)
	{
		if(clickable is Troop)
		{
			SetCanvasPriority(clickable, clickable.GetGraphics(), TroopPriority);
			// Move this to
			
		} else if(clickable is Building)
		{
			SetCanvasPriority(clickable, clickable.GetGraphics(), BuildingPriority);
		
		} else if(clickable is Harvestable)
		{
			SetCanvasPriority(clickable, clickable.GetGraphics(), HarvestablePriority);
		}
		else if(clickable is Tile)
		{
			SetCanvasPriority(clickable, clickable.GetGraphics(), TilePriority);
		}
	}

	public void BeginCardDrag(CardView view, Vector2 screenPosition)
	{
		if (view == null)
		{
			return;
		}

		_draggedCard = view;
		_dragOffset = screenPosition - view.GlobalPosition;
		view.BeginDrag();
	}

	public void MoveCardDrag(Vector2 screenPosition)
	{
		if (_draggedCard == null)
		{
			return;
		}

		_draggedCard.MoveDrag(screenPosition, _dragOffset);
	}

	public void EndCardDrag()
	{
		if (_draggedCard == null)
		{
			return;
		}

		CardView view = _draggedCard;
		_draggedCard = null;

		Vector2 dropPosition = GetGlobalMousePosition();
		ClearCardDragHighlight();
		view.EndDrag();
		view.Hand?.PlayCard(view, dropPosition);
	}

	public void CancelCardDrag()
	{
		if (_draggedCard == null)
		{
			return;
		}

		_draggedCard.EndDrag();
		_draggedCard = null;
		ClearCardDragHighlight();
	}

	private void UpdateCardDragHighlight()
	{
		Tile tile = WorldManager.GetTileAtWorldPosition(mousePos);

		if (tile == _dragHighlightedTile)
		{
			return;
		}

		_dragHighlightedTile?.Reset();
		_dragHighlightedTile = tile;

		if (tile != null)
		{
			tile.Highlight();
		}
		else
		{
			WorldManager.highlightedTile = null;
		}
	}

	private void ClearCardDragHighlight()
	{
		if (_dragHighlightedTile != null)
		{
			_dragHighlightedTile.Reset();
			_dragHighlightedTile = null;
		}

		WorldManager.highlightedTile = null;
	}

	private static bool IsAlive(object item)
	{
		return item is GodotObject obj && GodotObject.IsInstanceValid(obj);
	}

	private static void ResetCanvasPriority(object item, Sprite2D graphics)
	{
		if (item is CanvasItem canvas && GodotObject.IsInstanceValid(canvas))
		{
			canvas.ZIndex = 0;

			if (graphics != null && GodotObject.IsInstanceValid(graphics))
			{
				graphics.ZIndex = 0;
			}
		}
	}

	private static void SetCanvasPriority(object item, Sprite2D graphics, int priority)
	{
		if (item is CanvasItem canvas && GodotObject.IsInstanceValid(canvas))
		{
			canvas.ZIndex = priority;

			if (graphics != null && GodotObject.IsInstanceValid(graphics))
			{
				graphics.ZIndex = priority;
			}
		}
	}

	public static void SnapToMouse(Node2D someDraggable, Vector2 mousePos)
	{
		Node2D draggable = someDraggable.GetOwner<Node2D>() ?? someDraggable;
		draggable.Position = mousePos;
	}
}
