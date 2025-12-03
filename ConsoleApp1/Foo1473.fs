namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1473 = Foo of Foo1472 | Bar

[<RequireQualifiedAccess>]
module Foo1473 =
    let foo: Foo1473 = Foo1473.Foo Foo1472.foo
