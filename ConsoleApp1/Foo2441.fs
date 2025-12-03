namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2441 = Foo of Foo2440 | Bar

[<RequireQualifiedAccess>]
module Foo2441 =
    let foo: Foo2441 = Foo2441.Foo Foo2440.foo
