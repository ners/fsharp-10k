namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo379 = Foo of Foo378 | Bar

[<RequireQualifiedAccess>]
module Foo379 =
    let foo: Foo379 = Foo379.Foo Foo378.foo
