namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1729 = Foo of Foo1728 | Bar

[<RequireQualifiedAccess>]
module Foo1729 =
    let foo: Foo1729 = Foo1729.Foo Foo1728.foo
