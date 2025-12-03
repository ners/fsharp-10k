namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5661 = Foo of Foo5660 | Bar

[<RequireQualifiedAccess>]
module Foo5661 =
    let foo: Foo5661 = Foo5661.Foo Foo5660.foo
