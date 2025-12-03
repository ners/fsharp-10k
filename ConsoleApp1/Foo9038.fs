namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9038 = Foo of Foo9037 | Bar

[<RequireQualifiedAccess>]
module Foo9038 =
    let foo: Foo9038 = Foo9038.Foo Foo9037.foo
