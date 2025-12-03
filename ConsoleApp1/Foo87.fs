namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo87 = Foo of Foo86 | Bar

[<RequireQualifiedAccess>]
module Foo87 =
    let foo: Foo87 = Foo87.Foo Foo86.foo
