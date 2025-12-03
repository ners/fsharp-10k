namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5322 = Foo of Foo5321 | Bar

[<RequireQualifiedAccess>]
module Foo5322 =
    let foo: Foo5322 = Foo5322.Foo Foo5321.foo
