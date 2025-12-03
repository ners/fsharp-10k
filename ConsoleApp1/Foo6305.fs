namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6305 = Foo of Foo6304 | Bar

[<RequireQualifiedAccess>]
module Foo6305 =
    let foo: Foo6305 = Foo6305.Foo Foo6304.foo
