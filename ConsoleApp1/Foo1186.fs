namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1186 = Foo of Foo1185 | Bar

[<RequireQualifiedAccess>]
module Foo1186 =
    let foo: Foo1186 = Foo1186.Foo Foo1185.foo
