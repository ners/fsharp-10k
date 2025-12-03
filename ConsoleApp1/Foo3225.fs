namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3225 = Foo of Foo3224 | Bar

[<RequireQualifiedAccess>]
module Foo3225 =
    let foo: Foo3225 = Foo3225.Foo Foo3224.foo
