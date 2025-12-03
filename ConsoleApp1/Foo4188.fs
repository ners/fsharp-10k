namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4188 = Foo of Foo4187 | Bar

[<RequireQualifiedAccess>]
module Foo4188 =
    let foo: Foo4188 = Foo4188.Foo Foo4187.foo
