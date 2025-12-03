namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo545 = Foo of Foo544 | Bar

[<RequireQualifiedAccess>]
module Foo545 =
    let foo: Foo545 = Foo545.Foo Foo544.foo
