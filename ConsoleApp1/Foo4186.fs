namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4186 =
    | Foo of Foo4185
    | Bar

[<RequireQualifiedAccess>]
module Foo4186 =
    let foo: Foo4186 = Foo4186.Foo Foo4185.foo

    let tryGetFoo (foo: Foo4186) : Foo4185 option =
        match foo with
        | Foo4186.Foo foo -> Some foo
        | Foo4186.Bar -> None
