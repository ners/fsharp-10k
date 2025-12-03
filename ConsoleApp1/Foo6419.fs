namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6419 = Foo of Foo6418 | Bar

[<RequireQualifiedAccess>]
module Foo6419 =
    let foo: Foo6419 = Foo6419.Foo Foo6418.foo
