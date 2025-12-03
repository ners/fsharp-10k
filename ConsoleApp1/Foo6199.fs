namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6199 = Foo of Foo6198 | Bar

[<RequireQualifiedAccess>]
module Foo6199 =
    let foo: Foo6199 = Foo6199.Foo Foo6198.foo
