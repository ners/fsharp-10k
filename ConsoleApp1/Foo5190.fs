namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5190 = Foo of Foo5189 | Bar

[<RequireQualifiedAccess>]
module Foo5190 =
    let foo: Foo5190 = Foo5190.Foo Foo5189.foo
