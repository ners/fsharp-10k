namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo735 = Foo of Foo734 | Bar

[<RequireQualifiedAccess>]
module Foo735 =
    let foo: Foo735 = Foo735.Foo Foo734.foo
