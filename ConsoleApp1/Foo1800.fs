namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1800 = Foo of Foo1799 | Bar

[<RequireQualifiedAccess>]
module Foo1800 =
    let foo: Foo1800 = Foo1800.Foo Foo1799.foo
