namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5175 = Foo of Foo5174 | Bar

[<RequireQualifiedAccess>]
module Foo5175 =
    let foo: Foo5175 = Foo5175.Foo Foo5174.foo
