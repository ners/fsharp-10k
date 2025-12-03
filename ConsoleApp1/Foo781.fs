namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo781 = Foo of Foo780 | Bar

[<RequireQualifiedAccess>]
module Foo781 =
    let foo: Foo781 = Foo781.Foo Foo780.foo
