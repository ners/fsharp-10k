namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6427 = Foo of Foo6426 | Bar

[<RequireQualifiedAccess>]
module Foo6427 =
    let foo: Foo6427 = Foo6427.Foo Foo6426.foo
