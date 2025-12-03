namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1691 = Foo of Foo1690 | Bar

[<RequireQualifiedAccess>]
module Foo1691 =
    let foo: Foo1691 = Foo1691.Foo Foo1690.foo
