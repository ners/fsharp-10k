namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5234 = Foo of Foo5233 | Bar

[<RequireQualifiedAccess>]
module Foo5234 =
    let foo: Foo5234 = Foo5234.Foo Foo5233.foo
