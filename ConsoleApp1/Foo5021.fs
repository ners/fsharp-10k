namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5021 = Foo of Foo5020 | Bar

[<RequireQualifiedAccess>]
module Foo5021 =
    let foo: Foo5021 = Foo5021.Foo Foo5020.foo
