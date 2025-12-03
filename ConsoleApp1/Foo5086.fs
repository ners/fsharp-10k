namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5086 = Foo of Foo5085 | Bar

[<RequireQualifiedAccess>]
module Foo5086 =
    let foo: Foo5086 = Foo5086.Foo Foo5085.foo
