namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4168 =
    | Foo of Foo4167
    | Bar

[<RequireQualifiedAccess>]
module Foo4168 =
    let foo: Foo4168 = Foo4168.Foo Foo4167.foo

    let tryGetFoo (foo: Foo4168) : Foo4167 option =
        match foo with
        | Foo4168.Foo foo -> Some foo
        | Foo4168.Bar -> None
