namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3500 = Foo of Foo3499 | Bar

[<RequireQualifiedAccess>]
module Foo3500 =
    let foo: Foo3500 = Foo3500.Foo Foo3499.foo
