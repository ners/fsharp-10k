namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9417 = Foo of Foo9416 | Bar

[<RequireQualifiedAccess>]
module Foo9417 =
    let foo: Foo9417 = Foo9417.Foo Foo9416.foo
