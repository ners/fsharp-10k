namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo137 = Foo of Foo136 | Bar

[<RequireQualifiedAccess>]
module Foo137 =
    let foo: Foo137 = Foo137.Foo Foo136.foo
