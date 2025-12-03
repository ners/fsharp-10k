namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5839 = Foo of Foo5838 | Bar

[<RequireQualifiedAccess>]
module Foo5839 =
    let foo: Foo5839 = Foo5839.Foo Foo5838.foo
