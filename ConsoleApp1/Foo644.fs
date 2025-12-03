namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo644 = Foo of Foo643 | Bar

[<RequireQualifiedAccess>]
module Foo644 =
    let foo: Foo644 = Foo644.Foo Foo643.foo
