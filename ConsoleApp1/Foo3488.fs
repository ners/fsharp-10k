namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3488 = Foo of Foo3487 | Bar

[<RequireQualifiedAccess>]
module Foo3488 =
    let foo: Foo3488 = Foo3488.Foo Foo3487.foo
