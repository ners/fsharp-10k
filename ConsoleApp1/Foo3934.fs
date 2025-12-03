namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3934 = Foo of Foo3933 | Bar

[<RequireQualifiedAccess>]
module Foo3934 =
    let foo: Foo3934 = Foo3934.Foo Foo3933.foo
