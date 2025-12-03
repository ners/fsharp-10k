namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1458 = Foo of Foo1457 | Bar

[<RequireQualifiedAccess>]
module Foo1458 =
    let foo: Foo1458 = Foo1458.Foo Foo1457.foo
