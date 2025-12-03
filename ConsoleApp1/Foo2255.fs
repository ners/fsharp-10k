namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2255 = Foo of Foo2254 | Bar

[<RequireQualifiedAccess>]
module Foo2255 =
    let foo: Foo2255 = Foo2255.Foo Foo2254.foo
