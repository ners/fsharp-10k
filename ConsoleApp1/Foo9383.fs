namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9383 = Foo of Foo9382 | Bar

[<RequireQualifiedAccess>]
module Foo9383 =
    let foo: Foo9383 = Foo9383.Foo Foo9382.foo
