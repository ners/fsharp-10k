namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo964 = Foo of Foo963 | Bar

[<RequireQualifiedAccess>]
module Foo964 =
    let foo: Foo964 = Foo964.Foo Foo963.foo
