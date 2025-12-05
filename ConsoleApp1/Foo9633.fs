namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9633 =
    | Foo of Foo9632
    | Bar

[<RequireQualifiedAccess>]
module Foo9633 =
    let foo: Foo9633 = Foo9633.Foo Foo9632.foo

    let tryGetFoo (foo: Foo9633) : Foo9632 option =
        match foo with
        | Foo9633.Foo foo -> Some foo
        | Foo9633.Bar -> None
