namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo249 = Foo of Foo248 | Bar

[<RequireQualifiedAccess>]
module Foo249 =
    let foo: Foo249 = Foo249.Foo Foo248.foo
