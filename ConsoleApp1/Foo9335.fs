namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9335 = Foo of Foo9334 | Bar

[<RequireQualifiedAccess>]
module Foo9335 =
    let foo: Foo9335 = Foo9335.Foo Foo9334.foo
