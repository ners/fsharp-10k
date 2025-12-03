namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2183 = Foo of Foo2182 | Bar

[<RequireQualifiedAccess>]
module Foo2183 =
    let foo: Foo2183 = Foo2183.Foo Foo2182.foo
