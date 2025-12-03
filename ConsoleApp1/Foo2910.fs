namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2910 = Foo of Foo2909 | Bar

[<RequireQualifiedAccess>]
module Foo2910 =
    let foo: Foo2910 = Foo2910.Foo Foo2909.foo
