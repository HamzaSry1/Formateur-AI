import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Category } from '../../../core/models';

@Component({
  selector: 'app-category-card',
  imports: [RouterLink],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <a class="card surface-card" [routerLink]="['/categories', category().id]"
       [style.--accent]="category().colorHex">
      <div class="glow"></div>
      <div class="ic"><span class="material-icons-round">{{ category().icon }}</span></div>
      <h3>{{ category().name }}</h3>
      <p class="muted">{{ category().description }}</p>
      <div class="foot">
        <span class="count">{{ category().formationCount }} formations</span>
        <span class="arrow material-icons-round">arrow_forward</span>
      </div>
    </a>
  `,
  styles: [`
    .card {
      position: relative;
      display: flex;
      flex-direction: column;
      gap: 10px;
      padding: 24px;
      overflow: hidden;
      transition: transform 0.35s var(--ease-out), box-shadow 0.35s var(--ease-out);
    }
    .card:hover { transform: translateY(-6px); box-shadow: var(--shadow-lg); }
    .card:hover .arrow { transform: translateX(4px); }
    .card:hover .glow { opacity: 1; }
    .glow {
      position: absolute; inset: 0;
      background: radial-gradient(140px 140px at 85% -10%, color-mix(in srgb, var(--accent) 40%, transparent), transparent 70%);
      opacity: 0.6; transition: opacity 0.35s var(--ease-out);
      pointer-events: none;
    }
    .ic {
      width: 56px; height: 56px; border-radius: 16px;
      display: grid; place-items: center; color: #fff;
      background: linear-gradient(135deg, var(--accent), color-mix(in srgb, var(--accent) 55%, #000 15%));
      box-shadow: 0 8px 20px color-mix(in srgb, var(--accent) 40%, transparent);
    }
    .ic .material-icons-round { font-size: 28px; }
    h3 { font-size: 1.25rem; }
    p {
      font-size: 0.9rem; line-height: 1.5; margin: 0;
      display: -webkit-box; -webkit-line-clamp: 2; line-clamp: 2;
      -webkit-box-orient: vertical; overflow: hidden;
    }
    .foot {
      margin-top: auto; padding-top: 12px;
      display: flex; align-items: center; justify-content: space-between;
    }
    .count { font-weight: 600; font-size: 0.85rem; color: var(--accent); }
    .arrow { color: var(--accent); transition: transform 0.3s var(--ease-out); }
  `],
})
export class CategoryCardComponent {
  readonly category = input.required<Category>();
}
