namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo991 =
    | Foo of Foo990
    | Bar

[<RequireQualifiedAccess>]
module Foo991 =
    let foo: Foo991 = Foo991.Foo Foo990.foo

    let tryGetFoo (foo: Foo991) : Foo990 option =
        match foo with
        | Foo991.Foo foo -> Some foo
        | Foo991.Bar -> None
