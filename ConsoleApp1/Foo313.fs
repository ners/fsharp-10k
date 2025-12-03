namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo313 = Foo of Foo312 | Bar

[<RequireQualifiedAccess>]
module Foo313 =
    let foo: Foo313 = Foo313.Foo Foo312.foo
