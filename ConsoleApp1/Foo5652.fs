namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5652 = Foo of Foo5651 | Bar

[<RequireQualifiedAccess>]
module Foo5652 =
    let foo: Foo5652 = Foo5652.Foo Foo5651.foo
