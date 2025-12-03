namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1558 = Foo of Foo1557 | Bar

[<RequireQualifiedAccess>]
module Foo1558 =
    let foo: Foo1558 = Foo1558.Foo Foo1557.foo
