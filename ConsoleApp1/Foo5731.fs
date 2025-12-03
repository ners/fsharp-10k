namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5731 = Foo of Foo5730 | Bar

[<RequireQualifiedAccess>]
module Foo5731 =
    let foo: Foo5731 = Foo5731.Foo Foo5730.foo
