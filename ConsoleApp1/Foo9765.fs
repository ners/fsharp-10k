namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9765 = Foo of Foo9764 | Bar

[<RequireQualifiedAccess>]
module Foo9765 =
    let foo: Foo9765 = Foo9765.Foo Foo9764.foo
