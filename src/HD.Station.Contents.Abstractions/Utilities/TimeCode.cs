using System;
using System.Collections.Generic;
using System.Text;

namespace HD.Station.Contents
{
    public struct TimeCode : IComparable {
        public static TimeCode _tcZero = new TimeCode(0, 0, 0, 0);
        public static TimeCode _tcOne = new TimeCode(0, 0, 0, 1);
        public static TimeCode _tcSec = new TimeCode(0, 0, 1, 0);
        public static TimeCode _tcDay = new TimeCode(24, 0, 0, 0);
        public static TimeCode _tcScroll = new TimeCode(0, 0, 5, 0);

        public TimeCode(TimeCode tc) {
            _h = tc._h;
            _m = tc._m;
            _s = tc._s;
            _f = tc._f;
        }

        /// <summary>
        /// Convert tu frame -> TimeCode
        /// </summary>
        /// <param name="frame"></param>
        public void FromFrame(long frame) {
            byte myhour, myminute, mysecond, myframe;
            myhour = (byte)(frame / 90000);
            myminute = (byte)((frame - myhour * 90000) / 1500);
            mysecond = (byte)((frame - myhour * 90000 - myminute * 1500) / 25);
            myframe = (byte)((frame - myhour * 90000 - myminute * 1500 - mysecond * 25));
            _h = myhour;
            _m = myminute;
            _s = mysecond;
            _f = myframe;
        }

        /// <summary>
        /// Convert từ TimeSpan -> TimeCode
        /// </summary>
        /// <param name="time"></param>
        public void FromTimeSpan(TimeSpan time) {
            byte myhour, myminute, mysecond, myframe;
            myhour = (byte)(time.Hours + time.Days * 24);
            myminute = (byte)time.Minutes;
            mysecond = (byte)time.Seconds;
            myframe = (byte)(time.Milliseconds / 40);
            _h = myhour;
            _m = myminute;
            _s = mysecond;
            _f = myframe;
        }

        public void FromMiliSecond(long ms) {
            long myframe = (int)Math.Ceiling((double)ms / 40);
            FromFrame(myframe);
        }

        public TimeCode AddMillisecond(long ms) {
            TimeCode tcAdd = new TimeCode();
            tcAdd.FromMiliSecond(ms);
            return this + tcAdd;
        }

        /// <summary>
        /// Convert tu time code sang frame
        /// </summary>
        /// <returns></returns>
        public long ToLong() {
            return (_f + _s * 25 + _m * 1500 + _h * 90000);
        }

        public long ToMillisecond() {
            return (_f + _s * 25 + _m * 1500 + _h * 90000) * 40;
        }

        public TimeSpan ToTimeSpan() {
            return new TimeSpan(0, Hour, Minute, Second, Frame * 40);
        }

        public TimeCode(byte hour, byte minute, byte second, byte frame) {
            _h = hour;
            _m = minute;
            _s = second;
            _f = frame;
        }

        public TimeCode Celling() {
            if (Frame == 0) {
                return this;
            }
            else {
                TimeCode tc = new TimeCode();
                tc.FromFrame((_s + 1) * 25 + _m * 1500 + _h * 90000);
                return tc;
            }
        }

        public TimeCode Round() {
            TimeCode tc = new TimeCode(_h, _m, _s, 0);
            return tc;
        }

        public static bool operator ==(TimeCode tc1, TimeCode tc2) {
            if (tc1.Hour == tc2.Hour && tc1.Minute == tc2.Minute && tc1.Second == tc2.Second && tc1.Frame == tc2.Frame) {
                return (true);
            }
            else {
                return (false);
            }
        }

        public static bool operator !=(TimeCode tc1, TimeCode tc2) {
            return !(tc1 == tc2);
        }

        public static TimeCode operator -(TimeCode tc2, TimeCode tc1) {
            TimeCode tc = new TimeCode(0, 0, 0, 0);
            long t1, t2, t;
            t1 = tc1.Frame + tc1.Second * 25 + tc1.Minute * 1500 + tc1.Hour * 90000;
            t2 = tc2.Frame + tc2.Second * 25 + tc2.Minute * 1500 + tc2.Hour * 90000;
            if (t2 >= t1) {
                t = t2 - t1;
            }
            else {
                //t = 2160000-t1 + t2;
                t = 0;
            }

            tc.Hour = (byte)(t / 90000);
            tc.Minute = (byte)((t - tc.Hour * 90000) / 1500);
            tc.Second = (byte)((t - tc.Hour * 90000 - tc.Minute * 1500) / 25);
            tc.Frame = (byte)((t - tc.Hour * 90000 - tc.Minute * 1500 - tc.Second * 25));
            return tc;
        }

