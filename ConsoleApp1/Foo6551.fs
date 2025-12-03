namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6551 = Foo of Foo6550 | Bar

[<RequireQualifiedAccess>]
module Foo6551 =
    let foo: Foo6551 = Foo6551.Foo Foo6550.foo
