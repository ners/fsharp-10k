namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4933 = Foo of Foo4932 | Bar

[<RequireQualifiedAccess>]
module Foo4933 =
    let foo: Foo4933 = Foo4933.Foo Foo4932.foo
