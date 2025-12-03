namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9017 = Foo of Foo9016 | Bar

[<RequireQualifiedAccess>]
module Foo9017 =
    let foo: Foo9017 = Foo9017.Foo Foo9016.foo
