namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8145 = Foo of Foo8144 | Bar

[<RequireQualifiedAccess>]
module Foo8145 =
    let foo: Foo8145 = Foo8145.Foo Foo8144.foo
