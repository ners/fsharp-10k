namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2418 = Foo of Foo2417 | Bar

[<RequireQualifiedAccess>]
module Foo2418 =
    let foo: Foo2418 = Foo2418.Foo Foo2417.foo
