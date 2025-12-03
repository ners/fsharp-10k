namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2799 = Foo of Foo2798 | Bar

[<RequireQualifiedAccess>]
module Foo2799 =
    let foo: Foo2799 = Foo2799.Foo Foo2798.foo
