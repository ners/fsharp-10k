namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2486 = Foo of Foo2485 | Bar

[<RequireQualifiedAccess>]
module Foo2486 =
    let foo: Foo2486 = Foo2486.Foo Foo2485.foo
