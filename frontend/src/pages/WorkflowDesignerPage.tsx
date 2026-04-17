import React, { useCallback, useEffect, useState } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import {
  ReactFlow,
  Background,
  Controls,
  MiniMap,
  addEdge,
  useNodesState,
  useEdgesState,
  type Connection,
  type Node,
  type Edge,
  BackgroundVariant,
} from '@xyflow/react';
import '@xyflow/react/dist/style.css';
import { workflowService, instanceService } from '../services/api';
import type { WorkflowDefinition } from '../types';

interface StepNode {
  stepId: string;
  type: string;
  name: string;
  description?: string;
  nextSteps: string[];
}

function stepsToFlow(stepsJson: string | null): { nodes: Node[]; edges: Edge[] } {
  if (!stepsJson) return { nodes: [], edges: [] };

  try {
    const parsed = JSON.parse(stepsJson);

    // Handle nodes/edges graph format
    if (parsed.nodes && parsed.edges) {
      const nodes: Node[] = parsed.nodes.map((n: { stepId?: string; key?: string; type?: string; name?: string; position?: { x: number; y: number } }, i: number) => ({
        id: n.stepId || n.key || `node-${i}`,
        type: 'default',
        position: n.position || { x: i * 200, y: 100 },
        data: { label: `${n.name || n.stepId || 'Step'}\n(${n.type || 'Task'})` },
        style: getNodeStyle(n.type),
      }));

      const edges: Edge[] = parsed.edges.map((e: { from: string; to: string }, i: number) => ({
        id: `e-${i}`,
        source: e.from,
        target: e.to,
        animated: true,
      }));

      return { nodes, edges };
    }

    // Handle flat array format
    if (Array.isArray(parsed)) {
      const steps: StepNode[] = parsed;
      const nodes: Node[] = steps.map((s, i) => ({
        id: s.stepId,
        type: 'default',
        position: { x: i * 220, y: 100 },
        data: { label: `${s.name}\n(${s.type})` },
        style: getNodeStyle(s.type),
      }));

      const edges: Edge[] = [];
      steps.forEach((s) => {
        s.nextSteps?.forEach((next, ei) => {
          edges.push({
            id: `e-${s.stepId}-${next}-${ei}`,
            source: s.stepId,
            target: next,
            animated: true,
          });
        });
      });

      return { nodes, edges };
    }
  } catch {
    // Invalid JSON
  }

  return { nodes: [], edges: [] };
}

function getNodeStyle(type?: string): React.CSSProperties {
  switch (type) {
    case 'Start': return { backgroundColor: '#e8f5e9', border: '2px solid #4caf50', borderRadius: '50%', width: 80, height: 80, display: 'flex', alignItems: 'center', justifyContent: 'center' };
    case 'End': return { backgroundColor: '#ffebee', border: '2px solid #f44336', borderRadius: '50%', width: 80, height: 80, display: 'flex', alignItems: 'center', justifyContent: 'center' };
    case 'HumanTask': return { backgroundColor: '#e3f2fd', border: '2px solid #2196f3', borderRadius: '8px', padding: '10px' };
    default: return { backgroundColor: '#fff3e0', border: '2px solid #ff9800', borderRadius: '8px', padding: '10px' };
  }
}

