namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5225 = Foo of Foo5224 | Bar

[<RequireQualifiedAccess>]
module Foo5225 =
    let foo: Foo5225 = Foo5225.Foo Foo5224.foo
