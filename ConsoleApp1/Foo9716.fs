namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9716 = Foo of Foo9715 | Bar

[<RequireQualifiedAccess>]
module Foo9716 =
    let foo: Foo9716 = Foo9716.Foo Foo9715.foo
