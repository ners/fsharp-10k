namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9729 = Foo of Foo9728 | Bar

[<RequireQualifiedAccess>]
module Foo9729 =
    let foo: Foo9729 = Foo9729.Foo Foo9728.foo
