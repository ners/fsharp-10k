namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8489 = Foo of Foo8488 | Bar

[<RequireQualifiedAccess>]
module Foo8489 =
    let foo: Foo8489 = Foo8489.Foo Foo8488.foo
