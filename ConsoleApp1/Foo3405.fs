namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3405 = Foo of Foo3404 | Bar

[<RequireQualifiedAccess>]
module Foo3405 =
    let foo: Foo3405 = Foo3405.Foo Foo3404.foo
