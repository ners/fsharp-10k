namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4596 = Foo of Foo4595 | Bar

[<RequireQualifiedAccess>]
module Foo4596 =
    let foo: Foo4596 = Foo4596.Foo Foo4595.foo
