import React from "react";

import './wave.css'

const Wave = ({isMirror = false, height = 65}) =>
{
    let wave = "wave";
    if(isMirror)
    {
        wave = "waveMirror";
    }

    return (
        <svg className={wave} height={height} xmlns="http://www.w3.org/2000/svg" xmlnsXlink="http://www.w3.org/1999/xlink" x="0px"
             y="0px" viewBox="0 0 1400 100" preserveAspectRatio="none">
            <path d="M0,60 C280,-15 580,5 760,55 C940,105 1180,85 1400,35 V100 H0 Z" />
        </svg>
    )
}

export default Wave;