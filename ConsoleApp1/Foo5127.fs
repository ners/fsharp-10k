namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5127 = Foo of Foo5126 | Bar

[<RequireQualifiedAccess>]
module Foo5127 =
    let foo: Foo5127 = Foo5127.Foo Foo5126.foo
