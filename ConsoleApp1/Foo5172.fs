namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5172 = Foo of Foo5171 | Bar

[<RequireQualifiedAccess>]
module Foo5172 =
    let foo: Foo5172 = Foo5172.Foo Foo5171.foo
