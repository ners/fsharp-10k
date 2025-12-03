namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9027 = Foo of Foo9026 | Bar

[<RequireQualifiedAccess>]
module Foo9027 =
    let foo: Foo9027 = Foo9027.Foo Foo9026.foo
