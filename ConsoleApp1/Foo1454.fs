namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1454 = Foo of Foo1453 | Bar

[<RequireQualifiedAccess>]
module Foo1454 =
    let foo: Foo1454 = Foo1454.Foo Foo1453.foo
