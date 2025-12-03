namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8390 = Foo of Foo8389 | Bar

[<RequireQualifiedAccess>]
module Foo8390 =
    let foo: Foo8390 = Foo8390.Foo Foo8389.foo
