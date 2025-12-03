namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1475 = Foo of Foo1474 | Bar

[<RequireQualifiedAccess>]
module Foo1475 =
    let foo: Foo1475 = Foo1475.Foo Foo1474.foo
