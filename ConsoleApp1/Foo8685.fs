namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8685 = Foo of Foo8684 | Bar

[<RequireQualifiedAccess>]
module Foo8685 =
    let foo: Foo8685 = Foo8685.Foo Foo8684.foo
