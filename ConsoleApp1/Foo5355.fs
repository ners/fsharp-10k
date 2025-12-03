namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5355 = Foo of Foo5354 | Bar

[<RequireQualifiedAccess>]
module Foo5355 =
    let foo: Foo5355 = Foo5355.Foo Foo5354.foo
