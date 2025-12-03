namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2798 = Foo of Foo2797 | Bar

[<RequireQualifiedAccess>]
module Foo2798 =
    let foo: Foo2798 = Foo2798.Foo Foo2797.foo
