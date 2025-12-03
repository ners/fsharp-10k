namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2286 = Foo of Foo2285 | Bar

[<RequireQualifiedAccess>]
module Foo2286 =
    let foo: Foo2286 = Foo2286.Foo Foo2285.foo
