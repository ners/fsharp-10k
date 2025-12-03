namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo24 = Foo of Foo23 | Bar

[<RequireQualifiedAccess>]
module Foo24 =
    let foo: Foo24 = Foo24.Foo Foo23.foo
