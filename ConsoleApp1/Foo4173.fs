namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4173 =
    | Foo of Foo4172
    | Bar

[<RequireQualifiedAccess>]
module Foo4173 =
    let foo: Foo4173 = Foo4173.Foo Foo4172.foo

    let tryGetFoo (foo: Foo4173) : Foo4172 option =
        match foo with
        | Foo4173.Foo foo -> Some foo
        | Foo4173.Bar -> None
