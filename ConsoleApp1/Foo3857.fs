namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3857 = Foo of Foo3856 | Bar

[<RequireQualifiedAccess>]
module Foo3857 =
    let foo: Foo3857 = Foo3857.Foo Foo3856.foo
