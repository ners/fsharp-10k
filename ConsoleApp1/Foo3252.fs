namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3252 = Foo of Foo3251 | Bar

[<RequireQualifiedAccess>]
module Foo3252 =
    let foo: Foo3252 = Foo3252.Foo Foo3251.foo
