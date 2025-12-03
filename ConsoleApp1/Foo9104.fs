namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9104 = Foo of Foo9103 | Bar

[<RequireQualifiedAccess>]
module Foo9104 =
    let foo: Foo9104 = Foo9104.Foo Foo9103.foo
