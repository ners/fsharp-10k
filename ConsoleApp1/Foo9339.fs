namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9339 = Foo of Foo9338 | Bar

[<RequireQualifiedAccess>]
module Foo9339 =
    let foo: Foo9339 = Foo9339.Foo Foo9338.foo
