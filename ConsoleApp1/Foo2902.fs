namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2902 = Foo of Foo2901 | Bar

[<RequireQualifiedAccess>]
module Foo2902 =
    let foo: Foo2902 = Foo2902.Foo Foo2901.foo
