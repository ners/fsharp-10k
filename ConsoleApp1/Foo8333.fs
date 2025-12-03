namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8333 = Foo of Foo8332 | Bar

[<RequireQualifiedAccess>]
module Foo8333 =
    let foo: Foo8333 = Foo8333.Foo Foo8332.foo
