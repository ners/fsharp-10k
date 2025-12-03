namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5887 = Foo of Foo5886 | Bar

[<RequireQualifiedAccess>]
module Foo5887 =
    let foo: Foo5887 = Foo5887.Foo Foo5886.foo
