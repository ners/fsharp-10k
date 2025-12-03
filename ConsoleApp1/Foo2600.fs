namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2600 = Foo of Foo2599 | Bar

[<RequireQualifiedAccess>]
module Foo2600 =
    let foo: Foo2600 = Foo2600.Foo Foo2599.foo
