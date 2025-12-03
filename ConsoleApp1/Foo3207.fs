namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3207 = Foo of Foo3206 | Bar

[<RequireQualifiedAccess>]
module Foo3207 =
    let foo: Foo3207 = Foo3207.Foo Foo3206.foo
