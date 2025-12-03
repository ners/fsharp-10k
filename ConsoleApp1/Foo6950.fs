namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6950 = Foo of Foo6949 | Bar

[<RequireQualifiedAccess>]
module Foo6950 =
    let foo: Foo6950 = Foo6950.Foo Foo6949.foo
