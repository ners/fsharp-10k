namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1739 = Foo of Foo1738 | Bar

[<RequireQualifiedAccess>]
module Foo1739 =
    let foo: Foo1739 = Foo1739.Foo Foo1738.foo
