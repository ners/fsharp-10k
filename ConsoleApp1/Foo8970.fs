namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8970 = Foo of Foo8969 | Bar

[<RequireQualifiedAccess>]
module Foo8970 =
    let foo: Foo8970 = Foo8970.Foo Foo8969.foo
