namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3538 = Foo of Foo3537 | Bar

[<RequireQualifiedAccess>]
module Foo3538 =
    let foo: Foo3538 = Foo3538.Foo Foo3537.foo
