namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8557 = Foo of Foo8556 | Bar

[<RequireQualifiedAccess>]
module Foo8557 =
    let foo: Foo8557 = Foo8557.Foo Foo8556.foo
