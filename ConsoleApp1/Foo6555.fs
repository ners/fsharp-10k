namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6555 = Foo of Foo6554 | Bar

[<RequireQualifiedAccess>]
module Foo6555 =
    let foo: Foo6555 = Foo6555.Foo Foo6554.foo
