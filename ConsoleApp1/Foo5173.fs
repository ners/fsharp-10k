namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5173 = Foo of Foo5172 | Bar

[<RequireQualifiedAccess>]
module Foo5173 =
    let foo: Foo5173 = Foo5173.Foo Foo5172.foo
