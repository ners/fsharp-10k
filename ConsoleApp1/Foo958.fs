namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo958 = Foo of Foo957 | Bar

[<RequireQualifiedAccess>]
module Foo958 =
    let foo: Foo958 = Foo958.Foo Foo957.foo
