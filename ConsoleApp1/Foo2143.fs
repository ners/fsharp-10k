namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2143 = Foo of Foo2142 | Bar

[<RequireQualifiedAccess>]
module Foo2143 =
    let foo: Foo2143 = Foo2143.Foo Foo2142.foo
