namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2620 = Foo of Foo2619 | Bar

[<RequireQualifiedAccess>]
module Foo2620 =
    let foo: Foo2620 = Foo2620.Foo Foo2619.foo
