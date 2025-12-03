namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5890 = Foo of Foo5889 | Bar

[<RequireQualifiedAccess>]
module Foo5890 =
    let foo: Foo5890 = Foo5890.Foo Foo5889.foo
