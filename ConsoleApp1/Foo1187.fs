namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1187 = Foo of Foo1186 | Bar

[<RequireQualifiedAccess>]
module Foo1187 =
    let foo: Foo1187 = Foo1187.Foo Foo1186.foo
