namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo184 = Foo of Foo183 | Bar

[<RequireQualifiedAccess>]
module Foo184 =
    let foo: Foo184 = Foo184.Foo Foo183.foo
