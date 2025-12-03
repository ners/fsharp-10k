namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4322 = Foo of Foo4321 | Bar

[<RequireQualifiedAccess>]
module Foo4322 =
    let foo: Foo4322 = Foo4322.Foo Foo4321.foo
