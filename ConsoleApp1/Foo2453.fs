namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2453 = Foo of Foo2452 | Bar

[<RequireQualifiedAccess>]
module Foo2453 =
    let foo: Foo2453 = Foo2453.Foo Foo2452.foo
