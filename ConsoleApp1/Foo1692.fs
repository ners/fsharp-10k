namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1692 = Foo of Foo1691 | Bar

[<RequireQualifiedAccess>]
module Foo1692 =
    let foo: Foo1692 = Foo1692.Foo Foo1691.foo
