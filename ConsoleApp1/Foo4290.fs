namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4290 =
    | Foo of Foo4289
    | Bar

[<RequireQualifiedAccess>]
module Foo4290 =
    let foo: Foo4290 = Foo4290.Foo Foo4289.foo

    let tryGetFoo (foo: Foo4290) : Foo4289 option =
        match foo with
        | Foo4290.Foo foo -> Some foo
        | Foo4290.Bar -> None
