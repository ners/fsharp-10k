namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6159 = Foo of Foo6158 | Bar

[<RequireQualifiedAccess>]
module Foo6159 =
    let foo: Foo6159 = Foo6159.Foo Foo6158.foo
