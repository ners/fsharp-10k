namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo217 =
    | Foo of Foo216
    | Bar

[<RequireQualifiedAccess>]
module Foo217 =
    let foo: Foo217 = Foo217.Foo Foo216.foo

    let tryGetFoo (foo: Foo217) : Foo216 option =
        match foo with
        | Foo217.Foo foo -> Some foo
        | Foo217.Bar -> None
