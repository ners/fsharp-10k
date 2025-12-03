namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3614 = Foo of Foo3613 | Bar

[<RequireQualifiedAccess>]
module Foo3614 =
    let foo: Foo3614 = Foo3614.Foo Foo3613.foo
