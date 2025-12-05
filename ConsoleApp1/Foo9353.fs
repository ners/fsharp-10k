namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9353 =
    | Foo of Foo9352
    | Bar

[<RequireQualifiedAccess>]
module Foo9353 =
    let foo: Foo9353 = Foo9353.Foo Foo9352.foo

    let tryGetFoo (foo: Foo9353) : Foo9352 option =
        match foo with
        | Foo9353.Foo foo -> Some foo
        | Foo9353.Bar -> None
