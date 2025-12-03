namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4546 = Foo of Foo4545 | Bar

[<RequireQualifiedAccess>]
module Foo4546 =
    let foo: Foo4546 = Foo4546.Foo Foo4545.foo
