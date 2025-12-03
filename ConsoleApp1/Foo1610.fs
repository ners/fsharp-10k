namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1610 = Foo of Foo1609 | Bar

[<RequireQualifiedAccess>]
module Foo1610 =
    let foo: Foo1610 = Foo1610.Foo Foo1609.foo
