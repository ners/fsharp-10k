namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6462 = Foo of Foo6461 | Bar

[<RequireQualifiedAccess>]
module Foo6462 =
    let foo: Foo6462 = Foo6462.Foo Foo6461.foo
