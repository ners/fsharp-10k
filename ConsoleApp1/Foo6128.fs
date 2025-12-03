namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6128 = Foo of Foo6127 | Bar

[<RequireQualifiedAccess>]
module Foo6128 =
    let foo: Foo6128 = Foo6128.Foo Foo6127.foo
