namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9704 = Foo of Foo9703 | Bar

[<RequireQualifiedAccess>]
module Foo9704 =
    let foo: Foo9704 = Foo9704.Foo Foo9703.foo
