namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2430 = Foo of Foo2429 | Bar

[<RequireQualifiedAccess>]
module Foo2430 =
    let foo: Foo2430 = Foo2430.Foo Foo2429.foo
