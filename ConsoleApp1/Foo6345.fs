namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6345 = Foo of Foo6344 | Bar

[<RequireQualifiedAccess>]
module Foo6345 =
    let foo: Foo6345 = Foo6345.Foo Foo6344.foo
