namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6286 = Foo of Foo6285 | Bar

[<RequireQualifiedAccess>]
module Foo6286 =
    let foo: Foo6286 = Foo6286.Foo Foo6285.foo
