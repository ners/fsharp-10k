namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6107 = Foo of Foo6106 | Bar

[<RequireQualifiedAccess>]
module Foo6107 =
    let foo: Foo6107 = Foo6107.Foo Foo6106.foo
