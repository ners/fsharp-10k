namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3435 = Foo of Foo3434 | Bar

[<RequireQualifiedAccess>]
module Foo3435 =
    let foo: Foo3435 = Foo3435.Foo Foo3434.foo
