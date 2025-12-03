namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1789 = Foo of Foo1788 | Bar

[<RequireQualifiedAccess>]
module Foo1789 =
    let foo: Foo1789 = Foo1789.Foo Foo1788.foo
