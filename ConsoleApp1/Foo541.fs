namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo541 =
    | Foo of Foo540
    | Bar

[<RequireQualifiedAccess>]
module Foo541 =
    let foo: Foo541 = Foo541.Foo Foo540.foo

    let tryGetFoo (foo: Foo541) : Foo540 option =
        match foo with
        | Foo541.Foo foo -> Some foo
        | Foo541.Bar -> None
