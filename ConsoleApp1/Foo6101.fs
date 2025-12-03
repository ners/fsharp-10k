namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6101 = Foo of Foo6100 | Bar

[<RequireQualifiedAccess>]
module Foo6101 =
    let foo: Foo6101 = Foo6101.Foo Foo6100.foo
