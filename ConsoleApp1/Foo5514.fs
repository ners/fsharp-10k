namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5514 = Foo of Foo5513 | Bar

[<RequireQualifiedAccess>]
module Foo5514 =
    let foo: Foo5514 = Foo5514.Foo Foo5513.foo
