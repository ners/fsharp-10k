namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9151 = Foo of Foo9150 | Bar

[<RequireQualifiedAccess>]
module Foo9151 =
    let foo: Foo9151 = Foo9151.Foo Foo9150.foo
