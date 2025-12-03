namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo145 = Foo of Foo144 | Bar

[<RequireQualifiedAccess>]
module Foo145 =
    let foo: Foo145 = Foo145.Foo Foo144.foo
