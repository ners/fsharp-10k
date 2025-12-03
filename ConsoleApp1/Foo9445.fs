namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9445 = Foo of Foo9444 | Bar

[<RequireQualifiedAccess>]
module Foo9445 =
    let foo: Foo9445 = Foo9445.Foo Foo9444.foo
