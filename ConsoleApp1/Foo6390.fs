namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6390 = Foo of Foo6389 | Bar

[<RequireQualifiedAccess>]
module Foo6390 =
    let foo: Foo6390 = Foo6390.Foo Foo6389.foo
