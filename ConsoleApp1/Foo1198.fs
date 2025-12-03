namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1198 = Foo of Foo1197 | Bar

[<RequireQualifiedAccess>]
module Foo1198 =
    let foo: Foo1198 = Foo1198.Foo Foo1197.foo
