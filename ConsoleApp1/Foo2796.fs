namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2796 = Foo of Foo2795 | Bar

[<RequireQualifiedAccess>]
module Foo2796 =
    let foo: Foo2796 = Foo2796.Foo Foo2795.foo
