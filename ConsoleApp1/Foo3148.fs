namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3148 = Foo of Foo3147 | Bar

[<RequireQualifiedAccess>]
module Foo3148 =
    let foo: Foo3148 = Foo3148.Foo Foo3147.foo
