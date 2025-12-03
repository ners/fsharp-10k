namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9907 = Foo of Foo9906 | Bar

[<RequireQualifiedAccess>]
module Foo9907 =
    let foo: Foo9907 = Foo9907.Foo Foo9906.foo
