namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5600 = Foo of Foo5599 | Bar

[<RequireQualifiedAccess>]
module Foo5600 =
    let foo: Foo5600 = Foo5600.Foo Foo5599.foo
