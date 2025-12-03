namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5101 = Foo of Foo5100 | Bar

[<RequireQualifiedAccess>]
module Foo5101 =
    let foo: Foo5101 = Foo5101.Foo Foo5100.foo
