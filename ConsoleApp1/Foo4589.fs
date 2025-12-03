namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4589 = Foo of Foo4588 | Bar

[<RequireQualifiedAccess>]
module Foo4589 =
    let foo: Foo4589 = Foo4589.Foo Foo4588.foo
