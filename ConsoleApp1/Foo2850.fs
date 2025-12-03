namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2850 = Foo of Foo2849 | Bar

[<RequireQualifiedAccess>]
module Foo2850 =
    let foo: Foo2850 = Foo2850.Foo Foo2849.foo
