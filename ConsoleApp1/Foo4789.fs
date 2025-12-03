namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4789 = Foo of Foo4788 | Bar

[<RequireQualifiedAccess>]
module Foo4789 =
    let foo: Foo4789 = Foo4789.Foo Foo4788.foo
