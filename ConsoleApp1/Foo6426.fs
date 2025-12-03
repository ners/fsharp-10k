namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6426 = Foo of Foo6425 | Bar

[<RequireQualifiedAccess>]
module Foo6426 =
    let foo: Foo6426 = Foo6426.Foo Foo6425.foo
