namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1130 = Foo of Foo1129 | Bar

[<RequireQualifiedAccess>]
module Foo1130 =
    let foo: Foo1130 = Foo1130.Foo Foo1129.foo
