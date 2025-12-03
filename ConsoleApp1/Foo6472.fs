namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6472 = Foo of Foo6471 | Bar

[<RequireQualifiedAccess>]
module Foo6472 =
    let foo: Foo6472 = Foo6472.Foo Foo6471.foo
