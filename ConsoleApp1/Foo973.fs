namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo973 =
    | Foo of Foo972
    | Bar

[<RequireQualifiedAccess>]
module Foo973 =
    let foo: Foo973 = Foo973.Foo Foo972.foo

    let tryGetFoo (foo: Foo973) : Foo972 option =
        match foo with
        | Foo973.Foo foo -> Some foo
        | Foo973.Bar -> None
