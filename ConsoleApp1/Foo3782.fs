namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3782 = Foo of Foo3781 | Bar

[<RequireQualifiedAccess>]
module Foo3782 =
    let foo: Foo3782 = Foo3782.Foo Foo3781.foo
