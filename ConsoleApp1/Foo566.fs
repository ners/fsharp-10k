namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo566 = Foo of Foo565 | Bar

[<RequireQualifiedAccess>]
module Foo566 =
    let foo: Foo566 = Foo566.Foo Foo565.foo
