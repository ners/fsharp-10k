namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3733 = Foo of Foo3732 | Bar

[<RequireQualifiedAccess>]
module Foo3733 =
    let foo: Foo3733 = Foo3733.Foo Foo3732.foo
