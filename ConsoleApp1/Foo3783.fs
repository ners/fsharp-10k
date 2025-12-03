namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3783 = Foo of Foo3782 | Bar

[<RequireQualifiedAccess>]
module Foo3783 =
    let foo: Foo3783 = Foo3783.Foo Foo3782.foo
