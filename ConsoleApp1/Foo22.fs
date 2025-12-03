namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo22 = Foo of Foo21 | Bar

[<RequireQualifiedAccess>]
module Foo22 =
    let foo: Foo22 = Foo22.Foo Foo21.foo
