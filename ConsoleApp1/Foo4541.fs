namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4541 =
    | Foo of Foo4540
    | Bar

[<RequireQualifiedAccess>]
module Foo4541 =
    let foo: Foo4541 = Foo4541.Foo Foo4540.foo

    let tryGetFoo (foo: Foo4541) : Foo4540 option =
        match foo with
        | Foo4541.Foo foo -> Some foo
        | Foo4541.Bar -> None
