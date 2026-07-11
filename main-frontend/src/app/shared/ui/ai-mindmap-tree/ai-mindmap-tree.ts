import { Component, input, computed, signal } from '@angular/core';
import { MindMapNode } from '../../../core/models/lecture';

interface LayoutNode {
  path: string;
  name: string;
  x: number;
  y: number;
  depth: number;
  width: number;
  hasChildren: boolean;
}

interface Connection {
  x1: number; y1: number; x2: number; y2: number;
}

const LEVEL_SPACING = 170;
const NODE_HEIGHT = 32;
const PADDING = 60;

@Component({
  selector: 'app-ai-mindmap-tree',
  imports: [],
  templateUrl: './ai-mindmap-tree.html',
  styleUrl: './ai-mindmap-tree.css',
})
export class AiMindMapTree {
  readonly node = input.required<MindMapNode>();

  expanded = signal<Set<string>>(new Set(['0']));

  scale = signal(1);
  panX = signal(0);
  panY = signal(0);
  isDragging = false;
  dragStartX = 0;
  dragStartY = 0;
  panStartX = 0;
  panStartY = 0;

  zoomTransform = computed(() =>
    `translate(${this.panX()} ${this.panY()}) scale(${this.scale()})`
  );

  toggleNode(path: string): void {
    this.expanded.update(set => {
      const next = new Set(set);
      if (next.has(path)) next.delete(path);
      else next.add(path);
      return next;
    });
  }

  isExpanded(path: string): boolean {
    return this.expanded().has(path);
  }

  onWheel(event: WheelEvent): void {
    event.preventDefault();
    const svg = event.currentTarget as SVGSVGElement;
    const rect = svg.getBoundingClientRect();
    const mx = event.clientX - rect.left;
    const my = event.clientY - rect.top;
    const vb = svg.viewBox.baseVal;
    const vw = vb.width;
    const vh = vb.height;
    const svgW = rect.width;
    const svgH = rect.height;
    const svgX = (mx / svgW) * vw + vb.x;
    const svgY = (my / svgH) * vh + vb.y;

    const delta = -event.deltaY * 0.001;
    const newScale = Math.max(0.2, Math.min(3, this.scale() * (1 + delta)));

    this.panX.set(svgX - (svgX - this.panX()) * newScale / this.scale());
    this.panY.set(svgY - (svgY - this.panY()) * newScale / this.scale());
    this.scale.set(newScale);
  }

  onMouseDown(event: MouseEvent): void {
    this.isDragging = true;
    this.dragStartX = event.clientX;
    this.dragStartY = event.clientY;
    this.panStartX = this.panX();
    this.panStartY = this.panY();
    (event.currentTarget as SVGSVGElement).style.cursor = 'grabbing';
  }

  onMouseMove(event: MouseEvent): void {
    if (!this.isDragging) return;
    this.panX.set(this.panStartX + (event.clientX - this.dragStartX) * (1 / this.scale()));
    this.panY.set(this.panStartY + (event.clientY - this.dragStartY) * (1 / this.scale()));
  }

  onMouseUp(event: MouseEvent): void {
    this.isDragging = false;
    (event.currentTarget as SVGSVGElement).style.cursor = 'grab';
  }

  onMouseLeave(event: MouseEvent): void {
    this.isDragging = false;
    ((event.currentTarget as unknown) as SVGSVGElement).style.cursor = 'grab';
  }

  resetView(): void {
    this.scale.set(1);
    this.panX.set(0);
    this.panY.set(0);
  }

  zoomIn(): void {
    const newScale = Math.min(3, this.scale() * 1.3);
    this.panX.set(this.panX() - (newScale / this.scale() - 1) * this.panX());
    this.panY.set(this.panY() - (newScale / this.scale() - 1) * this.panY());
    this.scale.set(newScale);
  }

  zoomOut(): void {
    const newScale = Math.max(0.2, this.scale() / 1.3);
    this.panX.set(this.panX() - (newScale / this.scale() - 1) * this.panX());
    this.panY.set(this.panY() - (newScale / this.scale() - 1) * this.panY());
    this.scale.set(newScale);
  }

  private leafCount(n: MindMapNode): number {
    if (!n.children?.length) return 1;
    let total = 0;
    for (const c of n.children) total += this.leafCount(c);
    return total;
  }

  private pillWidth(name: string): number {
    const w = name.length * 8 + 32 + 20;
    return Math.max(64, Math.min(400, w));
  }

  private layout(
    n: MindMapNode,
    startAngle: number,
    endAngle: number,
    depth: number,
    prefix: string,
    expanded: Set<string>,
  ): { nodes: LayoutNode[]; connections: Connection[] } {
    const angle = (startAngle + endAngle) / 2;
    const radius = depth * LEVEL_SPACING;
    const rad = angle - Math.PI / 2;
    const x = Math.round(radius * Math.cos(rad));
    const y = Math.round(radius * Math.sin(rad));
    const path = prefix || '0';

    const nodes: LayoutNode[] = [{
      path,
      name: n.name,
      x, y, depth,
      width: this.pillWidth(n.name),
      hasChildren: !!n.children?.length,
    }];
    const connections: Connection[] = [];

    if (n.children?.length && expanded.has(path)) {
      const totalLeaves = this.leafCount(n);
      let currentAngle = startAngle;

      let idx = 0;
      for (const child of n.children) {
        const childLeaves = this.leafCount(child);
        const sliceWidth = (endAngle - startAngle) * childLeaves / totalLeaves;
        const childEndAngle = currentAngle + sliceWidth;
        const childAngle = (currentAngle + childEndAngle) / 2;
        const childRadius = (depth + 1) * LEVEL_SPACING;
        const childRad = childAngle - Math.PI / 2;
        const cx = Math.round(childRadius * Math.cos(childRad));
        const cy = Math.round(childRadius * Math.sin(childRad));

        connections.push({ x1: x, y1: y, x2: cx, y2: cy });

        const sub = this.layout(child, currentAngle, childEndAngle, depth + 1, `${path}/${idx}`, expanded);
        idx++;
        nodes.push(...sub.nodes);
        connections.push(...sub.connections);
        currentAngle = childEndAngle;
      }
    }

    return { nodes, connections };
  }

  readonly tree = computed(() => {
    const root = this.node();
    if (!root) return { nodes: [], connections: [], viewBox: '0 0 0 0' };

    const expanded = this.expanded();
    const { nodes, connections } = this.layout(root, 0, 2 * Math.PI, 0, '0', expanded);

    if (nodes.length === 0) return { nodes: [], connections: [], viewBox: '0 0 0 0' };

    let minX = Infinity, minY = Infinity, maxX = -Infinity, maxY = -Infinity;
    for (const n of nodes) {
      const halfW = n.width / 2;
      if (n.x - halfW < minX) minX = n.x - halfW;
      if (n.y - NODE_HEIGHT / 2 < minY) minY = n.y - NODE_HEIGHT / 2;
      if (n.x + halfW > maxX) maxX = n.x + halfW;
      if (n.y + NODE_HEIGHT / 2 > maxY) maxY = n.y + NODE_HEIGHT / 2;
    }

    const w = maxX - minX + PADDING * 2;
    const h = maxY - minY + PADDING * 2;
    const vb = `${minX - PADDING} ${minY - PADDING} ${w} ${h}`;

    return { nodes, connections, viewBox: vb };
  });
}
