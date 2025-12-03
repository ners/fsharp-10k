namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3003 = Foo of Foo3002 | Bar

[<RequireQualifiedAccess>]
module Foo3003 =
    let foo: Foo3003 = Foo3003.Foo Foo3002.foo
