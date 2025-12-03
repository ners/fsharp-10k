namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6340 = Foo of Foo6339 | Bar

[<RequireQualifiedAccess>]
module Foo6340 =
    let foo: Foo6340 = Foo6340.Foo Foo6339.foo
