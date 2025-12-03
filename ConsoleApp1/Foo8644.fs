namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8644 = Foo of Foo8643 | Bar

[<RequireQualifiedAccess>]
module Foo8644 =
    let foo: Foo8644 = Foo8644.Foo Foo8643.foo
