namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3616 = Foo of Foo3615 | Bar

[<RequireQualifiedAccess>]
module Foo3616 =
    let foo: Foo3616 = Foo3616.Foo Foo3615.foo
