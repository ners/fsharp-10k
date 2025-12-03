namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9018 = Foo of Foo9017 | Bar

[<RequireQualifiedAccess>]
module Foo9018 =
    let foo: Foo9018 = Foo9018.Foo Foo9017.foo
