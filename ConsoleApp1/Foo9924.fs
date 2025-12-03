namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9924 = Foo of Foo9923 | Bar

[<RequireQualifiedAccess>]
module Foo9924 =
    let foo: Foo9924 = Foo9924.Foo Foo9923.foo
