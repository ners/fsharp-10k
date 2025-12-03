namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo360 = Foo of Foo359 | Bar

[<RequireQualifiedAccess>]
module Foo360 =
    let foo: Foo360 = Foo360.Foo Foo359.foo
