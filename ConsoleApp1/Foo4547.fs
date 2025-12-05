namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4547 =
    | Foo of Foo4546
    | Bar

[<RequireQualifiedAccess>]
module Foo4547 =
    let foo: Foo4547 = Foo4547.Foo Foo4546.foo

    let tryGetFoo (foo: Foo4547) : Foo4546 option =
        match foo with
        | Foo4547.Foo foo -> Some foo
        | Foo4547.Bar -> None
