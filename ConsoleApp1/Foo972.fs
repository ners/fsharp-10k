namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo972 =
    | Foo of Foo971
    | Bar

[<RequireQualifiedAccess>]
module Foo972 =
    let foo: Foo972 = Foo972.Foo Foo971.foo

    let tryGetFoo (foo: Foo972) : Foo971 option =
        match foo with
        | Foo972.Foo foo -> Some foo
        | Foo972.Bar -> None
