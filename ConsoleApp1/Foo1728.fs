namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1728 = Foo of Foo1727 | Bar

[<RequireQualifiedAccess>]
module Foo1728 =
    let foo: Foo1728 = Foo1728.Foo Foo1727.foo
