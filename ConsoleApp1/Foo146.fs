namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo146 = Foo of Foo145 | Bar

[<RequireQualifiedAccess>]
module Foo146 =
    let foo: Foo146 = Foo146.Foo Foo145.foo
