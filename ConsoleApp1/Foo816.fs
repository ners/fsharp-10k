namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo816 = Foo of Foo815 | Bar

[<RequireQualifiedAccess>]
module Foo816 =
    let foo: Foo816 = Foo816.Foo Foo815.foo
