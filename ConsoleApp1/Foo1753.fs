namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1753 = Foo of Foo1752 | Bar

[<RequireQualifiedAccess>]
module Foo1753 =
    let foo: Foo1753 = Foo1753.Foo Foo1752.foo
