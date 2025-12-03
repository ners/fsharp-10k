namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9592 = Foo of Foo9591 | Bar

[<RequireQualifiedAccess>]
module Foo9592 =
    let foo: Foo9592 = Foo9592.Foo Foo9591.foo
