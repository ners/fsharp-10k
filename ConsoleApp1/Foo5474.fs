namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5474 = Foo of Foo5473 | Bar

[<RequireQualifiedAccess>]
module Foo5474 =
    let foo: Foo5474 = Foo5474.Foo Foo5473.foo
