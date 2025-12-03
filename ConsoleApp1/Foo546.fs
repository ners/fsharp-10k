namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo546 = Foo of Foo545 | Bar

[<RequireQualifiedAccess>]
module Foo546 =
    let foo: Foo546 = Foo546.Foo Foo545.foo
