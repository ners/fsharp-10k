namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3149 = Foo of Foo3148 | Bar

[<RequireQualifiedAccess>]
module Foo3149 =
    let foo: Foo3149 = Foo3149.Foo Foo3148.foo
