namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5150 = Foo of Foo5149 | Bar

[<RequireQualifiedAccess>]
module Foo5150 =
    let foo: Foo5150 = Foo5150.Foo Foo5149.foo
