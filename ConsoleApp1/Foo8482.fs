namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8482 = Foo of Foo8481 | Bar

[<RequireQualifiedAccess>]
module Foo8482 =
    let foo: Foo8482 = Foo8482.Foo Foo8481.foo
