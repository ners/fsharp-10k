namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6478 = Foo of Foo6477 | Bar

[<RequireQualifiedAccess>]
module Foo6478 =
    let foo: Foo6478 = Foo6478.Foo Foo6477.foo
