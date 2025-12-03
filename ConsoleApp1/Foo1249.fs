namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1249 = Foo of Foo1248 | Bar

[<RequireQualifiedAccess>]
module Foo1249 =
    let foo: Foo1249 = Foo1249.Foo Foo1248.foo
