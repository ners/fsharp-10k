namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9444 = Foo of Foo9443 | Bar

[<RequireQualifiedAccess>]
module Foo9444 =
    let foo: Foo9444 = Foo9444.Foo Foo9443.foo
