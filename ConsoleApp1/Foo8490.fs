namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8490 = Foo of Foo8489 | Bar

[<RequireQualifiedAccess>]
module Foo8490 =
    let foo: Foo8490 = Foo8490.Foo Foo8489.foo
