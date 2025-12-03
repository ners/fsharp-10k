namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo505 = Foo of Foo504 | Bar

[<RequireQualifiedAccess>]
module Foo505 =
    let foo: Foo505 = Foo505.Foo Foo504.foo
