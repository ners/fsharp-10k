namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5840 = Foo of Foo5839 | Bar

[<RequireQualifiedAccess>]
module Foo5840 =
    let foo: Foo5840 = Foo5840.Foo Foo5839.foo
