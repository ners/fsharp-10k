namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3964 = Foo of Foo3963 | Bar

[<RequireQualifiedAccess>]
module Foo3964 =
    let foo: Foo3964 = Foo3964.Foo Foo3963.foo
