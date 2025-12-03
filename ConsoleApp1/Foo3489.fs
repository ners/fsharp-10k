namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3489 = Foo of Foo3488 | Bar

[<RequireQualifiedAccess>]
module Foo3489 =
    let foo: Foo3489 = Foo3489.Foo Foo3488.foo
