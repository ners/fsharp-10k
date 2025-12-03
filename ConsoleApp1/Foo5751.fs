namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5751 = Foo of Foo5750 | Bar

[<RequireQualifiedAccess>]
module Foo5751 =
    let foo: Foo5751 = Foo5751.Foo Foo5750.foo
