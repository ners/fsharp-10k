namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5580 = Foo of Foo5579 | Bar

[<RequireQualifiedAccess>]
module Foo5580 =
    let foo: Foo5580 = Foo5580.Foo Foo5579.foo
