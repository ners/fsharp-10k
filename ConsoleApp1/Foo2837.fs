namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2837 = Foo of Foo2836 | Bar

[<RequireQualifiedAccess>]
module Foo2837 =
    let foo: Foo2837 = Foo2837.Foo Foo2836.foo
