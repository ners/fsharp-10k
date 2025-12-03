namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1474 = Foo of Foo1473 | Bar

[<RequireQualifiedAccess>]
module Foo1474 =
    let foo: Foo1474 = Foo1474.Foo Foo1473.foo
