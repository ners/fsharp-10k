namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo430 = Foo of Foo429 | Bar

[<RequireQualifiedAccess>]
module Foo430 =
    let foo: Foo430 = Foo430.Foo Foo429.foo
