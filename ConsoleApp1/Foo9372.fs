namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9372 = Foo of Foo9371 | Bar

[<RequireQualifiedAccess>]
module Foo9372 =
    let foo: Foo9372 = Foo9372.Foo Foo9371.foo
