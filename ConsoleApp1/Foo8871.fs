namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8871 = Foo of Foo8870 | Bar

[<RequireQualifiedAccess>]
module Foo8871 =
    let foo: Foo8871 = Foo8871.Foo Foo8870.foo
