namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1740 = Foo of Foo1739 | Bar

[<RequireQualifiedAccess>]
module Foo1740 =
    let foo: Foo1740 = Foo1740.Foo Foo1739.foo
