namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6418 = Foo of Foo6417 | Bar

[<RequireQualifiedAccess>]
module Foo6418 =
    let foo: Foo6418 = Foo6418.Foo Foo6417.foo
