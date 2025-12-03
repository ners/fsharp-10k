namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5671 = Foo of Foo5670 | Bar

[<RequireQualifiedAccess>]
module Foo5671 =
    let foo: Foo5671 = Foo5671.Foo Foo5670.foo
