namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2909 = Foo of Foo2908 | Bar

[<RequireQualifiedAccess>]
module Foo2909 =
    let foo: Foo2909 = Foo2909.Foo Foo2908.foo
