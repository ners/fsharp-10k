namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6258 = Foo of Foo6257 | Bar

[<RequireQualifiedAccess>]
module Foo6258 =
    let foo: Foo6258 = Foo6258.Foo Foo6257.foo
