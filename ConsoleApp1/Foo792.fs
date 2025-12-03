namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo792 = Foo of Foo791 | Bar

[<RequireQualifiedAccess>]
module Foo792 =
    let foo: Foo792 = Foo792.Foo Foo791.foo
