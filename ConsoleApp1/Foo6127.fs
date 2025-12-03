namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6127 = Foo of Foo6126 | Bar

[<RequireQualifiedAccess>]
module Foo6127 =
    let foo: Foo6127 = Foo6127.Foo Foo6126.foo
