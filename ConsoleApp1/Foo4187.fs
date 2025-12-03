namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4187 = Foo of Foo4186 | Bar

[<RequireQualifiedAccess>]
module Foo4187 =
    let foo: Foo4187 = Foo4187.Foo Foo4186.foo
