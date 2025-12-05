namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9110 =
    | Foo of Foo9109
    | Bar

[<RequireQualifiedAccess>]
module Foo9110 =
    let foo: Foo9110 = Foo9110.Foo Foo9109.foo

    let tryGetFoo (foo: Foo9110) : Foo9109 option =
        match foo with
        | Foo9110.Foo foo -> Some foo
        | Foo9110.Bar -> None
