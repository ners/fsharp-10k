namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3344 = Foo of Foo3343 | Bar

[<RequireQualifiedAccess>]
module Foo3344 =
    let foo: Foo3344 = Foo3344.Foo Foo3343.foo
