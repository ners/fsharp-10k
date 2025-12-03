namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9371 = Foo of Foo9370 | Bar

[<RequireQualifiedAccess>]
module Foo9371 =
    let foo: Foo9371 = Foo9371.Foo Foo9370.foo
