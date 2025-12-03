namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5356 = Foo of Foo5355 | Bar

[<RequireQualifiedAccess>]
module Foo5356 =
    let foo: Foo5356 = Foo5356.Foo Foo5355.foo
