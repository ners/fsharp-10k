namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9254 =
    | Foo of Foo9253
    | Bar

[<RequireQualifiedAccess>]
module Foo9254 =
    let foo: Foo9254 = Foo9254.Foo Foo9253.foo

    let tryGetFoo (foo: Foo9254) : Foo9253 option =
        match foo with
        | Foo9254.Foo foo -> Some foo
        | Foo9254.Bar -> None
