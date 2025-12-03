namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2855 = Foo of Foo2854 | Bar

[<RequireQualifiedAccess>]
module Foo2855 =
    let foo: Foo2855 = Foo2855.Foo Foo2854.foo