export const WorkflowDesignerPage: React.FC = () => {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const [workflow, setWorkflow] = useState<WorkflowDefinition | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [nodes, setNodes, onNodesChange] = useNodesState<Node>([]);
  const [edges, setEdges, onEdgesChange] = useEdgesState<Edge>([]);

  useEffect(() => {
    if (!id) {
      setLoading(false);
      return;
    }
    const load = async () => {
      try {
        const response = await workflowService.get(id);
        const wf = response.data;
        setWorkflow(wf);
        const { nodes: n, edges: e } = stepsToFlow(wf.stepsJson);
        setNodes(n);
        setEdges(e);
      } catch (err: unknown) {
        setError(err instanceof Error ? err.message : 'Failed to load workflow');
      } finally {
        setLoading(false);
      }
    };
    load();
  }, [id, setNodes, setEdges]);

  const onConnect = useCallback(
    (connection: Connection) => setEdges((eds) => addEdge({ ...connection, animated: true }, eds)),
    [setEdges]
  );

  const handleAddStep = () => {
    const stepId = `step_${Date.now()}`;
    const newNode: Node = {
      id: stepId,
      type: 'default',
      position: { x: Math.random() * 400 + 100, y: Math.random() * 300 + 50 },
      data: { label: 'New Task\n(HumanTask)' },
      style: getNodeStyle('HumanTask'),
    };
    setNodes((nds) => [...nds, newNode]);
  };

  const handleSave = async () => {
    if (!id || !workflow) return;
    const stepsJson = JSON.stringify({
      nodes: nodes.map((n) => ({
        stepId: n.id,
        type: 'HumanTask',
        name: String(n.data.label).split('\n')[0],
        position: n.position,
      })),
      edges: edges.map((e) => ({ from: e.source, to: e.target })),
    });

    try {
      await workflowService.update(id, { stepsJson });
      setError(null);
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Failed to save');
    }
  };

  const handlePublish = async () => {
    if (!id) return;
    try {
      await workflowService.publish(id);
      setWorkflow((prev) => prev ? { ...prev, status: 'Published' } : prev);
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Failed to publish');
    }
  };

  const handleStartInstance = async () => {
    if (!id) return;
    try {
      await instanceService.start(id);
      navigate('/instances');
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Failed to start instance');
    }
  };

  if (loading) return <div style={{ padding: '20px' }}>Loading workflow...</div>;

  return (
    <div style={styles.container}>
      <div style={styles.toolbar}>
        <button onClick={() => navigate('/workflows')} style={styles.backBtn}>
          &larr; Back
        </button>
        <h2 style={styles.title}>{workflow?.name || 'New Workflow'}</h2>
        {workflow?.status === 'Draft' && (
          <>
            <button onClick={handleAddStep} style={styles.btn}>+ Add Step</button>
            <button onClick={handleSave} style={{ ...styles.btn, backgroundColor: '#1976d2' }}>Save</button>
            <button onClick={handlePublish} style={{ ...styles.btn, backgroundColor: '#4caf50' }}>Publish</button>
          </>
        )}
        {workflow?.status === 'Published' && (
          <button onClick={handleStartInstance} style={{ ...styles.btn, backgroundColor: '#9c27b0' }}>
            Start Instance
          </button>
        )}
        <span style={{
          ...styles.badge,
          backgroundColor: workflow?.status === 'Published' ? '#4caf50' :
            workflow?.status === 'Draft' ? '#ff9800' : '#9e9e9e',
        }}>
          {workflow?.status}
        </span>
      </div>

      {error && <div style={styles.error}>{error}</div>}

      <div style={styles.canvas}>
        <ReactFlow
          nodes={nodes}
          edges={edges}
          onNodesChange={onNodesChange}
          onEdgesChange={onEdgesChange}
          onConnect={onConnect}
          fitView
          snapToGrid
        >
          <Background variant={BackgroundVariant.Dots} gap={16} />
          <Controls />
          <MiniMap />
        </ReactFlow>
      </div>
    </div>
  );
};

const styles: Record<string, React.CSSProperties> = {
  container: { display: 'flex', flexDirection: 'column', height: 'calc(100vh - 60px)' },
  toolbar: { display: 'flex', alignItems: 'center', gap: '8px', padding: '12px 20px', borderBottom: '1px solid #e0e0e0', backgroundColor: '#fafafa' },
  title: { margin: 0, fontSize: '18px', flex: 1 },
  backBtn: { background: 'none', border: 'none', color: '#1976d2', cursor: 'pointer', fontSize: '14px' },
  btn: { padding: '6px 14px', backgroundColor: '#ff9800', color: 'white', border: 'none', borderRadius: '4px', cursor: 'pointer', fontSize: '13px', fontWeight: 600 },
  badge: { padding: '3px 10px', borderRadius: '10px', color: 'white', fontSize: '11px', fontWeight: 600 },
  error: { color: '#d32f2f', backgroundColor: '#fdecea', padding: '8px 20px', fontSize: '13px' },
  canvas: { flex: 1 },
};
