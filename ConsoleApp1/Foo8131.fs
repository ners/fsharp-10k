namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8131 = Foo of Foo8130 | Bar

[<RequireQualifiedAccess>]
module Foo8131 =
    let foo: Foo8131 = Foo8131.Foo Foo8130.foo
