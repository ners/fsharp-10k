namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9641 = Foo of Foo9640 | Bar

[<RequireQualifiedAccess>]
module Foo9641 =
    let foo: Foo9641 = Foo9641.Foo Foo9640.foo
