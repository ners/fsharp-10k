namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1259 = Foo of Foo1258 | Bar

[<RequireQualifiedAccess>]
module Foo1259 =
    let foo: Foo1259 = Foo1259.Foo Foo1258.foo
