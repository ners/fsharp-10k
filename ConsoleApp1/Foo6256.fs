namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6256 = Foo of Foo6255 | Bar

[<RequireQualifiedAccess>]
module Foo6256 =
    let foo: Foo6256 = Foo6256.Foo Foo6255.foo
