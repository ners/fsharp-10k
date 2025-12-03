namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6088 = Foo of Foo6087 | Bar

[<RequireQualifiedAccess>]
module Foo6088 =
    let foo: Foo6088 = Foo6088.Foo Foo6087.foo
