namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9938 =
    | Foo of Foo9937
    | Bar

[<RequireQualifiedAccess>]
module Foo9938 =
    let foo: Foo9938 = Foo9938.Foo Foo9937.foo

    let tryGetFoo (foo: Foo9938) : Foo9937 option =
        match foo with
        | Foo9938.Foo foo -> Some foo
        | Foo9938.Bar -> None
