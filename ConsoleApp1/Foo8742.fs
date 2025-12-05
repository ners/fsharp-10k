namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8742 =
    | Foo of Foo8741
    | Bar

[<RequireQualifiedAccess>]
module Foo8742 =
    let foo: Foo8742 = Foo8742.Foo Foo8741.foo

    let tryGetFoo (foo: Foo8742) : Foo8741 option =
        match foo with
        | Foo8742.Foo foo -> Some foo
        | Foo8742.Bar -> None
