namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9615 = Foo of Foo9614 | Bar

[<RequireQualifiedAccess>]
module Foo9615 =
    let foo: Foo9615 = Foo9615.Foo Foo9614.foo
