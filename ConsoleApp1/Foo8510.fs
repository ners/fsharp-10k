namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8510 = Foo of Foo8509 | Bar

[<RequireQualifiedAccess>]
module Foo8510 =
    let foo: Foo8510 = Foo8510.Foo Foo8509.foo
