namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5165 = Foo of Foo5164 | Bar

[<RequireQualifiedAccess>]
module Foo5165 =
    let foo: Foo5165 = Foo5165.Foo Foo5164.foo
