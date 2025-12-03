namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8509 = Foo of Foo8508 | Bar

[<RequireQualifiedAccess>]
module Foo8509 =
    let foo: Foo8509 = Foo8509.Foo Foo8508.foo
