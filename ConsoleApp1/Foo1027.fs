namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1027 = Foo of Foo1026 | Bar

[<RequireQualifiedAccess>]
module Foo1027 =
    let foo: Foo1027 = Foo1027.Foo Foo1026.foo
