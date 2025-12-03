namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8070 = Foo of Foo8069 | Bar

[<RequireQualifiedAccess>]
module Foo8070 =
    let foo: Foo8070 = Foo8070.Foo Foo8069.foo
