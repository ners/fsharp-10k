namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9150 = Foo of Foo9149 | Bar

[<RequireQualifiedAccess>]
module Foo9150 =
    let foo: Foo9150 = Foo9150.Foo Foo9149.foo
