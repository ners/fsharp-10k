namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2155 = Foo of Foo2154 | Bar

[<RequireQualifiedAccess>]
module Foo2155 =
    let foo: Foo2155 = Foo2155.Foo Foo2154.foo
