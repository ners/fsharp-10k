namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo742 =
    | Foo of Foo741
    | Bar

[<RequireQualifiedAccess>]
module Foo742 =
    let foo: Foo742 = Foo742.Foo Foo741.foo

    let tryGetFoo (foo: Foo742) : Foo741 option =
        match foo with
        | Foo742.Foo foo -> Some foo
        | Foo742.Bar -> None
