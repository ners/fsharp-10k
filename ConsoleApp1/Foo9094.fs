namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9094 =
    | Foo of Foo9093
    | Bar

[<RequireQualifiedAccess>]
module Foo9094 =
    let foo: Foo9094 = Foo9094.Foo Foo9093.foo

    let tryGetFoo (foo: Foo9094) : Foo9093 option =
        match foo with
        | Foo9094.Foo foo -> Some foo
        | Foo9094.Bar -> None
