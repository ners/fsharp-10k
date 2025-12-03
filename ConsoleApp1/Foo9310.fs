namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9310 = Foo of Foo9309 | Bar

[<RequireQualifiedAccess>]
module Foo9310 =
    let foo: Foo9310 = Foo9310.Foo Foo9309.foo
