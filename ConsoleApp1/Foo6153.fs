namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6153 = Foo of Foo6152 | Bar

[<RequireQualifiedAccess>]
module Foo6153 =
    let foo: Foo6153 = Foo6153.Foo Foo6152.foo
