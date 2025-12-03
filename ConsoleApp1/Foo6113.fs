namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6113 = Foo of Foo6112 | Bar

[<RequireQualifiedAccess>]
module Foo6113 =
    let foo: Foo6113 = Foo6113.Foo Foo6112.foo
