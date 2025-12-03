namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2860 = Foo of Foo2859 | Bar

[<RequireQualifiedAccess>]
module Foo2860 =
    let foo: Foo2860 = Foo2860.Foo Foo2859.foo
