namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5564 = Foo of Foo5563 | Bar

[<RequireQualifiedAccess>]
module Foo5564 =
    let foo: Foo5564 = Foo5564.Foo Foo5563.foo
