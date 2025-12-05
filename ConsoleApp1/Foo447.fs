namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo447 =
    | Foo of Foo446
    | Bar

[<RequireQualifiedAccess>]
module Foo447 =
    let foo: Foo447 = Foo447.Foo Foo446.foo

    let tryGetFoo (foo: Foo447) : Foo446 option =
        match foo with
        | Foo447.Foo foo -> Some foo
        | Foo447.Bar -> None
