namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5149 = Foo of Foo5148 | Bar

[<RequireQualifiedAccess>]
module Foo5149 =
    let foo: Foo5149 = Foo5149.Foo Foo5148.foo
