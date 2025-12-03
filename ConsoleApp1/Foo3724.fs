namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3724 = Foo of Foo3723 | Bar

[<RequireQualifiedAccess>]
module Foo3724 =
    let foo: Foo3724 = Foo3724.Foo Foo3723.foo
