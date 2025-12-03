namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8641 = Foo of Foo8640 | Bar

[<RequireQualifiedAccess>]
module Foo8641 =
    let foo: Foo8641 = Foo8641.Foo Foo8640.foo
