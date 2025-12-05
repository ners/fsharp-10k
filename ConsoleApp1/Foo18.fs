namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo18 =
    | Foo of Foo17
    | Bar

[<RequireQualifiedAccess>]
module Foo18 =
    let foo: Foo18 = Foo18.Foo Foo17.foo

    let tryGetFoo (foo: Foo18) : Foo17 option =
        match foo with
        | Foo18.Foo foo -> Some foo
        | Foo18.Bar -> None
