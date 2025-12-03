namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9292 = Foo of Foo9291 | Bar

[<RequireQualifiedAccess>]
module Foo9292 =
    let foo: Foo9292 = Foo9292.Foo Foo9291.foo
