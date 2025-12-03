namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8520 = Foo of Foo8519 | Bar

[<RequireQualifiedAccess>]
module Foo8520 =
    let foo: Foo8520 = Foo8520.Foo Foo8519.foo
