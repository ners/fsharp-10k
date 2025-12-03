namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5230 = Foo of Foo5229 | Bar

[<RequireQualifiedAccess>]
module Foo5230 =
    let foo: Foo5230 = Foo5230.Foo Foo5229.foo
