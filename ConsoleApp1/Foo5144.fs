namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5144 = Foo of Foo5143 | Bar

[<RequireQualifiedAccess>]
module Foo5144 =
    let foo: Foo5144 = Foo5144.Foo Foo5143.foo
