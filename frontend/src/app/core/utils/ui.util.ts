import { Difficulty } from '../models';

/** CSS badge class for a difficulty level. */
export function difficultyClass(difficulty: Difficulty | string): string {
  switch ((difficulty || '').toLowerCase()) {
    case 'beginner': return 'badge-beginner';
    case 'intermediate': return 'badge-intermediate';
    case 'advanced': return 'badge-advanced';
    default: return 'badge-beginner';
  }
}

const GRADIENTS = [
  'linear-gradient(135deg,#6366f1,#8b5cf6)',
  'linear-gradient(135deg,#ec4899,#f43f5e)',
  'linear-gradient(135deg,#06b6d4,#3b82f6)',
  'linear-gradient(135deg,#10b981,#22d3ee)',
  'linear-gradient(135deg,#f59e0b,#ec4899)',
  'linear-gradient(135deg,#8b5cf6,#06b6d4)',
];

/** Deterministic gradient from any string seed (used for avatars). */
export function gradientFor(seed: string): string {
  let hash = 0;
  for (let i = 0; i < seed.length; i++) hash = (hash * 31 + seed.charCodeAt(i)) & 0xffffffff;
  return GRADIENTS[Math.abs(hash) % GRADIENTS.length];
}
