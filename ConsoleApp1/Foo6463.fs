namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6463 = Foo of Foo6462 | Bar

[<RequireQualifiedAccess>]
module Foo6463 =
    let foo: Foo6463 = Foo6463.Foo Foo6462.foo
