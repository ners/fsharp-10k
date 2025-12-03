namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9807 = Foo of Foo9806 | Bar

[<RequireQualifiedAccess>]
module Foo9807 =
    let foo: Foo9807 = Foo9807.Foo Foo9806.foo
