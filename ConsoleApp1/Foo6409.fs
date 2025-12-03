namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6409 = Foo of Foo6408 | Bar

[<RequireQualifiedAccess>]
module Foo6409 =
    let foo: Foo6409 = Foo6409.Foo Foo6408.foo
