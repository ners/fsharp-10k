namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4016 =
    | Foo of Foo4015
    | Bar

[<RequireQualifiedAccess>]
module Foo4016 =
    let foo: Foo4016 = Foo4016.Foo Foo4015.foo

    let tryGetFoo (foo: Foo4016) : Foo4015 option =
        match foo with
        | Foo4016.Foo foo -> Some foo
        | Foo4016.Bar -> None
