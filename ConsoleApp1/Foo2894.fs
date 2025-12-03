namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2894 = Foo of Foo2893 | Bar

[<RequireQualifiedAccess>]
module Foo2894 =
    let foo: Foo2894 = Foo2894.Foo Foo2893.foo
