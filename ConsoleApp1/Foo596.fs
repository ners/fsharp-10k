namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo596 = Foo of Foo595 | Bar

[<RequireQualifiedAccess>]
module Foo596 =
    let foo: Foo596 = Foo596.Foo Foo595.foo
