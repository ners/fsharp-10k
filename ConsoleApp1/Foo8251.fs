namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8251 = Foo of Foo8250 | Bar

[<RequireQualifiedAccess>]
module Foo8251 =
    let foo: Foo8251 = Foo8251.Foo Foo8250.foo
