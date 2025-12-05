namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo942 =
    | Foo of Foo941
    | Bar

[<RequireQualifiedAccess>]
module Foo942 =
    let foo: Foo942 = Foo942.Foo Foo941.foo

    let tryGetFoo (foo: Foo942) : Foo941 option =
        match foo with
        | Foo942.Foo foo -> Some foo
        | Foo942.Bar -> None
