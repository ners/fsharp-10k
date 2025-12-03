namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5084 = Foo of Foo5083 | Bar

[<RequireQualifiedAccess>]
module Foo5084 =
    let foo: Foo5084 = Foo5084.Foo Foo5083.foo
