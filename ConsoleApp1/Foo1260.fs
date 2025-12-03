namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1260 = Foo of Foo1259 | Bar

[<RequireQualifiedAccess>]
module Foo1260 =
    let foo: Foo1260 = Foo1260.Foo Foo1259.foo
