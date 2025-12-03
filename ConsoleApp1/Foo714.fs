namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo714 = Foo of Foo713 | Bar

[<RequireQualifiedAccess>]
module Foo714 =
    let foo: Foo714 = Foo714.Foo Foo713.foo
