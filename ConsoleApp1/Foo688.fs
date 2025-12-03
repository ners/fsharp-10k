namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo688 = Foo of Foo687 | Bar

[<RequireQualifiedAccess>]
module Foo688 =
    let foo: Foo688 = Foo688.Foo Foo687.foo
