namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1648 = Foo of Foo1647 | Bar

[<RequireQualifiedAccess>]
module Foo1648 =
    let foo: Foo1648 = Foo1648.Foo Foo1647.foo
