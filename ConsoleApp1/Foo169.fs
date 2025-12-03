namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo169 = Foo of Foo168 | Bar

[<RequireQualifiedAccess>]
module Foo169 =
    let foo: Foo169 = Foo169.Foo Foo168.foo
