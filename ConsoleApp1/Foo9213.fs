namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9213 = Foo of Foo9212 | Bar

[<RequireQualifiedAccess>]
module Foo9213 =
    let foo: Foo9213 = Foo9213.Foo Foo9212.foo
