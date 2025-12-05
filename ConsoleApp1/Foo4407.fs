namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4407 =
    | Foo of Foo4406
    | Bar

[<RequireQualifiedAccess>]
module Foo4407 =
    let foo: Foo4407 = Foo4407.Foo Foo4406.foo

    let tryGetFoo (foo: Foo4407) : Foo4406 option =
        match foo with
        | Foo4407.Foo foo -> Some foo
        | Foo4407.Bar -> None
