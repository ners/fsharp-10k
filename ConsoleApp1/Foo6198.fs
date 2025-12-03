namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6198 = Foo of Foo6197 | Bar

[<RequireQualifiedAccess>]
module Foo6198 =
    let foo: Foo6198 = Foo6198.Foo Foo6197.foo
