namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6304 = Foo of Foo6303 | Bar

[<RequireQualifiedAccess>]
module Foo6304 =
    let foo: Foo6304 = Foo6304.Foo Foo6303.foo
