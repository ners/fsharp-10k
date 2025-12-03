namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6545 = Foo of Foo6544 | Bar

[<RequireQualifiedAccess>]
module Foo6545 =
    let foo: Foo6545 = Foo6545.Foo Foo6544.foo
