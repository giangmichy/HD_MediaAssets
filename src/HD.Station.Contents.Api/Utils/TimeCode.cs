using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HD.Station.Contents.Api.Utils
{
    public struct TimeCode {
        public static int Framerate_Numerator = 25;
        public static int Framerate_Demoniator = 1;

        public TimeCode(TimeCode tc) {
            h = tc.h;
            m = tc.m;
            s = tc.s;
            f = tc.f;
        }

        /// <summary>
        /// Convert tu frame -> TimeCode
        /// </summary>
        /// <param name="frame"></param>
        public void FromLong(long frame) {
            byte myhour, myminute, mysecond, myframe;
            myhour = (byte)(frame / 90000);
            myminute = (byte)((frame - myhour * 90000) / 1500);
            mysecond = (byte)((frame - myhour * 90000 - myminute * 1500) / 25);
            myframe = (byte)((frame - myhour * 90000 - myminute * 1500 - mysecond * 25));
            h = myhour;
            m = myminute;
            s = mysecond;
            f = myframe;
        }
        /// <summary>
        /// Convert tu time code sang frame
        /// </summary>
        /// <returns></returns>
        public long ToLong() {
            return (f + s * 25 + m * 1500 + h * 90000);
        }

        public TimeCode(byte hour, byte minute, byte second, byte frame) {
            h = hour;
            m = minute;
            s = second;
            f = frame;
        }

        public static bool operator ==(TimeCode tc1, TimeCode tc2) {
            if (tc1.Hour == tc2.Hour && tc1.Minute == tc2.Minute && tc1.Second == tc2.Second && tc1.Frame == tc2.Frame)
                return (true);
            else
                return (false);
        }
        public static bool operator !=(TimeCode tc1, TimeCode tc2) {
            return !(tc1 == tc2);
        }
        public static TimeCode operator -(TimeCode tc2, TimeCode tc1) {
            TimeCode tc = new TimeCode(0, 0, 0, 0);
            long t1, t2, t;
            t1 = tc1.Frame + tc1.Second * 25 + tc1.Minute * 1500 + tc1.Hour * 90000;
            t2 = tc2.Frame + tc2.Second * 25 + tc2.Minute * 1500 + tc2.Hour * 90000;
            if (t2 >= t1)
                t = t2 - t1;
            else
                //t = 2160000-t1 + t2;
                t = 0;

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
            if (str == null || str.Length == 0)
                return tc;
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
        public TimeCode Clone() {
            TimeCode tc = new TimeCode();
            tc.Hour = this.Hour;
            tc.Minute = this.Minute;
            tc.Second = this.Second;
            tc.Frame = this.Frame;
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
        public byte Hour {
            get {
                return (h);
            }
            set {
                h = value;
            }
        }
        public byte Minute {
            get {
                return (m);
            }
            set {
                m = value;
            }
        }
        public byte Second {
            get {
                return (s);
            }
            set {
                s = value;
            }
        }
        public byte Frame {
            get {
                return (f);
            }
            set {
                f = value;
            }
        }
        public string ToHDString() {
            return string.Format("{0:00}:{1:00}:{2:00}.{3:00}", h, m, s, f);

        }
        public string ToClockString() {
            return string.Format("{0:00}:{1:00}:{2:00}", h, m, s);
        }
        public override string ToString() {

            return (String.Format("{0:00}:{1:00}:{2:00}.{3:00}", h, m, s, f));
        }
        private byte h;
        private byte m;
        private byte s;
        private byte f;

    }
}
