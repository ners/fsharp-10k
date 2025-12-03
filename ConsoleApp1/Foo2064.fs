namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2064 = Foo of Foo2063 | Bar

[<RequireQualifiedAccess>]
module Foo2064 =
    let foo: Foo2064 = Foo2064.Foo Foo2063.foo
