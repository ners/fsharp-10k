namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9152 = Foo of Foo9151 | Bar

[<RequireQualifiedAccess>]
module Foo9152 =
    let foo: Foo9152 = Foo9152.Foo Foo9151.foo
