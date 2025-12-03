namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5166 = Foo of Foo5165 | Bar

[<RequireQualifiedAccess>]
module Foo5166 =
    let foo: Foo5166 = Foo5166.Foo Foo5165.foo
