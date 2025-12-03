namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6466 = Foo of Foo6465 | Bar

[<RequireQualifiedAccess>]
module Foo6466 =
    let foo: Foo6466 = Foo6466.Foo Foo6465.foo
