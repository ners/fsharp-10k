namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1752 = Foo of Foo1751 | Bar

[<RequireQualifiedAccess>]
module Foo1752 =
    let foo: Foo1752 = Foo1752.Foo Foo1751.foo
