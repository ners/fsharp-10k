namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4169 =
    | Foo of Foo4168
    | Bar

[<RequireQualifiedAccess>]
module Foo4169 =
    let foo: Foo4169 = Foo4169.Foo Foo4168.foo

    let tryGetFoo (foo: Foo4169) : Foo4168 option =
        match foo with
        | Foo4169.Foo foo -> Some foo
        | Foo4169.Bar -> None
