namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1577 = Foo of Foo1576 | Bar

[<RequireQualifiedAccess>]
module Foo1577 =
    let foo: Foo1577 = Foo1577.Foo Foo1576.foo
