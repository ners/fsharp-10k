namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3962 = Foo of Foo3961 | Bar

[<RequireQualifiedAccess>]
module Foo3962 =
    let foo: Foo3962 = Foo3962.Foo Foo3961.foo
