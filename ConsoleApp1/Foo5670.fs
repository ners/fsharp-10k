namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5670 = Foo of Foo5669 | Bar

[<RequireQualifiedAccess>]
module Foo5670 =
    let foo: Foo5670 = Foo5670.Foo Foo5669.foo
