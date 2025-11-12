using System.ComponentModel.Design;

namespace OOParserBeispiel
{
    /// <summary>
    /// Represents a simple double digit parser.
    /// Accept doubles and signed integers etc. lets see...
    /// 
    /// We want to parse stings in the form:
    /// "123.345"
    /// Additionally we want have a sign before e.g.
    /// "+123.345"
    /// OR a minus...
    /// "-123.234"
    /// 
    /// But we also can accept (un)signed integers (without a dot)
    /// We steer that by parser options (see class attributs)
    /// Default: DoubleParsing -> true.
    /// </summary>
    public class SimpleDoubleParser
    {
        /// <summary>
        /// Default constructor.
        /// </summary>
        public SimpleDoubleParser()
        {
        }

        /// <summary>
        /// Parse an input string related to the parsers options
        /// (e.g. AllowDouble, AllowNegative, ...)
        /// </summary>
        /// <param name="input">Your inputstring to parse</param>
        /// <returns>true, if parse was ok, false if there was an error (not accepted)</returns>
        public bool Accept(string input)
        {
            var result = false;
            var allowDouble = this.AllowDouble;
            var allowNegative = this.AllowNegative;

            // FSM - Finite Statusmaschine
            var state = 0;
            var endState = 3 ;
            var error = false;

            for (int i = 0; i < input.Length; i++)
            {
                var c = input[i];
                var isDigit = (c >= '0' && c <= '9');

                switch (state)
                {
                    //-----------------------------------
                    case 0:
                    {
                        
                        // switch input sign
                        if (isDigit)
                        {
                            state = 3;
                        }
                        else
                        {
                            switch (c)
                            {
                                case '+': state = 1; break;
                                case '-': state = 2; break;
                                default: error = true; break;
                            }
                        }
                        break;
                    }
                    //-----------------------------------
                    case 1:
                    {
                        if (isDigit) state = 3; else error = true;
                        break;
                    }
                    //-----------------------------------
                    case 2:
                    {
                        if (isDigit) state = 3; else error = true;
                        break;
                    }
                    //-----------------------------------
                    case 3:
                    {
                        if (isDigit)
                        {
                            state = 3;
                        }
                        else
                        {
                            switch (c)
                            {
                                case '.': state = 4; break;
                                default: error = true; break;
                            }
                        }
                        break;
                    }
                    //-----------------------------------
                    case 4:
                    {
                        if (isDigit) state = 3; else error = true;
                        break;
                    }

                    //-----------------------------------
                    default:
                    {
                        error = true;
                        break;
                    }
                }

                // FSM principles.
                // accept if state is endstate (reached)
                // AND (dont forget) there is no error noted :)
                result = (state == endState);
                result &= !error;

                // we speed up on not result (not accepted)
                // due this happens on error or misleading states etc,
                // and then I think we can stop parsing the follow ups.
                if (!result) break;
            }

            return result;
        }

        /// <summary>
        /// If set to true, parser parses doubles, default is true
        /// </summary>
        public bool AllowDouble { get; set; } = true;

        /// <summary>
        /// Allow negative numbers yes or no, default is true.
        /// </summary>
        public bool AllowNegative { get; set; } = true;
    }
}