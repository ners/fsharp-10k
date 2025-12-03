namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9451 = Foo of Foo9450 | Bar

[<RequireQualifiedAccess>]
module Foo9451 =
    let foo: Foo9451 = Foo9451.Foo Foo9450.foo
