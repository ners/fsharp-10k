namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2187 = Foo of Foo2186 | Bar

[<RequireQualifiedAccess>]
module Foo2187 =
    let foo: Foo2187 = Foo2187.Foo Foo2186.foo
