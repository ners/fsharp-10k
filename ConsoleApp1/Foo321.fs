namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo321 = Foo of Foo320 | Bar

[<RequireQualifiedAccess>]
module Foo321 =
    let foo: Foo321 = Foo321.Foo Foo320.foo
