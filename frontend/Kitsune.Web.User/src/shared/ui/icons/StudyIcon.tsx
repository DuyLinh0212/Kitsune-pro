const paths = {
  review:'M4 9a8.5 8.5 0 1 1 0 6M4 4v5h5M12 7v5l3 2',
  cup:'M7 4h10v5a5 5 0 0 1-10 0zM7 6H3q0 7 5 7M17 6h4q0 7-5 7M12 14v5m-5 1h10',
  game:'M7 6h10q3 0 4 6l1 5q-1 5-6-1H8q-5 6-6 1l1-5q1-6 4-6zM6 11h4m-2-2v4m7-2h.1m2.5-2h.1',
  bell:'M5 15q1-1 1-6a6 6 0 0 1 12 0q0 5 1 6l2 2H3zM10 20q2 2 4 0',
  fire:'M12 2q1 6-3 9L6 7q-7 12 5 15-3-5 2-8 3 5 0 8Q28 18 12 2Z',
  audio:'M3 9h4l5-5v16l-5-5H3zM16 8q4 4 0 8m3-11q7 7 0 14',
  person:'M16 8a4 4 0 1 1-8 0 4 4 0 1 1 8 0M4 21a8 7 0 0 1 16 0',
  lock:'M5 10h14v11H5zM8 10V7a4 4 0 0 1 8 0v3m-4 4v3',
  eye:'M2 12q10-15 20 0-10 15-20 0ZM15 12a3 3 0 1 1-6 0 3 3 0 0 1 6 0',
  chart:'M4 4v16h16M8 15v-4m5 4V7m5 8V4',
  heart:'M12 21 4 13C-3 5 7 0 12 7c5-7 15-2 8 6z',
  close:'M6 6l12 12M6 18 18 6',
  folder:'M3 5h7l2 3h9v12H3z',
  check:'M4 12l5 5L20 6',
  pencil:'m4 16 12-12 4 4L8 20l-5 1zM13 7l4 4',
  down:'M5 9l7 7 7-7',
  exit:'M12 4H4v16h8m-3-8h12m-5-5 5 5-5 5',
  plus:'M4 12h16M12 4v16',
} as const;
export function StudyIcon({name, size=19}:{name:keyof typeof paths;size?:number}) {
  return <svg width={size} height={size} viewBox="0 0 24 24" aria-hidden="true" fill="none" stroke="currentColor" strokeWidth="1.8" strokeLinecap="round" strokeLinejoin="round"><path d={paths[name]}/></svg>;
}
