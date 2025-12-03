namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5164 = Foo of Foo5163 | Bar

[<RequireQualifiedAccess>]
module Foo5164 =
    let foo: Foo5164 = Foo5164.Foo Foo5163.foo
