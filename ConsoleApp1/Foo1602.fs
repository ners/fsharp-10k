namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1602 = Foo of Foo1601 | Bar

[<RequireQualifiedAccess>]
module Foo1602 =
    let foo: Foo1602 = Foo1602.Foo Foo1601.foo
