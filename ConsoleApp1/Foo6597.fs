namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6597 = Foo of Foo6596 | Bar

[<RequireQualifiedAccess>]
module Foo6597 =
    let foo: Foo6597 = Foo6597.Foo Foo6596.foo
