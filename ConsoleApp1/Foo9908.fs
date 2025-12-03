namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9908 = Foo of Foo9907 | Bar

[<RequireQualifiedAccess>]
module Foo9908 =
    let foo: Foo9908 = Foo9908.Foo Foo9907.foo
