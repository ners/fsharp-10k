namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1801 = Foo of Foo1800 | Bar

[<RequireQualifiedAccess>]
module Foo1801 =
    let foo: Foo1801 = Foo1801.Foo Foo1800.foo
