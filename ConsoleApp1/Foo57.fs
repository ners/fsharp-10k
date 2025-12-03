namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo57 = Foo of Foo56 | Bar

[<RequireQualifiedAccess>]
module Foo57 =
    let foo: Foo57 = Foo57.Foo Foo56.foo
