namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5758 = Foo of Foo5757 | Bar

[<RequireQualifiedAccess>]
module Foo5758 =
    let foo: Foo5758 = Foo5758.Foo Foo5757.foo
