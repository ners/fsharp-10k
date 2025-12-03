namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2142 = Foo of Foo2141 | Bar

[<RequireQualifiedAccess>]
module Foo2142 =
    let foo: Foo2142 = Foo2142.Foo Foo2141.foo
