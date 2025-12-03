namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6532 = Foo of Foo6531 | Bar

[<RequireQualifiedAccess>]
module Foo6532 =
    let foo: Foo6532 = Foo6532.Foo Foo6531.foo
