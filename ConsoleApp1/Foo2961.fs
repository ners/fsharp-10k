namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2961 = Foo of Foo2960 | Bar

[<RequireQualifiedAccess>]
module Foo2961 =
    let foo: Foo2961 = Foo2961.Foo Foo2960.foo
