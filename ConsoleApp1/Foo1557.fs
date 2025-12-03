namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1557 = Foo of Foo1556 | Bar

[<RequireQualifiedAccess>]
module Foo1557 =
    let foo: Foo1557 = Foo1557.Foo Foo1556.foo
