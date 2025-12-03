namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5706 = Foo of Foo5705 | Bar

[<RequireQualifiedAccess>]
module Foo5706 =
    let foo: Foo5706 = Foo5706.Foo Foo5705.foo
