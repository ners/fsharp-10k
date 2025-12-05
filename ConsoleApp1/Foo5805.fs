namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5805 =
    | Foo of Foo5804
    | Bar

[<RequireQualifiedAccess>]
module Foo5805 =
    let foo: Foo5805 = Foo5805.Foo Foo5804.foo

    let tryGetFoo (foo: Foo5805) : Foo5804 option =
        match foo with
        | Foo5805.Foo foo -> Some foo
        | Foo5805.Bar -> None
