namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1091 = Foo of Foo1090 | Bar

[<RequireQualifiedAccess>]
module Foo1091 =
    let foo: Foo1091 = Foo1091.Foo Foo1090.foo
