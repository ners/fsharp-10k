namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo403 =
    | Foo of Foo402
    | Bar

[<RequireQualifiedAccess>]
module Foo403 =
    let foo: Foo403 = Foo403.Foo Foo402.foo

    let tryGetFoo (foo: Foo403) : Foo402 option =
        match foo with
        | Foo403.Foo foo -> Some foo
        | Foo403.Bar -> None
