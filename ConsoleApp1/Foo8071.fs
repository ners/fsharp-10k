namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8071 = Foo of Foo8070 | Bar

[<RequireQualifiedAccess>]
module Foo8071 =
    let foo: Foo8071 = Foo8071.Foo Foo8070.foo
