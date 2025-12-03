namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3630 = Foo of Foo3629 | Bar

[<RequireQualifiedAccess>]
module Foo3630 =
    let foo: Foo3630 = Foo3630.Foo Foo3629.foo
