namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1032 = Foo of Foo1031 | Bar

[<RequireQualifiedAccess>]
module Foo1032 =
    let foo: Foo1032 = Foo1032.Foo Foo1031.foo
