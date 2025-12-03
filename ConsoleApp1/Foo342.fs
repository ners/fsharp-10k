namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo342 = Foo of Foo341 | Bar

[<RequireQualifiedAccess>]
module Foo342 =
    let foo: Foo342 = Foo342.Foo Foo341.foo
