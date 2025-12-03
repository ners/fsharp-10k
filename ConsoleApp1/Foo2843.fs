namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2843 = Foo of Foo2842 | Bar

[<RequireQualifiedAccess>]
module Foo2843 =
    let foo: Foo2843 = Foo2843.Foo Foo2842.foo
