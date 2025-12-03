namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2865 = Foo of Foo2864 | Bar

[<RequireQualifiedAccess>]
module Foo2865 =
    let foo: Foo2865 = Foo2865.Foo Foo2864.foo
