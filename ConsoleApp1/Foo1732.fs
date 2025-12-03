namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1732 = Foo of Foo1731 | Bar

[<RequireQualifiedAccess>]
module Foo1732 =
    let foo: Foo1732 = Foo1732.Foo Foo1731.foo
