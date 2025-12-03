namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9088 = Foo of Foo9087 | Bar

[<RequireQualifiedAccess>]
module Foo9088 =
    let foo: Foo9088 = Foo9088.Foo Foo9087.foo
