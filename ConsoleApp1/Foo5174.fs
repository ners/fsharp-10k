namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5174 = Foo of Foo5173 | Bar

[<RequireQualifiedAccess>]
module Foo5174 =
    let foo: Foo5174 = Foo5174.Foo Foo5173.foo
