namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1583 = Foo of Foo1582 | Bar

[<RequireQualifiedAccess>]
module Foo1583 =
    let foo: Foo1583 = Foo1583.Foo Foo1582.foo
