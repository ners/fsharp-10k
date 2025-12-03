namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9028 = Foo of Foo9027 | Bar

[<RequireQualifiedAccess>]
module Foo9028 =
    let foo: Foo9028 = Foo9028.Foo Foo9027.foo
