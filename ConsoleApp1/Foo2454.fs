namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2454 = Foo of Foo2453 | Bar

[<RequireQualifiedAccess>]
module Foo2454 =
    let foo: Foo2454 = Foo2454.Foo Foo2453.foo
