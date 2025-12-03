namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6459 = Foo of Foo6458 | Bar

[<RequireQualifiedAccess>]
module Foo6459 =
    let foo: Foo6459 = Foo6459.Foo Foo6458.foo
