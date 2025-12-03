namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9541 = Foo of Foo9540 | Bar

[<RequireQualifiedAccess>]
module Foo9541 =
    let foo: Foo9541 = Foo9541.Foo Foo9540.foo
