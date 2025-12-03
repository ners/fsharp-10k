namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9718 = Foo of Foo9717 | Bar

[<RequireQualifiedAccess>]
module Foo9718 =
    let foo: Foo9718 = Foo9718.Foo Foo9717.foo
