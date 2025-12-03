namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1802 = Foo of Foo1801 | Bar

[<RequireQualifiedAccess>]
module Foo1802 =
    let foo: Foo1802 = Foo1802.Foo Foo1801.foo
