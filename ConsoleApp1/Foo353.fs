namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo353 =
    | Foo of Foo352
    | Bar

[<RequireQualifiedAccess>]
module Foo353 =
    let foo: Foo353 = Foo353.Foo Foo352.foo

    let tryGetFoo (foo: Foo353) : Foo352 option =
        match foo with
        | Foo353.Foo foo -> Some foo
        | Foo353.Bar -> None
