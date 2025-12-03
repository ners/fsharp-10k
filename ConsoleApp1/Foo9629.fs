namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9629 = Foo of Foo9628 | Bar

[<RequireQualifiedAccess>]
module Foo9629 =
    let foo: Foo9629 = Foo9629.Foo Foo9628.foo
