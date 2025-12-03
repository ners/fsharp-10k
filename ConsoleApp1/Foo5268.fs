namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5268 = Foo of Foo5267 | Bar

[<RequireQualifiedAccess>]
module Foo5268 =
    let foo: Foo5268 = Foo5268.Foo Foo5267.foo