        public static TimeCode operator +(TimeCode tc1, TimeCode tc2) {
            TimeCode tc = new TimeCode(0, 0, 0, 0);
            long t1, t2, t;
            t1 = tc1.Frame + tc1.Second * 25 + tc1.Minute * 1500 + tc1.Hour * 90000;
            t2 = tc2.Frame + tc2.Second * 25 + tc2.Minute * 1500 + tc2.Hour * 90000;
            t = t1 + t2;

            tc.Hour = (byte)(t / 90000);
            tc.Minute = (byte)((t - (long)(tc.Hour * 90000)) / 1500);
            tc.Second = (byte)((t - (long)(tc.Hour * 90000) - (long)(tc.Minute * 1500)) / 25);
            tc.Frame = (byte)((t - tc.Hour * 90000 - tc.Minute * 1500 - tc.Second * 25));

            return (tc);
            //return new TimeCode((byte)(tc1.hour+tc2.h), 0, 0, 0);
        }
        public static bool operator >=(TimeCode tc1, TimeCode tc2) {
            return (tc1.ToLong() >= tc2.ToLong());
        }
        public static bool operator <=(TimeCode tc1, TimeCode tc2) {
            return (tc1.ToLong() <= tc2.ToLong());
        }
        public static bool operator >(TimeCode tc1, TimeCode tc2) {
            return (tc1.ToLong() > tc2.ToLong());
        }
        public static bool operator <(TimeCode tc1, TimeCode tc2) {
            return (tc1.ToLong() < tc2.ToLong());
        }

        public static explicit operator TimeCode(string str) {
            TimeCode tc = new TimeCode(0, 0, 0, 0);
            try {
                string[] arr = str.Split(new char[] { ':', '.' });
                tc.Hour = Convert.ToByte(arr[0]);
                tc.Minute = Convert.ToByte(arr[1]);
                tc.Second = Convert.ToByte(arr[2]);
                tc.Frame = Convert.ToByte(arr[3]);
                return tc;
            }
            catch {
                return tc;
            }
        }

        public static explicit operator TimeCode(TimeSpan time) {
            TimeCode tc = new TimeCode(0, 0, 0, 0);
            tc.FromTimeSpan(time);
            return tc;
        }

        public static explicit operator TimeCode(int frame) {
            TimeCode tc = new TimeCode(0, 0, 0, 0);
            tc.FromFrame(frame);
            return tc;
        }

        public static explicit operator TimeCode(long milisecond) {
            TimeCode tc = new TimeCode(0, 0, 0, 0);
            tc.FromMiliSecond(milisecond);
            return tc;
        }

        public static bool TryParse(string str, ref TimeCode tc) {
            // TimeCode tc = new TimeCode(0, 0, 0, 0);
            try {
                string[] arr = str.Split(new char[] { ':', '.' });
                tc.Hour = Convert.ToByte(arr[0]);
                tc.Minute = Convert.ToByte(arr[1]);
                tc.Second = Convert.ToByte(arr[2]);
                tc.Frame = Convert.ToByte(arr[3]);

                return true;
            }
            catch {
                return false;
            }
        }
        public void Set(TimeCode tc) {
            this = tc;

        }
        public byte Hour {
            get {
                return (_h);
            }
            set {
                _h = value;
            }
        }
        public byte Minute {
            get {
                return (_m);
            }
            set {
                _m = value;
            }
        }
        public byte Second {
            get {
                return (_s);
            }
            set {
                _s = value;
            }
        }
        public byte Frame {
            get {
                return (_f);
            }
            set {
                _f = value;
            }
        }
        public string ToHDString() {
            return string.Format("{0:00}:{1:00}:{2:00}.{3:00}", _h, _m, _s, _f);

        }
        public string ToClockString() {
            return string.Format("{0:00}:{1:00}:{2:00}", _h, _m, _s);
        }
        public override string ToString() {

            return (string.Format("{0}:{1}:{2}.{3}", _h, _m, _s, _f));
        }
        private byte _h;
        private byte _m;
        private byte _s;
        private byte _f;

        public int CompareTo(object obj) {
            if (obj == null || obj.GetType() != typeof(TimeCode)) {
                return 1;
            }

            TimeCode otherTimeCode = (TimeCode)obj;

            return this.ToLong().CompareTo(otherTimeCode.ToLong());
        }
    }
}
