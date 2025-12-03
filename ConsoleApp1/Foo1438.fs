namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1438 = Foo of Foo1437 | Bar

[<RequireQualifiedAccess>]
module Foo1438 =
    let foo: Foo1438 = Foo1438.Foo Foo1437.foo
