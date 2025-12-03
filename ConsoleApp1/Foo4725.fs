namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4725 = Foo of Foo4724 | Bar

[<RequireQualifiedAccess>]
module Foo4725 =
    let foo: Foo4725 = Foo4725.Foo Foo4724.foo
