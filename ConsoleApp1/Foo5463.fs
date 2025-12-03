namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5463 = Foo of Foo5462 | Bar

[<RequireQualifiedAccess>]
module Foo5463 =
    let foo: Foo5463 = Foo5463.Foo Foo5462.foo
