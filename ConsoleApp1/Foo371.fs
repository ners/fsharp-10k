namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo371 =
    | Foo of Foo370
    | Bar

[<RequireQualifiedAccess>]
module Foo371 =
    let foo: Foo371 = Foo371.Foo Foo370.foo

    let tryGetFoo (foo: Foo371) : Foo370 option =
        match foo with
        | Foo371.Foo foo -> Some foo
        | Foo371.Bar -> None
