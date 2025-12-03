namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5142 = Foo of Foo5141 | Bar

[<RequireQualifiedAccess>]
module Foo5142 =
    let foo: Foo5142 = Foo5142.Foo Foo5141.foo
