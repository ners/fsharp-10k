namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5143 = Foo of Foo5142 | Bar

[<RequireQualifiedAccess>]
module Foo5143 =
    let foo: Foo5143 = Foo5143.Foo Foo5142.foo
