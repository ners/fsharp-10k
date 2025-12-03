namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1778 = Foo of Foo1777 | Bar

[<RequireQualifiedAccess>]
module Foo1778 =
    let foo: Foo1778 = Foo1778.Foo Foo1777.foo
