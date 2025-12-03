namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8971 = Foo of Foo8970 | Bar

[<RequireQualifiedAccess>]
module Foo8971 =
    let foo: Foo8971 = Foo8971.Foo Foo8970.foo
