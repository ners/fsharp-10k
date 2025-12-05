namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4176 =
    | Foo of Foo4175
    | Bar

[<RequireQualifiedAccess>]
module Foo4176 =
    let foo: Foo4176 = Foo4176.Foo Foo4175.foo

    let tryGetFoo (foo: Foo4176) : Foo4175 option =
        match foo with
        | Foo4176.Foo foo -> Some foo
        | Foo4176.Bar -> None
