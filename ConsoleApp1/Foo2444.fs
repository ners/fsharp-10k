namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2444 = Foo of Foo2443 | Bar

[<RequireQualifiedAccess>]
module Foo2444 =
    let foo: Foo2444 = Foo2444.Foo Foo2443.foo
