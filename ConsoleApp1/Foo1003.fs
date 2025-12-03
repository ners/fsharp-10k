namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1003 = Foo of Foo1002 | Bar

[<RequireQualifiedAccess>]
module Foo1003 =
    let foo: Foo1003 = Foo1003.Foo Foo1002.foo
