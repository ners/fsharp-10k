namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8556 = Foo of Foo8555 | Bar

[<RequireQualifiedAccess>]
module Foo8556 =
    let foo: Foo8556 = Foo8556.Foo Foo8555.foo
