namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9442 = Foo of Foo9441 | Bar

[<RequireQualifiedAccess>]
module Foo9442 =
    let foo: Foo9442 = Foo9442.Foo Foo9441.foo
