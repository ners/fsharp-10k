namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8872 = Foo of Foo8871 | Bar

[<RequireQualifiedAccess>]
module Foo8872 =
    let foo: Foo8872 = Foo8872.Foo Foo8871.foo
