namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9291 = Foo of Foo9290 | Bar

[<RequireQualifiedAccess>]
module Foo9291 =
    let foo: Foo9291 = Foo9291.Foo Foo9290.foo
