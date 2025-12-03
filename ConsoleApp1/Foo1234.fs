namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1234 = Foo of Foo1233 | Bar

[<RequireQualifiedAccess>]
module Foo1234 =
    let foo: Foo1234 = Foo1234.Foo Foo1233.foo
