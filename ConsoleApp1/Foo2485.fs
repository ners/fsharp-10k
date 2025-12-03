namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2485 = Foo of Foo2484 | Bar

[<RequireQualifiedAccess>]
module Foo2485 =
    let foo: Foo2485 = Foo2485.Foo Foo2484.foo
