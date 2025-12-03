namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo121 = Foo of Foo120 | Bar

[<RequireQualifiedAccess>]
module Foo121 =
    let foo: Foo121 = Foo121.Foo Foo120.foo
