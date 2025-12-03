namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5886 = Foo of Foo5885 | Bar

[<RequireQualifiedAccess>]
module Foo5886 =
    let foo: Foo5886 = Foo5886.Foo Foo5885.foo
