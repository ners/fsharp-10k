namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6807 = Foo of Foo6806 | Bar

[<RequireQualifiedAccess>]
module Foo6807 =
    let foo: Foo6807 = Foo6807.Foo Foo6806.foo
