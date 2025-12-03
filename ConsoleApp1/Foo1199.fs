namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1199 = Foo of Foo1198 | Bar

[<RequireQualifiedAccess>]
module Foo1199 =
    let foo: Foo1199 = Foo1199.Foo Foo1198.foo
