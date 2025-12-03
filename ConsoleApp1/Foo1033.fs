namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1033 = Foo of Foo1032 | Bar

[<RequireQualifiedAccess>]
module Foo1033 =
    let foo: Foo1033 = Foo1033.Foo Foo1032.foo
