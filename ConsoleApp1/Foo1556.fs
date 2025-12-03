namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1556 = Foo of Foo1555 | Bar

[<RequireQualifiedAccess>]
module Foo1556 =
    let foo: Foo1556 = Foo1556.Foo Foo1555.foo
