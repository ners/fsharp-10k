namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo23 = Foo of Foo22 | Bar

[<RequireQualifiedAccess>]
module Foo23 =
    let foo: Foo23 = Foo23.Foo Foo22.foo
