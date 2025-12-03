namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9020 = Foo of Foo9019 | Bar

[<RequireQualifiedAccess>]
module Foo9020 =
    let foo: Foo9020 = Foo9020.Foo Foo9019.foo
