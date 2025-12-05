namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9962 =
    | Foo of Foo9961
    | Bar

[<RequireQualifiedAccess>]
module Foo9962 =
    let foo: Foo9962 = Foo9962.Foo Foo9961.foo

    let tryGetFoo (foo: Foo9962) : Foo9961 option =
        match foo with
        | Foo9962.Foo foo -> Some foo
        | Foo9962.Bar -> None
