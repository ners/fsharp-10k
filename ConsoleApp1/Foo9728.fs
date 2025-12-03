namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9728 = Foo of Foo9727 | Bar

[<RequireQualifiedAccess>]
module Foo9728 =
    let foo: Foo9728 = Foo9728.Foo Foo9727.foo
