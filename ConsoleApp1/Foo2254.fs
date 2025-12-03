namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2254 = Foo of Foo2253 | Bar

[<RequireQualifiedAccess>]
module Foo2254 =
    let foo: Foo2254 = Foo2254.Foo Foo2253.foo
