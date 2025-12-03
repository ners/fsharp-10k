namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6179 = Foo of Foo6178 | Bar

[<RequireQualifiedAccess>]
module Foo6179 =
    let foo: Foo6179 = Foo6179.Foo Foo6178.foo
