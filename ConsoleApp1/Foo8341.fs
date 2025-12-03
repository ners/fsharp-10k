namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8341 = Foo of Foo8340 | Bar

[<RequireQualifiedAccess>]
module Foo8341 =
    let foo: Foo8341 = Foo8341.Foo Foo8340.foo
