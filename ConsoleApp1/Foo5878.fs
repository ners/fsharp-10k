namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5878 = Foo of Foo5877 | Bar

[<RequireQualifiedAccess>]
module Foo5878 =
    let foo: Foo5878 = Foo5878.Foo Foo5877.foo
