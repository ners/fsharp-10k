namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1286 = Foo of Foo1285 | Bar

[<RequireQualifiedAccess>]
module Foo1286 =
    let foo: Foo1286 = Foo1286.Foo Foo1285.foo
