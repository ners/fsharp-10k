namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9338 = Foo of Foo9337 | Bar

[<RequireQualifiedAccess>]
module Foo9338 =
    let foo: Foo9338 = Foo9338.Foo Foo9337.foo
