namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo377 = Foo of Foo376 | Bar

[<RequireQualifiedAccess>]
module Foo377 =
    let foo: Foo377 = Foo377.Foo Foo376.foo
