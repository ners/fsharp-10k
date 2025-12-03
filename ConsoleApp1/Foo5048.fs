namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5048 = Foo of Foo5047 | Bar

[<RequireQualifiedAccess>]
module Foo5048 =
    let foo: Foo5048 = Foo5048.Foo Foo5047.foo
