namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo241 = Foo of Foo240 | Bar

[<RequireQualifiedAccess>]
module Foo241 =
    let foo: Foo241 = Foo241.Foo Foo240.foo
