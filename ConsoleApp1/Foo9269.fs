namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9269 =
    | Foo of Foo9268
    | Bar

[<RequireQualifiedAccess>]
module Foo9269 =
    let foo: Foo9269 = Foo9269.Foo Foo9268.foo

    let tryGetFoo (foo: Foo9269) : Foo9268 option =
        match foo with
        | Foo9269.Foo foo -> Some foo
        | Foo9269.Bar -> None
