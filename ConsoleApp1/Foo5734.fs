namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5734 = Foo of Foo5733 | Bar

[<RequireQualifiedAccess>]
module Foo5734 =
    let foo: Foo5734 = Foo5734.Foo Foo5733.foo
