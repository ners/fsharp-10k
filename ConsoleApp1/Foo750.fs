namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo750 = Foo of Foo749 | Bar

[<RequireQualifiedAccess>]
module Foo750 =
    let foo: Foo750 = Foo750.Foo Foo749.foo
