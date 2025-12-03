namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6257 = Foo of Foo6256 | Bar

[<RequireQualifiedAccess>]
module Foo6257 =
    let foo: Foo6257 = Foo6257.Foo Foo6256.foo
