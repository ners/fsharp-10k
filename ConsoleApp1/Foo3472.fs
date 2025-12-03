namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3472 = Foo of Foo3471 | Bar

[<RequireQualifiedAccess>]
module Foo3472 =
    let foo: Foo3472 = Foo3472.Foo Foo3471.foo
