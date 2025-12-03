namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3741 = Foo of Foo3740 | Bar

[<RequireQualifiedAccess>]
module Foo3741 =
    let foo: Foo3741 = Foo3741.Foo Foo3740.foo
