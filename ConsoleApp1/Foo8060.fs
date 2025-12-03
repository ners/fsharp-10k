namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8060 = Foo of Foo8059 | Bar

[<RequireQualifiedAccess>]
module Foo8060 =
    let foo: Foo8060 = Foo8060.Foo Foo8059.foo
