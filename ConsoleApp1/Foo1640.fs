namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1640 = Foo of Foo1639 | Bar

[<RequireQualifiedAccess>]
module Foo1640 =
    let foo: Foo1640 = Foo1640.Foo Foo1639.foo
