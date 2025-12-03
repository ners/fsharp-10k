namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4484 = Foo of Foo4483 | Bar

[<RequireQualifiedAccess>]
module Foo4484 =
    let foo: Foo4484 = Foo4484.Foo Foo4483.foo
