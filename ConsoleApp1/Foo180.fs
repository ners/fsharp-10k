namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo180 = Foo of Foo179 | Bar

[<RequireQualifiedAccess>]
module Foo180 =
    let foo: Foo180 = Foo180.Foo Foo179.foo
