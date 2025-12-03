namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6564 = Foo of Foo6563 | Bar

[<RequireQualifiedAccess>]
module Foo6564 =
    let foo: Foo6564 = Foo6564.Foo Foo6563.foo
