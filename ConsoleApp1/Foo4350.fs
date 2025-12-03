namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4350 = Foo of Foo4349 | Bar

[<RequireQualifiedAccess>]
module Foo4350 =
    let foo: Foo4350 = Foo4350.Foo Foo4349.foo
