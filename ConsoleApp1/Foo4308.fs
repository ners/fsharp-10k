namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4308 =
    | Foo of Foo4307
    | Bar

[<RequireQualifiedAccess>]
module Foo4308 =
    let foo: Foo4308 = Foo4308.Foo Foo4307.foo

    let tryGetFoo (foo: Foo4308) : Foo4307 option =
        match foo with
        | Foo4308.Foo foo -> Some foo
        | Foo4308.Bar -> None
