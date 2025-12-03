namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5546 = Foo of Foo5545 | Bar

[<RequireQualifiedAccess>]
module Foo5546 =
    let foo: Foo5546 = Foo5546.Foo Foo5545.foo
