namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3856 = Foo of Foo3855 | Bar

[<RequireQualifiedAccess>]
module Foo3856 =
    let foo: Foo3856 = Foo3856.Foo Foo3855.foo
