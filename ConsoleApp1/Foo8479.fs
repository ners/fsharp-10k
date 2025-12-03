namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8479 = Foo of Foo8478 | Bar

[<RequireQualifiedAccess>]
module Foo8479 =
    let foo: Foo8479 = Foo8479.Foo Foo8478.foo
