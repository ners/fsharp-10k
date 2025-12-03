namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3445 = Foo of Foo3444 | Bar

[<RequireQualifiedAccess>]
module Foo3445 =
    let foo: Foo3445 = Foo3445.Foo Foo3444.foo
