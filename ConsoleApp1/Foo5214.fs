namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5214 = Foo of Foo5213 | Bar

[<RequireQualifiedAccess>]
module Foo5214 =
    let foo: Foo5214 = Foo5214.Foo Foo5213.foo
