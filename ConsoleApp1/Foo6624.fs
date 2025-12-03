namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6624 = Foo of Foo6623 | Bar

[<RequireQualifiedAccess>]
module Foo6624 =
    let foo: Foo6624 = Foo6624.Foo Foo6623.foo
