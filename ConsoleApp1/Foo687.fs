namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo687 = Foo of Foo686 | Bar

[<RequireQualifiedAccess>]
module Foo687 =
    let foo: Foo687 = Foo687.Foo Foo686.foo
