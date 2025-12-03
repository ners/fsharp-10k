namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6951 = Foo of Foo6950 | Bar

[<RequireQualifiedAccess>]
module Foo6951 =
    let foo: Foo6951 = Foo6951.Foo Foo6950.foo
