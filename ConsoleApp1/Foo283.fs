namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo283 = Foo of Foo282 | Bar

[<RequireQualifiedAccess>]
module Foo283 =
    let foo: Foo283 = Foo283.Foo Foo282.foo
