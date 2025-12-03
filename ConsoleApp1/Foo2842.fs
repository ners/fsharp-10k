namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2842 = Foo of Foo2841 | Bar

[<RequireQualifiedAccess>]
module Foo2842 =
    let foo: Foo2842 = Foo2842.Foo Foo2841.foo
