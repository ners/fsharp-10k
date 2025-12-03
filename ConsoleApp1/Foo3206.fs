namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3206 = Foo of Foo3205 | Bar

[<RequireQualifiedAccess>]
module Foo3206 =
    let foo: Foo3206 = Foo3206.Foo Foo3205.foo
