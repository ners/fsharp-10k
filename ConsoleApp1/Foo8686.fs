namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8686 = Foo of Foo8685 | Bar

[<RequireQualifiedAccess>]
module Foo8686 =
    let foo: Foo8686 = Foo8686.Foo Foo8685.foo
